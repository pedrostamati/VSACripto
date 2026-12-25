using System.Globalization;
using System.Text;

namespace VsaMonitor;

/// <summary>
/// v15.6 · ★ Estrategia validada BTC·ETH (velas diarias). Las mismas reglas que la tarjeta «💰 Estrategia validada» de la app
/// (y que el «Especialista BTC·ETH» de Pulso Pro), con la misma cuenta:
///   BTC: compra si el cierre supera el mayor de los 20 cierres anteriores con volumen ≥ 1,5× su media de 20 días.
///   ETH: compra si la SuperTrend (10 · 3 ATR de Wilder) está alcista y el cierre supera la EMA 20.
///   Las dos: solo con el cierre sobre su SMA 200 y BTC sobre la suya. Venta: cierre diario bajo la EMA 20.
/// Se decide al cierre (00:00 UTC = 21:00 ART) y se opera en la apertura siguiente.
/// </summary>
public static class Especialista
{
    public sealed class Status
    {
        public string Sym = "";
        public long LastOpenTime;
        public double LastClose, EmaThr, SmaThr, Dch, VolThr, VolLast, VolAvgLast, StLine, BtcSmaThr, Atr22;
        public bool StUp, BtcOk = true, InPos;
        public string? SignalToday;              // "BUY" / "SELL" si la última vela cerrada dio señal
        public string? LastSigType;
        public long LastSigTime;
        public double LastSigPrice;
        public double SmaAtLast, EmaAtLast;
        public double BuyThr => Sym == "ETH" ? Math.Max(Math.Max(EmaThr, SmaThr), StUp ? double.NegativeInfinity : StLine) : Math.Max(Dch, SmaThr);
    }

    private static bool Fin(double x) => !double.IsNaN(x) && !double.IsInfinity(x);

    private static double[] Sma(double[] a, int p)
    {
        var o = new double[a.Length]; double s = 0;
        for (int i = 0; i < a.Length; i++) { s += a[i]; if (i >= p) s -= a[i - p]; o[i] = i >= p - 1 ? s / p : double.NaN; }
        return o;
    }

    private static double[] Ema(double[] a, int p)
    {
        var o = new double[a.Length]; double k = 2.0 / (p + 1), e = double.NaN;
        for (int i = 0; i < a.Length; i++)
        {
            if (i == p - 1) { double s = 0; for (int j = 0; j < p; j++) s += a[j]; e = s / p; }
            else if (i >= p) e = a[i] * k + e * (1 - k);
            o[i] = i >= p - 1 ? e : double.NaN;
        }
        return o;
    }

    private static double[] Atr(IList<Candle> b, int p)
    {
        int n = b.Count; var o = new double[n]; var tr = new double[n];
        for (int i = 0; i < n; i++)
        {
            double hl = b[i].High - b[i].Low;
            tr[i] = i == 0 ? hl : Math.Max(hl, Math.Max(Math.Abs(b[i].High - b[i - 1].Close), Math.Abs(b[i].Low - b[i - 1].Close)));
            o[i] = double.NaN;
        }
        if (n < p) return o;
        double s = 0; for (int i = 0; i < p; i++) s += tr[i];
        o[p - 1] = s / p;
        for (int i = p; i < n; i++) o[i] = (o[i - 1] * (p - 1) + tr[i]) / p;
        return o;
    }

    private static (int[] Dir, double[] Line) SuperTrend(IList<Candle> b, int n, double m)
    {
        var a = Atr(b, n); int len = b.Count; var dir = new int[len]; var line = new double[len];
        double ub = double.NaN, lb = double.NaN; int d = 1;
        for (int i = 0; i < len; i++)
        {
            dir[i] = -1; line[i] = double.NaN;
            if (!Fin(a[i])) continue;
            double md = (b[i].High + b[i].Low) / 2, bu = md + m * a[i], bl = md - m * a[i], pub = ub, plb = lb, pc = i > 0 ? b[i - 1].Close : b[i].Close;
            ub = !Fin(pub) || bu < pub || pc > pub ? bu : pub;
            lb = !Fin(plb) || bl > plb || pc < plb ? bl : plb;
            if (d == 1 && b[i].Close < lb) d = -1; else if (d == -1 && b[i].Close > ub) d = 1;
            dir[i] = d; line[i] = d == 1 ? lb : ub;
        }
        return (dir, line);
    }

    /// <summary>Evalúa la regla con velas diarias CERRADAS (sin la que está en formación).</summary>
    public static Status? Evaluate(string sym, List<Candle> closed, List<Candle>? btcClosed)
    {
        int n = closed.Count; if (n < 230) return null;
        var c = closed.Select(x => x.Close).ToArray(); var v = closed.Select(x => x.Volume).ToArray();
        var sma = Sma(c, 200); var ema = Ema(c, 20); var atr22 = Atr(closed, 22); var volAvg = Sma(v, 20); var st = SuperTrend(closed, 10, 3.0);
        var dch = new double[n];
        for (int i = 0; i < n; i++) { if (i < 20) { dch[i] = double.NaN; continue; } double hc = double.NegativeInfinity; for (int j = i - 20; j < i; j++) if (c[j] > hc) hc = c[j]; dch[i] = hc; }
        Dictionary<long, bool>? btcOk = null;
        double btcSmaThr = double.NaN;
        if (btcClosed != null && btcClosed.Count >= 200)
        {
            var bc = btcClosed.Select(x => x.Close).ToArray(); var bs = Sma(bc, 200);
            btcOk = new Dictionary<long, bool>(btcClosed.Count);
            for (int i = 0; i < btcClosed.Count; i++) btcOk[btcClosed[i].OpenTime] = !Fin(bs[i]) || bc[i] > bs[i];
            double s199 = 0; for (int i = bc.Length - 199; i < bc.Length; i++) s199 += bc[i]; btcSmaThr = s199 / 199;
        }
        bool BtcOkAt(long t) => btcOk == null || !btcOk.TryGetValue(t, out bool ok) || ok;
        bool EntryAt(int i)
        {
            if (!(Fin(sma[i]) && c[i] > sma[i])) return false;
            if (!BtcOkAt(closed[i].OpenTime)) return false;
            if (sym == "ETH") return st.Dir[i] == 1 && Fin(ema[i]) && c[i] > ema[i];
            bool volOk = volAvg[i] > 0 && v[i] > 1.5 * volAvg[i];
            return Fin(dch[i]) && c[i] > dch[i] && volOk;
        }
        var s = new Status { Sym = sym };
        bool inPos = false; int lastSigIdx = -1;
        for (int i = 0; i < n; i++)
        {
            if (!inPos) { if (EntryAt(i)) { inPos = true; lastSigIdx = i; s.LastSigType = "BUY"; } }
            else if (Fin(ema[i]) && c[i] < ema[i]) { inPos = false; lastSigIdx = i; s.LastSigType = "SELL"; }
        }
        int k = n - 1;
        s.InPos = inPos;
        if (lastSigIdx >= 0) { s.LastSigTime = closed[lastSigIdx].OpenTime; s.LastSigPrice = c[lastSigIdx]; }
        s.SignalToday = lastSigIdx == k ? s.LastSigType : null;
        s.LastOpenTime = closed[k].OpenTime; s.LastClose = c[k]; s.EmaThr = ema[k]; s.EmaAtLast = ema[k]; s.SmaAtLast = sma[k]; s.Atr22 = atr22[k];
        double s199b = 0; for (int i = k - 198; i <= k; i++) s199b += c[i]; s.SmaThr = s199b / 199;
        double mx = double.NegativeInfinity; for (int i = k - 19; i <= k; i++) if (c[i] > mx) mx = c[i]; s.Dch = mx;
        double v19 = 0; for (int i = k - 18; i <= k; i++) v19 += v[i];
        s.VolThr = (1.5 / 20.0) * v19 / (1 - 1.5 / 20.0); s.VolLast = v[k]; s.VolAvgLast = volAvg[k];
        s.StUp = st.Dir[k] == 1; s.StLine = st.Line[k];
        s.BtcSmaThr = btcSmaThr; s.BtcOk = BtcOkAt(closed[k].OpenTime);
        return s;
    }

    // Números con formato argentino (la app compila con InvariantGlobalization)
    public static string Ar(double x, int dec = 2)
    {
        if (!Fin(x)) return "—";
        string t = Math.Abs(x).ToString("N" + dec, CultureInfo.InvariantCulture).Replace(",", "§").Replace(".", ",").Replace("§", ".");
        return (x < 0 ? "−" : "") + t;
    }
    private static string Pct(double x, int dec = 1) => Fin(x) ? (x > 0 ? "+" : "") + Ar(x * 100, dec) + " %" : "—";
    private static string Day(long t) => DateTimeOffset.FromUnixTimeMilliseconds(t).UtcDateTime.ToString("dd/MM/yy", CultureInfo.InvariantCulture);

    /// <summary>Fracción del capital a invertir: lo menor entre riesgo ÷ distancia (3 ATR22, mínimo 2 %) y el tope.</summary>
    public static double SizeFraction(Status s, double riskPct, double capPct)
    {
        double dist = Math.Max(0.02, (Fin(s.Atr22) ? s.Atr22 : s.LastClose * 0.05) * 3.0 / s.LastClose);
        return Math.Min(riskPct / 100.0 / dist, capPct / 100.0);
    }

    public static string StatusLine(Status s)
    {
        string state = s.SignalToday == "BUY" ? "🟢 COMPRA (comprar en la apertura)" : s.SignalToday == "SELL" ? "🔴 VENTA (vender en la apertura)"
            : s.InPos ? $"EN POSICIÓN · vende si cierra < {Ar(s.EmaThr)}" : s.LastClose <= s.SmaThr ? $"FUERA · bloqueada por la SMA 200 (habilita con un cierre > {Ar(s.SmaThr)})"
            : (s.Sym == "ETH" && !s.BtcOk) ? $"FUERA · bloqueada: BTC debajo de su SMA 200 ({Ar(s.BtcSmaThr)})" : $"FUERA · compra si cierra > {Ar(s.BuyThr)}" + (s.Sym == "BTC" ? $" con volumen ≥ {Ar(s.VolThr, 0)} BTC" : "");
        return $"{s.Sym} {state}";
    }

    public static string SignalMessage(Status s, double riskPct, double capPct)
    {
        var sb = new StringBuilder();
        bool buy = s.SignalToday == "BUY";
        sb.Append(buy ? "★🟢 COMPRA CONFIRMADA · " : "★🔴 VENTA CONFIRMADA · ").Append(s.Sym).Append(" (estrategia validada, 1 día)\n");
        sb.Append($"Vela diaria del {Day(s.LastOpenTime)} (cierre 21:00 ART): {Ar(s.LastClose)} USDT\n");
        if (buy)
        {
            sb.Append(s.Sym == "BTC"
                ? $"Motivo: superó el máximo de 20 cierres con volumen {Ar(s.VolAvgLast > 0 ? s.VolLast / s.VolAvgLast : double.NaN, 2)}× su media, sobre su SMA 200.\n"
                : "Motivo: SuperTrend (10 · 3) alcista y cierre sobre la EMA 20, con ETH y BTC sobre su SMA 200.\n");
            double f = SizeFraction(s, riskPct, capPct);
            sb.Append($"🎯 Qué hacer: comprar en la apertura (ya abrió). Tamaño de referencia: {Ar(f * 100, 0)} % del capital (riesgo {Ar(riskPct, 0)} %, tope {Ar(capPct, 0)} %).\n");
            sb.Append($"🚪 Salida: vender cuando una vela diaria CIERRE bajo la EMA 20 (hoy: {Ar(s.EmaThr)}).\n");
        }
        else
        {
            sb.Append($"Motivo: cerró debajo de su EMA 20 ({Ar(s.EmaAtLast)}).\n");
            sb.Append("🎯 Qué hacer: vender en la apertura y esperar en USDT la próxima compra.\n");
        }
        sb.Append("📘 Regla con ganancia probada 2018–2026 después de comisiones (BTC: ruptura con volumen · ETH: SuperTrend + EMA 20 · filtros SMA 200 y BTC). Detalle en la tarjeta «💰 Estrategia validada» de la app.");
        return sb.ToString();
    }
}

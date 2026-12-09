# VSA & Orderflow v15.5.10 · Anticipo validado

Terminal cuantitativa autocontenida (Web, PWA, Android APK y Backend 24/7 en C# .NET 8) impulsada por APIs públicas gratuitas.

## v15.5.10 (lo visto en el celular a las 12:55 del 8/12)
1. **Amplitud del mercado limpia y única**: la tira de calor y la barra Risk-On/Off usaban universos y reglas distintas y contaban cualquier par USDT. En el listado en vivo de Binance del 8/12 a las 13:05, 15 de los 61 pares con más de 5 M de volumen no eran cripto: acciones y ETF tokenizados (NVDAB, SOXLB, SPCXB, MSTRB…), dos stables nuevas que no estaban en la lista (RWUSD y U, precio 1,0001–1,0005, rango 0,02–0,05 %) y oro tokenizado (XAUT, PAXG). De las 9 «subas» de la tira, 5 eran U (+0,01 %), XAUT (+0,67 %), PAXG (+0,65 %), SPCXB (+0,54 %) y TRX (+0,23 %). Ahora hay una sola amplitud: sin stables (lista + detector de anclaje a 1 USD: |precio − 1| < 1,2 % y rango de 24 h < 0,8 %), oro, envueltos (WBTC, WBETH, BNSOL), euro ni acciones tokenizadas (ticker bursátil + «B»; las criptos con base terminada en B están en una lista), y lo que se movió menos de ±0,5 % no vota. Mismo momento: 11 suben, 30 bajan, 5 planas → 27 % de las que se movieron, mediana −1,63 % → RISK-OFF. El chip muestra el porcentaje y el detalle.
2. **Backend, el mismo error y la misma corrección**: el reporte diario contaba todo par USDT con más de 20 M, stables incluidas. Con el listado de las 13:16 daba «43 % en verde · NEUTRAL», y 5 de los 9 verdes eran USDC, USD1, U, RLUSD y RWUSD (+0,01 a +0,04 %). Con la regla nueva, sobre el mismo listado: 46 criptos, 13 suben, 26 bajan, 7 planas, 33 %, mediana −1,23 % → RISK-OFF. La clasificación del backend (C#) y la de la app (JS) dan exactamente lo mismo sobre el mismo listado (probado).
3. **Escáner y ranking cross-sectional sin stables ni oro**: el Top 25 del escáner y el Top 10 de favoritas ya no traen stables, oro ni acciones tokenizadas (siguen en el buscador). En el ranking cross-sectional, RWUSD (una stable) salía 2.ª en Long y 1.ª en Short, y XAUT 4.ª y 3.ª: su rango casi nulo se premiaba como «baja volatilidad». Además, una sola moneda con +102 % (EDEN) dejaba a todas las demás con fuerza relativa bajo cero y el ranking de cortos elegía por baja volatilidad a las más fuertes (TRX, XRP, DOGE). El puntaje pasa a un z robusto (mediana y MAD, recortado a ±3): el primer corto es STRK (−10,9 %), la más débil. El listado sale por la capa de datos (data-api.binance.vision con respaldo).
4. **Pilar de funding del motor de 7 pilares**: «Exceso Largos (Funding / Deb.)» también se prendía con una baja de 24 h mayor a 1,5 %. Con funding −0,0042 % (cortos pagando) sumaba 13 puntos de VENTA por «Debilidad −3 %» (31 → 44): afirmaba un exceso de largos que el dato contradecía y contaba dos veces el momentum que ya mide el pilar de tendencia. Ahora mide solo funding y siempre lo muestra: «Funding −0,0042 %/8 h · pagan los cortos: no hay exceso de largos». Del lado compra, lo mismo con «Combustible squeeze (Funding)».
5. **Cono del Anticipo clásico sin inclinar cuando no hay ventaja**: el «Centro» de la tabla y el «P50» del gráfico salían de inclinar el cono con el mismo puntaje que no le ganó a la climatología, y la tarjeta lo llamaba «centro de la banda (deriva reciente)», que no era: en BTC 1D el filtro de Kalman marcaba −0,114 %/vela y el centro quedaba por encima del precio. Sin ventaja medida, el cono queda centrado en el precio (mismo ancho), la tabla muestra «± 80 %» (semiancho en logaritmo, la misma convención que el Anticipo v2), el cono del gráfico va en color neutro y sin etiqueta P50, y el HUD del gráfico muestra la misma lectura que la tarjeta (antes mostraba el título calibrado, que podía ser el opuesto). Con ventaja medida, todo vuelve a inclinarse.
6. **Libro profundo vigente**: si el precio cruza una pared del libro de 1000 niveles, se vuelve a bajar a los 30 s. Antes podía quedar hasta 5 minutos mostrando «ya la cruzó».
7. **Reglas que no pagan**: «débil» (ámbar) se asignaba con p < 0,10 del exceso bruto aunque el neto fuera negativo (1m, V02: neto −0,23 % por operación). Ahora esas reglas dicen «no cubre costos» (gris). La ayuda explica las dos etiquetas.
8. **Imanes y niveles**: un mismo precio con dos nombres ocupaba dos renglones de imanes; ahora se fusiona («VAL = Mín 20») y los niveles de estructura iguales se nombran juntos («mínimo de 20 velas = VAL»).
9. **Avisos**: la explicación de las alarmas agregaba a todo aviso «Esta señal fue evaluada con datos causales… y contrastada», también a los montajes (pre-avisos que no son reglas evaluadas); se quitó. Los pasos ya no saltan del 2 al 4. Spring y Upthrust dejan de prometer «excelente relación riesgo/beneficio»: remiten a la etiqueta de su regla en el par. Las alarmas de soporte/resistencia («una de las mejores entradas Long») y de pozos de liquidación («suele formar un piso excelente») pasan a decir lo que son: puntos de decisión que la app no midió, y en el caso de los pozos, una estimación. Los montajes usan coma decimal («A 0,02 ATR»).
10. **Pantalla**: los factores que solo existen en vivo van bajo el subtítulo «Solo en vivo · no suman al porcentaje» (el «no suma» dentro de la columna partía «Posición» en dos renglones). El glosario describe el motor de 7 pilares actual.

## v15.5.9 (el número que se ve es el que se probó)
1. **Lectura en vivo = modelo probado**: el porcentaje del Anticipo clásico sumaba tres factores que solo existen en vivo (libro, posición y multi-TF); la prueba de ventaja y la calibración nunca los vieron. Además la prueba usaba Hurst 0,5 fijo y la calibración no usaba el régimen del marco mayor. En BTC 1D, con los datos de la prueba, en vivo daba 47,4 % y el modelo probado 53,0 %. Ahora esos tres factores se muestran apagados («no suma») y el porcentaje es exactamente el modelo que se prueba; la prueba y la calibración usan el Hurst y el régimen de cada vela, igual que en vivo. El multi-TF, además, promediaba reglas sin evidencia de 1m y 5m: pasaba de −14 a −100 en una hora.
2. **Investigación repetida con el protocolo nuevo** (45 pares, últimas 3000 velas, misma prueba de la app): Brier Skill mediano −0,70 % en 1h, −1,44 % en 4h y −1,15 % en 1d (con Hurst 0,5 eran −0,46 %, −1,17 % y −0,83 %); AUC mediana 0,48–0,53; ningún par de los 135 con ventaja. Los textos de la app citan estos números.
3. **Salida en spot contra el ruido**: la referencia del motor de 7 pilares (mínimo de la última vela) se compara con la banda del 80 % de 1 vela del modelo de volatilidad. En BTC 1D estaba a −3,3 %, dentro de la banda de ±7,35 %: un día normal la toca.
4. **Textos**: los «imanes» de liquidación pasan a ser lo que son (cuentas para una posición abierta ahora, que se mueven con el precio); «Disparadores» pasa a «Niveles de estructura», con el nombre del nivel y su distancia; el flujo de OI dice «Salen largos» con los números (no se distingue un cierre de una liquidación); la posición usa el L/S contra su semana; el botón «−» de la Lectura Rápida queda en la línea del título.

## v15.5.8 (lo visto en el celular a las 3:50)
1. **Botón «−» que desaparecía**: el tape de trades repinta el DOM hasta 60 veces por segundo, y el observador que vuelve a poner los botones de minimizar esperaba 60 ms sin cambios antes de correr; con trades llegando, la espera se reiniciaba sin fin y las fichas que se re-dibujan solas (Anticipo v2) quedaban sin botón. Ahora corre como mucho cada 250 ms, pero siempre corre (en la prueba, con cambios cada 10 ms, el botón volvió en 82 ms). Lo mismo para el estado de los desplegables. El tape ya no se repinta cuando su pestaña no está a la vista (ahorra batería).
2. **«Los factores se cancelan» y «Acuerdo 0»**: con tendencia, flujo, valor, posición y multi-TF abajo y solo el semanal arriba, decía que se cancelaban. Ahora dice «4 de 5 factores tiran abajo, pero combinados marcan 47 % arriba a 6 velas, cerca de la mitad», y el medidor muestra «4/5 tiran abajo» en lugar de «Acuerdo 0». Con una lectura que sí tiene lado, el acuerdo se mide contra ese mismo lado.
3. **Pilares que se entienden**: «Spot −8,7 % · CB −0,07 %» pasa a «CVD spot 30 h −8,7 % · Coinbase −0,07 %»; «Abajo 5 %» pasa a «liq. est. abajo 5 %».
4. **Textos**: el motor se llama «Motor de 7 pilares · puntaje Compra / Venta»; la evidencia del Plan ya no termina en «))»; las alarmas de entrada o salida de stablecoins se presentan como contexto (la app no probó si anticipan el precio), no como señal para comprar o vender.

## v15.5.7 (lo visto en el celular a las 3 h)
1. **7 pilares sin «inminente»**: las barras dicen «Puntaje COMPRA» y «Puntaje VENTA», y el veredicto alto dice «CONFLUENCIA … · sin validar». La explicación de sus alarmas decía «el escenario de mayor probabilidad estadística» y «aumenta fuertemente la probabilidad de una caída»; el puntaje nunca se midió. Ahora dice que es heurístico, que el marcador lo está midiendo y que no es una entrada por sí solo. Lo mismo en el glosario, en la compresión TTM («explosión inminente») y en el nombre de V58 (también en el backend).
2. **Régimen del Anticipo clásico**: «Régimen bajista se sostiene 100 %» era la frecuencia de quedarse igual de una vela a la siguiente en las últimas 80 velas; con un régimen hecho de medias móviles casi siempre da 95–100 % y no pronostica nada. Ahora muestra cuántas velas lleva y cuántas veces cambió.
3. **Evidencia de las reglas**: «neto +2,62 % (t 1,1) · exceso +6,50 % · p 0,0087» mezclaba dos pruebas. El p es el de la permutación del exceso contra entrar en una vela cualquiera; ahora va junto a eso: «vs. vela cualquiera +6,50 % (p 0,0087)». El t 1,1 sigue diciendo que el neto no se distingue de cero.
4. **Regla de venta en spot, leída como salida**: el Plan agrega cuánto rindió tener la moneda después de la señal contra una vela cualquiera (en BTC 1D, V24: −2,86 % contra +3,64 % a 24 velas, 38 casos).
5. **Libro**: el alcance de los 1000 niveles se mide contra el precio actual, igual que las paredes (antes una pared a +0,81 % aparecía fuera de un libro que «llegaba» a +0,76 %).
6. **Textos**: el Anticipo v2 dice «la banda del 80 % es ±X %» en lugar de «el movimiento esperado es ±X %»; el pie muestra los dos servidores (spot y futuros).

## v15.5.6 (primeros resultados del marcador en vivo)
1. **Referencia correcta**: el Brier Skill del marcador se calculaba contra la tasa de suba de los propios vencidos. Con 3 vencidos en la misma dirección esa tasa da 0 % o 100 % y el resultado quedaba en «—». Ahora cada registro guarda la tasa base que la app conocía al registrarlo; los registros viejos, que no la tienen, se comparan contra 50 % y la tabla lo aclara.
2. **Pocos casos, en gris**: una fila con menos de 30 vencidos va en gris, dice «3 de 30» y muestra el intervalo de confianza del 90 % (Wilson). Por ejemplo, 3 de 3 dentro de la banda es compatible con una cobertura real de 53 %, así que «100 %» todavía no significa nada.
3. **Se registra lo que se ve**: el Anticipo (factores) registra la lectura que muestra la pantalla (sin ventaja medida, la que no está corregida) y espera a que termine la prueba de ventaja para hacerlo, así el registro lleva su tasa base. Antes registraba el número corregido, que podía marcar una llamada alcista que la pantalla no mostraba.

## v15.5.5 (lo visto en el celular a las 22 h)
1. **Mapa de 11 temporalidades**: pintaba rojo o verde con reglas que la misma app marcaba «sin evidencia», «débil» o «poca muestra» (por ejemplo, «COMPRA FUERTE» en 15m con neto −0,40 %). Ahora el color lleno queda para reglas con evidencia en el par (el mismo criterio del Plan); el resto muestra su lado con una línea fina, y la etiqueta pierde el «FUERTE» y va en gris.
2. **Marcador**: dice cuándo vence el próximo pronóstico (por ejemplo, «el 13/12, 21:00 (BTCUSDT 1D)»), para que «0 puntuados» no parezca una falla.
3. **L/S de cuentas relativo**: en BTC el L/S global está casi siempre arriba de 1,35, así que sumaba 12 puntos de «long squeeze» de forma permanente. Ahora se compara con sus últimos 7 días (42 tramos de 4 h, en logaritmo; la línea de base se baja cada 30 min) y suma solo si se aparta más de 1 σ. Si esa serie no carga, vuelve al umbral fijo.
4. **Régimen**: el texto fijo ya no repite los números de BTC del estudio (decía Sharpe 0,52 mientras el recuadro en vivo mostraba 0,53).

## v15.5.4 (lo visto en el celular a las 21 h)
1. **Anticipo clásico sin ventaja medida**: en BTC 1D mostraba «SESGO ALCISTA» en verde con tendencia −63, flujo −45 y multi-TF −87. La lectura cruda era 48 %; la calibración, con pendiente 0,43, la corría hacia la tasa de suba de los últimos cierres (55 %) y daba vuelta el título. Sin ventaja medida, título y tabla usan la lectura cruda, el título va en gris y el «centro esperado» pasa a ser «centro de la banda (deriva reciente)». La versión corregida queda en la ayuda emergente de cada celda.
2. **Libro de órdenes**: en el mismo instante, el top 20 de BTCUSDT daba −90,6 % y el libro dentro de ±0,5 %, +9,4 %. La barra usa ahora el desequilibrio dentro de ±0,5 % (1000 niveles); las paredes son la orden suelta más grande de cada lado fuera del primer 0,05 % (por ejemplo, 47.000 con 592 mil USDT), medidas contra el precio actual y marcadas si el precio ya las cruzó. El libro profundo se baja cada 5 min o cuando el precio se movió 0,25 %.
3. **Detector de squeeze**: el «65/100 · INMINENTE» salía del top 20 (−92 %), del OI, de un L/S que en BTC casi siempre supera 1,35 y de las ventas de la vela, con funding negativo aunque la leyenda decía «funding alto». Ahora usa el libro de ±0,5 %, cada puntaje dice qué lo suma y los niveles son Bajo, Medio y Alto.
4. **Spot**: la Lectura Rápida bajista dice «CONTEXTO DEFENSIVO · en spot: no comprar o proteger» en lugar de «favorable para shorts».
5. **Calendario macro** en la hora local del celular y sin la columna de tipo, para que la tabla entre en pantalla.

## v15.5.3 (lo visto en el celular con BTC 1D)
1. **Ficha de ayuda siempre al final**: el orden guardado en v15.5.1 la había dejado primera en Radar. Las fichas «Cómo se calcula…» quedan fijas al final, y una ficha nueva o renombrada aparece junto a su vecina de fábrica en lugar de saltar arriba de todo.
2. **Calendario macro con fechas oficiales** (BLS y Fed) y horario de verano de EE.UU.: CPI de noviembre el 10/12/2026 (la app decía 14/12), NFP de diciembre el 8/1/2027 (decía 1/1, feriado), FOMC 2027 según el calendario revisado el 12/11/2026 (sin decisión en octubre; la de diciembre pasa al 17/11). Fuera de la tabla, el NFP sale de la regla del BLS (reproduce las 14 fechas oficiales cargadas). El backend usa las mismas fechas y su freno macro ahora cubre CPI y NFP, no solo el FOMC.
3. **Anticipo v2**: dice desde qué cierre se miden las bandas y cuándo cierra «1 vela» (en 1D era la vela del día, casi cerrada) y compara con el precio actual. Las llamadas fuertes muestran su referencia sin ventaja (mismo reparto compra/venta, solo con la deriva de la muestra): en BTC 1D, +54 pb contra +11 pb.
4. **Sin ventaja medida no hay «probabilidad»**: el Anticipo clásico (también en EQUILIBRIO), los colores de su tabla, el acuerdo entre temporalidades y el modelo adaptativo muestran la tasa base cuando la prueba vela por vela no encuentra ventaja. El factor HTF dice su temporalidad (en 1D es 1W, EMA 50/200).
5. **Libro de órdenes**: el top 20 de BTCUSDT cubre ±0,02 %, así que sus «paredes» eran el mejor bid/ask. Ahora las paredes salen de 1000 niveles (±0,7–1,2 %) agrupados cada 0,1 %, con refresco cada 5 minutos; el desequilibrio del top 20 solo entra en el pronóstico en velas de hasta 5 minutos.
6. **Spot**: el lado VENTA del motor de 7 pilares se presenta como referencia de salida, no como corto. El plan operativo muestra el estado del régimen diario y avisa cuando una compra con evidencia va contra un régimen AFUERA.
7. **Alarma de RSI extremo**: en lugar de afirmar que «históricamente rebota», mide qué pasó en el par después de lecturas así. En BTC 1D: 18 casos sin solaparse, a 6 velas 50 % arriba y −1,69 % de media, contra 55 % y +0,38 % de cualquier ventana de 6 velas (t −1,0).
8. **Sesiones**: horario de Wall Street con horario de verano; la etiqueta de liquidez sale del volumen medido de la franja (antes era fija por hora). El delta de la vela en formación muestra su unidad.

## v15.5.2 (mediciones estables y orden de fichas)
1. **Mediciones ancladas al reloj**: la prueba de dirección, la cobertura de las bandas, los reentrenos del modelo de volatilidad y la ventana del modelo adaptativo eligen sus velas por número absoluto de vela (`round(t / duración)`), no por posición dentro de la ventana descargada. Antes, cada vela nueva corría la «fase» del muestreo y las métricas saltaban sin que cambiara el mercado: en 13 velas seguidas de BTC 1h la tasa base variaba 3,5 puntos y el Brier Skill 1,65 puntos; ahora 0 y 0,26 puntos. Los resultados sobre 45 pares no cambian (HAR gana en 44 de 45; cobertura mediana del 80 % entre 77,6 % y 80,3 %; adaptativo fiable en 0 de 180 casos).
2. **Orden de fichas a prueba de renombres**: la clave de cada ficha sin `id` ignora la versión entre paréntesis del título. Al pasar «Cómo se calcula todo esto (v6.0…)» a «(v15.5…)», la ficha dejó de reconocerse y saltó arriba de todo en Radar. El orden guardado se migra solo, también al importar un backup.
3. **Backup**: el orden de fichas importado se aplica en el momento (antes recién al reabrir la app).

## v15.5.1 (correcciones sobre lo visto en el celular)
1. **Pilar 7 de los 7 pilares**: sumaba 12 puntos de VENTA con el modelo adaptativo sin ventaja (su probabilidad era la tasa base del mes, bajista). Ahora solo suma si el modelo tiene ventaja medida; sin datos tampoco suma (antes daba 12 a ambos lados).
2. **Tasa base con su ventana**: el Anticipo v2 y la franja adaptativa mostraban 51 % y 45 % sin aclarar que miden períodos distintos (112 y 37 días).
3. **Acierto de llamadas fuertes** con su referencia sin ventaja (p. ej. 56 % contra 54 % que daría el azar).
4. **Anticipo clásico**: sin ventaja medida, el texto dice «el modelo marca X %» en lugar de «X % de que el cierre quede…».
5. **Plan operativo**: el consejo de vender o reducir solo aparece si la regla tiene evidencia; si no, avisa que no es una señal.
6. **Backup**: incluye el marcador en vivo (sin esto, reinstalar el APK lo borraba).
7. Texto de ayuda actualizado a v15.5.

## Qué cambió en v15.5 y por qué

Antes de tocar el código se corrió el motor original de v15.4 en Node sobre velas reales de Binance spot
(45 pares, 1h / 4h / 1d, hasta 8 años) con validación fuera de muestra:

| Qué se midió | Resultado |
|---|---|
| Anticipo de v15.4 (dirección a 6 velas) | Brier Skill −1,1 % a −2,5 % (peor que la tasa base), AUC ≈ 0,49–0,51. Cuando decía 60 % de suba, subía ~47 %. |
| Edge Lab del backup (46 pares × 4 TF) | 0 de 234 reglas validadas; 104 «en contra», sobre todo por costos en 15m/1h. |
| Aprendizaje adaptativo (franja 🧠) | Fuga de etiquetas: mostraba BSS +1,3 % a +2,6 % y «fiable» en 51–70 % de los casos. Corregido: −4,9 % a −6,1 %, «fiable» en 0 %. |
| Modelos direccionales nuevos (40 variables, walk-forward purgado) | Tampoco superaron a la tasa base. |
| Volatilidad (HAR-RV) | R² fuera de muestra 33–58 % a 6–24 velas (agrupado) contra 20–44 % del EWMA. Por par le gana al EWMA en 43–45 de 45 pares (1h y 4h). |
| Momentum diario, regla fija 2 de 3 (24/60/120 días) | BTC 2018–2026: Sharpe 0,99 contra 0,52 de comprar y mantener, caída máxima −50 % contra −77 %. Mejoró el Sharpe en el 80 % de 45 monedas. |

### Interfaz (index.html)
1. **Anticipo v2** (pestaña Radar, nueva tarjeta): tamaño del próximo movimiento con HAR-RV en walk-forward y bandas conformales
   adaptativas (cobertura medida), probabilidad de movimiento mayor a lo normal, régimen de varias semanas de BTC y del par,
   prueba de honestidad de la dirección y **marcador en vivo** que guarda cada pronóstico y lo puntúa cuando vence (exporta CSV).
2. **Anticipo clásico**: banner con su habilidad medida en la serie; chip «sin ventaja medida»; calibración ajustada con el 70 % viejo
   y validada en el 30 % reciente (antes se ajustaba y medía sobre la misma muestra). Se quitó «techo práctico 70 %».
3. **Aprendizaje adaptativo**: sin fuga de etiquetas (cada muestra espera h velas antes de entrenar), evaluación sin solape contra la
   climatología conocida en cada momento y exigencia de t ≥ 1,65.
4. **7 pilares**: marcado como heurística sin validar; cada alarma entra al marcador en vivo; el aviso por Telegram lo dice.

### Backend C# (VsaMonitor)
1. Filtro de régimen del EdgeBook igual al del Laboratorio web (antes permitía reversión contra tendencia y todo en lateral).
2. `requireValidatedEdge` (config): solo alerta reglas validadas por el Laboratorio. Viene en `true` en este `config.json`.
3. Endpoints públicos `data-api.binance.vision` / `data-stream.binance.vision` primero: desde ubicaciones con HTTP 451
   (como suelen ser los runners de GitHub en EE. UU.) `api.binance.com`, `fapi` y `stream.binance.com` no responden.
4. `config.json` pasa a **spot** con apalancamiento 1, igual que los ajustes de la web (la operatoria real es spot). Para volver a futuros: `"market": "futures"`.

## Novedades de v15.4
1. **Reloj de Sesiones Globales & Killzones + Estacionalidad Horaria (`#cSessions` en Radar).**
2. **Comparador Multi-Cripto hasta 12 monedas en paralelo (`#cCompare` en Edge).**
3. **Escáner Multi-Par de Imanes de Liquidez y S1/R1 (`#cMagScan` en Escáner).**
4. **Reporte Diario Automático por Telegram (Backend C# `.NET 8`).**
5. **Glosario ampliado** + 70 reglas, Edge Lab OOS + Brier Score, Mapa de Liquidez, S/R, On-Chain, Multi-Moneda e historial de alarmas.

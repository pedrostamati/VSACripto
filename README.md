# VSA & Orderflow v15.6 · Anticipo validado

Terminal cuantitativa autocontenida (Web, PWA, Android APK y Backend 24/7 en C# .NET 8) impulsada por APIs públicas gratuitas.

## v15.6 · 💰 Estrategia validada BTC·ETH (25/12/2026)
Parte de la v15.5.24, que no se había subido al repo: incluye todos sus arreglos (prima de Coinbase con precio viejo, signo del Brier Skill, ATR que dice de qué vela es, ⓘ en su lugar, aviso flotante escondido).

**Nuevo**
1. **Tarjeta «💰 Estrategia validada · BTC y ETH»**, la primera del Radar. Es la regla diaria del «Especialista BTC·ETH» de Pulso Pro: la única que, en unas 250.000 simulaciones, ganó dinero después de comisiones en los dos períodos probados (2018–2022 y 2023–2026) y cayó mucho menos que comprar y mantener.
   - **Reglas:** BTC compra cuando el cierre diario supera el mayor de los 20 cierres anteriores con volumen ≥ 1,5× su media de 20 días; ETH compra cuando la SuperTrend (10 · 3 ATR) está alcista y el cierre supera la EMA 20. Las dos, solo con el cierre sobre su SMA 200 y BTC sobre la suya. Venta: vela diaria que cierra bajo la EMA 20. Se decide al cierre (21:00 hora argentina) y se opera en la apertura siguiente. Siempre Spot y velas diarias, sin importar el par o la temporalidad elegidos arriba.
   - **Qué hacer hoy**, para BTC y para ETH, en palabras: comprar, vender, mantener o esperar en USDT, y por qué (filtros SMA 200 y BTC, volumen, SuperTrend).
   - **Precio exacto** que tiene que superar o perder el cierre de hoy. Se sabe de antemano: cerrar bajo la EMA 20 de hoy es lo mismo que cerrar bajo la de ayer; cerrar sobre la SMA 200 es superar el promedio de los últimos 199 cierres; el volumen mínimo es 1,5 × la suma de los últimos 19 días ÷ 18,5.
   - **Tu tamaño:** capital, riesgo (1, 2 o 3 %) y tope por moneda (30, 40 o 60 %): cuánto comprar si hay señal, en USDT y en unidades.
   - **Historia real** día por día con las velas de Binance desde 2018 (todo, 2018–2022 y 2023 en adelante): ganancia anual, caída máxima, ganancia/caída, operaciones, acierto, factor de beneficio, tiempo invertido, años, robustez por mitades, curva contra comprar y mantener, últimas operaciones y CSV.
   - **Alarma a las 21:00** si BTC o ETH dan compra o venta (suena hasta silenciarla, queda en el historial y sale por Telegram si está configurado en Ajustes). Una sola vez por vela.
   - **Por qué esta y no 1 hora:** el resumen del estudio (259 estrategias diarias, ~490.000 variantes, 24 métodos de salida y 234 indicadores en 11 temporalidades) con la tabla por temporalidad.
2. **Plan operativo:** una línea con lo que dijo el estudio de temporalidades sobre la temporalidad elegida (por ejemplo, en 1H ganó en los dos períodos el 6 % de las combinaciones en BTC y el 4 % en ETH; en 1D, el 84 % y el 75 %).
3. **Monitor 24/7 (Telegram):** al cierre diario manda «★ COMPRA CONFIRMADA» o «★ VENTA CONFIRMADA» de BTC o ETH con el motivo, qué hacer, el tamaño de referencia y el precio de salida, una sola vez por vela. El reporte diario y el mensaje de prueba suman el estado de la estrategia. Nuevo archivo `VsaMonitor/Especialista.cs`; en `config.json`, `especialistaOn` (prendida por defecto), `especialistaRiskPct` y `especialistaCapPct`. Para probar sin Telegram: `ESP_SELFTEST=1`.

**Verificado**
- El motor de la tarjeta da exactamente los mismos números que Pulso Pro con los mismos datos (04/03/18 → 21/12/26, capital 1.000, riesgo 2 %, tope 40 %, 0,15 % por lado): +12,49 % por año, caída máxima −10,55 %, 94 operaciones (BTC 27, ETH 67), factor de beneficio 3,90, acierto 43,6 %, comisiones 93,50; mitades +16,67 % y +8,46 %; año por año idéntico.
- El monitor en C# y la app calculan los mismos niveles con la vela del 24/12/26 (BTC: SMA 200 68.596,27, EMA 20 48.537,01, máximo de 20 cierres 50.433,05, volumen mínimo 44.431; ETH: 2.039,07, 1.519,57, SuperTrend 1.654,25) y la misma última señal (venta del 07/10/26). Con las 2.000 velas que baja el monitor, las señales desde julio de 2022 son idénticas a las de la historia completa.
- App en el navegador (celular de 360 y 390 px, tema oscuro y claro): la tarjeta es la primera del Radar, tiene «Cómo leerla», sus ⓘ y el botón de plegar; la historia, el tamaño, la alarma (suena una sola vez por vela) y la nota del Plan funcionan; sin desbordes ni errores de página.
- El monitor compila con .NET 8 sin advertencias.

**Cómo actualizar**
1. Reemplazá en la raíz del repo `index.html`, `sw.js`, `manifest.json`, `README.md` y `config.json`, y en `VsaMonitor/` los archivos `Program.cs` y `Models.cs`; agregá el nuevo `VsaMonitor/Especialista.cs`.
2. El push de `index.html` dispara «Compilar App Android (APK)» y el de `VsaMonitor/**` recompila el monitor; si alguno no arranca, corrélo desde Actions → Run workflow.
3. Instalá el APK nuevo encima del anterior. Al pie de la pantalla tiene que decir «Versión v15.6».
4. Para ver ya mismo el estado de la estrategia en Telegram: Actions → «VSA & Orderflow v4.0 Monitor» → Run workflow con «Enviar mensaje de prueba» en 1.

## v15.5.24 · Capturas del 19/12, 14:58–15:01 (BTC Spot 1H, con la v15.5.23)
**Corregido**
1. **Prima de Coinbase con un precio de hace dos horas.** El 19/12 Coinbase no tuvo operaciones de BTC-USD entre las 13:01 y las 15:13 (hora de Buenos Aires): su ticker seguía dando 47.159,99, que es el precio del último trade. La app lo comparaba con el precio de Binance de ese momento (46.815) y mostraba «Coinbase +0,73 %» en el pilar «Spot vs Perps» (una prima así es rarísima: lo normal es entre −0,1 % y +0,15 %). Ahora:
   - se lee la hora del último trade de Coinbase (con el reloj corregido contra el servidor de Binance); con más de 5 minutos, la tarjeta Multi-exchange dice «sin operar» y «Coinbase no registra operaciones desde las HH:MM…», y el pilar dice «Coinbase sin operar: no se usa»;
   - una prima de más de ±0,6 % solo se usa si Kraken (también en dólares) la confirma; si no, «dudoso» y no suma;
   - Kraken se toma por la punta media del libro (su último trade no trae hora);
   - el monitor 24/7 hace lo mismo en las alertas de Telegram: «🌐 Coinbase: sin operar desde las HH:MM UTC (último precio viejo, no se usa)».
   Importa porque esa prima decide si el pilar spot suma: con el dato viejo, una prima de +0,73 % habría frenado el lado venta aunque el CVD spot cayera.
2. **Brier Skill del Anticipo v2 con un t del signo contrario.** Mostraba «+0,01 %» con «t −0,03». El t promediaba grupos de 5 pronósticos y el último grupo, incompleto, pesaba como uno entero; cuando el Brier Skill está cerca de cero eso podía invertir el signo. Ahora la media del t es la de todos los pronósticos (la misma del Brier Skill) y la varianza pesa cada grupo por su tamaño: con grupos iguales da exactamente lo mismo que antes. En 3.000 series simuladas casi en empate, la cuenta vieja daba el signo contrario en 85 y la nueva en ninguna. Además, el número va en verde o rojo solo si el t es significativo (|t| ≥ 1,65); si no, en gris y con «empate».
3. **«ATR al 72 %» en los 7 pilares y «ATR al 76 %» en la bobina.** Las dos cuentas eran correctas y usan la última vela cerrada, pero entre una captura y otra cerró la vela de las 15:00 (con velas reales: la de las 13:00 tenía el ATR al 72 % de su media y la de las 14:00 al 76 %). Sin decir la vela, parecía una contradicción. Ahora: «ATR al 72 % de su media en la vela 13:00», «(vela 14:00, la última cerrada)» y, con NR7, «la vela 13:00 fue la más angosta de 7».
4. **Explicaciones (ⓘ) mal ubicadas.**
   - Quedaban entre el rótulo y su número («Vol: ⓘ 0,89x», «Deriva Kalman ⓘ+0,106 %/vela», «Bobina ⓘ90/100»): ahora van después del número y su unidad.
   - La de «Medias 50/200:» se la llevaba el subtítulo «medias 50/200» del factor HTF: los subtítulos ya no reciben ⓘ y la de «Medias 50/200:» quedó en su fila.
   - En los 7 pilares la ⓘ caía en el renglón de la etiqueta «▲ COMPRA»: ahora va arriba a la derecha de cada pilar.
   - La barra «Abrir todas / Cerrar todas» ocupaba cuatro renglones: ahora es una sola línea.
   - En la Lectura Rápida, la guía quedaba entre el veredicto y sus motivos: ahora va debajo de los motivos.
   - En los pilares, el título ya no llega a la ⓘ y el contenido arranca arriba (antes quedaba centrado y con aire de más).
5. **Pastilla oscura abajo, en el centro.** El aviso flotante («Copiado», «Marcador borrado»…) escondido asomaba unos 9 px por debajo, porque bajarlo un 140 % de su alto no alcanzaba a sacarlo de la pantalla. Ahora además se vuelve invisible hasta que aparece.

**Revisado y correcto (recalculado con las velas reales de esos momentos)**
- Aprendizaje adaptativo «t −2,31» el 17/12 y el 19/12: n pasó de 149 a 156 y el Brier Skill de −7,47 % a −7,18 %; el t dio −2,312 y −2,315, que redondean igual.
- «P(>típ.) 53 %» en 1, 6 y 24 velas: la volatilidad pronosticada estaba cerca de su mediana (percentil 39–42 %). El 17/12 estaba alta (percentil 74–85 %) y daba 66/67/73 %.
- Suma de los 7 pilares, funding, L/S, niveles de liquidación, ATR de los imanes y el «cumple» del marcador.

**Cómo actualizar**
1. Reemplazá en el repo `index.html`, `sw.js`, `manifest.json`, `README.md` y `VsaMonitor/Program.cs` (esta vez cambió el monitor 24/7: la prima de Coinbase de las alertas de Telegram).
2. El push de `index.html` dispara «Compilar App Android (APK)» y el de `VsaMonitor/Program.cs` recompila el monitor en su próxima corrida; si alguno no arranca, corrélo desde Actions → Run workflow.
3. Instalá el APK nuevo encima del anterior. Al pie de la pantalla tiene que decir «Versión v15.5.24».

**Verificado**
- Pruebas nuevas de la v15.5.24, en Spot y en Futuros: Coinbase (las funciones y la app entera con un Coinbase sin operar desde hace 2 h 40 min: KPI «sin operar», aviso con la hora y pilar sin la prima; después con un trade reciente: la prima vuelve), Brier Skill (mismo signo que su t, color y «empate»), ATR con su vela (bobina, pilar, NR7 y en vivo), ⓘ en las cinco pestañas (ninguna entre un rótulo y su número, ninguna en subtítulos, la de los pilares arriba a la derecha sin tocar el título y sin desbordes, barra en una línea), Lectura Rápida y aviso flotante. Sin fallas.
- El t del Brier Skill en simulación: en 3.000 series casi en empate la cuenta vieja daba el signo contrario en 85 y la nueva en 0; en 400 series con sesgo, 23 contra 0.
- Monitor 24/7: compila con .NET 8 y la validación de Coinbase se probó con un trade de hace dos horas, uno reciente, una prima de +0,74 % sin confirmar y una respuesta sin hora.
- Recorrido completo Spot y Futuros (BTC, ETH y SOL; 1D, 4H y 1H) con las invariantes de antes y las nuevas (Coinbase solo con dato reciente, signo y color del Brier Skill, ATR con su vela, ⓘ en su lugar, guía de la Lectura Rápida): sin fallas ni errores de página.
- Pruebas de la v15.5.22 y v15.5.23, explicaciones, alertas, avisos, marcador, muestra efectiva, planes Spot y Futuros, Futuros en vivo y pestañas: sin fallas. La prueba de alertas falló la primera vez por cómo arma su escenario: con el precio de hoy, el salto inicial cruzaba la misma zona que después medía (y la app, como corresponde, no repite el aviso de esa zona por 20 minutos). Se corrigió la prueba; la app no cambió en eso.

## v15.5.23 · Capturas del 17/12 a las 20:57 (ya con la v15.5.22)
**Gráfico nuevo para el celular**
- Arriba se elige qué ver: «Simple» (velas, medias 21/50/200, soportes y resistencias cercanos, señales), «Niveles» (POC/VAH/VAL, perfil de volumen, liquidaciones), «Flujo» (VWAP, señales y CVD), «Plan» (stop, objetivo y cono) o «Todo». «Capas ▾» prende o apaga cada una. Arranca en «Simple» una sola vez.
- Las etiquetas van en el eje derecho, ordenadas por importancia y sin taparse; las que no entran se omiten. El perfil de volumen pasó a la izquierda y las liquidaciones a una franja angosta junto al eje (antes pintaban todo el fondo y tapaban las últimas velas).
- El precio en vivo está siempre en el eje, con lo que falta para el cierre de la vela. El 17/12 la etiqueta de ETH mostraba 1.474,13 (el cierre de la última vela visible) con el precio en 1.437,10. La vela abierta ahora sigue a cada operación (cierre, máximo y mínimo; el volumen sigue por REST cada 15 s).
- Tocar una vela muestra una cruz con su ficha (apertura, máximo, mínimo, cierre, volumen y compras) y el precio donde tocaste; tocar dos veces o «Ahora ▶▶» vuelve al presente. Controles debajo del gráfico, con botones más grandes.
- Debajo, «Qué estás viendo» explica cada capa visible en palabras simples, con sus valores de ahora (por ejemplo: «el precio está arriba de la 21 y la 21 arriba de la 50: el corto plazo va para arriba»).

**Explicaciones en el lugar**
- Cada tarjeta de las cinco pestañas tiene arriba «Cómo leerla»: una línea siempre visible y, al tocarla, qué es, cómo se lee, para qué sirve, qué no dice y una lectura de «Ahora» en palabras simples (7 pilares, Anticipo v2, Anticipo, Veredicto, Microestructura, Vela en formación, Plan, Sesiones, osciladores, soportes y resistencias…).
- Cada número importante tiene su ⓘ: al tocarla, la explicación aparece debajo de ese número, en la misma tarjeta, y queda abierta aunque la tarjeta se redibuje. Tocarla no dispara lo que hace la tarjeta (cambiar de temporalidad, por ejemplo).
- Cada pestaña tiene «Abrir todas / Cerrar todas».

**Corregido**
1. Spring y upthrust del cierre: decían «A 0,05 ATR del mínimo de 20 velas (44.756,16)… Si lo perfora» con la vela abierta ya en 44.526,84. Ahora dicen que la vela abierta ya lo perforó, hasta dónde, y que se confirma si cierra arriba; la nota de la vela abierta no repite el mismo montaje como si fuera otro.
2. «En la lectura pesa más el HTF 4H (medias 50/200) (abajo)»: ahora «…, que tira abajo».
3. Marcador: la cobertura dice si cumple, cubre de más (bandas más anchas de lo necesario) o cubre de menos. El 17/12 mostraba 91 % con IC 81–97 % sin decirlo.
4. Reloj de temporalidades: «gira en 144 h» y «sin giro en 24 h» pasaron a «a 144 h ya no» y «mismo lado hasta 24 h», con su explicación.
5. Anticipo v2: si la vela abierta pasó también la banda de 6 velas, lo dice (la fila decía «ya afuera ↓» y el texto no).
6. Autoprueba: muestra cada escenario con el nombre de su regla (V01 y V02 todavía decían «con volumen bajo»).
7. Alertas: el selector «Apagada / Solo Compra / Solo Venta / Compra y Venta» se salía 16 px de la pantalla (ya pasaba en la v15.5.22).

**Revisado y correcto**
- Funding +0,0038 % en los 7 pilares y +0,0037 % en Microestructura: es la misma estimación que Binance actualiza todo el tiempo, leída con segundos de diferencia.
- RISK-ON 87 % con Fear & Greed 8: miden cosas distintas (cuántas suben hoy contra el ánimo acumulado).

**Cómo actualizar**
1. Reemplazá en el repo `index.html`, `sw.js`, `manifest.json` y `README.md` (el backend no cambió desde la v15.5.21).
2. El push de `index.html` dispara «Compilar App Android (APK)»; si no arranca, corrélo desde Actions → Run workflow.
3. Instalá el APK nuevo encima del anterior. Al pie de la pantalla tiene que decir «Versión v15.5.23».

**Verificado**
- Gráfico (Spot y Futuros): los cinco atajos, etiquetas sin encimarse y dentro del panel, una sola etiqueta de precio en vivo igual al precio, la vela abierta siguiendo al precio, tocar, arrastrar, «Ahora ▶▶», dos toques, paso único a «Simple» y leyenda que explica cada capa sin valores vacíos. Sin fallas.
- Explicaciones: las 31 tarjetas de las cinco pestañas tienen su «Cómo leerla»; las ⓘ aparecen en los números, la explicación sale en la misma tarjeta, sigue abierta cuando la tarjeta se redibuja y tocarla no cambia la temporalidad; con todas abiertas, nada se sale de los 360 px. Sin fallas.
- Recorrido completo Spot y Futuros (BTC, ETH y SOL; 1D, 4H y 1H) con las invariantes de la v15.5.22 y las nuevas (sin dos paréntesis, reloj con palabras claras, spring/upthrust que dicen lo que ya hizo la vela abierta, veredicto de cobertura, una guía por tarjeta): sin fallas ni errores de página.
- Alertas, avisos, imán, marcador, muestra efectiva, planes Spot y Futuros, Futuros en vivo y pestañas: sin fallas. La prueba del marcador atrapó un error de esta misma versión antes de entregarla (el veredicto de cobertura rompía la tabla cuando había pronósticos de dirección) y quedó corregido.

## v15.5.22 · Capturas del 17/12 (Spot BTC 1H, 12:25–12:26)
Las capturas eran de la **v15.5.20**: lo de la v15.5.21 (marcador que entra en el celular, Sharpe en dos filas, umbrales de los pilares, un sonido por movimiento, montajes con su nivel, V01/V02, «al revés») todavía no estaba en el teléfono.

**Corregido**
1. **Aceptación del valor con el precio en vivo.** «Aceptación sobre el valor» miraba solo el cierre de la última vela: decía «el camino fácil es la liquidez de arriba» con el precio ya de vuelta debajo del VAH (45.671,91) y la vela abierta armando un upthrust. Ahora, si el precio volvió adentro del valor, queda «Aceptación sobre el valor, en duda», sin lado y con el nivel. Lo mismo bajo el VAL.
2. **Vela abierta junto a los montajes del cierre.** El Anticipo clásico nombraba el spring o upthrust de la vela abierta solo cuando no había montajes. Ahora lo agrega debajo de los montajes, dice que uno sale de la vela cerrada y el otro de la abierta, y avisa cuando van para lados distintos.
3. **Pilar spot/perps.** Con CVD spot +8,9 % y Coinbase −0,12 % no sumaba sin decir por qué. Ahora: «el CVD alcanza (suma desde +1,5 %), pero Coinbase va en contra (para sumar a compra, Coinbase desde −0,04 %)», y lo simétrico para venta.
4. **Factor HTF.** «HTF 4H −100» con la vela de 4H subiendo: el factor es el régimen de las medias 50/200 de la temporalidad mayor, no su última vela. Ahora lo dice debajo del nombre («medias 50/200») y en las frases de la lectura.
5. **Versión a la vista.** En el celular el encabezado la corta («VSA & O…»). Ahora está al pie de la pantalla, con qué hacer si después de actualizar sigue la anterior.
6. **7 pilares.** El número y su unidad ya no se separan al partir el renglón («+9,0» en uno y «% · Coinbase» en el siguiente).

**Cómo actualizar**
1. Reemplazá en el repo `index.html`, `sw.js`, `manifest.json` y `README.md` (y `VsaMonitor/QuantEngine.cs` si no subiste la v15.5.21).
2. El push de `index.html` dispara «Compilar App Android (APK)»; si no arranca, corrélo a mano desde Actions → Run workflow.
3. Bajá el APK del artefacto de esa corrida e instalalo encima del anterior (con `APK_KEY_PASS` configurado, conserva los datos).
4. Al pie de la pantalla tiene que decir «Versión v15.5.22».

**Verificado**
- Casos forzados sobre datos reales: aceptación con el precio adentro y afuera del valor (por arriba y por abajo); upthrust en la vela abierta con un montaje del cierre del otro lado, del mismo lado y sin montaje; CVD con Coinbase en contra, a favor y sin dato; HTF con su medida; versión al pie. Sin fallas; la v15.5.21 falla 16 de esas comprobaciones.
- Recorrido completo Spot y Futuros (BTC, ETH y SOL; 1D, 4H y 1H) con las invariantes nuevas: sin fallas ni errores.
- Alertas, avisos de RSI, imán y 7 pilares, marcador con el ancho medido, muestra efectiva, planes Spot y Futuros, Futuros en vivo y pestañas: sin fallas.

## v15.5.21 · Capturas del 14/12 (Spot BTC 1H, 11:40–11:42)
**Corregido**
1. **Marcador en el celular.** «≈ 27 indep. · de 30» en un solo renglón ensanchaba la columna «Vencidos» (no se parte) y la tabla se salía de la pantalla: se cortaban «Contra la tasa base» y el BSS. Ahora cada nota va en su renglón y los encabezados se pueden partir.
2. **Un sonido por movimiento.** A las 11:41 sonaron «PROBANDO SOPORTE» y «MONTAJE · Spring armado» por la misma bajada de BTC a 46.843. Un aviso sin validar del mismo par, mercado y lado dentro de 2 minutos de otro que sonó queda en el historial (🔔) y en Telegram («mismo movimiento que…»), pero no vuelve a sonar ni abre otra ventana: si la del primero sigue abierta, se agrega abajo. Las alarmas validadas suenan siempre.
3. **Pilares que dicen cuándo suman.** El de flujo decía «ShareZ +1,8 · RVOL 0,66x · no suma» mientras la Lectura Rápida decía «flujo comprador»: le faltaba que la vela cerrara en la parte alta de su rango (más del 57,5 %) o RVOL desde 1,3x. Ahora lo dice, con dónde cerró. El de spot/perps dice su umbral (±1,5 % de CVD spot con Coinbase sin ir en contra), como los demás.
4. **Montajes Spring y Upthrust.** Dicen el nivel («mínimo de 20 velas (46.666,00)»), si los dispara el flujo o una mecha larga, y qué no está medido en palabras claras. Decía «Si vuelve adentro o no, no está medido» sin decir adentro de qué.
5. **V01 y V02.** Se llamaban «Deriva bajista por falta de compradores» y «Subida silenciosa sin oposición», pero miden precio con poco volumen (ΔP, RVOL < 0,75 y cierre), no el reparto de compras y ventas: en 15m figuraba «falta de compradores» con «compras 55,5 %». Ahora: «Deriva bajista con poco volumen» y «Subida silenciosa con poco volumen» (también en el backend).
6. **Aprendizaje adaptativo.** El factor «Flujo» del Anticipo marcaba +84 (compras) y el adaptativo «Flujo CVD (−0,46)»: el modelo aprendió un peso negativo. Ahora esos factores llevan «al revés» y una línea explica qué significa.
7. **Régimen.** El Sharpe por mitades va en dos filas (en un renglón se partía en el celular).

**Revisado y correcto**
- El aviso de soporte de las 11:41 es legítimo con la regla nueva: el precio venía de arriba de la zona con margen y entró al bajar a 46.843.
- 1W y 1D con «compras 47,0 %»: coincidencia real (47,01 % y 46,98 % en Binance).
- «Spring armado» del Anticipo y «Spring · armándose» de la vela en formación: el primero es el montaje (precio cerca del mínimo con compras) y el segundo la lista de la regla; los dos dicen que no hay spring todavía.

**Verificado**
- Recorrido completo Spot y Futuros con invariantes nuevas (marcador sin desbordar, pilar de flujo con su motivo, montajes con nivel, nombres de V01/V02): sin fallas.
- Alertas con el caso nuevo del mismo movimiento, avisos de RSI, imán y 7 pilares, marcador (con el ancho medido), muestra efectiva, planes, Futuros en vivo y pestañas. Backend compilado sin advertencias.

## v15.5.20 · Capturas del 13/12 (Spot BTC 1H, 23:19–23:21)
**Corregido**
1. **Aviso de soporte/resistencia.** A las 23:20 sonó «PROBANDO SOPORTE · entró desde arriba» con el precio subiendo adentro de la zona desde hacía más de un minuto: se asomó un instante sobre el borde (47.732,87) y volvió. Ahora cada zona tiene su estado: se arma recién cuando el precio estuvo afuera con margen (0,25 ATR más allá del borde) desde la última vez que estuvo adentro, y el lado por donde entra es el de ese margen. Las zonas se siguen por superposición cuando se recalculan. Con el tope de 12 toques dice «12 o más».
2. **Niveles para la próxima vela.** Los niveles de estructura, los imanes «Mín/Máx 20», POC/VAH/VAL y el spring o upthrust de la vela abierta usaban las velas anteriores a la última cerrada (las ventanas de las reglas, que comparan una vela contra las previas). Decía «cierre bajo 47.569,75 · mínimo de 5 velas» e «imán Mín 20 · 47.440,44» con la vela de las 23:00 cerrada en 47.160,76. Ahora incluyen la última cerrada, y el POC es el mismo del pie del gráfico.
3. **7 pilares.** El detalle muestra los siete con el lado al que suma cada uno («▲ COMPRA +14», «▼ VENTA +15», «suma a los dos», «no suma»). Con «COMPRA 14/100 (1/7)» el detalle mostraba solo el lado VENTA y no se veía cuál sumaba: era el imán de liquidez de arriba (cortos 60 %). La nota del stop dice que el del Plan es el de Ajustes (o el de la salida validada), no «el de la regla».
4. **Medias 21/50.** La Lectura Rápida decía «Estructura lateral/en transición» y el pilar de tendencia «Bajo EMA21/50» con la misma vela: el pilar acepta la EMA21 hasta 0,2 % del otro lado de la EMA50 (estaba +0,08 %) y la Lectura Rápida no. Ahora usan la misma regla, también en el escáner, y el texto dice dónde está la EMA21. La Lectura Rápida aclara que el flujo es el de la última vela cerrada (decía «activa» con la vela abierta comprando).
5. **Cobertura de las bandas «80 %».** El Anticipo clásico juzgaba con ±2,5 puntos fijos («esta fue más ancha de lo necesario» con 83 %) y el Anticipo v2 con el intervalo de la muestra efectiva («las dos cumplieron»). Ahora las dos tarjetas usan la misma regla.
6. **Marcador en vivo.** Se registra un pronóstico por vela y cada uno mira 6 velas: dos seguidos del mismo par comparten 5 velas y no son dos pruebas. Cada uno cuenta por lo que no pisa al anterior («≈ N indep.»); los intervalos, el gris (menos de 30) y los textos de los avisos usan esa cuenta. Los vencidos que no se pudieron puntuar ya no dejan el retorno medio en NaN.
7. **Funding.** Un solo par de umbrales en toda la app, a la misma distancia del neutro de Binance (+0,0100 %): −0,0050 % y +0,0250 %. El detector de squeeze sumaba puntos con −0,0005 % («funding negativo») y el pilar decía que no había cortos apiñados. La ficha de Microestructura y el factor «Posición» usan los mismos escalones.
8. **Vela en formación.** Dice «Por ahora cumple» (la vela sigue abierta) y el porcentaje con un decimal: decía «Ya está: ya pinchó…» y «Falta: compras por encima del 55 % (ahora 55 %)» con 54,7 %. El Anticipo clásico, cuando dice «Sin montaje anticipatorio», nombra el spring o upthrust que se arma en la vela abierta.
9. **Anticipo v2.** «1 vela» es la abierta y dice cuánto le falta para cerrar («mañana a las 00:00 (en 40 min)»). Si el precio ya salió de la banda de una fila, la fila dice «ya afuera» y el texto lo explica. Las mitades del régimen dicen «Sharpe por mitades: 1.ª … · 2.ª …».
10. **Mapa de Liquidez y aviso de imán.** La grilla se corría con cada tick del precio: el mismo pozo caía a veces en un casillero y a veces en dos, y el «mayor pozo» saltaba entre dos parecidos (en BTC, 45.2xx y 43.1xx) con movimientos de décimas. Además, al llegar a un pozo de largos con el precio bajo el centro de su casillero, el pozo pasaba a «cortos» y desaparecía, así que el aviso de imán casi nunca sonaba (la prueba automática no encontraba ningún precio que lo hiciera sonar, ni en la v15.5.19). Ahora la grilla se ancla en el último cierre, el casillero del precio queda del lado con más liquidez, y el aviso vigila el pozo grande más cercano (al menos el 60 % del mayor de su lado).
11. **Diseño.** El chip de la Lectura Rápida se parte en dos renglones en vez de cortarse en el borde.

**Verificado**
- Recorrido completo Spot y Futuros con invariantes nuevas para estos puntos: sin fallas.
- Alertas (42 controles; la v15.5.19 falla el caso del borde), avisos de RSI, imán y 7 pilares (16 controles), marcador con registros que se pisan (10 controles), cálculo de la muestra efectiva (9 controles).

## v15.5.19 · Capturas del 11/12 (Spot, 19:46–19:48)
**Corregido**
1. **7 pilares.** Con «NO OPERAR» (ningún lado llega a 55) o con un evento macro en curso, ya no hay gatillo, stop ni objetivo. Decía «esperar ruptura sobre 46.820,31 · SL … · Obj 2R …» con compra 44 contra venta 43. Cuando sí hay gatillo, aclara que su stop es propio del motor (1,35 ATR del gatillo) y no el del Plan, que sale de la regla. El detalle de pilares dice «lado COMPRA: 44 contra 43» en vez de «dominante».
2. **Vela en formación.** Dice «Bobina armada (N/100)» solo si la bobina del Anticipo está armada (desde 52/100). Si no, dice «Rango comprimido» y el puntaje de la bobina. Decía «Bobina · la vela abierta sigue apretada» mientras el Anticipo decía «No hay bobina armada (37/100)».
3. **Plan.** Ya no muestra dos recuadros con lo mismo («sin evidencia»). El botón de Paper dice qué se prueba: «Probar en Paper (sin evidencia)», o «Paper igual (bloqueada)» cuando el filtro duro de régimen bloquea la señal. Antes era «⚡ Ejecutar en Paper», destacado, debajo de «Bloqueado por Filtro Duro de Régimen».
4. **Aprendizaje adaptativo.** El texto dice «el modelo marca 51 % ↑ y es peor que la tasa base», igual que el chip; antes decía «sin ventaja». El Brier Skill negativo con t ≤ −1,65 sale en rojo.
5. **Encabezado.** Dice «ATR bajo» o «ATR alto»: era el percentil del ATR en 100 velas. Antes decía «Vol. baja», y en la línea de abajo «Vol 24 h» es el volumen.
6. **Cuenta regresiva de la vela.** Ya no alterna cada segundo entre «cierra en 12 min 09 s» y «1H · 12 min 08 s».
7. **Libro y Fear & Greed.** «hace 3 min» y el spread ya no se parten en dos renglones cruzados. El Fear & Greed muestra el número en el chip y, abajo, «Miedo extremo · ayer 5».
8. **Tabla del Anticipo.** La columna sin ventaja medida se llama «Lectura ↑», para que se sepa de qué lado es el porcentaje.

**Verificado**
- Recorrido completo Spot y Futuros con invariantes nuevas para estos ocho puntos: sin fallas.
- Pruebas de alertas (40 controles) y de osciladores, imán y 7 pilares (15 controles): sin fallas.

## v15.5.18 · Alertas revisadas (capturas del 10/12, 11:24–11:34, Spot y Futuros)
**Lo que estaba mal en las alertas.** Las pruebas automáticas las tenían apagadas, así que nunca se ejercitaron. El 10/12 a las 11:34 sonó «PRECIO EN SOPORTE FUERTE S1 (8 toques)» con pasos para comprar y poner el stop, sobre un nivel que nadie midió. El aviso no decía que el régimen diario estaba AFUERA. Tampoco decía que una vela normal de 1H (±1,26 %) cruza entera esa zona (±0,27 %).

**Corregido · alertas**
1. **Un solo motor de avisos.** Cuatro avisos se evaluaban dentro del dibujo de su tarjeta: soportes/resistencias, RSI/divergencias/squeeze, 7 pilares e imán de liquidez. El de 7 pilares solo sonaba con el Radar a la vista y el del imán solo con la pestaña del mapa abierta. Ahora se evalúan cada segundo con el precio en vivo, en cualquier pestaña.
2. **Suenan al entrar en la condición, no en cada vela.** Antes, con el precio adentro de un soporte, sonaba en cada vela. El RSI extremo sonaba en cada vela mientras durara. Ahora:
   - Soporte o resistencia: suena al entrar a la zona, con el rol que le da el lado por donde entra. Se rearma cuando el precio se aleja 0,6 ATR, nunca antes de 20 min.
   - RSI: suena en la primera vela del tramo extremo y se rearma cuando el RSI vuelve a 30 o a 70.
   - Divergencia: una vez por pivote.
   - 7 pilares: suena al pasar de 75 y se rearma cuando baja de 65.
   - Imán: una vez por pozo.
   - Al abrir la app o cambiar de par, observa 20 s sin sonar, porque los datos llegan de a partes.
3. **Dos niveles.**
   - «Alarma»: tus alertas de precio y las señales con respaldo o validadas. Suena hasta que la silencies.
   - «Aviso sin validar»: todo lo demás. Suena 2 veces, lo dice en el cartel y no tapa una alarma que esté a la vista.
4. **Textos honestos.**
   - Sin «FUERTE» por cantidad de toques y sin pasos para comprar en niveles sin medir.
   - Cada aviso dice el mercado, el régimen diario del Anticipo v2 y el rango normal de 1 vela.
   - «SEÑAL DE COMPRA CONFIRMADA» pasa a «COMPRA CON RESPALDO», que es la etiqueta real de la regla.
   - En Spot, una venta es «SALIDA», en la app y en el backend. El backend mandaba el SL y el objetivo de un corto.
5. **Un solo Telegram por alerta**, con la explicación de pantalla. Varios avisos lo mandaban dos veces.
6. **Los avisos se miden solos.** Cada uno queda en el marcador del Anticipo v2 y se puntúa a las 6 velas, en tres filas nuevas: «Avisos S/R», «Avisos RSI y squeeze» y «Avisos imán».
7. **Alertas de precio.**
   - Suenan al cruzar el objetivo.
   - La repetible se rearma cuando el precio vuelve 0,15 % del otro lado. Antes sonaba cada 60 s mientras siguiera pasado; el backend mandaba un Telegram por minuto, las 24 h.
   - Un objetivo que ya se cumple no se crea, porque sonaba al instante.
8. **Historial.**
   - Guarda las últimas 200 alarmas y todas las fijadas; antes no tenía tope.
   - La campana cuenta las nuevas; antes mostraba el total («95»).
   - Guarda el mercado, y «Abrir par» abre el par en su mercado.
9. **On-chain y titulares.**
   - Suenan una vez por episodio y se recuerdan entre aperturas. Antes volvían a sonar cada vez que abrías la app.
   - La congestión de Bitcoin sale en ámbar.
   - Los titulares se clasifican por palabra entera («bank» ya no cuenta como «ban») y ya no dicen «cisne negro».
10. **Notificaciones en Android.** Salen por el service worker; con `new Notification()`, Chrome en Android no mostraba nada. Tocar la notificación abre la app.
11. **Un solo lugar para los avisos.** Todos los avisos sin validar se prenden y apagan desde la tarjeta de alertas.

**Corregido · capturas**
1. La píldora muestra el avance de la carga: «CARGANDO 4/11».
2. **Reloj de temporalidades.** Decía «El acuerdo se cae en 6,0 h, limitado por 15m» aunque 15m no giraba: 6 h son sus 24 velas. Ahora dice «se cae» solo si gira la temporalidad que manda. Si no gira, dice «aguanta al menos X, hasta donde ve 15m».
3. **Bobina.** La nota, la ficha («Bobina 34/100 · armada») y los montajes usan el mismo umbral, 52. Ya no dice «bobina activa» y «No hay compresión» a la vez.
4. **Imanes juntados.** Muestran el precio de cada nivel, por ejemplo «POC = Mín 20 · 47.495,05 / 47.505,40».
5. **Fear & Greed.** «ayer N» va debajo del chip; antes se metía en la ficha de al lado.
6. **Evento macro.** Dice «CPI · salió hace 54 min» y después el siguiente evento. Antes decía «CPI · 0 h» después del dato.
7. **Cobertura de la banda.** Cumple si el 80 % entra en el intervalo de lo medido, con la muestra efectiva. Antes, con un margen fijo de ±2,5 puntos, el 77 % a 6 velas «se quedaba corto».
8. **Aprendizaje adaptativo.** Con t ≤ −1,65 dice «PEOR QUE LA TASA BASE»; antes decía «sin ventaja medida». Ya no muestra factores que aportan 0,00.
9. **Detector de squeeze.** Dice «libro −15 % a favor de las ventas (±0,50 % del precio)»; antes decía «libro ±0,50 % −15 %».

**Verificado**
- **Prueba nueva de alertas (40 controles).** Corre con las alertas prendidas, el WebSocket simulado y Telegram interceptado.
  - El aviso de soporte suena una sola vez al entrar a la zona. Es nivel «aviso», no da pasos para comprar, dice el mercado, el régimen y el rango de 1 vela, manda un solo Telegram y queda en el marcador.
  - Adentro de la zona no vuelve a sonar. Se rearma solo cuando el precio se aleja y pasaron 20 min.
  - La alerta de precio suena al cruzar y se rearma del otro lado. Un objetivo ya cumplido se rechaza. Una alarma no queda tapada por un aviso.
  - El historial tiene tope, la campana cuenta las nuevas y «Abrir par» abre el par en su mercado.
  - v15.5.17 falla 26 controles y después se traba con la alarma sonando sin parar.
- **Osciladores, imán y 7 pilares (15 controles), sin fallas.** El RSI avisa en la primera vela del tramo extremo y no en las tres siguientes (velas sintéticas). El imán avisa una vez cerca del pozo y no repite quieto. El motor de 7 pilares corre y guarda su rearme. Nada suena en la observación inicial.
- **Recorrido completo, sin fallas.** Spot y Futuros, con invariantes nuevas para reloj, bobina, imanes, F&G, macro, adaptativo y squeeze. También pasan Futuros en vivo, restaurar backup, libro, pestañas, escáner, cambios rápidos de par y plan.
- Backend compilado con .NET 8, sin advertencias.


## v15.5.17 · Futuros con datos reales (capturas del 9/12 23:59 a 10/12 00:07, Spot y Futuros)
**El problema de fondo: en Futuros no llegaban datos en vivo.** Binance dividió el WebSocket de Futuros USDT-M en rutas (`/public`, `/market`, `/private`) y desde el 23/04/2026 la dirección vieja no manda miniTicker, aggTrade ni liquidaciones. La app abría la conexión (punto verde, «Conectado en vivo») y no recibía nada: la cabecera se movía solo por REST cada ~30 s, la cinta de agresores quedaba vacía y las liquidaciones reales no llegaban. El backend (VsaMonitor) tenía el mismo problema en modo Futuros.

**Corregido**
1. **WebSocket de Futuros:** precio, cinta y liquidaciones por `wss://fstream.binance.com/market/...`; el backend usa `/public` para el libro y `/market` para `!ticker@arr`. «Conectado» ahora quiere decir «recibiendo datos»: si una conexión abre y no trae nada en 30 s, la píldora lo marca y se reconecta sola.
2. **Open Interest en contratos:** antes se medía en dólares, que suben solos con el precio (con BTC +4,1 %, el OI en dólares daba +3,5 % y la ficha decía «Entran largos» aunque los contratos habían bajado). Ahora se mide en contratos, contra el OI de ahora (24 h y 1 h exactas), con el mismo umbral (±2 %) en la ficha y en los dos detectores. El L/S es el de los últimos 5 minutos.
3. **Perpetuos TradFi fuera de la amplitud:** Futuros lista ~180 perpetuos de acciones, ETF, oro y plata (`contractType` TRADIFI_PERPETUAL). SOXL (+11,5 %) y el oro estaban 3.º y 4.º en la tira y votaban en «RISK-ON». Se leen del exchangeInfo y se excluyen de la amplitud, la tira y el Top del escáner (siguen en el buscador, marcados «TradFi»).
4. **Reloj de temporalidades:** muestra el porcentaje del lado que nombra («Abajo 57 %»; decía «Abajo 43 %», que era el de suba).
5. **Qué pesa más en la lectura:** sale del aporte de cada término. Decía «pesa más el flujo agresivo que la tendencia» con el HTF 4H en −100, que era el que más pesaba.
6. **Subtítulo del Anticipo:** «lectura de factores · sin ventaja medida» en vez de «calibrado en esta serie» cuando la tabla muestra la lectura cruda.
7. **Libro:** imanes, factor «Libro» y montaje usan el libro profundo de la tarjeta de Microestructura (los imanes decían «Pared bid 48.967,70» y la tarjeta 48.831,40). Las distancias a las paredes se miden contra el precio de la cabecera y se actualizan con cada tick. El top 20 dice cuánto abarca (en Futuros no son «centavos»).
8. **Régimen diario:** siempre con velas diarias de Spot (es una regla de Spot): da lo mismo en Spot y en Futuros (antes Sharpe de comprar y mantener 0,54 contra 0,44).
9. **Mismo 24 h en cabecera, estrella y tira** (en Futuros decían +4,19 % y +3,9 %).
10. **Mapa de temporalidades:** COMPRA o VENTA en vez de «BREAKOUT», «FUERTE» solo con evidencia, y el lado de cada regla de «También activas»; nombres en hasta 3 renglones.
11. **Píldora de APIs:** mientras reconsulta cuenta el último resultado (caía a «APIs 9/16…»).
12. **Plan:** «ganaron 28 de 79 operaciones (35,4 %, prácticamente el necesario)» y por qué puede haber más ganadoras que las necesarias con neto negativo.
13. **Textos:** Fear & Greed «Miedo extremo (ayer 5)»; «el modelo marca 55 % ↑»; «incluye 6 registros viejos, medidos contra 50 %»; «se puntúa solo en el minuto siguiente si la app está abierta»; ««1 vela» es la que cierra mañana a las 00:00»; la nota del gris solo si hay gris; p con dos decimales; negativos con «−»; detalle de los pilares de tendencia y compresión; el conteo «0 cambios en 81 velas» solo cuando dice algo; pie sin «com. ·».

**Verificado**
- Recorrido completo (33 controles, Spot y Futuros) con invariantes nuevas: reloj contra la lectura de cada temporalidad, qué pesa más contra las barras, subtítulo, paredes de imanes contra la tarjeta, distancias contra la cabecera, lado de las reglas, OI en contratos contra la ficha, TradFi fuera de la tira. Sin fallas.
- Prueba nueva de Futuros en vivo con el WebSocket simulado como funciona Binance hoy: v15.5.16 falla 12 controles (ruta vieja sin datos, «Conectado en vivo» igual, TradFi en la tira, «Entran largos» con contratos en baja, reloj al revés…); v15.5.17 pasa todos, incluida la reconexión cuando la conexión deja de mandar datos.
- Restaurar backup Spot → Futuros con datos de Futuros distintos: el régimen diario da idéntico en los dos mercados (v15.5.16 reproducía el −50 %/0,54 contra −49 %/0,44 de las capturas).
- Backend compilado con .NET 8 sin advertencias.

## v15.5.16 · Spot después del cierre diario (capturas del 9/12, 22:17–22:19)
**El cierre de las 21:00 se procesó bien.**
- La fila 1D muestra la vela nueva: cerró a las 21:00, con Δ +6,56 %.
- El régimen diario pasó a «hace 35 días» y los retornos de 24, 60 y 120 días se recalcularon.
- La FOMC salió del calendario.
- El Anticipo v2 ancla las bandas en el último cierre de 1H (22:00 · 49.729,13).
- Las dos bandas y las dos notas coinciden (80 % y 78 %; R² 40 % contra 28 %).
- El listado de Spot está cargado: la tira muestra «RISK-ON 70 %».

**Corregido**
1. **Reloj de temporalidades:** decía «4 de 4 apuntan abajo» con 1D en «Arriba 55 %» y «En contra: 1D» en la misma frase. Contaba todas las temporalidades con lado, no solo las del lado del acuerdo. El error ya estaba y se vio ahora porque, desde v15.5.14, el reloj muestra la lectura cruda (1D: 55 %, que tiene lado).
2. **Marcador:** decía «El próximo vence hoy a las 10/12, 00:00». Miraba el día un instante antes del cierre y mostraba la hora del cierre. Ahora dice «mañana a las 00:00».
3. **Cabecera:** el chip «Bajista» (medias 50/200) chocaba con la lectura rápida «Estructura alcista sobre EMA 21/50», que mira medias más cortas. Ahora dice «Bajista 50/200» y explica la diferencia al tocarlo.
4. **Tabla del Anticipo v2:** cada horizonte dice si su banda cumplió. En BTC 1H, a 24 velas, cubrió el 73 %: «se quedó corta».
5. **Nota de bandas:** dice «la volatilidad de las próximas velas» y no «de los próximos días», que no aplica en 1H.
6. **Barra «Libro» del Anticipo:** dice «≤5 m» en vez de «n/a», con la explicación: el libro solo cuenta en velas de 5 minutos o menos.
7. **Spread:** si es menor que 0,01 bps, se muestra «<0,01» y no «0,00».

**Verificado**
- **Recorrido completo:** 33 controles con datos reales, sin fallas ni errores de JavaScript.
- **Controles nuevos:**
  - El reloj cuenta bien (2/2, 3/3, 4/4 en los 33 controles).
  - El marcador no dice «hoy» con otra fecha.
  - El chip de la cabecera dice «50/200».
- **Otras pruebas:** restaurar un backup de Spot a Futuros, libro asimétrico, pestañas, escáner, carrera multi-exchange y regresión entre pares. Sin fallas.

## v15.5.15 · restaurar un backup recarga los datos (capturas del 9/12, 15:19–15:22)
**Confirmado en el celular:** lo de v15.5.14 funciona.
- Los gatillos dicen dónde quedan contra el precio de ahora.
- El reloj coincide con la tabla (1D a 1 vela: 57 % en los dos).
- La explicación de los factores cubre el empate («se reparten (2 abajo, 2 arriba); pesa más el HTF 1W»).
- El libro mide todo desde la misma foto.
- El OI ya no suma a los dos detectores.

**El problema de esta ronda.** En Futuros, la app mostraba la historia de Spot.
- La prueba de dirección, la tasa base y los cubos de calibración eran idénticos a los de Spot: 448 pronósticos en 2.688 días, cuando Futuros tiene 390 en 2.340 porque el perpetuo existe desde el 8/9/2019.
- Las últimas velas, en cambio, eran de Futuros: la vela del 8/12 quedó con el volumen de Futuros contra un promedio de Spot. Su RVOL pasó de 0,88x a 5,05x, disparó V09 «Clímax vendedor / capitulación» y armó un plan de compra que no existía.
- El listado de Futuros nunca se bajó: la tira decía «SIN MUESTRA».

**Causa.** Restaurar un backup (y también «Cargar desde GitHub») reemplazaba los ajustes, incluido el mercado, sin volver a bajar los datos. La app quedaba con los datos del mercado anterior; las actualizaciones siguientes (precio, últimas velas, funding) ya venían del nuevo.

**Reproducción con Futuros simulado distinto de Spot** (velas desde el listado, precio ×0,9996, volumen ×8), arrancando en Spot y restaurando un backup de Futuros:

| | v15.5.14 | v15.5.15 |
|---|---|---|
| Velas 1D | 2.999 (desde 23/9/2018, Spot) | 2.649 (desde 8/9/2019, Futuros) |
| Prueba de dirección | 448 / 2.688 días (la de Spot) | 390 / 2.340 días |
| Fila 1D | V09 «Clímax vendedor», neto +4,10 % (como en la captura) | V64, sin V09 falso |
| Listado de Futuros | 5 pares (solo favoritas) | 702 pares |

**Corregido**
1. Restaurar un backup o cargar la configuración de GitHub recarga los datos si cambian el mercado, el par o la historia, y baja el listado del mercado nuevo.
2. Red de seguridad: los datos guardan con qué mercado, par e historia se bajaron. Si por cualquier camino no coinciden con los ajustes, se recarga todo en el segundo siguiente. Probado cambiando el par por detrás: a los segundos ya estaban los datos de ETH.
3. El listado de 24 h (amplitud, tira y buscador) se renueva cada 2 minutos. Antes se bajaba una sola vez al abrir la app y, con la app abierta horas, la amplitud mostraba cambios viejos.
4. **Plan operativo.** El «acierto necesario para empatar» (33,8 %) se mostraba al lado del acierto de la evidencia (76,9 %), que mide otra cosa: cerrar en positivo a 6 velas, sin stop ni objetivo.
   - Ahora se compara con la misma operación (stop, objetivo y plazo) en la historia del par. En las pruebas dio, por ejemplo, «ganaron 26,0 % de 100 operaciones» o «34,6 % de 52».
   - El plazo dice si difiere del de la evidencia: «12 velas (plazo máximo del plan; la evidencia mide a 6)».
5. **Detalles.**
   - «vs. vela cualquiera» pasa a «exceso sobre una vela cualquiera», porque es la diferencia, no el rendimiento de una vela cualquiera.
   - La etiqueta de sesiones pasa a «FRANJA DE LIQUIDEZ BAJA (típico 0,82x)»: es el volumen típico de esa franja, no el de ahora.

**Verificado**
- **Recorrido completo:** 33 controles, sin fallas ni errores de JavaScript, con controles nuevos para el plan y la evidencia.
- **Pruebas nuevas:** restaurar un backup de Spot a Futuros, y la red de seguridad.
- **Otras pruebas:** libro asimétrico, pestañas, escáner, carrera multi-exchange y regresión entre pares. Sin fallas.

**Lo que no cubre**
- Futuros reales siguen sin poder probarse desde este servidor. Por eso esta prueba usa un Futuros simulado que, a diferencia de antes, no es igual a Spot.
- El backend no cambió desde v15.5.10.

## v15.5.14 · revisado en Futuros (capturas del 9/12, 13:21–13:23)
**Confirmado en el celular:** lo de v15.5.13 funciona.
- Las dos bandas muestran su cobertura medida (81 % y 80 %).
- La nota de validación separa el R² por serie del R² con los 45 pares juntos.
- El «movimiento típico» dice que es la mediana.
- La tasa base del adaptativo dice su ventana.
- El libro se mide a la misma distancia de cada lado.

**Encontrado en Futuros y corregido.** Es el mismo tipo de falla: dos números o dos lecturas que no cierran entre sí.

1. **Libro: alcance y ventana medidos contra precios distintos.** La tarjeta decía «llega de −0,35 % a +0,20 % del precio actual» y «se mide en ±0,27 % (hasta donde llega el lado más corto)». El alcance se medía contra el precio de ahora y la ventana contra el precio de cuando se bajó el libro.
   - Ahora alcance, ventana y desequilibrio salen de la misma foto del libro y se miden contra el precio de ese momento. La tarjeta dice cuándo se bajó y con qué precio.
   - No se hizo al revés (todo contra el precio de ahora) porque, con un libro de hace minutos, eso inventa un sesgo: si el precio subió, del lado de las compras faltan las órdenes que lo siguieron.
   - El libro se vuelve a bajar si el precio se mueve 0,1 % (antes, 0,25 %).
2. **La misma suba de OI sumaba a los dos detectores.** «OI 24 h +8,7 %» aparecía como motivo de short squeeze y de long squeeze a la vez, mientras la ficha «Flujo OI vs Precio» decía «Entran largos».
   - Ahora el OI se lee junto con el precio, igual que en la ficha: si entran o salen largos, suma al long squeeze; si entran o salen cortos, al short squeeze.
   - Con los datos de la captura, el short squeeze baja de 62 a 44. El long squeeze sigue en 18, ahora con el motivo «entran largos».
3. **Gatillo del motor de 7 pilares en Futuros, sin contexto.** Decía «esperar quiebre bajo 46.182,90 · SL 51.233,94». Con el precio en 50.604,70, el gatillo estaba a −8,7 % y el SL a +1,2 %, y la tarjeta no lo decía. Los niveles salen de la última vela cerrada.
   - Ahora los tres gatillos (compra, venta en spot y venta en Futuros) dicen dónde quedan contra el último cierre y la banda de 1 vela, que es lo único medido, y contra el precio de ahora.
   - Si el precio ya pasó el nivel, lo dice: «el gatillo se recalcula con el próximo cierre». Antes, después de una suba fuerte, podía pedir «esperar ruptura sobre» un nivel que ya se había superado.
4. **Reloj de temporalidades distinto de la tabla.** En la misma tarjeta, el reloj decía «1D · ~24 H · 54 %» y la fila de 1 vela de la tabla, 56 %. El reloj usaba la probabilidad recalibrada; la tabla, como no hay ventaja medida, usa la lectura cruda. Ahora los dos muestran el mismo número.
5. **«Los factores se reparten (2 abajo, 1 arriba) y marcan 54 % arriba»**, con «2/3 tiran abajo» al lado. La explicación de v15.5.13 solo cubría mayorías de 3 o más.
   - Ahora vale para cualquier mayoría y para el empate: «2 de 3 factores tiran abajo, pero el HTF 1W tira arriba y pesa más que los dos juntos».
   - Si la lectura va para un lado y la mayoría de los factores para el otro, también lo explica.
6. **R² sin poder predictivo.** Arriba decía «la volatilidad no se deja anticipar mejor que con el promedio (R² 0,6 %)» y abajo, «la de acá explica más de la volatilidad futura (R² 1 % contra -5 %)».
   - Ahora, si ninguna de las dos pasa el umbral del chip «vol sin poder predictivo» (2 %), la nota dice que ninguna anticipa la volatilidad a ese plazo.
   - El R² sale con el mismo formato en todos lados: 0,6 % y −5 %, con signo menos.
7. **Dos «regímenes» con edades distintas.** «Régimen bajista hace 20 velas» es el cruce de medias 50/200 en esta temporalidad; «AFUERA · bajista · hace 34 días» es el momentum diario del Anticipo v2. El primero ahora dice «Medias 50/200: bajista hace 20 velas».
8. **Tira de amplitud trabada en «esperando el catálogo líquido».** El cálculo quedaba guardado 20 s aunque el catálogo llegara después. Ahora se recalcula apenas llega.
9. **Detalles.**
   - «49% ↑ / 51% ↓» pasa a «49 % ↑ / 51 % ↓», y «(-0,14)» a «(−0,14)».
   - «Factores dominantes hoy» del adaptativo pasa a «Lo que más pesa en su lectura hoy (aporte)»: son aportes de otro modelo, no los factores del clásico.

**Verificado**
- **Recorrido completo:** 33 controles en Spot y en Futuros simulados. Sin fallas ni errores de JavaScript.
- **Controles nuevos del recorrido:**
  - El alcance y la ventana del libro coinciden.
  - El OI no suma a los dos detectores.
  - El reloj coincide con la tabla.
  - La distancia del gatillo al precio está bien calculada.
  - El R² no dice «explica más» cuando ninguna banda anticipa, usa un solo formato y lleva signo menos.
- **Pruebas sobre el código tal como se publica:** la explicación de los factores, con 9 casos (entre ellos el de la captura), y el R², con 7.
- **Otras pruebas:** libro asimétrico, pestañas, escáner, carrera multi-exchange y regresión del Anticipo v2 entre pares. Sin fallas.

**Lo que no cubre**
- Futuros reales: Binance bloquea este servidor, así que las pruebas usan velas de spot y simulan funding, OI y largos/cortos.
- La tipografía exacta de tu teléfono y el cierre de las 21:00.
- El backend no cambió desde v15.5.10.

## v15.5.13 · números repetidos conciliados (capturas del 9/12, 09:35–09:37)
**Confirmado en el celular:** las correcciones de v15.5.12 funcionan.
- El Anticipo v2 de BTC muestra lo suyo: ±7,44 %, Brier Skill −1,99 %, tasa base 50 %.
- El marcador deja afuera los 10 rangos registrados antes de v15.5.11.
- El funding del pilar es del par.
- Las distancias a los niveles se miden contra el precio en vivo.

**La clase de falla que quedaba:** el mismo concepto con dos números en dos lugares, o un número con una explicación que no cerraba. Se revisaron todos los conceptos que aparecen más de una vez.

1. **Desequilibrio del libro.** Se sumaba ±0,5 % fijo de cada lado. El 9/12 a las 09:35, las ventas de los 1000 niveles llegaban solo a +0,39 % y las compras a −1,03 %: un lado se medía en 0,39 % y el otro en 0,5 %.
   - Prueba dirigida, con la misma liquidez por punto de distancia en los dos lados (el resultado correcto es 0 %): v15.5.12 daba +12,3 %, que alcanza para sumar puntos de short squeeze (el umbral es 12 %). v15.5.13 da 0,0 %.
   - Ahora los dos lados se miden hasta el alcance del más corto (máximo ±0,5 %). La barra y los detectores dicen la ventana usada («Libro ±0,39 %»).
2. **Dos bandas «80 %».** El Anticipo clásico usa EWMA (λ 0,94) con supuesto normal; el Anticipo v2 usa HAR con calibración conformal.
   - Ahora el Anticipo v2 mide también la cobertura de la banda EWMA, en el mismo tramo y con el mismo método.
   - Las dos tarjetas muestran las dos coberturas y dicen si cada banda cumplió (dentro de ±2,5 puntos del 80 %).

   Medido el 9/12, a 6 velas:

   | Par y temporalidad | Banda EWMA (clásico) | Banda HAR (v2) | R² HAR / EWMA |
   |---|---|---|---|
   | BTC 1D | 81 % | 80 % | 9 % / 3 % |
   | BTC 1H | 81 % | 78 % | 40 % / 28 % |
   | ETH 4H | 84 % (más ancha de lo necesario) | 80 % | 17 % / 3 % |

   En 45 pares, la mediana de cobertura de la banda EWMA a 6 velas es 81–82 %: cumple en promedio. La HAR explica más de la volatilidad futura: le ganó en 41–44 de los 45 pares a 6 y 24 velas.
3. **Dato de calibración que contradecía a la prueba.** Sin ventaja medida, el Anticipo clásico seguía mostrando «cuando el modelo marcaba cerca de 53 %, el cierre quedó arriba el 59 % (n=68)». Era una muestra chica y con pronósticos solapados. La prueba sin solape del mismo tramo decía otra cosa: entre 52 y 58 %, arriba el 49 % (n=188).
   - Ahora, sin ventaja, el párrafo dice que la tabla es la lectura cruda y remite a la prueba sin solape.
   - Con ventaja, el párrafo aclara «con solape».
4. **«3 de 4 factores tiran abajo, pero combinados marcan 53 % arriba».** Era cierto, pero no decía por qué: el HTF 1W, arriba al máximo, pesa más que tendencia, flujo y valor juntos. Ahora lo dice. En BTC 1H, hoy: «el HTF 4H tira abajo y pesa más que los tres juntos». La tarjeta también aclara que, con la bobina activa, su inclinación suma al porcentaje.
5. **Dos R².** La tabla del Anticipo v2 muestra el R² de la serie (BTC 1D a 6 velas: 9 %), y la nota de validación decía «33–58 % (agrupado)». Las dos cifras son ciertas.
   - El 33–58 % junta los 45 pares, y ahí también cuenta que unos pares son más volátiles que otros.
   - Serie por serie, la mediana es 18–19 % en 1h y 4h y 8 % en 1d. Se volvió a medir con el mismo núcleo que corre en la app.
   - La nota ahora da las dos.
6. **«Movimiento típico» y «movimiento medio».** El típico (3,32 %) es la mediana; los promedios por quintil (4,36–5,34 %) quedan arriba por los movimientos grandes. Antes parecía que hasta el quintil más tranquilo se movía más que lo típico.
7. **Dos tasas base.** El Aprendizaje adaptativo decía 49 % y el Anticipo v2 50 %, porque miden ventanas distintas (995 y 2.688 días). Ahora el adaptativo dice «su tasa base: 49 % en 995 d» y, si difiere, cuál es la del Anticipo v2.
8. **Detalles.**
   - «50,6%» pasa a «50,6 %» y «24d −26,2%» a «24d −26,2 %».
   - La nota del método ya no dice que la banda clásica no tiene cobertura medida.

**Verificado**
- **Recorrido completo:** BTC, ETH y SOL; 1D, 4H y 1H; Spot y Futuros; idas, vueltas y cambios rápidos (33 controles). Sin fallas de invariantes ni errores de JavaScript.
- **Invariantes nuevos:**
  - La cobertura de la banda EWMA es la misma en las dos tarjetas.
  - La cobertura HAR a 6 velas es la misma en la tabla, en el texto y en las dos notas.
  - La ventana del libro es la misma en la barra y en los detectores.
  - La tasa base que cita el adaptativo es la del Anticipo v2.
  - Si el texto dice que un término «pesa más», la combinación queda de su lado.
- **Otras pruebas:** pestañas, escáner, carrera multi-exchange, y regresión del Anticipo v2 entre pares con migración del marcador. Sin fallas.

**Lo que no cubre**
- Futuros reales: este servidor recibe 451 de fapi, así que se simularon.
- La tipografía exacta de tu teléfono.
- El cierre de las 21:00 no se simuló.
- El backend no cambió desde v15.5.10.

## v15.5.12 · auditoría completa (no un parche por captura)
**Método.** En lugar de corregir lo que mostraba cada tanda de capturas:
- **Revisión de código por clase de falla:** cada caché, cada marca «en cálculo» y cada respuesta asíncrona que escribe en el estado (¿respeta par, mercado y generación?), y cada lugar que usa «el precio» (¿en vivo o el cierre de la última vela cerrada?).
- **Recorrido automático con invariantes, con datos reales:**
  - Navega BTC, ETH y SOL en 1D, 4H y 1H, Spot y Futuros, con idas, vueltas y cambios rápidos, y mide a los 4, 15 y 45 s.
  - Revisa que cada precio de cada tarjeta esté en la escala del par mirado.
  - Revisa que los datos que aparecen en varias tarjetas coincidan: funding, banda de 1 vela, Brier Skill, tasa base, régimen de amplitud, régimen diario y CVD spot.
  - Busca textos rotos («undefined», «NaN», «−0,00») y errores de JavaScript.
- **Barrido de pestañas:** Edge, Gráfico, Paper/Reglas y Escáner, disparando sus botones.
- **Pruebas dirigidas** a cada falla encontrada: con la versión anterior la falla se reproduce, con la nueva no.

**Encontrado y corregido**
1. **Datos multi-exchange sin par** (Coinbase premium, CVD spot y perps, basis): se guardaban sin controlar de qué par eran, y los usaban el pilar «Distribución Spot / Perps», la Lectura Rápida y el panel. Si cambiabas de par mientras la consulta seguía en curso, la nueva se salteaba («ocupado») y quedaba la del par anterior hasta 90 s.
   - Prueba dirigida: la consulta de ETH tarda 7 s y a los 2 s se pasa a BTC.
   - v15.5.11: el panel queda en ETH a los 9, 15 y 30 s.
   - v15.5.12: queda en BTC todo el tiempo, porque al terminar la consulta vieja se pide enseguida la del par nuevo.
   - El funding de Binance dentro de ese cálculo solo se toma si es del mismo par.
2. **Soportes y resistencias, su alarma («PRECIO EN SOPORTE FUERTE S1») y los mapas de liquidación** medían la distancia, el lado y el «EN ZONA» contra el cierre de la última vela cerrada: en 1D, el de ayer. La alarma podía sonar con el precio lejos, o no sonar con el precio encima. Ahora se mide contra el precio en vivo; las zonas se siguen armando con velas cerradas. Esto afecta al pilar «Imán de liquidez», al panel de liquidaciones, al gráfico y a la tarjeta de soportes y resistencias.
3. **Escáner de imanes y comparador:**
   - El «Precio» era el cierre de la última vela de 1 h cerrada: a las 23:47 decía BTC 47.724,78 con el precio en 47.18x, y el cambio de 24 h estaba igual de viejo.
   - La ventana de 7 días del mapa de liquidación usaba la temporalidad que estabas mirando: en 1D, 20 horas de velas de 1 h en vez de 168.
   - El análisis ignoraba tu umbral y tu RVOL, porque las opciones iban en el argumento equivocado.
   - Todo corregido.
4. **Cambio de par:** un mensaje tardío de la cinta en vivo del par anterior podía escribir su precio en la cabecera mientras cargaba el nuevo.
5. **Amplitud:** la tira y la barra la calculaban cada una en su momento. Con la amplitud justo en el umbral (37–38 %), una decía RISK-OFF y la otra NEUTRAL durante hasta 20 s; lo detectó el recorrido. Ahora hay un solo cálculo cada 20 s para las dos.
6. **Marcador:** registra solo resultados calculados para la vela vigente. Justo después de un cierre, mientras se recalculaba, podía registrar para la vela nueva la banda de la vela anterior.
7. **Ranking cross-sectional:** dice de qué mercado es y avisa si cambiaste de mercado.
8. **Textos con promesas no medidas:**
   - Explicaciones de alarmas: bobina («explosión direccional en 3 a 12 velas»), short y long squeeze (afirmaban como hecho lo que es un puntaje heurístico), upthrust (describía un rechazo ya consumado en un pre-aviso), divergencia («agotamiento»), mempool y TTM.
   - Montajes: Upthrust, Spring, Bobina y Divergencias.
   - Narrativa del Anticipo clásico: «la expansión suele salir en ~N velas», «el sesgo aguanta», «tiende a volver al valor».
   - Textos de DeFiLlama: «anticipa explosiones», «suelen liderar los ciclos alcistas».
   - Ahora dicen lo que está medido y lo que no.
9. **Respaldo:** las posiciones Paper restauradas no pueden volver marcadas como «en proceso». Si volvían así, dejaban de conciliarse contra las velas.

**Verificado sin hallazgos**
- Recorrido completo: en todos los pasos, precios en escala y datos repetidos iguales entre tarjetas, sin errores de JavaScript.
- Pestañas: sin textos rotos ni errores.
- Regresión del Anticipo v2 entre pares (BTC → ETH → BTC): bien.

**Lo que no cubre**
- Futuros reales: este servidor recibe 451 de fapi. En las pruebas, Futuros usó velas de spot y funding, interés abierto y largos/cortos simulados.
- La tipografía exacta de tu teléfono.
- El paso de las 21:00 (cierre diario) no se simuló; lo cubre la lógica de «resultado vigente» del punto 6.
- Las definiciones del glosario (conceptos con «suele…» de la jerga del mercado): no son salidas de la app y no se tocaron.
- El backend no cambió.

## v15.5.11 (lo visto en el celular a las 22:57 del 8/12)
1. **El Anticipo v2 de BTC mostraba datos de ETH**: guardaba un solo resultado por temporalidad (HAR y prueba de dirección) y la marca «en cálculo» nunca se borraba. Al volver a un par ya calculado en la misma vela no se recalculaba y quedaba el resultado del último par mirado hasta el próximo cierre. En la captura de las 22:57, BTC 1D mostraba el rango de ETH (1.323,72 – 1.543,04, que es ETH ±7,67 % alrededor de su cierre de 1.429,18), su alarma «Se viene movimiento grande» y su prueba de honestidad (Brier Skill +0,91 %, AUC 0,545, tasa base 52 %). Lo propio de BTC en ese momento: ±7,44 % (43.932,59 – 50.986,00), sin alarma de movimiento grande (el pronóstico separa poco en BTC: 5,34 % contra 4,36 % entre quintiles) y Brier Skill −1,99 %, AUC 0,500, tasa base 50 %. Reproducido en la v15.5.10 y corregido en la v15.5.11 con la misma secuencia BTC → ETH → BTC: ahora cada mercado|par|temporalidad tiene su resultado, la marca se borra al terminar y el rango se arma siempre desde el cierre que nombra el texto.
2. **El mismo error contaminaba el marcador en vivo**: el rango del 80 % de BTC se registraba con la banda de ETH, y el Anticipo con la tasa base del par anterior. Los registros nuevos llevan versión. Los rangos registrados antes de esta versión: los pendientes se borran (el registro correcto de esa vela entra al abrir el par) y los vencidos quedan en el CSV pero fuera de la estadística. Los Anticipos viejos conservan su probabilidad (que sí era del par) y se comparan contra 50 %. Lo mismo se aplica al restaurar un respaldo. El CSV agrega la columna «version».
3. **Ignición**: el «±X % en el Anticipo v2» del lado VENTA usaba la misma banda: ahora es la del par.
4. **Detalles**: el aviso de movimiento grande va en ámbar (no dice para qué lado; el rojo sugería baja); «Δ −0,00 %» pasa a «0,00 %» (el signo se decide después de redondear); el encabezado «Lectura» de la tabla del Anticipo clásico ya no se parte; la nota del libro profundo dice que también se vuelve a bajar al cruzar una pared; «(6 contra 50 %)» pasa a «(6 registros viejos contra 50 %)».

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

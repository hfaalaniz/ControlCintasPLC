# ControlCintasPLC
Control de 3 cintas transportadoras, leer el estado de entradas digitales con sensores, leer el estado de 4 entradas analogicas RTD y escribir en 4 salidas analogicas 4-20mA, usando un PLC Siemens S7-1200.
Interfaz de usuario (UI) desarrollada en C# con .NET 9 y WinForms.

Este es un proyecto de automatización industrial común, que involucra programación del PLC (usando TIA Portal) y comunicación Ethernet entre la app C# y el PLC. 
Esta es una guía para implementar proyectos basicos y escalables en complejidad, esta basado en la biblioteca S7NetPlus, que es gratuita y compatible con S7-1200.

## Interfaz de Usuario
![Interface de Usuario](screen_1.png)

## Pantalla de TIA Portal
![TIA Portal](screen_2.png)

## Codigo fuente en Visual Studio
![Codigo fuente Visual Studio](screen_3.png)

# Configuración del PLC S7-1200
## Hardware necesario:

PLC S7-1200 con módulo Ethernet (integrado en la mayoría).
3 salidas digitales para controlar los motores de las cintas (por ejemplo, relés o módulos de salida para motores).
Entradas para sensores (ej. botones de start/stop, sensores de proximidad para detectar objetos en las cintas).
Asume que las cintas son controladas por bits en un Data Block (DB) o memorias M.

## Equipo configurado en el proyecto TIA

| Módulo | Referencia |
|---|---|
| CPU 1214C DC/DC/DC (firmware V4.4) | 6ES7 214-1AG40-0XB0 |
| SM 1231 AI 4×RTD | 6ES7 231-5PD30-0XB0 |
| SM 1232 AQ4 | 6ES7 232-4HD30-0XB0 |

## Mapa de E/S

Las direcciones salen de la tabla de variables del proyecto TIA `ControlCintas` y son las que usa la aplicación.

### Entradas digitales

| Dirección | Variable | Uso en la app |
|---|---|---|
| %I0.0 | Start Cinta 1 | Se muestra |
| %I0.1 | Stop Cinta 1 | Se muestra |
| %I0.2 | Start Cinta 2 | Se muestra |
| %I0.3 | Stop Cinta 2 | Se muestra |
| %I0.4 | Start Cinta 3 | Se muestra |
| %I0.5 | Stop Cinta 3 | Se muestra |
| %I0.6 | Sensor Cinta 1 | Se muestra y se invierte con el botón «Sensor Cinta 1» |
| %I0.7 | Sensor Cinta 2 | Se muestra y se invierte con el botón «Sensor Cinta 2» |
| %I1.0 | Sensor Cinta 3 | Se muestra y se invierte con el botón «Sensor Cinta 3» |
| %I1.1 | Emergencia | Se muestra; la activan y desactivan los botones de emergencia |

### Salidas digitales

| Dirección | Variable | Uso en la app |
|---|---|---|
| %Q0.0 | Motor Cinta 1 | Se muestra en la barra de estado |
| %Q0.1 | Motor Cinta 2 | Se muestra en la barra de estado |
| %Q0.2 | Motor Cinta 3 | Se muestra en la barra de estado |

### Bloque de datos (DB1, «ControlCintas»)

| Dirección | Variable | Uso en la app |
|---|---|---|
| DB1.DBX0.0 | Cinta1_On | Se lee y se escribe (Encender Cinta 1, Marcha/Parada) |
| DB1.DBX0.1 | Cinta2_On | Se lee y se escribe (Encender Cinta 2, Marcha/Parada) |
| DB1.DBX0.2 | Cinta3_On | Se lee y se escribe (Encender Cinta 3, Marcha/Parada) |

### Analógicas

| Dirección | Señal | Uso en la app |
|---|---|---|
| %IW96 a %IW102 | RTD 1 a 4 (SM 1231) | Se muestran en °C. El módulo entrega un INT en décimas de grado (rango estándar); 32767 indica rotura de hilo o rebose |
| %QW96 a %QW102 | AQ 1 a 4, 4-20 mA (SM 1232) | Se escriben las cuatro juntas con «Aplicar AQ». 0 = 4 mA, 27648 = 20 mA |

### Notas

- ⚠ La app actual todavía lee las RTD en %IW64 y escribe las AQ en %QW64, que son las direcciones de las analógicas propias de la CPU, no las de los módulos. Se corrige al adaptar la app al programa SCL.
- Marcha enciende en el orden Cinta 3, Cinta 2, Cinta 1, con el retardo de la casilla «Tiempo» entre cada una; Parada apaga en el orden inverso. Al dar Marcha se ponen en 0 los tres sensores; la emergencia no se toca.
- Escribir en entradas (%I) sólo tiene efecto en simulación. En un PLC real la CPU actualiza las entradas en cada ciclo y pisa lo escrito.
- Con S7netplus, para escribir un bit hay que indicar byte y bit (`WriteBit`). La sobrecarga `Write(área, db, byte, bool)` sin número de bit escribe el byte entero.

## Programa SCL para N cintas (carpeta `PLC/`)

Programa nuevo que reemplaza al OB1 en KOP: cintas, sensores de temperatura y variadores configurables, hasta 16 de cada tipo. Arranca con 3 de cada uno. La app todavía usa DB1; se adapta en las etapas siguientes.

### Importar en TIA Portal

1. Trabajar sobre una copia del proyecto (*Proyecto → Guardar como…*).
2. *Fuentes externas → Agregar nuevo archivo externo*, en este orden: `01_UDTs.udt`, `02_DBs.db`, `03_FBs.scl`, `04_Planta.scl`. Con cada uno: clic derecho → *Generar bloques desde la fuente*.
3. Números de DB: `DB_General` = DB10, `DB_Cintas` = DB11, `DB_Temperaturas` = DB12, `DB_Variadores` = DB13.
4. CPU → *Protección y seguridad → Mecanismos de conexión*: **Permitir acceso PUT/GET**.
5. Compilar (*Software, compilar todo*).

### Mapa de E/S del programa SCL

| Cinta | Start | Stop | Sensor | Motor y marcha del variador | Sentido del variador | Fallo del variador | Consigna 4-20 mA | RTD |
|---|---|---|---|---|---|---|---|---|
| 1 | %I0.0 | %I0.1 | %I0.6 | %Q0.0 | %Q0.3 | %I1.2 | %QW96 | %IW96 |
| 2 | %I0.2 | %I0.3 | %I0.7 | %Q0.1 | %Q0.4 | %I1.3 | %QW98 | %IW98 |
| 3 | %I0.4 | %I0.5 | %I1.0 | %Q0.2 | %Q0.5 | %I1.4 | %QW100 | %IW100 |

Emergencia en %I1.1 (1 = emergencia). Libres: %I1.5, %Q0.6, %Q0.7, %Q1.0, %Q1.1, RTD 4 (%IW102) y AQ 4 (%QW102). Las 2 entradas analógicas propias de la CPU ocupan %IW64 a %IW67. Las direcciones físicas están sólo en `FC_Entradas` y `FC_Salidas`.

### Funcionamiento

- **Cinta:** Start (NA) da la orden de marcha y Stop (NA) la quita, con prioridad. Arranca sólo si la cinta de aguas abajo está en marcha. Fallo enclavado por atasco (sensor ocupado más del tiempo configurado), disparo de temperatura o fallo del variador; el rearme lo libera si la causa desapareció. Cuenta piezas con el sensor.
- **Secuencia:** arranca de la última cinta a la primera y para en el orden inverso, con el retardo configurado. Se aborta con la emergencia.
- **Temperatura:** °C = valor del módulo / 10. Aviso y disparo con 2 °C de histéresis; la rotura del sensor dispara.
- **Variador:** marcha con el motor de su cinta, sentido por salida digital y consigna por la AQ. Hay que configurarlo en modo *marcha + sentido*, no *FWD/REV*. El sentido cambia sólo con el variador parado. Sin realimentación analógica, la frecuencia que se muestra es una estimación con la rampa configurada, que tiene que ser igual a la del variador.
- **Simulación (PLCSIM):** con `SimulacionActiva` los sensores, las temperaturas y los fallos de los variadores salen de los bits `Sim*` de los DB, y los térmicos se dan por buenos.

## Para cada cinta: 
Un contacto normally open (NO) ligado al bit de control, que activa la salida del motor (ej. %Q0.0 para cinta 1).
Lógica básica para una cinta transportadora: Start button (%I0.0) sella el bit On, Stop button (%I0.1) lo resetea. Sensor de fin de línea apaga automáticamente si detecta objeto.
Para 3 cintas secuenciales: La cinta 2 se activa solo si la 1 está en marcha y hay un objeto detectado, etc.
Para 3 cintas con enecendido y apagado automatico con tiempo programable entre cada encendido/apagado

## Ejemplo de lógica simple para una cinta (extiende a 3):
En el OB1 (ciclo principal), se usa lógica simple para controlar salidas.

%I0.2      Cinta1_On    %I1.1           %Q0.1

----| |--------| |------|/|-------------|/|------------( )

Si Start presionado y no Stop, enciende motor.
Si sensor detecta atasco o fin, apaga.

## Desarrollo de la UI en C# .NET 9 WinForms
La UI se ha desarrollado en Visual Studio con .NET 9 usando la biblioteca S7netplus para la comunicacion con el PLC.

## Diseño de la UI:

- **Conectar al PLC:** dirección IP, puerto (102 por defecto) y los botones «Conectar» y «Desconectar».
- **Envío de comandos al PLC:**
  - Un botón por cinta («Encender Cinta 1/2/3») que invierte el bit `CintaN_On` en DB1, con el estado de cada cinta arriba.
  - «Marcha/Parada», que arranca o detiene las tres cintas en secuencia con el retardo de la casilla «Tiempo» (en ms).
  - «Activar Emergencia» y «Desactivar Emergencia», que escriben %I1.1.
  - «Aplicar AQ», que escribe las cuatro salidas analógicas.
- **Simulación:** los botones «Sensor Cinta 1/2/3» invierten %I0.6, %I0.7 y %I1.0 y se pintan de verde cuando la entrada está en 1. Al lado están los cuatro valores de las salidas analógicas (0 a 27648).
- **Entradas digitales:** las 10 entradas con su dirección y su nombre de TIA. Se pintan de verde cuando están en 1.
- **Línea de mensajes:** muestra con la hora el resultado de cada acción. Los errores se muestran en una ventana aparte.
- **Barra de estado:** motores (%Q0.0 a %Q0.2), temperaturas de las 4 RTD en °C y estado de la emergencia.

Un Timer lee el PLC cada 500 ms, con cuatro lecturas de bloque por ciclo. Si se pierde la conexión, la lectura se detiene y los indicadores vuelven a «--».

## Pruebas
Ejecuta PLCSIM, descarga programa, RUN.

Inicia NetToPLCSim, conecta, crea un servidor usando las IP asignadas.

Ejecuta la app C#, conecta a IP de NetToPLCSim:102 (ej. 192.168.1.11:102), el puerto 102 se asigna por defecto.

Debes ejecutar NetToPLCSim en modo administrador para que cierre s7iexe, de lo contrario no estará disponible el puerto 102.

Enciende/apaga, verifica estados en TIA Portal (DB1) y salidas simuladas.

Código para comunicación con el PLC:

Para conectar vía Ethernet (rack 0, slot 1 para S7-1200):

```csharp
plc = new Plc(CpuType.S71200, txtIP.Text, puerto, 0, 1); // Rack 0, Slot 1
plc.Open();
```



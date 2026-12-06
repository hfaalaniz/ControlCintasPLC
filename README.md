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
| %IW64 a %IW70 | RTD 1 a 4 (SM 1231) | Se muestran en °C. El módulo entrega un INT en décimas de grado (rango estándar); 32767 indica rotura de hilo o rebose |
| %QW64 a %QW70 | AQ 1 a 4, 4-20 mA (SM 1232) | Se escriben las cuatro juntas con «Aplicar AQ». 0 = 4 mA, 27648 = 20 mA |

### Notas

- Marcha enciende en el orden Cinta 3, Cinta 2, Cinta 1, con el retardo de la casilla «Tiempo» entre cada una; Parada apaga en el orden inverso. Al dar Marcha se ponen en 0 los tres sensores; la emergencia no se toca.
- Escribir en entradas (%I) sólo tiene efecto en simulación. En un PLC real la CPU actualiza las entradas en cada ciclo y pisa lo escrito.
- Con S7netplus, para escribir un bit hay que indicar byte y bit (`WriteBit`). La sobrecarga `Write(área, db, byte, bool)` sin número de bit escribe el byte entero.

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
Botones para cada cinta: "Encender Cinta 1", "Apagar Cinta 1", etc.

Labels o LEDs (usa PictureBox con imágenes verde/rojo) para mostrar estado (On/Off).

Un TextBox para la IP del PLC y un botón "Conectar".

Un Timer para leer estados periódicamente (cada 500ms).

## Pruebas
Ejecuta PLCSIM, descarga programa, RUN.

Inicia NetToPLCSim, conecta, crea un servidor usando las IP asignadas.

Ejecuta la app C#, conecta a IP de NetToPLCSim:502 (ej. 192.168.1.11:102), el puerto 102 se asigna por defecto.

Debes ejecutar NetToPLCSim en modo administrador para que cierre s7iexe, de lo contrario no estará disponible el puerto 102.

Enciende/apaga, verifica estados en TIA Portal (DB1) y salidas simuladas.

Código para comunicación con el PLC:

Para conectar vía Ethernet (rack 0, slot 1 para S7-1200)



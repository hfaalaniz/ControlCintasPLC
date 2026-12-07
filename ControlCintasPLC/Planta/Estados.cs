using static ControlCintasPLC.Planta.S7Bytes;

namespace ControlCintasPLC.Planta
{
    /// <summary>Estado de DB_General.</summary>
    public sealed record EstadoGeneral(
        bool Emergencia, bool CmdEmergenciaHMI, bool SimulacionActiva, bool SecuenciaActiva,
        int RetardoSecuenciaMs, int NumCintas, int PasoSecuencia)
    {
        public static EstadoGeneral Desde(ReadOnlySpan<byte> b) => new(
            Bit(b, MapaDb.General.Emergencia),
            Bit(b, MapaDb.General.CmdEmergenciaHMI),
            Bit(b, MapaDb.General.SimulacionActiva),
            Bit(b, MapaDb.General.SecuenciaActiva),
            DInt(b, MapaDb.General.RetardoSecuencia_ms),
            Int(b, MapaDb.General.NumCintas),
            Int(b, MapaDb.General.PasoSecuencia));
    }

    /// <summary>Estado de una cinta (UDT_Cinta).</summary>
    public sealed record EstadoCinta(
        bool CmdOn, bool Running, bool Fault, bool SensorEntrada, bool SensorSalida, bool Atasco,
        bool Habilitada, bool SimSensorEntrada, bool SimSensorSalida, bool Permiso, bool Termico,
        bool BotonStart, bool BotonStop, int TiempoAtascoS, int Contador)
    {
        public static EstadoCinta Desde(ReadOnlySpan<byte> b) => new(
            Bit(b, MapaDb.Cinta.CmdOn),
            Bit(b, MapaDb.Cinta.Running),
            Bit(b, MapaDb.Cinta.Fault),
            Bit(b, MapaDb.Cinta.SensorEntrada),
            Bit(b, MapaDb.Cinta.SensorSalida),
            Bit(b, MapaDb.Cinta.Atasco),
            Bit(b, MapaDb.Cinta.Habilitada),
            Bit(b, MapaDb.Cinta.SimSensorEntrada),
            Bit(b, MapaDb.Cinta.SimSensorSalida),
            Bit(b, MapaDb.Cinta.Permiso),
            Bit(b, MapaDb.Cinta.Termico),
            Bit(b, MapaDb.Cinta.BotonStart),
            Bit(b, MapaDb.Cinta.BotonStop),
            Int(b, MapaDb.Cinta.TiempoAtasco_s),
            DInt(b, MapaDb.Cinta.Contador));
    }

    /// <summary>Estado de un sensor de temperatura (UDT_Temperatura).</summary>
    public sealed record EstadoTemperatura(
        short Raw, float Valor, float LimiteAviso, float LimiteDisparo,
        bool Aviso, bool Disparo, bool RoturaSensor, bool Habilitado, int CintaAsociada, short SimRaw)
    {
        public static EstadoTemperatura Desde(ReadOnlySpan<byte> b) => new(
            Int(b, MapaDb.Temperatura.Raw),
            Real(b, MapaDb.Temperatura.Valor),
            Real(b, MapaDb.Temperatura.LimiteAviso),
            Real(b, MapaDb.Temperatura.LimiteDisparo),
            Bit(b, MapaDb.Temperatura.Aviso),
            Bit(b, MapaDb.Temperatura.Disparo),
            Bit(b, MapaDb.Temperatura.RoturaSensor),
            Bit(b, MapaDb.Temperatura.Habilitado),
            b[MapaDb.Temperatura.CintaAsociada],
            Int(b, MapaDb.Temperatura.SimRaw));
    }

    /// <summary>
    /// Estado de un variador (UDT_Variador). CintaAsociada la fija el cableado
    /// (0 = sin cablear). ActualHz es una estimación con la rampa, no una medición.
    /// </summary>
    public sealed record EstadoVariador(
        bool CmdReverse, bool Running, bool Fault, bool SentidoInverso, bool SimFallo,
        int CintaAsociada, float SetpointHz, float ActualHz, float FrecMaxHz, float RampaS)
    {
        public static EstadoVariador Desde(ReadOnlySpan<byte> b) => new(
            Bit(b, MapaDb.Variador.CmdReverse),
            Bit(b, MapaDb.Variador.Running),
            Bit(b, MapaDb.Variador.Fault),
            Bit(b, MapaDb.Variador.SentidoInverso),
            Bit(b, MapaDb.Variador.SimFallo),
            b[MapaDb.Variador.CintaAsociada],
            Real(b, MapaDb.Variador.SetpointHz),
            Real(b, MapaDb.Variador.ActualHz),
            Real(b, MapaDb.Variador.FrecMaxHz),
            Real(b, MapaDb.Variador.Rampa_s));
    }

    /// <summary>Lo leído del PLC en un ciclo.</summary>
    public sealed record FotoPlanta(
        EstadoGeneral General,
        IReadOnlyList<EstadoCinta> Cintas,
        IReadOnlyList<EstadoTemperatura> Temperaturas,
        IReadOnlyList<EstadoVariador> Variadores);
}

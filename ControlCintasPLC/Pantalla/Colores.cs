namespace ControlCintasPLC.Pantalla
{
    /// <summary>Colores de cada tono (cambian en vivo: no van al diseñador).</summary>
    public static class Colores
    {
        public static Color Fondo(Tono tono) => tono switch
        {
            Tono.Bien => Color.LimeGreen,
            Tono.Aviso => Color.Gold,
            Tono.Falla => Color.Tomato,
            Tono.Inactivo => Color.Gainsboro,
            _ => SystemColors.Control
        };

        /// <summary>Pinta una etiqueta con el texto y el tono de una indicación.</summary>
        public static void Pintar(Label etiqueta, Indicacion i)
        {
            etiqueta.Text = i.Texto;
            etiqueta.BackColor = Fondo(i.Tono);
        }

        /// <summary>Indicador de una señal: verde si está en 1.</summary>
        public static void Senal(Label etiqueta, bool activa) =>
            etiqueta.BackColor = activa ? Color.LimeGreen : SystemColors.Control;

        /// <summary>Sin dato: texto «--» y sin color.</summary>
        public static void Neutro(Label etiqueta, string texto = Presentacion.SinDato)
        {
            etiqueta.Text = texto;
            etiqueta.BackColor = SystemColors.Control;
        }
    }
}

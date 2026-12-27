using System.Globalization;

namespace Tostaduria;

internal static class TiempoEmpaque
{
    internal static int? DesdeTexto(string texto, string actividad = "empacado")
    {
        texto = (texto ?? "").Trim();
        if (texto.Length == 0) return null;
        string[] partes = texto.Split(':');
        if (partes.Length != 2
            || !int.TryParse(partes[0], NumberStyles.None, CultureInfo.InvariantCulture, out int horas)
            || !int.TryParse(partes[1], NumberStyles.None, CultureInfo.InvariantCulture, out int minutos)
            || horas < 0 || horas > 999 || minutos is < 0 or > 59)
            throw new ArgumentException($"Ingrese el tiempo de {actividad} en formato hh:mm, por ejemplo 01:25.");
        return checked(horas * 60 + minutos);
    }

    internal static string Formatear(int minutosTotales)
    {
        if (minutosTotales < 0) throw new ArgumentOutOfRangeException(nameof(minutosTotales));
        return $"{minutosTotales / 60}H{minutosTotales % 60:00}M";
    }
}

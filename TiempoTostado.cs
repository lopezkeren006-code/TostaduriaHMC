using System;
using System.Globalization;
namespace Tostaduria;
internal static class TiempoTostado
{
    internal static decimal DesdeTexto(string texto)
    {
        var partes = texto.Split(':');
        if (partes.Length != 2 || partes[0].Length != 2 || partes[1].Length != 2
            || !int.TryParse(partes[0], out int minutos) || !int.TryParse(partes[1], out int segundos)
            || minutos < 0 || segundos < 0 || segundos > 59)
            throw new ArgumentException("Ingrese el tiempo como mm:ss, por ejemplo 25:10. Los segundos deben estar entre 00 y 59.");
        return EnMinutos(minutos, segundos);
    }
    internal static decimal EnMinutos(decimal minutos, decimal segundos)
    {
        if (minutos < 0 || minutos != decimal.Truncate(minutos) || segundos < 0 || segundos > 59 || segundos != decimal.Truncate(segundos))
            throw new ArgumentOutOfRangeException(nameof(segundos), "Ingrese minutos enteros y segundos de 0 a 59.");
        return minutos + segundos / 60m;
    }
    internal static string Formatear(decimal minutos)
    {
        decimal totalSegundos = decimal.Round(minutos * 60m, 0, MidpointRounding.AwayFromZero);
        return decimal.Floor(totalSegundos / 60m).ToString("00", CultureInfo.InvariantCulture) + ":" + (totalSegundos % 60m).ToString("00", CultureInfo.InvariantCulture);
    }
}
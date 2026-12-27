namespace Tostaduria;

public sealed class LineaFacturaBolsa
{
    public string Producto { get; set; } = "";
    public decimal Onzas { get; set; }
    public int Cantidad { get; set; }
    public decimal Precio { get; set; }
    public decimal Total => Cantidad * Precio;
}
public sealed class FacturaBolsas
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Numero { get; set; } = "";
    public DateTime Fecha { get; set; }
    public string Cliente { get; set; } = "";
    public string Autor { get; set; } = "";
    public List<LineaFacturaBolsa> Lineas { get; set; } = new();
}
public sealed record SaldoProductoBolsa(string Producto, decimal Onzas, int Empacadas, int Entregadas)
{
    public override string ToString() => Producto + " · " + Presentacion;
    public int Disponibles => Empacadas - Entregadas;
    public string Presentacion => Onzas.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + " oz";
}
public sealed partial class Repositorio
{
    public static List<SaldoProductoBolsa> BolsasFacturables(Estado d)
    {
        int corte = d.CorteEmpaquesFacturas ?? d.Empaques.Select(e => e.Numero).DefaultIfEmpty(0).Max();
        var entradas = d.Empaques.Where(e => e.Numero > corte).SelectMany(e => e.Detalles)
            .GroupBy(x => (x.Presentacion, Onzas: x.OnzasPorBolsa > 0 ? x.OnzasPorBolsa : x.LibrasPorBolsa * 16m / Math.Max(1, x.BolsasPorPresentacion)))
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Bolsas));
        var salidas = d.FacturasBolsas.SelectMany(f => f.Lineas)
            .GroupBy(x => (x.Producto, x.Onzas)).ToDictionary(g => g.Key, g => g.Sum(x => x.Cantidad));
        return entradas.Keys.Concat(salidas.Keys).Distinct().OrderBy(k => k.Item1).ThenBy(k => k.Item2)
            .Select(k => new SaldoProductoBolsa(k.Item1, k.Item2, entradas.GetValueOrDefault(k), salidas.GetValueOrDefault(k))).ToList();
    }
    public void RegistrarFacturaBolsas(string numero, DateTime fecha, string cliente, List<LineaFacturaBolsa> lineas)
    {
        ExigirSesion();
        numero = numero.Trim(); cliente = cliente.Trim();
        Requerir(numero.Length is > 0 and <= 80 && cliente.Length is > 0 and <= 150, "Ingrese número de factura y cliente.");
        Requerir(lineas.Count > 0 && lineas.All(l => l.Cantidad > 0 && l.Precio > 0 && l.Precio <= 10000000 && l.Precio == decimal.Round(l.Precio, 2)), "Revise las cantidades y precios.");
        Cambiar(d =>
        {
            Requerir(d.CorteEmpaquesFacturas.HasValue, "El control de facturas no está inicializado.");
            Requerir(!d.FacturasBolsas.Any(f => f.Numero.Equals(numero, StringComparison.OrdinalIgnoreCase)), "Ese número de factura ya existe.");
            var saldos = BolsasFacturables(d).ToDictionary(x => (x.Producto, x.Onzas), x => x.Disponibles);
            foreach (var grupo in lineas.GroupBy(l => (l.Producto, l.Onzas)))
                Requerir(saldos.GetValueOrDefault(grupo.Key) >= grupo.Sum(l => l.Cantidad), "No hay suficientes bolsas disponibles para " + grupo.Key.Producto);
            d.FacturasBolsas.Add(new FacturaBolsas { Numero = numero, Fecha = fecha.Date, Cliente = cliente, Autor = Autor,
                Lineas = lineas.Select(l => new LineaFacturaBolsa { Producto = l.Producto, Onzas = l.Onzas, Cantidad = l.Cantidad, Precio = l.Precio }).ToList() });
        });
    }
}

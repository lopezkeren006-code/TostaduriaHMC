namespace Tostaduria;

public sealed class PrecioCosteo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime Fecha { get; set; }
    public string EstadoCafe { get; set; } = "Oro";
    public decimal PrecioQuintal { get; set; }
    public decimal LibrasQuintal { get; set; }
    public string Origen { get; set; } = "";
    public string Autor { get; set; } = "";
}

public sealed class ProduccionCosteo
{
    public int Numero { get; set; }
    public decimal Oro { get; set; }
    public decimal Tostado { get; set; }
}

public sealed class DetalleCosteo
{
    public string Concepto { get; set; } = "";
    public string Tipo { get; set; } = "Directo";
    public decimal Monto { get; set; }
    public string Origen { get; set; } = "Manual";
    public int? Referencia { get; set; }
}

public sealed class CosteoGuardado
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime Fecha { get; set; }
    public string Autor { get; set; } = "";
    public string Lote { get; set; } = "";
    public string TipoCafe { get; set; } = "";
    public string Modalidad { get; set; } = "Real";
    public List<ProduccionCosteo> Producciones { get; set; } = new();
    public decimal Oro { get; set; }
    public decimal Tostado { get; set; }
    public decimal? Pergamino { get; set; }
    public string Etapa { get; set; } = "";
    public decimal Rendimiento { get; set; }
    public decimal MermaLb { get; set; }
    public decimal MermaPorcentaje { get; set; }
    public PrecioCosteo Precio { get; set; } = new();
    public List<DetalleCosteo> Detalles { get; set; } = new();
    public decimal Directos { get; set; }
    public decimal Indirectos { get; set; }
    public decimal PorcentajeDirectos { get; set; }
    public decimal PorcentajeIndirectos { get; set; }
    public decimal Total { get; set; }
    public decimal Onzas { get; set; }
    public decimal CostoOnza { get; set; }
    public decimal? OnzasBolsa { get; set; }
    public decimal? EmpaqueBolsa { get; set; }
    public decimal? CostoBolsa { get; set; }
}

internal static class CalculoCosteo
{
    private const int LongitudConcepto = 200;

    internal static void ValidarConcepto(string concepto)
    {
        if (string.IsNullOrWhiteSpace(concepto) || concepto.Length > LongitudConcepto)
            throw new ArgumentException($"Ingrese un concepto de 1 a {LongitudConcepto} caracteres.");
    }

    public static CosteoGuardado Calcular(CosteoGuardado datos)
    {
        if (datos.Oro <= 0 || datos.Tostado <= 0 || datos.Tostado > datos.Oro)
            throw new ArgumentException("Revise los pesos de oro y tostado. Deben ser positivos y el tostado no puede superar al oro.");
        var p = datos.Precio;
        if (p.PrecioQuintal <= 0 || p.LibrasQuintal <= 0 || p.Fecha.Date > datos.Fecha.Date)
            throw new ArgumentException("Seleccione un precio vigente con precio y libras por quintal positivos.");
        decimal peso = p.EstadoCafe == "Oro" ? datos.Oro : p.EstadoCafe == "Pergamino" && datos.Pergamino > 0
            ? datos.Pergamino.Value : throw new ArgumentException("Indique el peso de pergamino correspondiente al precio.");
        if (p.EstadoCafe == "Pergamino" && peso < datos.Oro)
            throw new ArgumentException("Revise el peso de pergamino y oro de la etapa indicada.");
        foreach (var detalle in datos.Detalles)
            ValidarConcepto(detalle.Concepto);
        if (datos.Detalles.Any(d => d.Monto < 0 || (d.Tipo != "Directo" && d.Tipo != "Indirecto")))
            throw new ArgumentException("Revise los conceptos y montos.");
        datos.Detalles.RemoveAll(d => d.Origen == "Cafe");
        datos.Detalles.Insert(0, new DetalleCosteo { Concepto = "Café", Tipo = "Directo", Monto = p.PrecioQuintal / p.LibrasQuintal * peso, Origen = "Cafe" });
        datos.Rendimiento = datos.Tostado / datos.Oro * 100;
        datos.MermaLb = datos.Oro - datos.Tostado;
        datos.MermaPorcentaje = datos.MermaLb / datos.Oro * 100;
        datos.Directos = datos.Detalles.Where(d => d.Tipo == "Directo").Sum(d => d.Monto);
        datos.Indirectos = datos.Detalles.Where(d => d.Tipo == "Indirecto").Sum(d => d.Monto);
        datos.Total = datos.Directos + datos.Indirectos;
        datos.PorcentajeDirectos = datos.Total == 0 ? 0 : datos.Directos / datos.Total * 100;
        datos.PorcentajeIndirectos = datos.Total == 0 ? 0 : datos.Indirectos / datos.Total * 100;
        datos.Onzas = datos.Tostado * 16;
        datos.CostoOnza = datos.Total / datos.Onzas;
        if (datos.OnzasBolsa.HasValue != datos.EmpaqueBolsa.HasValue ||
            datos.OnzasBolsa <= 0 || datos.EmpaqueBolsa < 0)
            throw new ArgumentException("Indique las onzas y el costo de empaque por bolsa, o deje ambos pendientes.");
        datos.CostoBolsa = datos.OnzasBolsa.HasValue ? datos.CostoOnza * datos.OnzasBolsa.Value + datos.EmpaqueBolsa : null;
        return datos;
    }
}

public sealed partial class Repositorio
{
    public void EditarPrecioCosteo(PrecioCosteo precio)
    {
        ExigirSesion();
        if (precio.PrecioQuintal <= 0 || precio.LibrasQuintal <= 0)
            throw new ArgumentException("El precio y las libras por quintal deben ser positivos.");
        Cambiar(d => {
            int indice = d.PreciosCosteo.FindIndex(p => p.Id == precio.Id);
            if (indice < 0) throw new ArgumentException("El precio ya no está disponible.");
            var anterior = d.PreciosCosteo[indice];
            if (d.PreciosCosteo.Any(p => p.Id != precio.Id && p.EstadoCafe == anterior.EstadoCafe && p.Fecha.Date == precio.Fecha.Date))
                throw new ArgumentException("Ya existe otro precio para ese estado y fecha.");
            d.PreciosCosteo[indice] = new PrecioCosteo {
                Id=anterior.Id, Fecha=precio.Fecha.Date, EstadoCafe=anterior.EstadoCafe,
                PrecioQuintal=precio.PrecioQuintal, LibrasQuintal=precio.LibrasQuintal,
                Origen=precio.Origen, Autor=Autor
            };
        });
    }

    public void GuardarPrecioCosteo(PrecioCosteo precio)
    {
        ExigirSesion();
        if (precio.PrecioQuintal <= 0 || precio.LibrasQuintal <= 0 || (precio.EstadoCafe != "Oro" && precio.EstadoCafe != "Pergamino"))
            throw new ArgumentException("Precio o estado inválido.");
        Cambiar(d => {
            if (d.PreciosCosteo.Any(p => p.EstadoCafe == precio.EstadoCafe && p.Fecha.Date == precio.Fecha.Date))
                throw new ArgumentException("Ya existe un precio para ese estado y fecha.");
            precio.Autor = Autor;
            d.PreciosCosteo.Add(precio);
        });
    }

    public void GuardarCosteo(CosteoGuardado costeo)
    {
        ExigirSesion();
        Cambiar(d => {
            if (d.Costeos.Any(x => x.Id == costeo.Id)) throw new ArgumentException("Este costeo ya está guardado.");
            CalculoCosteo.Calcular(costeo);
            costeo.Autor = Autor;
            d.Costeos.Add(costeo);
        });
    }
}

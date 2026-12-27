namespace Tostaduria;

public sealed partial class Repositorio
{
    public IReadOnlyList<BolsaCatalogo> CatalogoBolsas => Datos.BolsasCatalogo.OrderBy(x => x.Codigo).ToList();
    public IReadOnlyList<MovimientoBolsa> HistorialBolsas => Datos.MovimientosBolsas.OrderByDescending(x => x.FechaHora).ToList();
    private static string RequeridoBolsa(string valor, string campo)
    {
        valor = (valor ?? "").Trim();
        if (valor.Length == 0 || valor.Length > 100) throw new Exception($"Ingrese {campo} (máximo 100 caracteres).");
        return valor;
    }
    public string AgregarBolsa(string nombre, string presentacion, int inicial)
    {
        ExigirAdmin(); nombre = RequeridoBolsa(nombre, "el nombre de la bolsa"); presentacion = RequeridoBolsa(presentacion, "la presentación");
        if (inicial < 0) throw new Exception("La cantidad inicial no puede ser negativa.");
        if (Datos.BolsasCatalogo.Any(x => x.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase) && x.Presentacion.Equals(presentacion, StringComparison.OrdinalIgnoreCase))) throw new Exception("Ya existe esa bolsa con esa presentación.");
        int n = Datos.BolsasCatalogo.Select(x => x.Codigo).Concat(Datos.MovimientosBolsas.Select(x => x.CodigoBolsa)).Select(c => int.TryParse(c.TrimStart('B'), out int v) ? v : 0).DefaultIfEmpty(0).Max() + 1;
        string codigo = "B" + n.ToString("D3");
        Cambiar(d => { var bolsa = new BolsaCatalogo { Codigo = codigo, Nombre = nombre, Presentacion = presentacion, Existencia = inicial }; d.BolsasCatalogo.Add(bolsa); if (inicial > 0) AgregarMovimiento(d, bolsa, "Existencia inicial", inicial, 0, inicial, "", Autor); });
        return codigo;
    }
    public void ModificarBolsa(string codigo, string nombre, string presentacion)
    {
        ExigirAdmin(); nombre = RequeridoBolsa(nombre, "el nombre de la bolsa"); presentacion = RequeridoBolsa(presentacion, "la presentación");
        Cambiar(d => { var b = d.BolsasCatalogo.SingleOrDefault(x => x.Codigo == codigo) ?? throw new Exception("La bolsa ya no está disponible."); if (d.BolsasCatalogo.Any(x => x.Codigo != codigo && x.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase) && x.Presentacion.Equals(presentacion, StringComparison.OrdinalIgnoreCase))) throw new Exception("Ya existe esa bolsa con esa presentación."); b.Nombre = nombre; b.Presentacion = presentacion; });
    }
    public void EliminarBolsa(string codigo)
    {
        ExigirAdmin(); Cambiar(d => { var b = d.BolsasCatalogo.SingleOrDefault(x => x.Codigo == codigo) ?? throw new Exception("La bolsa ya no está disponible."); if (b.Existencia != 0) throw new Exception("Registre primero la salida de las bolsas disponibles antes de eliminar este tipo."); d.BolsasCatalogo.Remove(b); });
    }
    public void RegistrarEntradaBolsa(string codigo, int cantidad) => RegistrarMovimientoBolsa(codigo, cantidad, true);
    public void RegistrarSalidaBolsa(string codigo, int cantidad) => RegistrarMovimientoBolsa(codigo, cantidad, false);
    private void RegistrarMovimientoBolsa(string codigo, int cantidad, bool entrada)
    {
        ExigirSesion(); if (cantidad <= 0) throw new Exception("La cantidad debe ser mayor que cero.");
        Cambiar(d => { var b = d.BolsasCatalogo.SingleOrDefault(x => x.Codigo == codigo) ?? throw new Exception("Seleccione una bolsa válida."); int antes = b.Existencia; if (!entrada && antes < cantidad) throw new Exception($"Existencia insuficiente. Disponible: {antes}."); int final = entrada ? checked(antes + cantidad) : antes - cantidad; b.Existencia = final; AgregarMovimiento(d, b, entrada ? "Entrada" : "Salida", cantidad, antes, final, "", Autor); });
    }
    private static void AgregarMovimiento(Estado d, BolsaCatalogo b, string tipo, int cantidad, int anterior, int final, string nota, string autor)
        => d.MovimientosBolsas.Add(new MovimientoBolsa { FechaHora = DateTime.Now, CodigoBolsa = b.Codigo, NombreBolsa = b.Nombre, Presentacion = b.Presentacion, TipoMovimiento = tipo, Cantidad = cantidad, ExistenciaAnterior = anterior, ExistenciaFinal = final, Nota = nota, Autor = autor });
}

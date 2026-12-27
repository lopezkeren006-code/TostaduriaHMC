using System.Security.Cryptography;
using System.Text.Json;

namespace Tostaduria;

public sealed class Usuario
{
    public string Nombre { get; set; } = "";
    public string Sal { get; set; } = "";
    public string Clave { get; set; } = "";
    public bool Administrador { get; set; }
}
public sealed class Entrada
{
    public int Numero { get; set; }
    public DateTime Fecha { get; set; }
    public string Tipo { get; set; } = "HG";
    public string Lote { get; set; } = "";
    public string Proveedor { get; set; } = "";
    public string Salida { get; set; } = "";
    public string EntradaDestino { get; set; } = "";
    public decimal Libras { get; set; }
    public string Nota { get; set; } = "";
    public string Autor { get; set; } = "";
}
public sealed class Tanda
{
    public decimal Oro { get; set; }
    public decimal Tostado { get; set; }
    public decimal TemperaturaInicial { get; set; }
    public decimal TemperaturaFinal { get; set; }
    public decimal Minutos { get; set; }
    public decimal Merma => Oro - Tostado;
    public decimal Porcentaje => Oro == 0 ? 0 : Merma / Oro * 100;
}
public sealed class Produccion
{
    public int Numero { get; set; }
    public DateTime Fecha { get; set; }
    public string Tipo { get; set; } = "HG";
    public string Lote { get; set; } = "";
    public string Destino { get; set; } = "Tostaduría";
    public List<Tanda> Tandas { get; set; } = new();
    public string Nota { get; set; } = "";
    public string Autor { get; set; } = "";
    public int? TiempoTostadoManualMinutos { get; set; }
    public decimal Oro => Tandas.Sum(t => t.Oro);
    public decimal Tostado => Tandas.Sum(t => t.Tostado);
}
public sealed class DetalleEmpaque
{
    public string Presentacion { get; set; } = "";
    public decimal LibrasPorBolsa { get; set; }
    public decimal OnzasPorBolsa { get; set; }
    public int BolsasPorPresentacion { get; set; } = 1;
    public string TipoCafe { get; set; } = "";
    public int Bolsas { get; set; }
    public decimal Total => LibrasPorBolsa * Bolsas;
    public decimal TotalOnzas => Total * 16m;
}
public sealed class ConsumoEmpaque
{
    public int Produccion { get; set; }
    public decimal Libras { get; set; }
    public int Bolsas { get; set; }
}
public sealed class Empaque
{
    public int Numero { get; set; }
    public int Produccion { get; set; }
    public List<ConsumoEmpaque> Consumos { get; set; } = new();
    public DateTime Fecha { get; set; }
    public int? TiempoEmpacadoMinutos { get; set; }
    public List<DetalleEmpaque> Detalles { get; set; } = new();
    public string Nota { get; set; } = "";
    public string Autor { get; set; } = "";
    public decimal Libras => Detalles.Sum(d => d.Total);
    public int Bolsas => Detalles.Sum(d => d.Bolsas);
}
public sealed class Pago
{
    public int Numero { get; set; }
    public string Trabajador { get; set; } = "";
    public DateTime Inicio { get; set; }
    public DateTime Fin { get; set; }
    public int Dias { get; set; }
    public decimal Tarifa { get; set; }
    public bool Pagado { get; set; }
    public DateTime? FechaPago { get; set; }
    public string Nota { get; set; } = "";
    public string Autor { get; set; } = "";
    public decimal Total => Dias * Tarifa;
}
public sealed class Gasto
{
    public int Numero { get; set; }
    public DateTime Fecha { get; set; }
    public string Categoria { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public string Proveedor { get; set; } = "";
    public string Comprobante { get; set; } = "";
    public decimal Monto { get; set; }
    public string Autor { get; set; } = "";
}
public sealed class TipoBolsa
{
    public string Nombre { get; set; } = "";
    public int Existencia { get; set; }
}
public sealed class BolsaCatalogo
{
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Presentacion { get; set; } = "";
    public int Existencia { get; set; }
}
public sealed class MovimientoBolsa
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime FechaHora { get; set; } = DateTime.Now;
    public string CodigoBolsa { get; set; } = "";
    public string NombreBolsa { get; set; } = "";
    public string Presentacion { get; set; } = "";
    public string TipoMovimiento { get; set; } = "";
    public int Cantidad { get; set; }
    public int ExistenciaAnterior { get; set; }
    public int ExistenciaFinal { get; set; }
    public string Nota { get; set; } = "";
    public string Autor { get; set; } = "";
}
public sealed class TiempoTostadoReporte
{
    public DateTime Desde { get; set; }
    public DateTime Hasta { get; set; }
    public int? Minutos { get; set; }
    public int? Empleados { get; set; }
    public string? NombresEmpleados { get; set; }
}
public sealed class Estado
{
    public List<PrecioCosteo> PreciosCosteo { get; set; } = new();
    public List<CosteoGuardado> Costeos { get; set; } = new();
    public List<string> Lotes { get; set; } = new();
    public List<string> Proveedores { get; set; } = new() { "Hacienda Montecristo", "BECAMO" };
    public List<string> DestinosEntrada { get; set; } = new() { "Tostaduría" };
    public int Version { get; set; } = 1;
    public Dictionary<string, int> UltimosNumeros { get; set; } = new();
    public List<Usuario> Usuarios { get; set; } = new();
    public List<Entrada> Entradas { get; set; } = new();
    public List<Produccion> Producciones { get; set; } = new();
    public List<Empaque> Empaques { get; set; } = new();
    public List<Pago> Pagos { get; set; } = new();
    public List<Gasto> Gastos { get; set; } = new();
    public List<TipoBolsa> TiposBolsas { get; set; } = new()
    {
        new() { Nombre = "12 oz" },
        new() { Nombre = "14 oz" },
        new() { Nombre = "16 oz" }
    };
    public int? CorteEmpaquesFacturas { get; set; }
    public List<FacturaBolsas> FacturasBolsas { get; set; } = new();
    public List<BolsaCatalogo> BolsasCatalogo { get; set; } = new();
    public List<MovimientoBolsa> MovimientosBolsas { get; set; } = new();
    public List<TiempoTostadoReporte> TiemposTostadoReportes { get; set; } = new();
}
public sealed record Saldo(string Lote, string Tipo, decimal Recibido, decimal Oro, decimal Tostado, decimal Empacado, int Bolsas);

public sealed partial class Repositorio
{
    private readonly AlmacenSql? almacenSql;
    public bool UsaSqlServer => almacenSql != null;
    public Estado Datos { get; private set; }
    public string Ruta { get; }
    public string Autor { get; set; } = "";
    public bool EsAdministrador => Datos.Usuarios.Any(u => u.Nombre == Autor && u.Administrador);
    static readonly JsonSerializerOptions Opciones = new() { WriteIndented = true };
    public Repositorio(string ruta) : this(ruta, null) { }
    public Repositorio(string ruta, AlmacenSql? almacen)
    {
        Ruta = ruta;
        almacenSql = almacen;
        Datos = almacenSql != null ? almacenSql.Cargar() : File.Exists(ruta) ? Leer(ruta) : new Estado();
        Datos.UltimosNumeros ??= new();
        Datos.CorteEmpaquesFacturas ??= Datos.Empaques.Select(e => e.Numero).DefaultIfEmpty(0).Max();
        ActualizarNumeros(Datos);
    }
    private static void ActualizarNumeros(Estado d)
    {
        void Guardar(string clave, IEnumerable<int> ids)
            => d.UltimosNumeros[clave] = Math.Max(d.UltimosNumeros.GetValueOrDefault(clave), ids.DefaultIfEmpty(0).Max());
        Guardar("Entradas", d.Entradas.Select(x => x.Numero));
        Guardar("Producciones", d.Producciones.Select(x => x.Numero));
        Guardar("Empaques", d.Empaques.Select(x => x.Numero));
        Guardar("Pagos", d.Pagos.Select(x => x.Numero));
        Guardar("Gastos", d.Gastos.Select(x => x.Numero));
    }
    private int SiguienteRegistro(string clave, IEnumerable<int> ids)
        => checked(Math.Max(Datos.UltimosNumeros.GetValueOrDefault(clave), ids.DefaultIfEmpty(0).Max()) + 1);
    static Estado Leer(string ruta)
    {
        var d = JsonSerializer.Deserialize<Estado>(File.ReadAllText(ruta)) ?? throw new InvalidDataException("El archivo de datos está vacío.");
        if (d.Version != 1 || d.Usuarios == null || d.Entradas == null || d.Producciones == null || d.Empaques == null || d.Pagos == null || d.Gastos == null)
            throw new InvalidDataException("El archivo de datos no tiene el formato esperado.");
        d.TiposBolsas ??= new();
        d.BolsasCatalogo ??= new(); d.MovimientosBolsas ??= new();
        d.TiemposTostadoReportes ??= new();
        return d;
    }
    void Cambiar(Action<Estado> accion)
    {
        var copia = JsonSerializer.Deserialize<Estado>(JsonSerializer.Serialize(Datos, Opciones))!;
        ActualizarNumeros(copia);
        accion(copia);
        ActualizarNumeros(copia);
        if (almacenSql != null)
        {
            try { almacenSql.Guardar(copia); }
            catch (ConflictoDatosException)
            {
                ActualizarDesdeServidor();
                throw new Exception("Otro equipo guardó cambios. Se cargaron los datos recientes y su captura sigue en pantalla. Revise las existencias y vuelva a guardar. Esta operación no se guardó.");
            }
            catch (Microsoft.Data.SqlClient.SqlException)
            {
                throw new Exception("No se pudo confirmar el guardado en SQL Server. Su captura sigue en pantalla. Compruebe la conexión y actualice los registros antes de intentar otra vez, para evitar duplicados.");
            }
            Datos = copia;
            return;
        }
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(Ruta))!);
        string temporal = Ruta + ".tmp";
        File.WriteAllText(temporal, JsonSerializer.Serialize(copia, Opciones));
        if (File.Exists(Ruta)) File.Replace(temporal, Ruta, Ruta + ".bak", true);
        else File.Move(temporal, Ruta);
        Datos = copia;
    }
    public void Respaldar(string destino)
    {
        ExigirAdmin();
        if (Path.GetFullPath(destino).Equals(Path.GetFullPath(Ruta), StringComparison.OrdinalIgnoreCase)) throw new Exception("Seleccione otro archivo para el respaldo.");
        File.WriteAllText(destino, JsonSerializer.Serialize(Datos, Opciones));
    }
    void ExigirAdmin() { PrepararOperacion(); if (!EsAdministrador) throw new Exception("Esta operación requiere un administrador."); }
    void ExigirSesion() { PrepararOperacion(); if (!Datos.Usuarios.Any(u => u.Nombre == Autor)) throw new Exception("Inicie sesión antes de registrar datos."); }
    static void Requerir(bool condicion, string mensaje) { if (!condicion) throw new Exception(mensaje); }
    static string Texto(string valor, string nombre)
    {
        valor = valor.Trim();
        Requerir(valor.Length is > 0 and <= 200, "Ingrese " + nombre + " (máximo 200 caracteres).");
        return valor;
    }
    static void TipoLote(string tipo, string lote)
    {
        Requerir(tipo is "HG" or "Stock", "Seleccione HG o Stock.");
        Texto(lote, "un lote");
    }
    static int Siguiente(IEnumerable<int> ids) => checked(ids.DefaultIfEmpty(0).Max() + 1);
    public static string Numero(int n) => n.ToString("D3");
    public int ProximaEntrada => SiguienteRegistro("Entradas", Datos.Entradas.Select(x => x.Numero));
    public int ProximaProduccion => SiguienteRegistro("Producciones", Datos.Producciones.Select(x => x.Numero));
    public int ProximoEmpaque => SiguienteRegistro("Empaques", Datos.Empaques.Select(x => x.Numero));
    public void CrearUsuario(string nombre, string clave, bool administrador)
    {
        PrepararOperacion();
        if (Datos.Usuarios.Count > 0) ExigirAdmin();
        nombre = Texto(nombre, "un usuario");
        Requerir(clave.Length >= 8, "La contraseña debe tener al menos 8 caracteres.");
        Requerir(!Datos.Usuarios.Any(u => u.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)), "Ese usuario ya existe.");
        byte[] sal = RandomNumberGenerator.GetBytes(16);
        string hash = Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(clave, sal, 150000, System.Security.Cryptography.HashAlgorithmName.SHA256, 32));
        Cambiar(d => d.Usuarios.Add(new Usuario { Nombre = nombre, Sal = Convert.ToBase64String(sal), Clave = hash, Administrador = administrador || d.Usuarios.Count == 0 }));
    }
    public bool Entrar(string nombre, string clave)
    {
        ActualizarDesdeServidor();
        var usuario = Datos.Usuarios.FirstOrDefault(u => u.Nombre.Equals(nombre.Trim(), StringComparison.OrdinalIgnoreCase));
        if (usuario == null) return false;
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(clave, Convert.FromBase64String(usuario.Sal), 150000, HashAlgorithmName.SHA256, 32);
        if (!CryptographicOperations.FixedTimeEquals(hash, Convert.FromBase64String(usuario.Clave))) return false;
        Autor = usuario.Nombre;
        return true;
    }
    public string[] LotesDisponibles => Catalogos.Lotes.Concat(Datos.Lotes)
        .Concat(Datos.Entradas.Select(x => x.Lote)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToArray();
    public string AgregarLote(string codigo, string nombre)
    {
        ExigirAdmin();
        codigo = Texto(codigo, "el código").ToUpperInvariant();
        nombre = Texto(nombre, "el nombre del lote").ToUpperInvariant();
        Requerir(codigo.All(char.IsLetterOrDigit), "El código debe contener solo letras o números.");
        if (int.TryParse(codigo, out int n)) codigo = n.ToString("D2");
        string lote = codigo + " - " + nombre;
        Requerir(lote.Length <= 200, "Código y nombre no deben superar 200 caracteres.");
        Requerir(!LotesDisponibles.Any(x => x.Split(" - ")[0].Equals(codigo, StringComparison.OrdinalIgnoreCase)), "Ese código de lote ya existe.");
        Cambiar(d => d.Lotes.Add(lote));
        return lote;
    }
    private void ValidarEdicionLote(string lote)
    {
        Requerir(!Catalogos.Lotes.Contains(lote, StringComparer.OrdinalIgnoreCase), "Los 19 lotes originales se conservan. Esta opción es para los lotes agregados.");
        Requerir(Datos.Lotes.Contains(lote), "El lote ya no existe. Cierre y vuelva a abrir el selector.");
        Requerir(!Datos.Entradas.Any(x => x.Lote == lote) && !Datos.Producciones.Any(x => x.Lote == lote),
            "Este lote tiene entradas o producciones asociadas y no se puede modificar ni eliminar.");
    }
    public void EliminarLote(string lote)
    {
        ExigirAdmin(); ValidarEdicionLote(lote);
        Cambiar(d => d.Lotes.Remove(lote));
    }
    public string ModificarLote(string anterior, string codigo, string nombre)
    {
        ExigirAdmin(); ValidarEdicionLote(anterior);
        codigo = Texto(codigo, "el código").ToUpperInvariant();
        nombre = Texto(nombre, "el nombre del lote").ToUpperInvariant();
        Requerir(codigo.All(char.IsLetterOrDigit), "El código debe contener solo letras o números.");
        if (int.TryParse(codigo, out int n)) codigo = n.ToString("D2");
        string nuevo = codigo + " - " + nombre;
        Requerir(nuevo.Length <= 200, "Código y nombre no deben superar 200 caracteres.");
        Requerir(!LotesDisponibles.Any(x => x != anterior && x.Split(" - ")[0].Equals(codigo, StringComparison.OrdinalIgnoreCase)), "Ese código de lote ya existe.");
        Cambiar(d => { d.Lotes.Remove(anterior); d.Lotes.Add(nuevo); });
        return nuevo;
    }
    public Entrada RegistrarEntrada(DateTime fecha, string tipo, string lote, string proveedor, decimal libras, string nota, string salida = "", string entradaDestino = "Tostaduría")
    {
        ExigirSesion(); TipoLote(tipo, lote);
        Requerir((string.IsNullOrEmpty(salida) || Catalogos.Salidas.Contains(salida)) && Datos.DestinosEntrada.Contains(entradaDestino), "Seleccione una entrada válida para el café.");
        Requerir(libras > 0 && libras <= 10000000, "Las libras recibidas deben ser mayores que cero.");
        var entrada = new Entrada { Numero = ProximaEntrada, Fecha = fecha.Date, Tipo = tipo, Lote = lote.Trim().ToUpperInvariant(), Proveedor = proveedor.Trim(), Salida = salida, EntradaDestino = entradaDestino, Libras = libras, Nota = nota.Trim(), Autor = Autor };
        Cambiar(d => d.Entradas.Add(entrada));
        return entrada;
    }
    public void EliminarInventario(string lote, string tipo)
    {
        ExigirAdmin();
        Cambiar(d =>
        {
            Requerir(d.Entradas.Any(e => e.Lote == lote && e.Tipo == tipo),
                "El registro seleccionado ya no existe.");
            Requerir(!d.Producciones.Any(p => p.Lote == lote && p.Tipo == tipo),
                "Este lote y tipo de café tienen producción asociada. Elimine primero los empaques y la producción desde sus respectivas ventanas.");
            d.Entradas.RemoveAll(e => e.Lote == lote && e.Tipo == tipo);
        });
    }

    public void EliminarEntrada(int numero)
    {
        ExigirAdmin();
        Cambiar(d =>
        {
            var entrada = d.Entradas.SingleOrDefault(e => e.Numero == numero)
                ?? throw new Exception("La entrada seleccionada ya no existe.");
            decimal recibido = d.Entradas.Where(e => e.Lote == entrada.Lote && e.Tipo == entrada.Tipo).Sum(e => e.Libras);
            decimal utilizado = d.Producciones.Where(p => p.Lote == entrada.Lote && p.Tipo == entrada.Tipo).Sum(p => p.Oro);
            Requerir(recibido - entrada.Libras >= utilizado,
                "No se puede eliminar esta entrada porque dejaría sin respaldo café utilizado en producción. Revise el lote y su inventario.");
            d.Entradas.Remove(entrada);
        });
    }
    public void EliminarTandaGuardada(int numero, int indice)
    {
        ExigirAdmin();
        Cambiar(d =>
        {
            var produccion = d.Producciones.SingleOrDefault(p => p.Numero == numero)
                ?? throw new Exception("La producción ya no existe.");
            Requerir(indice >= 0 && indice < produccion.Tandas.Count, "La tanda ya no está disponible.");
            Requerir(!d.Empaques.Any(e => ConsumosDe(e).Any(c => c.Produccion == numero)),
                "Esta producción tiene empaques asociados. Revise esos registros antes de quitar una tanda.");
            Requerir(!d.Costeos.Any(c => c.Producciones.Any(p => p.Numero == numero)),
                "Esta producción tiene costeos asociados. No se puede quitar una tanda desde aquí.");
            produccion.Tandas.RemoveAt(indice);
            if (produccion.Tandas.Count == 0) d.Producciones.Remove(produccion);
        });
    }

    public void EliminarProduccion(int numero)
    {
        ExigirAdmin();
        Cambiar(d =>
        {
            var produccion = d.Producciones.SingleOrDefault(p => p.Numero == numero)
                ?? throw new Exception("La producción seleccionada ya no existe.");
            Requerir(!d.Empaques.Any(e => ConsumosDe(e).Any(c => c.Produccion == numero)),
                "Esta producción tiene empaques asociados. Elimine primero esos empaques.");
            d.Producciones.Remove(produccion);
        });
    }
    public void EliminarEmpaque(int numero)
    {
        ExigirAdmin();
        Cambiar(d =>
        {
            var empaque = d.Empaques.SingleOrDefault(e => e.Numero == numero)
                ?? throw new Exception("El empaque seleccionado ya no existe.");
            d.Empaques.Remove(empaque);
            Requerir(BolsasFacturables(d).All(x => x.Disponibles >= 0),
                "Este empaque respalda bolsas ya facturadas. No se puede eliminar.");
        });
    }
    public void AgregarTipoBolsa(string nombre)
    {
        ExigirAdmin();
        nombre = Texto(nombre, "el tipo de bolsa");
        Requerir(nombre.Length <= 100, "El tipo de bolsa no debe superar 100 caracteres.");
        Requerir(!Datos.TiposBolsas.Any(x => x.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)),
            "Ese tipo de bolsa ya existe.");
        Cambiar(d => d.TiposBolsas.Add(new TipoBolsa { Nombre = nombre }));
    }
    public void ModificarTipoBolsa(string anterior, string nuevo)
    {
        ExigirAdmin();
        anterior = Texto(anterior, "el tipo de bolsa");
        nuevo = Texto(nuevo, "el nuevo tipo de bolsa");
        Requerir(nuevo.Length <= 100, "El tipo de bolsa no debe superar 100 caracteres.");
        Requerir(Datos.TiposBolsas.Any(x => x.Nombre.Equals(anterior, StringComparison.OrdinalIgnoreCase)),
            "El tipo de bolsa ya no existe.");
        Requerir(!Datos.TiposBolsas.Any(x => !x.Nombre.Equals(anterior, StringComparison.OrdinalIgnoreCase)
            && x.Nombre.Equals(nuevo, StringComparison.OrdinalIgnoreCase)), "Ese tipo de bolsa ya existe.");
        Cambiar(d => d.TiposBolsas.Single(x => x.Nombre.Equals(anterior, StringComparison.OrdinalIgnoreCase)).Nombre = nuevo);
    }
    public void EliminarTipoBolsa(string nombre)
    {
        ExigirAdmin();
        nombre = Texto(nombre, "el tipo de bolsa");
        Cambiar(d =>
        {
            var tipo = d.TiposBolsas.SingleOrDefault(x => x.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception("El tipo de bolsa ya no existe.");
            Requerir(tipo.Existencia == 0, "Registre el uso de las bolsas restantes antes de eliminar este tipo.");
            d.TiposBolsas.Remove(tipo);
        });
    }
    public void AgregarExistenciaBolsas(string nombre, int cantidad)
    {
        ExigirSesion();
        Requerir(cantidad > 0, "La cantidad a ingresar debe ser mayor que cero.");
        Cambiar(d =>
        {
            var tipo = d.TiposBolsas.SingleOrDefault(x => x.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception("Seleccione un tipo de bolsa válido.");
            tipo.Existencia = checked(tipo.Existencia + cantidad);
        });
    }
    public void RegistrarUsoBolsas(string nombre, int cantidad)
    {
        ExigirSesion();
        Requerir(cantidad > 0, "La cantidad usada debe ser mayor que cero.");
        Cambiar(d =>
        {
            var tipo = d.TiposBolsas.SingleOrDefault(x => x.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception("Seleccione un tipo de bolsa válido.");
            Requerir(tipo.Existencia >= cantidad, "No hay suficientes bolsas de ese tipo disponibles.");
            tipo.Existencia -= cantidad;
        });
    }
    public void EliminarPago(int numero)
    {
        ExigirAdmin();
        Cambiar(d =>
        {
            var pago = d.Pagos.SingleOrDefault(p => p.Numero == numero)
                ?? throw new Exception("El pago seleccionado ya no existe.");
            d.Pagos.Remove(pago);
        });
    }
    public void EliminarGasto(int numero)
    {
        ExigirAdmin();
        Cambiar(d =>
        {
            var gasto = d.Gastos.SingleOrDefault(g => g.Numero == numero)
                ?? throw new Exception("El gasto seleccionado ya no existe.");
            d.Gastos.Remove(gasto);
        });
    }
    public void EliminarUsuario(string nombre)
    {
        ExigirAdmin();
        Cambiar(d =>
        {
            var usuario = d.Usuarios.SingleOrDefault(u => u.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception("El usuario seleccionado ya no existe.");
            Requerir(!usuario.Nombre.Equals(Autor, StringComparison.OrdinalIgnoreCase), "No puede eliminar el usuario de la sesión actual.");
            Requerir(!usuario.Administrador || d.Usuarios.Count(u => u.Administrador) > 1,
                "Debe conservar al menos un administrador.");
            d.Usuarios.Remove(usuario);
        });
    }
    public decimal Oro(string lote, string tipo) => Datos.Entradas.Where(e => e.Lote == lote && e.Tipo == tipo).Sum(e => e.Libras) - Datos.Producciones.Where(p => p.Lote == lote && p.Tipo == tipo).Sum(p => p.Oro);
    public static IEnumerable<ConsumoEmpaque> ConsumosDe(Empaque empaque) => empaque.Consumos.Count > 0
        ? empaque.Consumos
        : new[] { new ConsumoEmpaque { Produccion = empaque.Produccion, Libras = empaque.Libras, Bolsas = empaque.Bolsas } };
    public decimal Tostado(int produccion) => Datos.Producciones.First(p => p.Numero == produccion).Tostado
        - Datos.Empaques.SelectMany(ConsumosDe).Where(c => c.Produccion == produccion).Sum(c => c.Libras);
    private IEnumerable<Produccion> OrigenesEmpaque(int produccion) => Datos.Producciones
        .Where(p => produccion == 0 || p.Numero == produccion).OrderBy(p => p.Fecha).ThenBy(p => p.Numero);

    // Regla: el café Stock solo se usa para Molido de 16 onzas.
    // Se reconoce por el nombre (ej. "050006 - CAFÉ MOLIDO DON MONCHO 16 ONZ").
    public static bool UsaStock(string presentacion)
    {
        string p = (presentacion ?? "").ToUpperInvariant();
        return presentacion == "Molido - 16 oz"
            || (p.Contains("MOLIDO") && (p.Contains("16 ONZ") || p.Contains("16 OZ")));
    }
    public decimal DisponibleEmpaque(string presentacion, int produccion = 0, List<DetalleEmpaque>? pendientes = null, string? tipoCafe = null)
    {
        var consumos = pendientes is { Count: > 0 } ? PlanificarEmpaque(produccion, pendientes, tipoCafe) : new List<ConsumoEmpaque>();
        return OrigenesEmpaque(produccion).Where(p => (tipoCafe == null || p.Tipo == tipoCafe) && (p.Tipo != "Stock" || tipoCafe == "Stock" || UsaStock(presentacion)))
            .Sum(p => Math.Max(0, Tostado(p.Numero) - consumos.Where(c => c.Produccion == p.Numero).Sum(c => c.Libras)));
    }
    public List<ConsumoEmpaque> PlanificarEmpaque(int produccion, List<DetalleEmpaque> detalles, string? tipoCafe = null)
    {
        Requerir(produccion >= 0 && (produccion == 0 || Datos.Producciones.Any(p => p.Numero == produccion)), "Seleccione una producción válida o el origen automático.");
        Requerir(detalles.Count > 0, "Agregue al menos una presentación.");
        foreach (var detalle in detalles)
        {
            bool antigua = Presentaciones.TryGetValue(detalle.Presentacion, out decimal pesoAntiguo)
                && pesoAntiguo == detalle.LibrasPorBolsa;
            decimal bolsasPorPresentacion = detalle.OnzasPorBolsa == 0 ? 0
                : detalle.LibrasPorBolsa * 16m / detalle.OnzasPorBolsa;
            bool onzasValidas = detalle.TipoCafe == "Stock"
                ? detalle.OnzasPorBolsa is 16m or 160m
                : detalle.OnzasPorBolsa is 8.9m or 12m or 14m or 16m;
            bool nueva = onzasValidas
                && detalle.LibrasPorBolsa > 0
                && detalle.BolsasPorPresentacion > 0
                && bolsasPorPresentacion == detalle.BolsasPorPresentacion
                && detalle.TipoCafe is "HG" or "Stock";
            Requerir(!string.IsNullOrWhiteSpace(detalle.Presentacion) && detalle.Presentacion.Length <= 100
                && detalle.Bolsas > 0 && (antigua || nueva),
                "Revise la presentación, las onzas por bolsa y la cantidad de bolsas.");
        }
        if (tipoCafe is not null)
            Requerir(detalles.All(d => d.TipoCafe == tipoCafe), "El tipo de café del empaque no coincide con la selección.");
        Requerir(tipoCafe == null || tipoCafe is "HG" or "Stock", "Seleccione un tipo de café válido.");
        var origenes = OrigenesEmpaque(produccion).Where(p => tipoCafe == null || p.Tipo == tipoCafe).ToList();
        // SQL Server guarda los consumos con seis decimales. Usa esa precisión
        // al repartir Stock para omitir remanentes que se guardarían como cero.
        var saldos = origenes.ToDictionary(p => p.Numero, p =>
        {
            decimal saldo = Math.Max(0, Tostado(p.Numero));
            return p.Tipo == "Stock" ? decimal.Round(saldo, 6, MidpointRounding.AwayFromZero) : saldo;
        });
        var consumos = new List<ConsumoEmpaque>();
        // Reserve restricted presentations first; Stock is only allowed for Molido 16 oz.
        foreach (var detalle in detalles.OrderBy(d => UsaStock(d.Presentacion)).ThenByDescending(d => d.LibrasPorBolsa))
        {
            int faltan = detalle.Bolsas;
            bool permiteStock = detalle.TipoCafe == "Stock" || UsaStock(detalle.Presentacion);
            var compatibles = origenes.Where(p => p.Tipo != "Stock" || permiteStock)
                .OrderBy(p => permiteStock && p.Tipo == "Stock" ? 0 : 1)
                .ThenBy(p => p.Fecha).ThenBy(p => p.Numero).ToList();
            decimal disponibleCompatible = compatibles.Sum(p => saldos[p.Numero]);
            // Stock se reserva como un solo saldo: una bolsa puede completarse con remanentes de varias tandas.
            if (permiteStock)
                ConsumirStockAgrupado(compatibles.Where(p => p.Tipo == "Stock").ToList(), detalle.LibrasPorBolsa, ref faltan, saldos, consumos);
            foreach (var origen in compatibles.Where(p => p.Tipo != "Stock"))
            {
                int bolsas = (int)Math.Min(faltan, decimal.Floor(saldos[origen.Numero] / detalle.LibrasPorBolsa));
                if (bolsas == 0) continue;
                decimal libras = bolsas * detalle.LibrasPorBolsa;
                consumos.Add(new ConsumoEmpaque { Produccion = origen.Numero, Libras = libras, Bolsas = bolsas });
                saldos[origen.Numero] -= libras; faltan -= bolsas;
                if (faltan == 0) break;
            }
            if (faltan > 0)
            {
                decimal necesario = detalle.Bolsas * detalle.LibrasPorBolsa;
                string mensaje = $"No se puede completar el empaque de {detalle.Presentacion}.\n\n" +
                    $"Bolsas solicitadas: {detalle.Bolsas}\n" +
                    $"Café necesario: {Estilo.Lb(necesario)}\n" +
                    $"Café disponible para esta presentación: {Estilo.Lb(disponibleCompatible)}\n" +
                    $"Bolsas completas posibles: {detalle.Bolsas - faltan}\n";
                if (disponibleCompatible < necesario)
                    mensaje += $"Café faltante: {Estilo.Lb(necesario - disponibleCompatible)}\n";
                else
                    mensaje += "El café disponible está repartido entre producciones y los remanentes no alcanzan para completar cada bolsa por separado.\n";
                if (consumos.Count > 0)
                    mensaje += "La disponibilidad considera las otras presentaciones de este empaque.\n";
                if (!permiteStock && origenes.Any(p => p.Tipo == "Stock" && saldos[p.Numero] > 0))
                    mensaje += "El café Stock disponible solo puede utilizarse en Molido de 16 onzas.\n";
                mensaje += "Reduzca las bolsas o revise el origen seleccionado.";
                throw new Exception(mensaje);
            }
        }
        return consumos.GroupBy(c => c.Produccion).Select(g => new ConsumoEmpaque
        { Produccion = g.Key, Libras = g.Sum(c => c.Libras), Bolsas = g.Sum(c => c.Bolsas) }).ToList();
    }
    private static void ConsumirStockAgrupado(List<Produccion> origenes, decimal librasPorBolsa, ref int faltan,
        Dictionary<int, decimal> saldos, List<ConsumoEmpaque> consumos)
    {
        if (faltan <= 0 || origenes.Count == 0) return;
        decimal disponible = origenes.Sum(p => saldos[p.Numero]);
        int bolsas = (int)Math.Min(faltan, decimal.Floor(disponible / librasPorBolsa));
        decimal porConsumir = bolsas * librasPorBolsa;
        decimal restoBolsa = 0;
        foreach (var origen in origenes)
        {
            if (porConsumir <= 0) break;
            decimal libras = Math.Min(porConsumir, saldos[origen.Numero]);
            if (libras <= 0) continue;
            decimal porAsignar = libras;
            int bolsasTerminadasAqui = 0;
            if (restoBolsa > 0)
            {
                decimal completar = Math.Min(porAsignar, librasPorBolsa - restoBolsa);
                restoBolsa += completar; porAsignar -= completar;
                if (restoBolsa >= librasPorBolsa) { bolsasTerminadasAqui++; restoBolsa = 0; }
            }
            int completas = (int)decimal.Floor(porAsignar / librasPorBolsa);
            bolsasTerminadasAqui += completas;
            porAsignar -= completas * librasPorBolsa;
            if (porAsignar > 0) restoBolsa += porAsignar;
            saldos[origen.Numero] -= libras;
            porConsumir -= libras;
            consumos.Add(new ConsumoEmpaque { Produccion = origen.Numero, Libras = libras, Bolsas = bolsasTerminadasAqui });
        }
        faltan -= bolsas;
    }
    public Produccion RegistrarProduccion(DateTime fecha, string tipo, string lote, string destino, List<Tanda> tandas, string nota)
    {
        ExigirSesion(); TipoLote(tipo, lote); lote = lote.Trim().ToUpperInvariant();
        Requerir(tandas.Count > 0, "Agregue al menos un bach.");
        Requerir(Datos.Producciones.Where(x => x.Fecha.Date == fecha.Date).Sum(x => x.Tandas.Count) + tandas.Count <= 40, "Solo se permiten 40 bach por día.");
        foreach (var t in tandas)
        {
            Requerir(t.Oro > 0 && t.Tostado > 0 && t.Tostado <= t.Oro, "El peso tostado debe ser mayor que cero y no superar el peso oro.");
            Requerir(t.Minutos > 0 && t.TemperaturaInicial >= 0 && t.TemperaturaFinal >= 0, "Revise el tiempo y las temperaturas.");
        }
        Requerir(tandas.Sum(t => t.Oro) <= Oro(lote, tipo), "No hay suficiente café oro para estas tandas.");
        var p = new Produccion { Numero = ProximaProduccion, Fecha = fecha.Date, Tipo = tipo, Lote = lote, Destino = Texto(destino, "el destino"), Tandas = tandas.ToList(), Nota = nota.Trim(), Autor = Autor };
        Cambiar(d => d.Producciones.Add(p)); return p;
    }
    public int? TiempoTostadoReporte(DateTime desde, DateTime hasta)
    {
        return Datos.TiemposTostadoReportes.FirstOrDefault(x => x.Desde.Date == desde.Date && x.Hasta.Date == hasta.Date)?.Minutos;
    }
    public int? EmpleadosReporte(DateTime desde, DateTime hasta)
    {
        return Datos.TiemposTostadoReportes.FirstOrDefault(x => x.Desde.Date == desde.Date && x.Hasta.Date == hasta.Date)?.Empleados;
    }
    public string? NombresEmpleadosReporte(DateTime desde, DateTime hasta)
    {
        return Datos.TiemposTostadoReportes.FirstOrDefault(x => x.Desde.Date == desde.Date && x.Hasta.Date == hasta.Date)?.NombresEmpleados;
    }
    public void GuardarTiempoTostadoReporte(DateTime desde, DateTime hasta, int? minutos)
    {
        ExigirSesion();
        Requerir(desde.Date <= hasta.Date, "La fecha inicial no puede superar la final.");
        Requerir(minutos is null or > 0, "El tiempo debe ser mayor que cero.");
        Cambiar(d =>
        {
            var existente = d.TiemposTostadoReportes.SingleOrDefault(x => x.Desde.Date == desde.Date && x.Hasta.Date == hasta.Date);
            if (existente == null) d.TiemposTostadoReportes.Add(new TiempoTostadoReporte { Desde = desde.Date, Hasta = hasta.Date, Minutos = minutos });
            else existente.Minutos = minutos;
        });
    }
    public void GuardarEmpleadosReporte(DateTime desde, DateTime hasta, int empleados, string? nombres = null)
    {
        ExigirSesion();
        Requerir(desde.Date <= hasta.Date, "La fecha inicial no puede superar la final.");
        Requerir(empleados > 0, "La cantidad de empleados debe ser mayor que cero.");
        Requerir(nombres == null || nombres.Length <= 500, "La lista de empleados no puede superar 500 caracteres.");
        Cambiar(d =>
        {
            var existente = d.TiemposTostadoReportes.SingleOrDefault(x => x.Desde.Date == desde.Date && x.Hasta.Date == hasta.Date);
            if (existente == null)
            {
                existente = new TiempoTostadoReporte { Desde = desde.Date, Hasta = hasta.Date };
                d.TiemposTostadoReportes.Add(existente);
            }
            existente.Empleados = empleados;
            existente.NombresEmpleados = nombres;
        });
    }
    public static readonly Dictionary<string, decimal> Presentaciones = new()
    {
        ["Molido - 12 oz"] = .75m,
        ["Molido - 16 oz"] = 1m,
        ["Molido - 48 oz"] = 3m,
        ["Grano - 12 oz"] = .75m,
        ["Grano - 16 oz"] = 1m,
        ["Grano - 48 oz"] = 3m
    };
    public Empaque RegistrarEmpaque(DateTime fecha, int produccion, List<DetalleEmpaque> detalles, string nota, string? tipoCafe = null, int? tiempoEmpacadoMinutos = null)
    {
        ExigirSesion();
        Requerir(tiempoEmpacadoMinutos is null or >= 0, "El tiempo de empacado debe ser válido.");
        var consumos = PlanificarEmpaque(produccion, detalles, tipoCafe);
        var e = new Empaque
        {
            Numero = ProximoEmpaque,
            Produccion = consumos.Count == 1 ? consumos[0].Produccion : 0,
            Consumos = consumos,
            Fecha = fecha.Date,
            TiempoEmpacadoMinutos = tiempoEmpacadoMinutos,
            Detalles = detalles.Select(d => new DetalleEmpaque
            {
                Presentacion = d.Presentacion,
                LibrasPorBolsa = d.LibrasPorBolsa,
                OnzasPorBolsa = d.OnzasPorBolsa,
                BolsasPorPresentacion = d.BolsasPorPresentacion,
                TipoCafe = d.TipoCafe,
                Bolsas = d.Bolsas
            }).ToList(),
            Nota = nota.Trim(),
            Autor = Autor
        };
        Cambiar(d => d.Empaques.Add(e)); return e;
    }
    public List<Saldo> Inventario() => Datos.Entradas.Select(e => (e.Lote, e.Tipo)).Distinct().OrderBy(x => x.Lote).ThenBy(x => x.Tipo).Select(x =>
    {
        var prods = Datos.Producciones.Where(p => p.Lote == x.Lote && p.Tipo == x.Tipo).ToList();
        var ids = prods.Select(p => p.Numero).ToHashSet();
        var empaques = Datos.Empaques.SelectMany(ConsumosDe).Where(c => ids.Contains(c.Produccion)).ToList();
        return new Saldo(x.Lote, x.Tipo, Datos.Entradas.Where(e => e.Lote == x.Lote && e.Tipo == x.Tipo).Sum(e => e.Libras),
            Oro(x.Lote, x.Tipo), prods.Sum(p => p.Tostado) - empaques.Sum(e => e.Libras), empaques.Sum(e => e.Libras), empaques.Sum(e => e.Bolsas));
    }).ToList();
    public Pago RegistrarPago(string trabajador, DateTime inicio, int dias, decimal tarifa, bool pagado, string nota, DateTime? finPeriodo = null)
    {
        ExigirAdmin(); trabajador = Texto(trabajador, "el trabajador"); inicio = inicio.Date; var fin = finPeriodo?.Date ?? inicio.AddDays(14);
        Requerir(fin >= inicio, "El fin del período no puede ser anterior al inicio.");
        Requerir(dias <= (fin - inicio).Days + 1, "Los días trabajados no pueden superar los días del período seleccionado.");
        Requerir(dias is > 0 and <= 15 && tarifa > 0, "Ingrese de 1 a 15 días y un pago diario mayor que cero.");
        Requerir(!Datos.Pagos.Any(p => p.Trabajador.Equals(trabajador, StringComparison.OrdinalIgnoreCase) && p.Inicio <= fin && p.Fin >= inicio), "Este trabajador ya tiene un período registrado que coincide con esas fechas.");
        var p = new Pago { Numero = SiguienteRegistro("Pagos", Datos.Pagos.Select(x => x.Numero)), Trabajador = trabajador, Inicio = inicio, Fin = fin, Dias = dias, Tarifa = tarifa, Pagado = pagado, FechaPago = pagado ? DateTime.Today : null, Nota = nota.Trim(), Autor = Autor };
        Cambiar(d => d.Pagos.Add(p)); return p;
    }
    public void MarcarPagado(int numero)
    {
        ExigirAdmin(); Cambiar(d => { var p = d.Pagos.Single(p => p.Numero == numero); Requerir(!p.Pagado, "Ese pago ya está pagado."); p.Pagado = true; p.FechaPago = DateTime.Today; });
    }
    public Gasto RegistrarGasto(DateTime fecha, string categoria, string descripcion, string proveedor, string comprobante, decimal monto)
    {
        ExigirAdmin(); Requerir(monto > 0, "El monto debe ser mayor que cero.");
        descripcion = Texto(descripcion, "una descripción"); categoria = Texto(categoria, "una categoría");
        if (!string.IsNullOrWhiteSpace(comprobante)) Requerir(!Datos.Gastos.Any(g => g.Comprobante.Equals(comprobante.Trim(), StringComparison.OrdinalIgnoreCase) && g.Proveedor.Equals(proveedor.Trim(), StringComparison.OrdinalIgnoreCase)), "Ese comprobante ya está registrado para el proveedor.");
        var g = new Gasto { Numero = SiguienteRegistro("Gastos", Datos.Gastos.Select(x => x.Numero)), Fecha = fecha.Date, Categoria = categoria, Descripcion = descripcion, Proveedor = proveedor.Trim(), Comprobante = comprobante.Trim(), Monto = monto, Autor = Autor };
        Cambiar(d => d.Gastos.Add(g)); return g;
    }
}

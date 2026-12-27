using System.Security.Cryptography;
using System.Text.Json;

namespace Tostaduria;

public sealed partial class Repositorio
{
    public void CambiarClave(string nombre, string clave)
    {
        ExigirAdmin();
        Requerir(clave.Length >= 8, "La contraseña debe tener al menos 8 caracteres.");
        byte[] sal = RandomNumberGenerator.GetBytes(16);
        string hash = Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(clave, sal, 150000, HashAlgorithmName.SHA256, 32));
        Cambiar(d => {
            var usuario = d.Usuarios.SingleOrDefault(u => u.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception("Seleccione un usuario registrado.");
            usuario.Sal = Convert.ToBase64String(sal); usuario.Clave = hash;
        });
    }

    private static Estado LeerRespaldo(string archivo)
    {
        using var documento = JsonDocument.Parse(File.ReadAllText(archivo));
        foreach (string campo in new[] { "Version", "Usuarios", "Entradas", "Producciones", "Empaques", "Pagos", "Gastos" })
            Requerir(documento.RootElement.TryGetProperty(campo, out _), "El archivo no es un respaldo completo del sistema.");
        var d = Leer(archivo);
        Requerir(d.Usuarios.Count > 0 && d.Usuarios.Any(u => u.Administrador), "El respaldo debe contener al menos un administrador.");
        Requerir(d.Usuarios.Select(u => u.Nombre.ToUpperInvariant()).Distinct().Count() == d.Usuarios.Count, "El respaldo tiene usuarios repetidos.");
        foreach (var u in d.Usuarios) {
            Texto(u.Nombre, "el nombre de usuario");
            Requerir(Convert.FromBase64String(u.Sal).Length == 16 && Convert.FromBase64String(u.Clave).Length == 32, "Las credenciales del respaldo no son válidas.");
        }
        void Numeros(IEnumerable<int> numeros) { var ids = numeros.ToList(); Requerir(ids.All(n => n > 0) && ids.Distinct().Count() == ids.Count, "El respaldo tiene números de registro inválidos o repetidos."); }
        Numeros(d.Entradas.Select(x => x.Numero)); Numeros(d.Producciones.Select(x => x.Numero));
        Numeros(d.Empaques.Select(x => x.Numero)); Numeros(d.Pagos.Select(x => x.Numero)); Numeros(d.Gastos.Select(x => x.Numero));
        foreach (var e in d.Entradas) { TipoLote(e.Tipo, e.Lote); Requerir(e.Libras > 0, "El respaldo tiene una entrada inválida."); }
        foreach (var p in d.Producciones) {
            TipoLote(p.Tipo, p.Lote);
            Requerir(p.Tandas is { Count: > 0 } && p.Tandas.All(t => t.Oro > 0 && t.Tostado > 0 && t.Tostado <= t.Oro && t.Minutos > 0 && t.TemperaturaInicial >= 0 && t.TemperaturaFinal >= 0), "El respaldo tiene tandas inválidas.");
        }
        foreach (var e in d.Empaques) {
            Requerir(e.Detalles is { Count: > 0 } && e.Consumos != null, "El respaldo tiene un empaque incompleto.");
            foreach(var detalle in e.Detalles!)
            {
                bool antigua = Presentaciones.TryGetValue(detalle.Presentacion, out decimal peso)
                    && peso == detalle.LibrasPorBolsa;
                decimal unidadesPorPresentacion = detalle.OnzasPorBolsa == 0 ? 0
                    : detalle.LibrasPorBolsa * 16m / detalle.OnzasPorBolsa;
                bool nueva = (detalle.OnzasPorBolsa is 8.9m or 12m or 14m or 16m
                        || detalle.TipoCafe == "Stock" && detalle.OnzasPorBolsa == 160m)
                    && detalle.LibrasPorBolsa > 0
                    && unidadesPorPresentacion >= 1
                    && unidadesPorPresentacion == decimal.Truncate(unidadesPorPresentacion)
                    && unidadesPorPresentacion == detalle.BolsasPorPresentacion
                    && detalle.TipoCafe is "HG" or "Stock";
                Requerir(detalle.Bolsas > 0 && (antigua || nueva), "El respaldo tiene presentaciones inválidas.");
            }
            var consumos = ConsumosDe(e).ToList();
            Requerir(consumos.All(c => c.Libras > 0 && c.Bolsas > 0 && d.Producciones.Any(p => p.Numero == c.Produccion)) && consumos.Sum(c => c.Libras) == e.Libras && consumos.Sum(c => c.Bolsas) == e.Bolsas, "Los consumos de empaque no coinciden con el respaldo.");
        }
        foreach (var grupo in d.Entradas.Select(e => (e.Tipo, e.Lote)).Concat(d.Producciones.Select(p => (p.Tipo, p.Lote))).Distinct())
            Requerir(d.Entradas.Where(e => e.Tipo == grupo.Tipo && e.Lote == grupo.Lote).Sum(e => e.Libras) >= d.Producciones.Where(p => p.Tipo == grupo.Tipo && p.Lote == grupo.Lote).Sum(p => p.Oro), "El respaldo dejaría café oro negativo.");
        foreach(var p in d.Producciones)
            Requerir(p.Tostado >= d.Empaques.SelectMany(ConsumosDe).Where(c => c.Produccion == p.Numero).Sum(c => c.Libras), "El respaldo dejaría café tostado negativo.");
        Requerir(d.Pagos.All(p => p.Dias > 0 && p.Dias <= 15 && p.Tarifa > 0 && p.Fin >= p.Inicio && p.Dias <= (p.Fin.Date - p.Inicio.Date).Days + 1) && d.Gastos.All(g => g.Monto > 0), "El respaldo tiene pagos o gastos inválidos.");
        d.UltimosNumeros ??= new(); ActualizarNumeros(d);
        return d;
    }

    public string ResumenRespaldo(string archivo)
    {
        ExigirAdmin(); var d = LeerRespaldo(archivo);
        return $"Usuarios: {d.Usuarios.Count}\nEntradas: {d.Entradas.Count}\nProducciones: {d.Producciones.Count}\nEmpaques: {d.Empaques.Count}\nPagos: {d.Pagos.Count}\nGastos: {d.Gastos.Count}";
    }

    public void RestaurarRespaldo(string archivo, string copiaSeguridad)
    {
        ExigirAdmin();
        Requerir(!Path.GetFullPath(archivo).Equals(Path.GetFullPath(copiaSeguridad), StringComparison.OrdinalIgnoreCase), "La copia de seguridad debe usar otro archivo.");
        Requerir(!File.Exists(copiaSeguridad), "La copia de seguridad ya existe. Elija otro nombre.");
        var restaurado = LeerRespaldo(archivo);
        Respaldar(copiaSeguridad); // Debe completarse antes de reemplazar los datos.
        Cambiar(d => {
            d.Version = restaurado.Version; d.Usuarios = restaurado.Usuarios;
            d.Entradas = restaurado.Entradas; d.Producciones = restaurado.Producciones;
            d.Empaques = restaurado.Empaques; d.Pagos = restaurado.Pagos; d.Gastos = restaurado.Gastos;
            d.UltimosNumeros = restaurado.UltimosNumeros;
        });
    }
}

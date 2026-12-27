namespace Tostaduria;

public sealed partial class Repositorio
{
    internal string[] DestinosEntradaDisponibles => Datos.DestinosEntrada.OrderBy(x => x).ToArray();

    internal string GuardarDestinoEntrada(string? anterior, string nombre)
    {
        ExigirAdmin();
        nombre = Texto(nombre, "el nombre de la entrada");
        Requerir(nombre.Length <= 30, "El nombre admite hasta 30 caracteres.");
        Requerir(anterior == null || Datos.DestinosEntrada.Contains(anterior), "La entrada seleccionada ya cambió.");
        Requerir(!Datos.DestinosEntrada.Any(x => x != anterior && x.Equals(nombre, StringComparison.OrdinalIgnoreCase)),
            "Esa entrada ya existe.");
        Cambiar(d =>
        {
            if (anterior != null) d.DestinosEntrada.Remove(anterior);
            d.DestinosEntrada.Add(nombre);
        });
        return nombre;
    }

    internal void EliminarDestinoEntrada(string nombre)
    {
        ExigirAdmin();
        Requerir(Datos.DestinosEntrada.Contains(nombre), "La entrada seleccionada ya cambió.");
        Cambiar(d => d.DestinosEntrada.Remove(nombre));
    }
}

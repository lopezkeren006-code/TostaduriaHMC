namespace Tostaduria;
public sealed partial class Repositorio
{
    public string[] ProveedoresDisponibles => Datos.Proveedores.OrderBy(x => x).ToArray();
    public string GuardarProveedor(string? anterior, string nombre)
    {
        ExigirAdmin();
        nombre = Texto(nombre, "el nombre del proveedor");
        Requerir(nombre.Length <= 200, "El nombre admite hasta 200 caracteres.");
        Requerir(!Datos.Proveedores.Any(x => x != anterior && x.Equals(nombre, StringComparison.OrdinalIgnoreCase)), "Ese proveedor ya existe.");
        if (anterior != null) Requerir(Datos.Proveedores.Contains(anterior), "El proveedor ya cambió. Abra nuevamente la lista.");
        Cambiar(d => { if (anterior != null) d.Proveedores.Remove(anterior); d.Proveedores.Add(nombre); });
        return nombre;
    }
}

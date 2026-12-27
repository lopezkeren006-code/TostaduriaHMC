using System.Data;
using Microsoft.Data.SqlClient;

namespace Tostaduria;

internal sealed class CatalogoTrabajadores
{
    private readonly Repositorio repo;
    internal CatalogoTrabajadores(Repositorio repositorio) { repo = repositorio; }

    internal static string ValidarNombre(string nombre)
    {
        nombre = nombre.Trim();
        if (nombre.Length == 0 || nombre.Length > 200)
            throw new ArgumentException("Ingrese un nombre de 1 a 200 caracteres.");
        return nombre;
    }

    private SqlConnection Abrir()
    {
        if (!repo.UsaSqlServer)
            throw new InvalidOperationException("El catálogo de trabajadores requiere SQL Server. En modo local puede continuar escribiendo el nombre manualmente.");
        var conexion = new SqlConnection(ConfiguracionDatos.Cargar().CadenaConexion());
        try
        {
            conexion.Open();
            using var comprobar = new SqlCommand("SELECT OBJECT_ID(N'dbo.Trabajadores', N'U')", conexion);
            if (comprobar.ExecuteScalar() is null or DBNull)
                throw new InvalidOperationException("Falta crear el catálogo de trabajadores. Ejecute BaseDatos/03-Crear-Trabajadores.sql en SSMS y vuelva a abrir la lista.");
            return conexion;
        }
        catch { conexion.Dispose(); throw; }
    }

    private void ExigirAdministrador()
    {
        if (!repo.EsAdministrador)
            throw new InvalidOperationException("Solo un administrador puede administrar trabajadores.");
    }

    internal DataTable Listar()
    {
        using var conexion = Abrir();
        using var consulta = new SqlDataAdapter("SELECT Id, Nombre FROM dbo.Trabajadores WHERE Activo = 1 ORDER BY Nombre", conexion);
        var tabla = new DataTable();
        consulta.Fill(tabla);
        return tabla;
    }

    internal void Guardar(int? id, string nombre)
    {
        ExigirAdministrador();
        nombre = ValidarNombre(nombre);
        using var conexion = Abrir();
        using var transaccion = conexion.BeginTransaction(IsolationLevel.Serializable);
        using var duplicado = new SqlCommand("SELECT COUNT(*) FROM dbo.Trabajadores WITH (UPDLOCK, HOLDLOCK) WHERE Nombre = @nombre AND (@id IS NULL OR Id <> @id)", conexion, transaccion);
        duplicado.Parameters.Add("@nombre", SqlDbType.NVarChar, 200).Value = nombre;
        duplicado.Parameters.Add("@id", SqlDbType.Int).Value = (object?)id ?? DBNull.Value;
        if (Convert.ToInt32(duplicado.ExecuteScalar()) != 0)
            throw new InvalidOperationException("Ese trabajador ya existe, incluso si está inactivo. No se permiten nombres duplicados.");

        if (id.HasValue)
        {
            using var actual = new SqlCommand("SELECT Nombre FROM dbo.Trabajadores WITH (UPDLOCK, HOLDLOCK) WHERE Id = @id AND Activo = 1", conexion, transaccion);
            actual.Parameters.Add("@id", SqlDbType.Int).Value = id.Value;
            string anterior = actual.ExecuteScalar() as string
                ?? throw new InvalidOperationException("El trabajador ya no está activo. Cierre y vuelva a abrir la lista.");
            if (!string.Equals(anterior, nombre, StringComparison.Ordinal))
            {
                using var pagos = new SqlCommand("SELECT COUNT(*) FROM dbo.Pagos WITH (UPDLOCK, HOLDLOCK) WHERE LTRIM(RTRIM(Trabajador)) = @anterior OR LTRIM(RTRIM(Trabajador)) = @nombre", conexion, transaccion);
                pagos.Parameters.Add("@anterior", SqlDbType.NVarChar, 200).Value = anterior;
                pagos.Parameters.Add("@nombre", SqlDbType.NVarChar, 200).Value = nombre;
                if (Convert.ToInt32(pagos.ExecuteScalar()) > 0)
                    throw new InvalidOperationException("No se puede cambiar un nombre vinculado a pagos. Se conserva para proteger el historial y la validación de períodos.");
            }
        }

        using var guardar = new SqlCommand(id.HasValue
            ? "UPDATE dbo.Trabajadores SET Nombre = @nombre WHERE Id = @id AND Activo = 1"
            : "INSERT dbo.Trabajadores (Nombre, Activo) VALUES (@nombre, 1)", conexion, transaccion);
        guardar.Parameters.Add("@nombre", SqlDbType.NVarChar, 200).Value = nombre;
        if (id.HasValue) guardar.Parameters.Add("@id", SqlDbType.Int).Value = id.Value;
        if (guardar.ExecuteNonQuery() != 1)
            throw new InvalidOperationException("El trabajador cambió. Cierre y vuelva a abrir la lista.");
        transaccion.Commit();
    }

    internal void Desactivar(int id)
    {
        ExigirAdministrador();
        using var conexion = Abrir();
        using var comando = new SqlCommand("UPDATE dbo.Trabajadores SET Activo = 0 WHERE Id = @id AND Activo = 1", conexion);
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;
        if (comando.ExecuteNonQuery() != 1)
            throw new InvalidOperationException("El trabajador ya no está activo. Cierre y vuelva a abrir la lista.");
    }
}

namespace Tostaduria;
internal sealed class ConflictoDatosException : Exception { }
public sealed partial class Repositorio
{
    public bool ActualizarDesdeServidor()
    {
        if (almacenSql == null) return false;
        try
        {
            if (almacenSql.ConsultarRevision() == almacenSql.RevisionCargada) return false;
            var recientes = almacenSql.Cargar();
            ActualizarNumeros(recientes);
            Datos = recientes;
            return true;
        }
        catch (Microsoft.Data.SqlClient.SqlException)
        {
            throw new Exception("No se pudo actualizar desde SQL Server. Revise la conexión. Los datos mostrados pueden estar desactualizados; su captura no se ha descartado.");
        }
    }
    private void PrepararOperacion()
    {
        if (ActualizarDesdeServidor())
            throw new Exception("Otro equipo guardó cambios. Se cargaron los datos recientes y su captura se conserva. Revise los registros y existencias antes de volver a guardar o confirmar la operación.");
    }
}

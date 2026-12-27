using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace Tostaduria;

/// <summary>Editar configuracion.json en la carpeta del proyecto antes de F5.</summary>
public sealed class ConfiguracionDatos
{
    public bool UsarSqlServer { get; set; }
    public string Servidor { get; set; } = @"PRINCIPAL\SQLEXPRESS";
    public string BaseDatos { get; set; } = "TostaduriaMontecristo";
    public bool AutenticacionWindows { get; set; } = true;
    public string UsuarioSql { get; set; } = "";
    public string ClaveSql { get; set; } = "";
    public static ConfiguracionDatos Cargar()
    {
        string ruta=Path.Combine(AppContext.BaseDirectory,"configuracion.json");
        if(!File.Exists(ruta)) throw new FileNotFoundException("Falta configuracion.json. Compile el proyecto completo en Visual Studio.",ruta);
        return JsonSerializer.Deserialize<ConfiguracionDatos>(File.ReadAllText(ruta))
            ?? throw new Exception("configuracion.json está vacío.");
    }
    public string CadenaConexion()
    {
        if(string.IsNullOrWhiteSpace(Servidor) || string.IsNullOrWhiteSpace(BaseDatos))
            throw new Exception("Indique Servidor y BaseDatos en configuracion.json.");
        var cadena=new SqlConnectionStringBuilder
        {
            DataSource=Servidor,InitialCatalog=BaseDatos,IntegratedSecurity=AutenticacionWindows,
            TrustServerCertificate=true,ConnectTimeout=8,ApplicationName="Tostaduria Hacienda Montecristo"
        };
        if (!AutenticacionWindows)
        {
            if (string.IsNullOrWhiteSpace(UsuarioSql) || string.IsNullOrEmpty(ClaveSql))
                throw new Exception("Indique UsuarioSql y ClaveSql en configuracion.json para usar autenticación de SQL Server.");
            cadena.UserID = UsuarioSql;
            cadena.Password = ClaveSql;
        }
        cadena["Encrypt"]=true;
        return cadena.ConnectionString;
    }
}

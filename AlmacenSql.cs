using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Tostaduria;

/// <summary>Persiste los módulos en tablas relacionadas, dentro de una transacción.
/// La revisión evita sobrescribir datos guardados por otra instancia del programa.</summary>
public sealed partial class AlmacenSql
{
    private readonly string cadena;
    private long revision;
    public AlmacenSql(string cadenaConexion) { cadena = cadenaConexion; }
    public long RevisionCargada => revision;
    public long ConsultarRevision()
    {
        using var c = Abrir();
        using var cmd = new SqlCommand("SELECT Revision FROM dbo.ControlSistema WHERE Id=1", c) { CommandTimeout = 8 };
        return Convert.ToInt64(cmd.ExecuteScalar() ?? throw new Exception("No existe el control de la base de datos."));
    }
    private SqlConnection Abrir()
    {
        var c = new SqlConnection(cadena);
        try { c.Open(); } catch { c.Dispose(); throw; }
        return c;
    }
    private static SqlCommand Comando(SqlConnection c, SqlTransaction t, string sql, params object?[] valores)
    {
        var cmd = new SqlCommand(sql, c, t) { CommandTimeout = 30 };
        for (int i=0;i<valores.Length;i++)
        {
            var valor=valores[i];
            var param=cmd.Parameters.AddWithValue("@p"+i, valor ?? DBNull.Value);
            if (valor is decimal) { param.SqlDbType=SqlDbType.Decimal;param.Precision=18;param.Scale=6; }
            if (valor is DateTime) param.SqlDbType=SqlDbType.Date;
            if (valor is string) { param.SqlDbType=SqlDbType.NVarChar;param.Size=-1; }
        }
        return cmd;
    }
    private static void Ejecutar(SqlConnection c, SqlTransaction t, string sql, params object?[] valores)
    { using var cmd=Comando(c,t,sql,valores);cmd.ExecuteNonQuery(); }
    private static List<T> Leer<T>(SqlConnection c, SqlTransaction t, string sql, Func<SqlDataReader,T> crear)
    {
        using var cmd=Comando(c,t,sql);using var r=cmd.ExecuteReader();var lista=new List<T>();
        while(r.Read()) lista.Add(crear(r));return lista;
    }
    public Estado Cargar()
    {
        using var c=Abrir();using var t=c.BeginTransaction(IsolationLevel.Serializable);
        var estado=new Estado();
        long revisionLeida;
        using(var cmd=Comando(c,t,"SELECT VersionEsquema,Revision,UltimoEntradas,UltimoProducciones,UltimoEmpaques,UltimoPagos,UltimoGastos FROM dbo.ControlSistema WITH (HOLDLOCK) WHERE Id=1"))
        using(var r=cmd.ExecuteReader())
        {
            if(!r.Read() || r.GetInt32(0)!=1) throw new Exception("Ejecute el script de BaseDatos para crear el esquema correspondiente.");
            revisionLeida=r.GetInt64(1);
            string[] claves={"Entradas","Producciones","Empaques","Pagos","Gastos"};
            for(int i=0;i<claves.Length;i++) estado.UltimosNumeros[claves[i]]=r.GetInt32(i+2);
        }
        // Un lote puede aportar libras a una bolsa que se completa con otro lote.
        Ejecutar(c, t, """
            IF EXISTS (
                SELECT 1 FROM sys.check_constraints
                WHERE parent_object_id = OBJECT_ID(N'dbo.ConsumosEmpaque')
                  AND name = N'CK_Consumos_Cantidades'
                  AND REPLACE(definition, N' ', N'') = N'([Libras]>(0)AND[Bolsas]>(0))'
            )
            BEGIN
                ALTER TABLE dbo.ConsumosEmpaque DROP CONSTRAINT CK_Consumos_Cantidades;
                ALTER TABLE dbo.ConsumosEmpaque WITH CHECK ADD CONSTRAINT CK_Consumos_Cantidades
                    CHECK (Libras > 0 AND Bolsas >= 0);
            END;
            """);
        Ejecutar(c,t,"IF OBJECT_ID(N'dbo.Proveedores', N'U') IS NULL BEGIN CREATE TABLE dbo.Proveedores (Nombre nvarchar(200) NOT NULL PRIMARY KEY); INSERT dbo.Proveedores VALUES(N'Hacienda Montecristo'),(N'BECAMO'); END");
        Ejecutar(c,t,"IF OBJECT_ID(N'dbo.TiemposTostadoReportes',N'U') IS NULL CREATE TABLE dbo.TiemposTostadoReportes(Desde date NOT NULL,Hasta date NOT NULL,Minutos int NULL,Empleados int NULL,CONSTRAINT PK_TiemposTostadoReportes PRIMARY KEY(Desde,Hasta)); IF COL_LENGTH(N'dbo.TiemposTostadoReportes',N'Empleados') IS NULL ALTER TABLE dbo.TiemposTostadoReportes ADD Empleados int NULL; IF EXISTS(SELECT 1 FROM sys.check_constraints WHERE name=N'CK_TiemposTostadoReportes_Minutos' AND parent_object_id=OBJECT_ID(N'dbo.TiemposTostadoReportes')) ALTER TABLE dbo.TiemposTostadoReportes DROP CONSTRAINT CK_TiemposTostadoReportes_Minutos; IF EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.TiemposTostadoReportes') AND name=N'Minutos' AND is_nullable=0) ALTER TABLE dbo.TiemposTostadoReportes ALTER COLUMN Minutos int NULL; IF NOT EXISTS(SELECT 1 FROM sys.check_constraints WHERE name=N'CK_TiemposTostadoReportes_Minutos' AND parent_object_id=OBJECT_ID(N'dbo.TiemposTostadoReportes')) ALTER TABLE dbo.TiemposTostadoReportes ADD CONSTRAINT CK_TiemposTostadoReportes_Minutos CHECK(Minutos IS NULL OR Minutos>0);");
        Ejecutar(c,t,"IF COL_LENGTH(N'dbo.TiemposTostadoReportes',N'NombresEmpleados') IS NULL ALTER TABLE dbo.TiemposTostadoReportes ADD NombresEmpleados nvarchar(500) NULL;");
        estado.TiemposTostadoReportes=Leer(c,t,"SELECT Desde,Hasta,Minutos,Empleados,NombresEmpleados FROM dbo.TiemposTostadoReportes ORDER BY Desde,Hasta",r=>new TiempoTostadoReporte { Desde=r.GetDateTime(0),Hasta=r.GetDateTime(1),Minutos=r.IsDBNull(2)?(int?)null:r.GetInt32(2),Empleados=r.IsDBNull(3)?(int?)null:r.GetInt32(3),NombresEmpleados=r.IsDBNull(4)?null:r.GetString(4) });
        estado.Proveedores=Leer(c,t,"SELECT Nombre FROM dbo.Proveedores ORDER BY Nombre",r=>r.GetString(0));
        Ejecutar(c,t,"IF OBJECT_ID(N'dbo.DestinosEntradaCafe', N'U') IS NULL BEGIN CREATE TABLE dbo.DestinosEntradaCafe (Nombre nvarchar(30) NOT NULL PRIMARY KEY); INSERT dbo.DestinosEntradaCafe VALUES(N'Tostaduría'); END");
        estado.DestinosEntrada=Leer(c,t,"SELECT Nombre FROM dbo.DestinosEntradaCafe ORDER BY Nombre",r=>r.GetString(0));
        Ejecutar(c,t,"IF OBJECT_ID(N'dbo.TiposBolsas',N'U') IS NULL BEGIN CREATE TABLE dbo.TiposBolsas (Nombre nvarchar(100) NOT NULL PRIMARY KEY, Existencia int NOT NULL CONSTRAINT CK_TiposBolsas_Existencia CHECK (Existencia>=0)); INSERT dbo.TiposBolsas(Nombre,Existencia) VALUES(N'12 oz',0),(N'14 oz',0),(N'16 oz',0); END");
        estado.TiposBolsas=Leer(c,t,"SELECT Nombre,Existencia FROM dbo.TiposBolsas ORDER BY Nombre",r=>new TipoBolsa { Nombre=r.GetString(0), Existencia=r.GetInt32(1) });
        Ejecutar(c,t,"IF OBJECT_ID(N'dbo.CatalogoExistenciasBolsas',N'U') IS NULL CREATE TABLE dbo.CatalogoExistenciasBolsas(Codigo nvarchar(10) NOT NULL PRIMARY KEY,Nombre nvarchar(100) NOT NULL,Presentacion nvarchar(100) NOT NULL,Existencia int NOT NULL CHECK(Existencia>=0)); IF COL_LENGTH(N'dbo.CatalogoExistenciasBolsas',N'Activa') IS NOT NULL BEGIN IF OBJECT_ID(N'dbo.DF_CatBolsas_Activa',N'D') IS NOT NULL ALTER TABLE dbo.CatalogoExistenciasBolsas DROP CONSTRAINT DF_CatBolsas_Activa; ALTER TABLE dbo.CatalogoExistenciasBolsas DROP COLUMN Activa; END; IF OBJECT_ID(N'dbo.MovimientosExistenciasBolsas',N'U') IS NULL CREATE TABLE dbo.MovimientosExistenciasBolsas(Id uniqueidentifier NOT NULL PRIMARY KEY,FechaHora datetime2(0) NOT NULL,CodigoBolsa nvarchar(10) NOT NULL,NombreBolsa nvarchar(100) NOT NULL,Presentacion nvarchar(100) NOT NULL,TipoMovimiento nvarchar(30) NOT NULL,Cantidad int NOT NULL CHECK(Cantidad>0),ExistenciaAnterior int NOT NULL,ExistenciaFinal int NOT NULL,Nota nvarchar(300) NOT NULL,Autor nvarchar(200) NOT NULL); IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name=N'IX_MovimientosExistenciasBolsas_Fecha' AND object_id=OBJECT_ID(N'dbo.MovimientosExistenciasBolsas')) CREATE INDEX IX_MovimientosExistenciasBolsas_Fecha ON dbo.MovimientosExistenciasBolsas(FechaHora DESC);");
        // El catálogo nuevo inicia vacío y permanece independiente del inventario legado y de Empaque.
        estado.BolsasCatalogo=Leer(c,t,"SELECT Codigo,Nombre,Presentacion,Existencia FROM dbo.CatalogoExistenciasBolsas ORDER BY Codigo",r=>new BolsaCatalogo { Codigo=r.GetString(0),Nombre=r.GetString(1),Presentacion=r.GetString(2),Existencia=r.GetInt32(3) });
        estado.MovimientosBolsas=Leer(c,t,"SELECT Id,FechaHora,CodigoBolsa,NombreBolsa,Presentacion,TipoMovimiento,Cantidad,ExistenciaAnterior,ExistenciaFinal,Nota,Autor FROM dbo.MovimientosExistenciasBolsas ORDER BY FechaHora DESC",r=>new MovimientoBolsa { Id=r.GetGuid(0),FechaHora=r.GetDateTime(1),CodigoBolsa=r.GetString(2),NombreBolsa=r.GetString(3),Presentacion=r.GetString(4),TipoMovimiento=r.GetString(5),Cantidad=r.GetInt32(6),ExistenciaAnterior=r.GetInt32(7),ExistenciaFinal=r.GetInt32(8),Nota=r.GetString(9),Autor=r.GetString(10) });
        estado.Lotes=Leer(c,t,"SELECT Codigo FROM dbo.LotesCafe ORDER BY Codigo",r=>r.GetString(0));
        estado.Usuarios=Leer(c,t,"SELECT [Nombre],[Sal],[Clave],[Administrador] FROM dbo.[Usuarios] ORDER BY [Nombre]",r=>new Usuario { Nombre=r.GetString(0), Sal=r.GetString(1), Clave=r.GetString(2), Administrador=r.GetBoolean(3) });
        estado.Entradas=Leer(c,t,"SELECT [Numero],[Fecha],[Tipo],[Lote],[Proveedor],[Salida],[EntradaDestino],[Libras],[Nota],[Autor] FROM dbo.[EntradasCafe] ORDER BY [Numero]",r=>new Entrada { Numero=r.GetInt32(0), Fecha=r.GetDateTime(1), Tipo=r.GetString(2), Lote=r.GetString(3), Proveedor=r.GetString(4), Salida=r.GetString(5), EntradaDestino=r.GetString(6), Libras=r.GetDecimal(7), Nota=r.GetString(8), Autor=r.GetString(9) });
        Ejecutar(c,t,"IF COL_LENGTH(N'dbo.ProduccionesCafe',N'TiempoTostadoManualMinutos') IS NULL ALTER TABLE dbo.ProduccionesCafe ADD TiempoTostadoManualMinutos int NULL;");
        estado.Producciones=Leer(c,t,"SELECT [Numero],[Fecha],[Tipo],[Lote],[Destino],[TiempoTostadoManualMinutos],[Nota],[Autor] FROM dbo.[ProduccionesCafe] ORDER BY [Numero]",r=>new Produccion { Numero=r.GetInt32(0), Fecha=r.GetDateTime(1), Tipo=r.GetString(2), Lote=r.GetString(3), Destino=r.GetString(4), TiempoTostadoManualMinutos=r.IsDBNull(5)?(int?)null:r.GetInt32(5), Nota=r.GetString(6), Autor=r.GetString(7) });
        Ejecutar(c,t,"IF COL_LENGTH(N'dbo.Empaques',N'TiempoEmpacadoMinutos') IS NULL ALTER TABLE dbo.Empaques ADD TiempoEmpacadoMinutos int NULL;");
        estado.Empaques=Leer(c,t,"SELECT [Numero],[Produccion],[Fecha],[TiempoEmpacadoMinutos],[Nota],[Autor] FROM dbo.[Empaques] ORDER BY [Numero]",r=>new Empaque { Numero=r.GetInt32(0), Produccion=r.GetInt32(1), Fecha=r.GetDateTime(2), TiempoEmpacadoMinutos=r.IsDBNull(3)?(int?)null:r.GetInt32(3), Nota=r.GetString(4), Autor=r.GetString(5) });
        estado.Pagos=Leer(c,t,"SELECT [Numero],[Trabajador],[Inicio],[Fin],[Dias],[Tarifa],[Pagado],[FechaPago],[Nota],[Autor] FROM dbo.[Pagos] ORDER BY [Numero]",r=>new Pago { Numero=r.GetInt32(0), Trabajador=r.GetString(1), Inicio=r.GetDateTime(2), Fin=r.GetDateTime(3), Dias=r.GetInt32(4), Tarifa=r.GetDecimal(5), Pagado=r.GetBoolean(6), FechaPago=r.IsDBNull(7) ? (DateTime?)null : r.GetDateTime(7), Nota=r.GetString(8), Autor=r.GetString(9) });
        estado.Gastos=Leer(c,t,"SELECT [Numero],[Fecha],[Categoria],[Descripcion],[Proveedor],[Comprobante],[Monto],[Autor] FROM dbo.[Gastos] ORDER BY [Numero]",r=>new Gasto { Numero=r.GetInt32(0), Fecha=r.GetDateTime(1), Categoria=r.GetString(2), Descripcion=r.GetString(3), Proveedor=r.GetString(4), Comprobante=r.GetString(5), Monto=r.GetDecimal(6), Autor=r.GetString(7) });
        var filasTandasProduccion=Leer(c,t,"SELECT [Produccion],[Orden],[Oro],[Tostado],[TemperaturaInicial],[TemperaturaFinal],[Minutos] FROM dbo.[TandasProduccion] ORDER BY [Produccion],Orden",r=>new { Padre=r.GetInt32(0), Fila=new Tanda { Oro=r.GetDecimal(2), Tostado=r.GetDecimal(3), TemperaturaInicial=r.GetDecimal(4), TemperaturaFinal=r.GetDecimal(5), Minutos=r.GetDecimal(6) } });
        foreach(var fila in filasTandasProduccion) estado.Producciones.Single(x=>x.Numero==fila.Padre).Tandas.Add(fila.Fila);
        Ejecutar(c,t,"IF COL_LENGTH(N'dbo.DetallesEmpaque',N'OnzasPorBolsa') IS NULL ALTER TABLE dbo.DetallesEmpaque ADD OnzasPorBolsa decimal(18,6) NOT NULL CONSTRAINT DF_DetallesEmpaque_OnzasPorBolsa DEFAULT(0);");
        Ejecutar(c,t,"IF COL_LENGTH(N'dbo.DetallesEmpaque',N'TipoCafe') IS NULL ALTER TABLE dbo.DetallesEmpaque ADD TipoCafe nvarchar(20) NOT NULL CONSTRAINT DF_DetallesEmpaque_TipoCafe DEFAULT(N'');");
        Ejecutar(c,t,"IF COL_LENGTH(N'dbo.DetallesEmpaque',N'BolsasPorPresentacion') IS NULL ALTER TABLE dbo.DetallesEmpaque ADD BolsasPorPresentacion int NOT NULL CONSTRAINT DF_DetallesEmpaque_BolsasPorPresentacion DEFAULT(1);");
        var filasDetallesEmpaque=Leer(c,t,"SELECT [Empaque],[Orden],[Presentacion],[LibrasPorBolsa],[Bolsas],[OnzasPorBolsa],[TipoCafe],[BolsasPorPresentacion] FROM dbo.[DetallesEmpaque] ORDER BY [Empaque],Orden",r=>new { Padre=r.GetInt32(0), Fila=new DetalleEmpaque { Presentacion=r.GetString(2), LibrasPorBolsa=r.GetDecimal(3), Bolsas=r.GetInt32(4), OnzasPorBolsa=r.GetDecimal(5), TipoCafe=r.GetString(6), BolsasPorPresentacion=r.GetInt32(7) } });
        foreach(var fila in filasDetallesEmpaque) estado.Empaques.Single(x=>x.Numero==fila.Padre).Detalles.Add(fila.Fila);
        var filasConsumosEmpaque=Leer(c,t,"SELECT [Empaque],[Orden],[Produccion],[Libras],[Bolsas] FROM dbo.[ConsumosEmpaque] ORDER BY [Empaque],Orden",r=>new { Padre=r.GetInt32(0), Fila=new ConsumoEmpaque { Produccion=r.GetInt32(2), Libras=r.GetDecimal(3), Bolsas=r.GetInt32(4) } });
        foreach(var fila in filasConsumosEmpaque) estado.Empaques.Single(x=>x.Numero==fila.Padre).Consumos.Add(fila.Fila);
        // Solo se crean tablas de control nuevas. Los empaques anteriores quedan como históricos.
        Ejecutar(c,t,"IF OBJECT_ID(N'dbo.ControlFacturasBolsas',N'U') IS NULL BEGIN CREATE TABLE dbo.ControlFacturasBolsas(Id int NOT NULL PRIMARY KEY, CorteEmpaques int NOT NULL); INSERT dbo.ControlFacturasBolsas VALUES(1,ISNULL((SELECT MAX(Numero) FROM dbo.Empaques),0)); END; IF OBJECT_ID(N'dbo.FacturasBolsas',N'U') IS NULL CREATE TABLE dbo.FacturasBolsas(Id uniqueidentifier NOT NULL PRIMARY KEY, Numero nvarchar(80) NOT NULL UNIQUE, Datos nvarchar(max) NOT NULL);");
        using(var cmd=Comando(c,t,"SELECT CorteEmpaques FROM dbo.ControlFacturasBolsas WHERE Id=1"))
            estado.CorteEmpaquesFacturas=Convert.ToInt32(cmd.ExecuteScalar() ?? throw new Exception("Falta el control de facturas."));
        estado.FacturasBolsas=Leer(c,t,"SELECT Datos FROM dbo.FacturasBolsas",r=>
            System.Text.Json.JsonSerializer.Deserialize<FacturaBolsas>(r.GetString(0)) ?? throw new Exception("Factura inválida."));
        CargarCosteos(c,t,estado);
        t.Commit();revision=revisionLeida;return estado;
    }
    private static void PrepararClaves(SqlConnection c, SqlTransaction t, string nombre, string tipo)
        => Ejecutar(c,t,$"CREATE TABLE #{nombre} (Id {tipo} NOT NULL PRIMARY KEY)");
    private static void Podar(SqlConnection c, SqlTransaction t, string tabla, string clave)
        => Ejecutar(c,t,$"DELETE fila FROM dbo.[{tabla}] fila WHERE NOT EXISTS(SELECT 1 FROM #{tabla} k WHERE k.Id=fila.[{clave}])");

    private static void ValidarLongitudesCaptura(SqlConnection c, SqlTransaction t, Estado estado)
    {
        var limites = Leer(c, t, """
            SELECT campos.Tabla, campos.Columna, col.max_length, col.system_type_id,
                   CONVERT(int, COLLATIONPROPERTY(col.collation_name, 'CodePage'))
            FROM (VALUES
                ('EntradasCafe', 'Nota'), ('EntradasCafe', 'Proveedor'),
                ('ProduccionesCafe', 'Nota'), ('Empaques', 'Nota'),
                ('Pagos', 'Nota'), ('Gastos', 'Proveedor')
            ) AS campos(Tabla, Columna)
            JOIN sys.columns AS col ON col.object_id = OBJECT_ID(N'dbo.' + campos.Tabla, N'U')
                AND col.name = campos.Columna
            """, r => (Tabla: r.GetString(0), Columna: r.GetString(1), MaxBytes: r.GetInt16(2),
                Tipo: r.GetByte(3), Pagina: r.IsDBNull(4) ? 0 : r.GetInt32(4)))
            .ToDictionary(columna => (columna.Tabla, columna.Columna));

        void Validar(string tabla, string columna, string campo, IEnumerable<string> valores)
        {
            if (!limites.TryGetValue((tabla, columna), out var limite))
                throw new InvalidOperationException($"No se pudo leer el tamaño de dbo.{tabla}.{columna} en SQL Server.");
            if (limite.MaxBytes == -1 || limite.Tipo is 35 or 99) return; // varchar(max), nvarchar(max), text y ntext

            bool unicode = limite.Tipo is 231 or 239; // nvarchar y nchar
            Encoding? codificacion = unicode ? null : CodePagesEncodingProvider.Instance.GetEncoding(limite.Pagina)
                ?? Encoding.GetEncoding(limite.Pagina);
            foreach (string valor in valores)
            {
                if (unicode && valor.Length > limite.MaxBytes / 2)
                    throw new ArgumentException($"{campo} admite hasta {limite.MaxBytes / 2} unidades de texto UTF-16.");
                if (codificacion != null && codificacion.GetByteCount(valor) > limite.MaxBytes)
                    throw new ArgumentException($"{campo} admite hasta {limite.MaxBytes} bytes con la codificación de SQL Server.");
            }
        }

        Validar("EntradasCafe", "Nota", "La observación de entrada", estado.Entradas.Select(x => x.Nota));
        Validar("EntradasCafe", "Proveedor", "El proveedor de entrada", estado.Entradas.Select(x => x.Proveedor));
        Validar("ProduccionesCafe", "Nota", "La observación de producción", estado.Producciones.Select(x => x.Nota));
        Validar("Empaques", "Nota", "La observación de empaque", estado.Empaques.Select(x => x.Nota));
        Validar("Pagos", "Nota", "La observación de pago", estado.Pagos.Select(x => x.Nota));
        Validar("Gastos", "Proveedor", "El proveedor de gastos", estado.Gastos.Select(x => x.Proveedor));
    }

    public void Guardar(Estado estado)
    {
        using var c=Abrir();using var t=c.BeginTransaction(IsolationLevel.Serializable);
        long actual;
        using(var cmd=Comando(c,t,"SELECT Revision FROM dbo.ControlSistema WITH (UPDLOCK,HOLDLOCK) WHERE Id=1"))
            actual=Convert.ToInt64(cmd.ExecuteScalar() ?? throw new Exception("No existe ControlSistema. Ejecute el script SQL."));
        if(actual!=revision) throw new ConflictoDatosException();
        ValidarLongitudesCaptura(c, t, estado);
        foreach (string lote in estado.Lotes)
            Ejecutar(c,t,"IF NOT EXISTS(SELECT 1 FROM dbo.LotesCafe WHERE Codigo=@p0) INSERT dbo.LotesCafe(Codigo) VALUES(@p0);",lote);
        foreach(var x in estado.TiemposTostadoReportes)
            Ejecutar(c,t,"UPDATE dbo.TiemposTostadoReportes SET Minutos=@p2,Empleados=@p3,NombresEmpleados=@p4 WHERE Desde=@p0 AND Hasta=@p1; IF @@ROWCOUNT=0 INSERT dbo.TiemposTostadoReportes(Desde,Hasta,Minutos,Empleados,NombresEmpleados) VALUES(@p0,@p1,@p2,@p3,@p4);",x.Desde,x.Hasta,x.Minutos,x.Empleados,x.NombresEmpleados);
        // Los detalles de las tandas y empaques se reemplazan en la misma transacción.
        Ejecutar(c,t,"DELETE FROM dbo.ConsumosEmpaque; DELETE FROM dbo.DetallesEmpaque; DELETE FROM dbo.TandasProduccion;");
        PrepararClaves(c,t,"Usuarios","nvarchar(200)");
        foreach(var x in estado.Usuarios)
            Ejecutar(c,t,"INSERT #Usuarios VALUES(@p0); UPDATE dbo.[Usuarios] SET [Sal]=@p1,[Clave]=@p2,[Administrador]=@p3 WHERE [Nombre]=@p0; IF @@ROWCOUNT=0 INSERT dbo.[Usuarios]([Nombre],[Sal],[Clave],[Administrador]) VALUES(@p0,@p1,@p2,@p3);",x.Nombre,x.Sal,x.Clave,x.Administrador);
        PrepararClaves(c,t,"EntradasCafe","int");
        foreach(var x in estado.Entradas)
            Ejecutar(c,t,"INSERT #EntradasCafe VALUES(@p0); UPDATE dbo.[EntradasCafe] SET [Fecha]=@p1,[Tipo]=@p2,[Lote]=@p3,[Proveedor]=@p4,[Salida]=@p5,[EntradaDestino]=@p6,[Libras]=@p7,[Nota]=@p8,[Autor]=@p9 WHERE [Numero]=@p0; IF @@ROWCOUNT=0 INSERT dbo.[EntradasCafe]([Numero],[Fecha],[Tipo],[Lote],[Proveedor],[Salida],[EntradaDestino],[Libras],[Nota],[Autor]) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9);",x.Numero,x.Fecha,x.Tipo,x.Lote,x.Proveedor,x.Salida,x.EntradaDestino,x.Libras,x.Nota,x.Autor);
        PrepararClaves(c,t,"ProduccionesCafe","int");
        foreach(var x in estado.Producciones)
            Ejecutar(c,t,"INSERT #ProduccionesCafe VALUES(@p0); UPDATE dbo.[ProduccionesCafe] SET [Fecha]=@p1,[Tipo]=@p2,[Lote]=@p3,[Destino]=@p4,[TiempoTostadoManualMinutos]=@p5,[Nota]=@p6,[Autor]=@p7 WHERE [Numero]=@p0; IF @@ROWCOUNT=0 INSERT dbo.[ProduccionesCafe]([Numero],[Fecha],[Tipo],[Lote],[Destino],[TiempoTostadoManualMinutos],[Nota],[Autor]) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7);",x.Numero,x.Fecha,x.Tipo,x.Lote,x.Destino,x.TiempoTostadoManualMinutos,x.Nota,x.Autor);
        PrepararClaves(c,t,"Empaques","int");
        foreach(var x in estado.Empaques)
            Ejecutar(c,t,"INSERT #Empaques VALUES(@p0); UPDATE dbo.[Empaques] SET [Produccion]=@p1,[Fecha]=@p2,[TiempoEmpacadoMinutos]=@p3,[Nota]=@p4,[Autor]=@p5 WHERE [Numero]=@p0; IF @@ROWCOUNT=0 INSERT dbo.[Empaques]([Numero],[Produccion],[Fecha],[TiempoEmpacadoMinutos],[Nota],[Autor]) VALUES(@p0,@p1,@p2,@p3,@p4,@p5);",x.Numero,x.Produccion,x.Fecha,x.TiempoEmpacadoMinutos,x.Nota,x.Autor);
        PrepararClaves(c,t,"Pagos","int");
        foreach(var x in estado.Pagos)
            Ejecutar(c,t,"INSERT #Pagos VALUES(@p0); UPDATE dbo.[Pagos] SET [Trabajador]=@p1,[Inicio]=@p2,[Fin]=@p3,[Dias]=@p4,[Tarifa]=@p5,[Pagado]=@p6,[FechaPago]=@p7,[Nota]=@p8,[Autor]=@p9 WHERE [Numero]=@p0; IF @@ROWCOUNT=0 INSERT dbo.[Pagos]([Numero],[Trabajador],[Inicio],[Fin],[Dias],[Tarifa],[Pagado],[FechaPago],[Nota],[Autor]) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9);",x.Numero,x.Trabajador,x.Inicio,x.Fin,x.Dias,x.Tarifa,x.Pagado,x.FechaPago,x.Nota,x.Autor);
        PrepararClaves(c,t,"Gastos","int");
        foreach(var x in estado.Gastos)
            Ejecutar(c,t,"INSERT #Gastos VALUES(@p0); UPDATE dbo.[Gastos] SET [Fecha]=@p1,[Categoria]=@p2,[Descripcion]=@p3,[Proveedor]=@p4,[Comprobante]=@p5,[Monto]=@p6,[Autor]=@p7 WHERE [Numero]=@p0; IF @@ROWCOUNT=0 INSERT dbo.[Gastos]([Numero],[Fecha],[Categoria],[Descripcion],[Proveedor],[Comprobante],[Monto],[Autor]) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7);",x.Numero,x.Fecha,x.Categoria,x.Descripcion,x.Proveedor,x.Comprobante,x.Monto,x.Autor);
        foreach(var padre in estado.Producciones)
        {
            var filas=padre.Tandas;
            for(int i=0;i<filas.Count;i++)
            {
                var x=filas[i];
                Ejecutar(c,t,"INSERT dbo.[TandasProduccion]([Produccion],[Orden],[Oro],[Tostado],[TemperaturaInicial],[TemperaturaFinal],[Minutos]) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6);",padre.Numero,i+1,x.Oro,x.Tostado,x.TemperaturaInicial,x.TemperaturaFinal,x.Minutos);
            }
        }
        foreach(var padre in estado.Empaques)
        {
            var filas=padre.Detalles;
            for(int i=0;i<filas.Count;i++)
            {
                var x=filas[i];
                Ejecutar(c,t,"INSERT dbo.[DetallesEmpaque]([Empaque],[Orden],[Presentacion],[LibrasPorBolsa],[Bolsas],[OnzasPorBolsa],[TipoCafe],[BolsasPorPresentacion]) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7);",padre.Numero,i+1,x.Presentacion,x.LibrasPorBolsa,x.Bolsas,x.OnzasPorBolsa,x.TipoCafe,x.BolsasPorPresentacion);
            }
        }
        foreach(var padre in estado.Empaques)
        {
            var filas=Repositorio.ConsumosDe(padre).ToList();
            for(int i=0;i<filas.Count;i++)
            {
                var x=filas[i];
                Ejecutar(c,t,"INSERT dbo.[ConsumosEmpaque]([Empaque],[Orden],[Produccion],[Libras],[Bolsas]) VALUES(@p0,@p1,@p2,@p3,@p4);",padre.Numero,i+1,x.Produccion,x.Libras,x.Bolsas);
            }
        }
        Podar(c,t,"Empaques","Numero");
        Podar(c,t,"ProduccionesCafe","Numero");
        Podar(c,t,"EntradasCafe","Numero");
        Podar(c,t,"Pagos","Numero");
        Podar(c,t,"Gastos","Numero");
        Podar(c,t,"Usuarios","Nombre");
        PrepararClaves(c,t,"TiposBolsas","nvarchar(100)");
        foreach(var x in estado.TiposBolsas)
            Ejecutar(c,t,"INSERT #TiposBolsas VALUES(@p0); UPDATE dbo.TiposBolsas SET Existencia=@p1 WHERE Nombre=@p0; IF @@ROWCOUNT=0 INSERT dbo.TiposBolsas(Nombre,Existencia) VALUES(@p0,@p1);",x.Nombre,x.Existencia);
        Podar(c,t,"TiposBolsas","Nombre");
        PrepararClaves(c,t,"CatalogoExistenciasBolsas","nvarchar(10)");
        foreach(var x in estado.BolsasCatalogo)
            Ejecutar(c,t,"INSERT #CatalogoExistenciasBolsas VALUES(@p0); UPDATE dbo.CatalogoExistenciasBolsas SET Nombre=@p1,Presentacion=@p2,Existencia=@p3 WHERE Codigo=@p0; IF @@ROWCOUNT=0 INSERT dbo.CatalogoExistenciasBolsas(Codigo,Nombre,Presentacion,Existencia) VALUES(@p0,@p1,@p2,@p3);",x.Codigo,x.Nombre,x.Presentacion,x.Existencia);
        Podar(c,t,"CatalogoExistenciasBolsas","Codigo");
        foreach(var x in estado.MovimientosBolsas)
            Ejecutar(c,t,"IF NOT EXISTS(SELECT 1 FROM dbo.MovimientosExistenciasBolsas WHERE Id=@p0) INSERT dbo.MovimientosExistenciasBolsas(Id,FechaHora,CodigoBolsa,NombreBolsa,Presentacion,TipoMovimiento,Cantidad,ExistenciaAnterior,ExistenciaFinal,Nota,Autor) VALUES(@p0,CONVERT(datetime2(0),@p1,126),@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10);",x.Id,x.FechaHora.ToString("yyyy-MM-ddTHH:mm:ss"),x.CodigoBolsa,x.NombreBolsa,x.Presentacion,x.TipoMovimiento,x.Cantidad,x.ExistenciaAnterior,x.ExistenciaFinal,x.Nota,x.Autor);
        Ejecutar(c,t,"DELETE FROM dbo.Proveedores");
        foreach(string proveedor in estado.Proveedores)
            Ejecutar(c,t,"INSERT dbo.Proveedores(Nombre) VALUES(@p0)",proveedor);
        Ejecutar(c,t,"DELETE FROM dbo.DestinosEntradaCafe");
        foreach(string destino in estado.DestinosEntrada)
            Ejecutar(c,t,"INSERT dbo.DestinosEntradaCafe(Nombre) VALUES(@p0)",destino);
        PrepararClaves(c,t,"LotesCafe","nvarchar(200)");
        foreach (string lote in Catalogos.Lotes.Concat(estado.Lotes).Concat(estado.Entradas.Select(x => x.Lote)).Concat(estado.Producciones.Select(x => x.Lote)).Distinct())
            Ejecutar(c,t,"INSERT #LotesCafe VALUES(@p0)",lote);
        Podar(c,t,"LotesCafe","Codigo");
        GuardarCosteos(c,t,estado);
        foreach(var factura in estado.FacturasBolsas)
            Ejecutar(c,t,"IF NOT EXISTS(SELECT 1 FROM dbo.FacturasBolsas WHERE Id=@p0) INSERT dbo.FacturasBolsas(Id,Numero,Datos) VALUES(@p0,@p1,@p2);",
                factura.Id,factura.Numero,System.Text.Json.JsonSerializer.Serialize(factura));
        long siguiente=checked(actual+1);
        Ejecutar(c,t,"UPDATE dbo.ControlSistema SET Revision=@p0,UltimoEntradas=@p1,UltimoProducciones=@p2,UltimoEmpaques=@p3,UltimoPagos=@p4,UltimoGastos=@p5 WHERE Id=1",
            siguiente,estado.UltimosNumeros.GetValueOrDefault("Entradas"),estado.UltimosNumeros.GetValueOrDefault("Producciones"),
            estado.UltimosNumeros.GetValueOrDefault("Empaques"),estado.UltimosNumeros.GetValueOrDefault("Pagos"),estado.UltimosNumeros.GetValueOrDefault("Gastos"));
        t.Commit();revision=siguiente;
    }
}

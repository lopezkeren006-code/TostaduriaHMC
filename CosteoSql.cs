using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace Tostaduria;

public sealed partial class AlmacenSql
{
    private static bool TieneCosteo(SqlConnection c, SqlTransaction t)
    {
        using var cmd = Comando(c,t,"SELECT CASE WHEN OBJECT_ID(N'dbo.CosteoPreciosCafe',N'U') IS NOT NULL AND OBJECT_ID(N'dbo.Costeos',N'U') IS NOT NULL AND OBJECT_ID(N'dbo.CosteoDetalles',N'U') IS NOT NULL AND OBJECT_ID(N'dbo.CosteoProducciones',N'U') IS NOT NULL THEN 1 ELSE 0 END");
        return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
    }

    private static void CargarCosteos(SqlConnection c, SqlTransaction t, Estado estado)
    {
        if (!TieneCosteo(c,t)) return;
        estado.PreciosCosteo = Leer(c,t,"SELECT Id,Fecha,EstadoCafe,PrecioQuintal,LibrasQuintal,Origen,Autor FROM dbo.CosteoPreciosCafe ORDER BY Fecha",r=>new PrecioCosteo {
            Id=r.GetGuid(0),Fecha=r.GetDateTime(1),EstadoCafe=r.GetString(2),PrecioQuintal=r.GetDecimal(3),LibrasQuintal=r.GetDecimal(4),Origen=r.GetString(5),Autor=r.GetString(6)
        });
        estado.Costeos = Leer(c,t,"SELECT DatosJson FROM dbo.Costeos ORDER BY Fecha",r=>
            JsonSerializer.Deserialize<CosteoGuardado>(r.GetString(0)) ?? throw new InvalidDataException("Costeo guardado inválido."));
    }

    private static void GuardarCosteos(SqlConnection c, SqlTransaction t, Estado estado)
    {
        if (!TieneCosteo(c,t))
        {
            if (estado.PreciosCosteo.Count != 0 || estado.Costeos.Count != 0)
                throw new InvalidOperationException("Ejecute la migración CosteoCafe.sql antes de guardar costeos.");
            return;
        }
        foreach (var p in estado.PreciosCosteo)
            Ejecutar(c,t,"IF EXISTS(SELECT 1 FROM dbo.CosteoPreciosCafe WHERE Id=@p0) UPDATE dbo.CosteoPreciosCafe SET Fecha=@p1,PrecioQuintal=@p3,LibrasQuintal=@p4,Origen=@p5,Autor=@p6 WHERE Id=@p0; ELSE INSERT dbo.CosteoPreciosCafe(Id,Fecha,EstadoCafe,PrecioQuintal,LibrasQuintal,Origen,Autor) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6)",p.Id,p.Fecha.Date,p.EstadoCafe,p.PrecioQuintal,p.LibrasQuintal,p.Origen,p.Autor);
        foreach (var x in estado.Costeos)
        {
            using var existe = Comando(c,t,"SELECT COUNT(*) FROM dbo.Costeos WHERE Id=@p0",x.Id);
            if (Convert.ToInt32(existe.ExecuteScalar()) != 0) continue;
            Ejecutar(c,t,"INSERT dbo.Costeos(Id,Fecha,Autor,Lote,TipoCafe,Modalidad,DatosJson) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6)",x.Id,x.Fecha.Date,x.Autor,x.Lote,x.TipoCafe,x.Modalidad,JsonSerializer.Serialize(x));
            for (int i=0;i<x.Detalles.Count;i++)
            {
                var d=x.Detalles[i];
                using var cmd=Comando(c,t,"INSERT dbo.CosteoDetalles(CosteoId,Orden,Concepto,Tipo,Monto,Origen,Referencia) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6)",x.Id,i+1,d.Concepto,d.Tipo,d.Monto,d.Origen,d.Referencia);
                cmd.Parameters["@p4"].Precision=28;
                cmd.Parameters["@p4"].Scale=12;
                cmd.ExecuteNonQuery();
            }
            foreach (var p in x.Producciones)
                Ejecutar(c,t,"INSERT dbo.CosteoProducciones(CosteoId,Numero,Oro,Tostado) VALUES(@p0,@p1,@p2,@p3)",x.Id,p.Numero,p.Oro,p.Tostado);
        }
    }
}

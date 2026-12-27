using System.Text;
using System.Windows.Forms;

namespace Tostaduria;

static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        if(args.Length>=2 && args[0]=="--self-test") return Pruebas.Ejecutar(args[1]);
        ApplicationConfiguration.Initialize();
        using var instancia = new Mutex(true,"Local\\TostaduriaProfesional-"+Environment.UserName,out bool nueva);
        if(!nueva){Estilo.Mostrar("El sistema ya está abierto. Revisa la barra de tareas.");return 0;}
        try
        {
            string carpeta=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"TostaduriaProfesional");
            var configuracion = ConfiguracionDatos.Cargar();
            if (args.Length > 0 && args[0] == "--probar-sql")
            {
                var datosSql = new AlmacenSql(configuracion.CadenaConexion()).Cargar();
                Estilo.Mostrar($"Conexión SQL correcta.\nServidor: {configuracion.Servidor}\nBase: {configuracion.BaseDatos}\nUsuarios: {datosSql.Usuarios.Count}\nEntradas: {datosSql.Entradas.Count}");
                return 0;
            }
            var repo=new Repositorio(Path.Combine(carpeta,"datos.json"),
                configuracion.UsarSqlServer ? new AlmacenSql(configuracion.CadenaConexion()) : null);
            while(true)
            {
                using var acceso=new FrmLogin(repo);
                if(acceso.ShowDialog()!=DialogResult.OK) break;
                using var ventana=new FrmMenu(repo);
                Application.Run(ventana);
                if (!ventana.VolverAlAcceso) break;
            }
            return 0;
        }
        catch(Exception ex)
        {
            MessageBox.Show("No se pudo abrir el sistema. Los datos existentes no se sobrescribieron.\nSi activó SQL, compruebe el servidor de configuracion.json y ejecute el script de BaseDatos.\n\n"+ex.Message,
                "Tostaduría de Café",MessageBoxButtons.OK,MessageBoxIcon.Error);
            return 1;
        }
    }
}

static class Pruebas
{
    public static int Ejecutar(string carpeta)
    {
        Directory.CreateDirectory(carpeta);
        string ruta=Path.Combine(carpeta,"prueba-"+Guid.NewGuid().ToString("N")+".json");
        var resultados=new List<string>();
        try
        {
            void Verificar(bool valor,string mensaje){if(!valor)throw new Exception(mensaje);resultados.Add("OK · "+mensaje);}
            void Rechaza(Action accion,string mensaje){bool fallo=false;try{accion();}catch{fallo=true;}Verificar(fallo,mensaje);}
            var r=new Repositorio(ruta);
            r.CrearUsuario("admin","PruebaSegura123",true);
            Verificar(!r.Entrar("admin","incorrecta"),"Rechaza contraseña incorrecta");
            Verificar(r.Entrar("admin","PruebaSegura123"),"Autenticación de administrador");
            var fecha=new DateTime(2026,10,15);
            var e=r.RegistrarEntrada(fecha,"HG","lote1","Proveedor",100,"");
            Verificar(e.Numero==1 && r.Oro("LOTE1","HG")==100,"Entrada consecutiva y saldo inicial");
            r.RegistrarEntrada(fecha,"Stock","lote2","",40,"");
            Rechaza(()=>r.RegistrarEntrada(fecha,"HG","lote1","",-2,""),"Rechaza entrada negativa");
            var tandas=new List<Tanda>{new(){Oro=100,Tostado=84,TemperaturaInicial=150,TemperaturaFinal=200,Minutos=15}};
            var p=r.RegistrarProduccion(fecha,"HG","lote1","Tostaduría",tandas,"");
            Verificar(r.Oro("LOTE1","HG")==0 && r.Tostado(p.Numero)==84,"Producción descuenta oro y agrega tostado");
            Rechaza(()=>r.RegistrarProduccion(fecha,"HG","lote1","Tostaduría",tandas,""),"Rechaza producción sin café disponible");
            var detalles=new List<DetalleEmpaque>{new(){Presentacion="Molido - 12 oz",LibrasPorBolsa=.75m,Bolsas=20},new(){Presentacion="Molido - 16 oz",LibrasPorBolsa=1,Bolsas=18},new(){Presentacion="Grano - 12 oz",LibrasPorBolsa=.75m,Bolsas=18},new(){Presentacion="Molido - 48 oz",LibrasPorBolsa=3,Bolsas=10}};
            var em=r.RegistrarEmpaque(fecha,p.Numero,detalles,"");
            Verificar(em.Bolsas==66 && em.Libras==76.5m && r.Tostado(p.Numero)==7.5m,"Empaque: 66 bolsas, 76.5 lb y remanente de 7.5 lb");
            Rechaza(()=>r.RegistrarEmpaque(fecha,p.Numero,detalles,""),"Rechaza empaque por encima de existencias");
            Rechaza(()=>r.RegistrarEmpaque(fecha,p.Numero,new(){new(){Presentacion="Molido - 12 oz",LibrasPorBolsa=.1m,Bolsas=1}},""),"Rechaza peso de presentación alterado");
            var saldo=r.Inventario().Single(x=>x.Tipo=="HG");
            Verificar(saldo.Oro==0 && saldo.Tostado==7.5m && saldo.Empacado==76.5m && saldo.Bolsas==66,"Inventario concilia todos los movimientos");
            var pago=r.RegistrarPago("Ana",fecha,12,300,false,"");
            Verificar(pago.Total==3600 && pago.Fin==fecha.AddDays(14),"Pago de 15 días: 12 × 300 = 3600");
            Rechaza(()=>r.RegistrarPago("ana",fecha.AddDays(2),10,300,false,""),"Evita períodos de pago duplicados o superpuestos");
            r.MarcarPagado(pago.Numero);
            Verificar(r.Datos.Pagos.Single().Pagado && r.Datos.Pagos.Single().FechaPago.HasValue,"Marca pago y fecha de pago");
            r.RegistrarGasto(fecha,"Materia prima","Compra","Proveedor","F001",2000);
            Rechaza(()=>r.RegistrarGasto(fecha,"Materia prima","Compra","Proveedor","F001",2000),"Evita comprobantes repetidos por proveedor");
            r.CrearUsuario("operador","PruebaOperador123",false);
            Verificar(r.Entrar("operador","PruebaOperador123"),"Acceso de operador");
            Rechaza(()=>r.RegistrarGasto(fecha,"Otros","Prueba","","",1),"Operador sin acceso a gastos");
            var reabierto=new Repositorio(ruta);
            Verificar(reabierto.Datos.Empaques.Single().Libras==76.5m && reabierto.ProximaEntrada==3,"Datos y consecutivos persisten al reabrir");
            string rutaOnzas=Path.Combine(carpeta,"onzas-"+Guid.NewGuid().ToString("N")+".json");
            var ro=new Repositorio(rutaOnzas);
            ro.CrearUsuario("admin","PruebaSegura123",true); ro.Entrar("admin","PruebaSegura123");
            ro.RegistrarEntrada(fecha,"HG","lote-onzas","Proveedor",1000,"");
            var po=ro.RegistrarProduccion(fecha,"HG","lote-onzas","Tostaduría",
                new(){new(){Oro=1000,Tostado=840,TemperaturaInicial=150,TemperaturaFinal=200,Minutos=15}},"");
            var doOnzas=new List<DetalleEmpaque>
            {
                new(){Presentacion="050004 - CAFÉ MOLIDO HG 12 ONZ",LibrasPorBolsa=.75m,OnzasPorBolsa=12,BolsasPorPresentacion=1,TipoCafe="HG",Bolsas=372},
                new(){Presentacion="050022 - CAFÉ MOLIDO 3 LBS BOLSA SENCILLA",LibrasPorBolsa=3,OnzasPorBolsa=16,BolsasPorPresentacion=3,TipoCafe="HG",Bolsas=121}
            };
            var eo=ro.RegistrarEmpaque(fecha,po.Numero,doOnzas,"","HG");
            Verificar(eo.Detalles[0].TotalOnzas==4464 && eo.Detalles[0].Total==279
                && eo.Detalles[1].TotalOnzas==5808 && eo.Detalles[1].Total==363
                && eo.Libras==642,"Cálculo de 372 bolsas de 12 oz y 121 presentaciones con 3 bolsas de 16 oz");
            var reabiertoOnzas=new Repositorio(rutaOnzas);
            Verificar(reabiertoOnzas.Datos.Empaques.Single().Detalles[1].BolsasPorPresentacion==3
                && reabiertoOnzas.Datos.Empaques.Single().Detalles[1].OnzasPorBolsa==16
                && reabiertoOnzas.Datos.Empaques.Single().Detalles[1].TipoCafe=="HG",
                "Persisten onzas, bolsas por presentación y tipo de café");
            r.Entrar("admin","PruebaSegura123");r.Respaldar(Path.Combine(carpeta,"respaldo-prueba.json"));
            Verificar(new Repositorio(Path.Combine(carpeta,"respaldo-prueba.json")).Datos.Pagos.Count==1,"Respaldo recupera registros");
            Verificar(Repositorio.Numero(1)=="001" && Repositorio.Numero(1000)=="1000","Consecutivos admiten 001 y 1000");
            File.WriteAllLines(Path.Combine(carpeta,"resultados.txt"),resultados,Encoding.UTF8);
            return 0;
        }
        catch(Exception ex){resultados.Add("ERROR · "+ex);File.WriteAllLines(Path.Combine(carpeta,"resultados.txt"),resultados,Encoding.UTF8);return 1;}
    }
}

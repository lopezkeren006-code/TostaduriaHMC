using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
namespace Tostaduria;
internal static class ValidacionFormulario
{
    private static readonly ConditionalWeakTable<Form, ErrorProvider> errores = new();
    private static Control Campo(Form f, string nombre) => f.Controls.Find(nombre, true).FirstOrDefault()
        ?? throw new InvalidOperationException("No se encontró el campo " + nombre);
    internal static void Inicializar(Form f)
    {
        string[] obligatorios = f switch
        {
            FrmEntradaCafe => new[] { "tipo", "lote", "entradaDestino", "lbs" },
            FrmProduccionCafe => new[] { "tipo", "lote", "destino", "oro", "tostado", "tiempoTostado" },
            FrmEmpaque => new[] { "txtCodigo", "bolsas" },
            FrmPagos => new[] { "trabajador", "inicio", "fin", "dias", "tarifa" },
            FrmGastos => new[] { "categoria", "descripcion", "monto" },
            FrmUsuarios => new[] { "nombre", "clave", "rol" },
            _ => Array.Empty<string>()
        };
        var error = new ErrorProvider { ContainerControl = f, BlinkStyle = ErrorBlinkStyle.NeverBlink };
        errores.Add(f, error); f.Disposed += (_, _) => error.Dispose();
        foreach (string nombre in obligatorios)
        {
            var c = Campo(f, nombre);
            c.TextChanged += (_, _) => error.SetError(c, "");
        }
    }
    internal static bool Comprobar(Form f, string accion, bool mostrarMensaje = true)
    {
        if (!errores.TryGetValue(f, out var error)) return true;
        error.Clear();
        if (accion is not ("GUARDAR" or "AGREGAR" or "AGREGAR TANDA" or "CREAR USUARIO")) return true;
        var fallos = new List<(Control Campo, string Mensaje)>();
        void Exigir(string nombre, bool condicion, string mensaje) { if (!condicion) fallos.Add((Campo(f, nombre), mensaje)); }
        string Texto(string n) => Campo(f, n).Text.Trim();
        decimal Valor(string n) => ((NumericUpDown)Campo(f, n)).Value;
        void TextoRequerido(string n, string etiqueta) => Exigir(n, Texto(n).Length > 0, "Complete " + etiqueta + ".");
        void Positivo(string n, string etiqueta) => Exigir(n, Valor(n) > 0, etiqueta + " debe ser mayor que cero.");
        void Detalles(string mensaje)
        {
            var tabla = (DataGridView)Campo(f, "Tabla");
            bool hay = tabla.Columns.Contains("Estado") && tabla.Rows.Cast<DataGridViewRow>().Any(row => Convert.ToString(row.Cells["Estado"].Value) == "Sin guardar");
            Exigir(f is FrmEmpaque ? "txtCodigo" : "oro", hay, mensaje);
        }
        switch (f)
        {
            case FrmEntradaCafe:
                TextoRequerido("tipo", "el tipo de café"); TextoRequerido("lote", "el lote");
                TextoRequerido("entradaDestino", "la entrada"); Positivo("lbs", "La cantidad de café oro"); break;
            case FrmProduccionCafe:
                TextoRequerido("tipo", "el tipo de café"); TextoRequerido("lote", "el lote"); TextoRequerido("destino", "el destino");
                if (accion == "AGREGAR TANDA")
                {
                    Positivo("oro", "La cantidad de café oro"); Positivo("tostado", "El peso tostado");
                    Exigir("tostado", Valor("tostado") <= Valor("oro"), "El peso tostado no puede superar el café oro.");
                    try { Exigir("tiempoTostado", TiempoTostado.DesdeTexto(Texto("tiempoTostado")) > 0, "Ingrese un tiempo mayor que 00:00."); }
                    catch (ArgumentException) { Exigir("tiempoTostado", false, "Ingrese el tiempo como mm:ss, con segundos entre 00 y 59."); }
                }
                else if (accion == "GUARDAR") Detalles("Agregue al menos una tanda antes de guardar.");
                break;
            case FrmEmpaque:
                if (accion == "AGREGAR") { TextoRequerido("txtCodigo", "el código del producto"); Positivo("bolsas", "La cantidad de bolsas"); }
                else if (accion == "GUARDAR") Detalles("Agregue al menos una presentación antes de guardar.");
                break;
            case FrmPagos:
                TextoRequerido("trabajador", "el trabajador"); Positivo("dias", "Los días trabajados"); Positivo("tarifa", "El pago por día");
                var inicio = ((DateTimePicker)Campo(f, "inicio")).Value.Date; var fin = ((DateTimePicker)Campo(f, "fin")).Value.Date;
                Exigir("fin", fin >= inicio, "El fin no puede ser anterior al inicio.");
                Exigir("dias", Valor("dias") <= 15 && Valor("dias") <= (fin - inicio).Days + 1, "Revise los días trabajados: no pueden superar 15 ni los días del período."); break;
            case FrmGastos:
                TextoRequerido("categoria", "la categoría"); TextoRequerido("descripcion", "la descripción"); Positivo("monto", "El monto"); break;
            case FrmUsuarios:
                TextoRequerido("nombre", "el usuario"); Exigir("clave", Campo(f, "clave").Text.Length >= 8, "La contraseña debe tener al menos 8 caracteres."); TextoRequerido("rol", "el rol"); break;
        }
        foreach (var fallo in fallos) error.SetError(fallo.Campo, fallo.Mensaje);
        if (fallos.Count == 0) return true;
        if (mostrarMensaje) MessageBox.Show(f, fallos[0].Mensaje, "Complete los datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        var primero = fallos.Select(x => x.Campo).FirstOrDefault(c => c.CanFocus);
        primero?.Focus();
        return false;
    }
}
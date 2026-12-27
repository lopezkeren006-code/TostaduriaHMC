using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Tostaduria;

internal static class CambiosPendientes
{
    private sealed record Consulta(Func<bool> TieneCambios);
    private static readonly ConditionalWeakTable<Form, Consulta> consultas = new();
    internal static void Registrar(Form formulario, Func<bool> consulta)
    {
        consultas.Remove(formulario);
        consultas.Add(formulario, new Consulta(consulta));
    }
    internal static bool HayCambios(Form formulario)
        => consultas.TryGetValue(formulario, out var consulta) && consulta.TieneCambios();
    internal static bool Confirmar(Form formulario, string accion)
        => !HayCambios(formulario) || Preguntar(formulario,
            "Hay datos sin guardar. Si continúa se perderán.\n\n¿Desea " + accion + " y descartar esos datos?");
    internal static bool ConfirmarCierre(Form menu, IEnumerable<Form> paginas)
        => !paginas.Any(HayCambios) || Preguntar(menu,
            "Hay datos sin guardar en uno o más formularios. Si sale se perderán.\n\n¿Desea salir y descartar esos datos?");
    private static bool Preguntar(Form propietario, string mensaje)
        => MessageBox.Show(propietario, mensaje, "Datos sin guardar",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;
}
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Tostaduria
{
    // Comportamiento de teclado compartido; no modifica el diseño de los formularios.
    internal static class NavegacionTeclado
    {
        internal static bool IntentarMover(Form formulario, Keys keyData, bool navegarCaptura = false)
        {
            if (keyData is not (Keys.Up or Keys.Down or Keys.Left or Keys.Right)
                && !(navegarCaptura && keyData == Keys.Enter))
                return false;

            Control? actual = BuscarControlEnfocado(formulario);
            if (actual == null)
                return false;

            if (navegarCaptura && keyData is Keys.Enter or Keys.Down or Keys.Up)
            {
                Control? campo = CampoDeCaptura(actual);
                if (campo is ComboBox { DroppedDown: true } ||
                    (keyData != Keys.Enter && campo is DateTimePicker))
                    return false;

                if (campo != null)
                    return MoverCampo(formulario, campo, keyData != Keys.Up);

                if (keyData == Keys.Enter)
                    return false;
            }

            if (UsaFlechasParaEditar(actual, keyData))
                return false;

            Control? destino = BuscarDestino(formulario, actual, keyData);
            if (destino != null && destino.Focus())
                return true;

            return false;
        }

        private static Control? CampoDeCaptura(Control control)
        {
            for (Control? padre = control; padre != null && padre is not Form; padre = padre.Parent)
            {
                if (padre is DataGridView or ComboBox or NumericUpDown or DateTimePicker)
                    return padre is DataGridView ? null : padre;
            }

            return control is TextBox { Multiline: false, ReadOnly: false } ? control : null;
        }

        private static bool MoverCampo(Form formulario, Control actual, bool avanzar)
        {
            for (Control? candidato = formulario.GetNextControl(actual, avanzar);
                candidato != null; candidato = formulario.GetNextControl(candidato, avanzar))
            {
                if (candidato.TabStop && candidato.CanSelect && CampoDeCaptura(candidato) == candidato)
                    return candidato.Focus();
            }
            return false;
        }

        private static Control? BuscarControlEnfocado(Control contenedor)
        {
            if (contenedor.Focused) return contenedor;
            foreach (Control hijo in contenedor.Controls)
            {
                if (!hijo.ContainsFocus) continue;
                Control? enfocado = BuscarControlEnfocado(hijo);
                if (enfocado != null) return enfocado;
            }
            return null;
        }

        private static bool UsaFlechasParaEditar(Control control, Keys tecla)
        {
            // Mantener la selección y edición nativas en estos controles y sus hijos.
            for (Control? padre = control; padre != null && padre is not Form; padre = padre.Parent)
            {
                if (padre is ComboBox or DateTimePicker or DataGridView or NumericUpDown or ListControl or TreeView or TrackBar)
                    return true;
            }
            if (control is TextBoxBase texto)
            {
                if (texto is TextBox { Multiline: true } || texto is RichTextBox)
                    return true;
                if (tecla == Keys.Left)
                    return texto.SelectionLength > 0 || texto.SelectionStart > 0;
                if (tecla == Keys.Right)
                    return texto.SelectionLength > 0 || texto.SelectionStart < texto.TextLength;
            }
            return false;
        }

        private static Control? BuscarDestino(Form formulario, Control actual, Keys tecla)
        {
            Point origen = CentroEnPantalla(actual);
            Control? mejor = null;
            double mejorDistancia = double.MaxValue;
            foreach (Control candidato in ControlesNavegables(formulario))
            {
                if (candidato == actual) continue;
                Point centro = CentroEnPantalla(candidato);
                int dx = centro.X - origen.X;
                int dy = centro.Y - origen.Y;
                int avance = tecla switch
                {
                    Keys.Right => dx,
                    Keys.Left => -dx,
                    Keys.Down => dy,
                    _ => -dy
                };
                if (avance <= 0) continue;
                int lateral = tecla == Keys.Left || tecla == Keys.Right ? Math.Abs(dy) : Math.Abs(dx);
                // Favorecer los campos de la misma fila o columna.
                double distancia = Math.Sqrt((double)dx * dx + (double)dy * dy) + 2d * lateral;
                if (distancia < mejorDistancia)
                {
                    mejorDistancia = distancia;
                    mejor = candidato;
                }
            }
            return mejor;
        }

        private static Point CentroEnPantalla(Control control)
        {
            return control.PointToScreen(new Point(control.Width / 2, control.Height / 2));
        }

        private static IEnumerable<Control> ControlesNavegables(Control contenedor)
        {
            foreach (Control hijo in contenedor.Controls)
            {
                if (!hijo.Visible || !hijo.Enabled) continue;
                if (hijo.TabStop && hijo.CanSelect && hijo is not Form && hijo is not GroupBox &&
                    hijo is not Panel && hijo is not TextBoxBase { ReadOnly: true })
                    yield return hijo;
                // Los controles compuestos manejan internamente su navegación.
                if (hijo is ComboBox or DateTimePicker or DataGridView or NumericUpDown or ListControl or TreeView or TrackBar)
                    continue;
                foreach (Control descendiente in ControlesNavegables(hijo))
                    yield return descendiente;
            }
        }
    }
}

using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace Tostaduria
{
    public static class CatalogoProductos
    {
        private const int LongitudCodigo = 10;

        private static SqlConnection ConexionNueva() =>
            new SqlConnection(ConfiguracionDatos.Cargar().CadenaConexion());

        public static DataTable Listar()
        {
            try
            {
                var dt = new DataTable();
                using var cn = ConexionNueva();
                using var da = new SqlDataAdapter(
                    "SELECT Codigo, Nombre FROM dbo.ProductosEmpaque WHERE Activo = 1 ORDER BY Codigo", cn);
                da.Fill(dt);
                return dt;
            }
            catch (SqlException)
            {
                var dt = new DataTable();
                dt.Columns.Add("Codigo", typeof(string));
                dt.Columns.Add("Nombre", typeof(string));
                foreach (var producto in ReporteCatalogo.Productos)
                    dt.Rows.Add(producto.Codigo, producto.Nombre);
                return dt;
            }
        }

        public static (string Codigo, string Nombre)? Buscar(string codigo)
        {
            codigo = ValidarCodigo(codigo);
            try
            {
                using var cn = ConexionNueva();
                using var cmd = new SqlCommand(
                    "SELECT Codigo, Nombre FROM dbo.ProductosEmpaque WHERE Codigo = @c AND Activo = 1", cn);
                cmd.Parameters.AddWithValue("@c", codigo);
                cn.Open();
                using var r = cmd.ExecuteReader();
                if (r.Read()) return (r.GetString(0), r.GetString(1));
            }
            catch (SqlException) { }

            return ReporteCatalogo.Productos.FirstOrDefault(p =>
                p.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase)) is var producto && producto.Codigo != null
                ? producto : null;
        }

        public static decimal? OnzasRegistradas(string codigo)
        {
            codigo = ValidarCodigo(codigo);
            try
            {
                using var cn = ConexionNueva();
            cn.Open();
            string? columna;
            using (var meta = new SqlCommand(
                "SELECT TOP (1) COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA='dbo' AND TABLE_NAME='ProductosEmpaque' AND COLUMN_NAME IN ('OnzasPorBolsa','OnzasBolsa','Onzas') ORDER BY CASE COLUMN_NAME WHEN 'OnzasPorBolsa' THEN 1 WHEN 'OnzasBolsa' THEN 2 ELSE 3 END", cn))
                columna = meta.ExecuteScalar() as string;
            if (columna == null) return null;
            using var cmd = new SqlCommand($"SELECT TRY_CONVERT(decimal(18,6), [{columna}]) FROM dbo.ProductosEmpaque WHERE Codigo=@c AND Activo=1", cn);
            cmd.Parameters.AddWithValue("@c", codigo);
            object? valor = cmd.ExecuteScalar();
                return valor == null || valor == DBNull.Value ? null : Convert.ToDecimal(valor, CultureInfo.InvariantCulture);
            }
            catch (SqlException) { return null; }
        }

        internal static string ValidarCodigo(string codigo)
        {
            codigo = codigo.Trim();
            if (codigo.Length == 0 || codigo.Length > LongitudCodigo)
                throw new ArgumentException($"Ingrese un código de 1 a {LongitudCodigo} caracteres.");
            return codigo;
        }

        internal static string ValidarNombre(string nombre)
        {
            nombre = nombre.Trim();
            if (nombre.Length == 0 || nombre.Length > 100)
                throw new ArgumentException("Ingrese un nombre de 1 a 100 caracteres.");
            return nombre;
        }

        public static void Agregar(string codigo, string nombre)
        {
            codigo = ValidarCodigo(codigo);
            nombre = ValidarNombre(nombre);
            using var cn = ConexionNueva();
            using var cmd = new SqlCommand(
                "INSERT INTO dbo.ProductosEmpaque (Codigo, Nombre, Activo) VALUES (@codigo, @nombre, 1)", cn);
            cmd.Parameters.Add("@codigo", SqlDbType.VarChar, LongitudCodigo).Value = codigo;
            cmd.Parameters.Add("@nombre", SqlDbType.VarChar, 100).Value = nombre;
            cn.Open();
            try { cmd.ExecuteNonQuery(); }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new InvalidOperationException("Ese código ya existe, incluso si el producto está inactivo. Use otro código.", ex);
            }
        }

        public static void Modificar(string codigo, string nombre)
        {
            codigo = ValidarCodigo(codigo);
            nombre = ValidarNombre(nombre);
            using var cn = ConexionNueva();
            using var cmd = new SqlCommand(
                "UPDATE dbo.ProductosEmpaque SET Nombre = @nombre WHERE Codigo = @codigo AND Activo = 1", cn);
            cmd.Parameters.Add("@codigo", SqlDbType.VarChar, LongitudCodigo).Value = codigo;
            cmd.Parameters.Add("@nombre", SqlDbType.VarChar, 100).Value = nombre;
            cn.Open();
            if (cmd.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("El producto ya no está activo o no existe. Cierre y vuelva a abrir la búsqueda.");
        }

        public static void Desactivar(string codigo)
        {
            codigo = ValidarCodigo(codigo);
            using var cn = ConexionNueva();
            using var cmd = new SqlCommand(
                "UPDATE dbo.ProductosEmpaque SET Activo = 0 WHERE Codigo = @codigo AND Activo = 1", cn);
            cmd.Parameters.Add("@codigo", SqlDbType.VarChar, LongitudCodigo).Value = codigo;
            cn.Open();
            if (cmd.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("El producto ya no está activo o no existe. Cierre y vuelva a abrir la búsqueda.");
        }

        // Lee el peso efectivo de la presentación cuando aparece en el catálogo.
        public static decimal PesoDesdeNombre(string nombre)
        {
            var onz = Regex.Match(nombre, @"(\d+(?:[.,]\d+)?)\s*(ONZ|OZ)\b", RegexOptions.IgnoreCase);
            if (onz.Success) return Num(onz.Groups[1].Value) / 16m;
            var lbs = Regex.Match(nombre, @"(\d+(?:[.,]\d+)?)\s*LBS?\b", RegexOptions.IgnoreCase);
            if (lbs.Success) return Num(lbs.Groups[1].Value);
            var gramos = Regex.Match(nombre, @"(\d+(?:[.,]\d+)?)\s*(GR|G)\b", RegexOptions.IgnoreCase);
            if (gramos.Success) return Num(gramos.Groups[1].Value) / 453.59237m;
            return 0;
        }

        // Peso total de la presentación de catálogo; 0 indica que el nombre no lo especifica.
        public static decimal PesoPorBolsa(string codigo, string nombre) => PesoDesdeNombre(nombre);

        private static decimal Num(string s) =>
            decimal.Parse(s.Replace(',', '.'), CultureInfo.InvariantCulture);
    }
}

using System;
using System.Configuration;
using MySqlConnector;

namespace KioscoAle.Data
{
    /// <summary>
    /// Conexión a MariaDB / MySQL Community. Reemplaza al anterior ConexionMongo
    /// y deja la creación de la base y las tablas a cargo de la aplicación.
    /// </summary>
    public static class ConexionMariaDB
    {
        private const string SqlBase =
            "CREATE DATABASE IF NOT EXISTS KioscoAleDB " +
            "DEFAULT CHARACTER SET utf8mb4 DEFAULT COLLATE utf8mb4_unicode_ci;";

        private const string SqlTablas = @"
CREATE TABLE IF NOT EXISTS productos (
  id            BIGINT AUTO_INCREMENT PRIMARY KEY,
  nombre        VARCHAR(150) NOT NULL,
  codigo_barras VARCHAR(64) NULL,
  categoria     VARCHAR(80) NOT NULL DEFAULT 'Sin categoría',
  unidad        VARCHAR(40) NOT NULL DEFAULT 'Unidad',
  medida        DECIMAL(12,3) NOT NULL DEFAULT 0,
  precio        DECIMAL(12,2) NOT NULL DEFAULT 0,
  cantidad      INT NOT NULL DEFAULT 0,
  foto          LONGBLOB NULL,
  fecha_ingreso DATETIME NOT NULL,
  UNIQUE KEY uk_productos_codigo (codigo_barras),
  KEY idx_productos_nombre (nombre)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS empleados (
  id          BIGINT AUTO_INCREMENT PRIMARY KEY,
  nombre      VARCHAR(120) NOT NULL,
  dni         VARCHAR(30) NOT NULL,
  activo      TINYINT(1) NOT NULL DEFAULT 1,
  fecha_alta  DATETIME NOT NULL,
  UNIQUE KEY uk_empleados_dni (dni)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS ventas (
  id                 BIGINT AUTO_INCREMENT PRIMARY KEY,
  numero             INT NOT NULL,
  fecha              DATETIME NOT NULL,
  total              DECIMAL(12,2) NOT NULL DEFAULT 0,
  cantidad_articulos INT NOT NULL DEFAULT 0,
  unidades           DECIMAL(12,3) NOT NULL DEFAULT 0,
  empleado_id        BIGINT NULL,
  empleado_nombre    VARCHAR(120) NOT NULL DEFAULT 'Administrador',
  comision           DECIMAL(12,2) NOT NULL DEFAULT 0,
  UNIQUE KEY uk_ventas_numero (numero),
  KEY idx_ventas_fecha (fecha),
  KEY idx_ventas_empleado (empleado_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS venta_items (
  id              BIGINT AUTO_INCREMENT PRIMARY KEY,
  venta_id        BIGINT NOT NULL,
  codigo_barras   VARCHAR(64) NULL,
  id_producto     BIGINT NULL,
  nombre          VARCHAR(150) NOT NULL,
  categoria       VARCHAR(80) NOT NULL DEFAULT '',
  unidad          VARCHAR(40) NOT NULL DEFAULT 'Unidad',
  medida          DECIMAL(12,3) NOT NULL DEFAULT 0,
  precio_unitario DECIMAL(12,2) NOT NULL DEFAULT 0,
  cantidad        DECIMAL(12,3) NOT NULL DEFAULT 1,
  KEY idx_items_venta (venta_id),
  KEY idx_items_codigo (codigo_barras),
  CONSTRAINT fk_items_venta FOREIGN KEY (venta_id)
    REFERENCES ventas(id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";

        /// <summary>Cadena leída de App.config (clave MariaDbConnectionString).</summary>
        public static string CadenaConexion
        {
            get
            {
                string cadena = ConfigurationManager.AppSettings["MariaDbConnectionString"];
                if (string.IsNullOrWhiteSpace(cadena))
                    cadena = "Server=127.0.0.1;Port=3306;Database=KioscoAleDB;Uid=root;Pwd=;CharSet=utf8mb4;";
                return cadena;
            }
        }

        /// <summary>Nombre de la base (clave MariaDbDatabase).</summary>
        public static string NombreBaseDatos
        {
            get
            {
                string nombre = ConfigurationManager.AppSettings["MariaDbDatabase"];
                return string.IsNullOrWhiteSpace(nombre) ? "KioscoAleDB" : nombre;
            }
        }

        /// <summary>Último error de conexión/inicialización, o null si está todo bien.</summary>
        public static string UltimoError { get; private set; }

        /// <summary>Devuelve una conexión nueva (el llamador debe disposingarla).</summary>
        public static MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(CadenaConexion);
        }

        /// <summary>Crea la base y las tablas si todavía no existen.</summary>
        public static bool Inicializar()
        {
            try
            {
                using (MySqlConnection sinBase = new MySqlConnection(SinBase(CadenaConexion)))
                {
                    sinBase.Open();
                    using (MySqlCommand cmd = sinBase.CreateCommand())
                    {
                        cmd.CommandText = "CREATE DATABASE IF NOT EXISTS `" +
                                          NombreBaseDatos.Replace("`", "``") +
                                          "` DEFAULT CHARACTER SET utf8mb4 " +
                                          "DEFAULT COLLATE utf8mb4_unicode_ci;";
                        cmd.ExecuteNonQuery();
                    }
                }

                using (MySqlConnection conexion = ObtenerConexion())
                {
                    conexion.Open();
                    foreach (string bloque in SqlTablas.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        string sql = bloque.Trim();
                        if (sql.Length == 0) continue;
                        using (MySqlCommand cmd = conexion.CreateCommand())
                        {
                            cmd.CommandText = sql;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Migración: bases creadas antes de las fotos no tienen
                    // esta columna. CREATE TABLE IF NOT EXISTS no la agrega.
                    AsegurarColumnaFoto(conexion);
                }

                UltimoError = null;
                return true;
            }
            catch (Exception ex)
            {
                UltimoError = ex.Message;
                return false;
            }
        }

        /// <summary>Prueba rápida de conexión; devuelve el error en texto.</summary>
        public static bool Probar(out string error)
        {
            error = null;
            try
            {
                using (MySqlConnection conexion = ObtenerConexion())
                {
                    conexion.Open();
                }
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        private static void AsegurarColumnaFoto(MySqlConnection conexion)
        {
            using (MySqlCommand cmd = conexion.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT COUNT(*) FROM information_schema.COLUMNS " +
                    "WHERE TABLE_SCHEMA=@base AND TABLE_NAME='productos' AND COLUMN_NAME='foto';";
                cmd.Parameters.AddWithValue("@base", NombreBaseDatos);
                if (Convert.ToInt32(cmd.ExecuteScalar()) > 0) return;
            }

            using (MySqlCommand cmd = conexion.CreateCommand())
            {
                cmd.CommandText = "ALTER TABLE productos ADD COLUMN foto LONGBLOB NULL AFTER cantidad;";
                cmd.ExecuteNonQuery();
            }
        }

        private static string SinBase(string cadena)
        {
            string[] partes = cadena.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            string resultado = string.Empty;
            foreach (string parte in partes)
            {
                if (parte.Trim().StartsWith("Database=", StringComparison.OrdinalIgnoreCase))
                    continue;
                if (parte.Trim().StartsWith("Initial Catalog=", StringComparison.OrdinalIgnoreCase))
                    continue;
                resultado += (resultado.Length == 0 ? string.Empty : ";") + parte;
            }
            return resultado;
        }
    }
}

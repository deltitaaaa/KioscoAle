using System;
using System.Collections.Generic;
using MySqlConnector;

namespace KioscoAle.Data
{
    /// <summary>Acceso a datos de empleados en MariaDB (tabla "empleados").</summary>
    public class EmpleadoRepository
    {
        private const string Columnas = "id,nombre,dni,activo,fecha_alta";

        /// <summary>Busca por DNI; si soloActivos es true ignora los dados de baja.</summary>
        public EmpleadoInfo BuscarPorDni(string dni, bool soloActivos)
        {
            if (string.IsNullOrWhiteSpace(dni)) return null;

            using (MySqlConnection c = ConexionMariaDB.ObtenerConexion())
            using (MySqlCommand cmd = c.CreateCommand())
            {
                cmd.CommandText = "SELECT " + Columnas + " FROM empleados WHERE dni=@dni" +
                                  (soloActivos ? " AND activo=1" : string.Empty) + " LIMIT 1;";
                cmd.Parameters.AddWithValue("@dni", dni.Trim());
                c.Open();
                using (MySqlDataReader r = cmd.ExecuteReader())
                    return r.Read() ? Leer(r) : null;
            }
        }

        public bool ExisteDni(string dni)
        {
            return BuscarPorDni(dni, false) != null;
        }

        public List<EmpleadoInfo> Listar()
        {
            List<EmpleadoInfo> lista = new List<EmpleadoInfo>();
            using (MySqlConnection c = ConexionMariaDB.ObtenerConexion())
            using (MySqlCommand cmd = c.CreateCommand())
            {
                cmd.CommandText = "SELECT " + Columnas + " FROM empleados ORDER BY nombre, id;";
                c.Open();
                using (MySqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read()) lista.Add(Leer(r));
                }
            }
            return lista;
        }

        /// <summary>Inserta un empleado y devuelve su ID autoincremental.</summary>
        public long Insertar(EmpleadoInfo e)
        {
            using (MySqlConnection c = ConexionMariaDB.ObtenerConexion())
            using (MySqlCommand cmd = c.CreateCommand())
            {
                cmd.CommandText =
                    "INSERT INTO empleados (nombre,dni,activo,fecha_alta) " +
                    "VALUES (@nombre,@dni,@activo,@fecha);";
                cmd.Parameters.AddWithValue("@nombre", e.Nombre ?? string.Empty);
                cmd.Parameters.AddWithValue("@dni", e.DNI ?? string.Empty);
                cmd.Parameters.AddWithValue("@activo", e.Activo ? 1 : 0);
                cmd.Parameters.AddWithValue("@fecha", e.FechaAlta);
                c.Open();
                cmd.ExecuteNonQuery();
                return Convert.ToInt64(cmd.LastInsertedId);
            }
        }

        /// <summary>Activa o da de baja a un empleado por su ID.</summary>
        public void CambiarEstado(long id, bool activo)
        {
            using (MySqlConnection c = ConexionMariaDB.ObtenerConexion())
            using (MySqlCommand cmd = c.CreateCommand())
            {
                cmd.CommandText = "UPDATE empleados SET activo=@activo WHERE id=@id;";
                cmd.Parameters.AddWithValue("@activo", activo ? 1 : 0);
                cmd.Parameters.AddWithValue("@id", id);
                c.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static EmpleadoInfo Leer(MySqlDataReader r)
        {
            return new EmpleadoInfo
            {
                Id = r.GetInt64("id"),
                Nombre = r.GetString("nombre"),
                DNI = r.GetString("dni"),
                Activo = r.GetInt32("activo") != 0,
                FechaAlta = r.GetDateTime("fecha_alta")
            };
        }
    }
}

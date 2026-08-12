using Microsoft.Data.SqlClient;
using Dapper;

namespace TP_LOGINN.Models
{
    public class BD
    {
        private static string _connectionString =
            @"Server=localhost;Database=TPSESIONES;Trusted_Connection=True;TrustServerCertificate=True;";

        private SqlConnection conexion;

        public BD()
        {
            conexion = new SqlConnection(_connectionString);
        }

        private void AbrirConexion()
        {
            if (conexion.State != System.Data.ConnectionState.Open)
            {
                conexion.Open();
            }
        }

        private void CerrarConexion()
        {
            if (conexion.State != System.Data.ConnectionState.Closed)
            {
                conexion.Close();
            }
        }

        public Usuario BuscarUsuario(string nombreUsuario)
        {
            AbrirConexion();

            string sql = "SELECT * FROM Usuario WHERE NombreUsuario = @pNombreUsuario";

            Usuario usuario = conexion.QueryFirstOrDefault<Usuario>(
                sql,
                new { pNombreUsuario = nombreUsuario }
            );

            CerrarConexion();

            return usuario;
        }

        public Usuario Login(string nombreUsuario, string contrasenia)
        {
            AbrirConexion();

            string sql = "SELECT * FROM Usuario WHERE NombreUsuario = @pNombreUsuario AND Contrasenia = @pContrasenia";

            Usuario usuario = conexion.QueryFirstOrDefault<Usuario>(
                sql,
                new
                {
                    pNombreUsuario = nombreUsuario,
                    pContrasenia = contrasenia
                }
            );

            CerrarConexion();

            return usuario;
        }

        public void RegistrarUsuario(Usuario usuario)
        {
            AbrirConexion();

            string sql = @"INSERT INTO Usuario
                           (NombreUsuario, Contrasenia, Nombre, Apellido, TipoUsuario)
                           VALUES
                           (@NombreUsuario, @Contrasenia, @Nombre, @Apellido, @TipoUsuario)";

            conexion.Execute(sql, usuario);

            CerrarConexion();
        }

        public Usuario BuscarUsuarioPorId(int id)
        {
            AbrirConexion();

            string sql = "SELECT * FROM Usuario WHERE Id = @pId";

            Usuario usuario = conexion.QueryFirstOrDefault<Usuario>(
                sql,
                new { pId = id }
            );

            CerrarConexion();

            return usuario;
        }
    }
}
using Microsoft.Data.SqlClient;
using Dapper;

namespace TP_LOGINN.Models
{
    public class BD
    {
        private string conexionString =
            @"Server=localhost;Database=TPSESIONES;Trusted_Connection=True;TrustServerCertificate=True;";

        private SqlConnection conexion;

        public BD()
        {
            conexion = new SqlConnection(conexionString);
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

            string sql = "SELECT * FROM Usuario WHERE NombreUsuario = @NombreUsuario";

            Usuario usuario = conexion.QueryFirstOrDefault<Usuario>(
                sql,
                new
                {
                    NombreUsuario = nombreUsuario
                }
            );

            CerrarConexion();

            return usuario;
        }

        public Usuario Login(string nombreUsuario, string contrasenia)
        {
            AbrirConexion();

            string sql = @"SELECT * FROM Usuario 
                           WHERE NombreUsuario = @NombreUsuario 
                           AND Contrasenia = @Contrasenia";

            Usuario usuario = conexion.QueryFirstOrDefault<Usuario>(
                sql,
                new
                {
                    NombreUsuario = nombreUsuario,
                    Contrasenia = contrasenia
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

            string sql = "SELECT * FROM Usuario WHERE Id = @Id";

            Usuario usuario = conexion.QueryFirstOrDefault<Usuario>(
                sql,
                new
                {
                    Id = id
                }
            );

            CerrarConexion();

            return usuario;
        }

        public bool CambiarContrasenia(int idUsuario, string contraseniaActual, string nuevaContrasenia)
        {
            AbrirConexion();

            string sql = @"UPDATE Usuario
                           SET Contrasenia = @NuevaContrasenia
                           WHERE Id = @IdUsuario AND Contrasenia = @ContraseniaActual";

            int filasAfectadas = conexion.Execute(
                sql,
                new
                {
                    IdUsuario = idUsuario,
                    ContraseniaActual = contraseniaActual,
                    NuevaContrasenia = nuevaContrasenia
                }
            );

            CerrarConexion();

            return filasAfectadas > 0;
        }
    }
}
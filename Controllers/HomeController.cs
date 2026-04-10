using Login.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Diagnostics;

namespace Login.Controllers
{
    public class HomeController : Controller

    {
        private readonly string connectionString;
        public HomeController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Usuario user)
        {
            bool usuarioValido = false;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string sql = "SELECT COUNT(*) FROM Usuarios WHERE email = @Email AND contraseña = @Contraseña";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Email", user.email);
                    cmd.Parameters.AddWithValue("@Contraseña", user.contraseña);

                    int count = (int)cmd.ExecuteScalar();

                    if (count > 0)
                    {
                        usuarioValido = true;
                    }
                }
            }

            if (usuarioValido)
            {
                HttpContext.Session.SetString("usuario", user.email);
                return RedirectToAction("Usuarios");
            }
            else
            {
                ViewBag.Error = "Usuario o contraseña incorrectos";
                return View();
            }
        }

        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Registro(Usuario user)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string checkSql = "SELECT COUNT(*) FROM Usuarios WHERE email = @Email";

                using (SqlCommand checkCmd = new SqlCommand(checkSql, con))
                {
                    checkCmd.Parameters.AddWithValue("@Email", user.email);

                    int existe = (int)checkCmd.ExecuteScalar();

                    if (existe > 0)
                    {
                        ViewBag.Error = "El usuario ya existe";
                        return View();
                    }
                }

                string insertSql = @"INSERT INTO Usuarios 
                                    (nombre, apellidos, email, contraseña, dni, telefono) 
                                    VALUES 
                                    (@nombre, @apellidos, @email, @contraseña, @dni, @telefono)";

                using (SqlCommand cmd = new SqlCommand(insertSql, con))
                {
                    cmd.Parameters.AddWithValue("@nombre", user.nombre);
                    cmd.Parameters.AddWithValue("@apellidos", user.apellidos);
                    cmd.Parameters.AddWithValue("@email", user.email);
                    cmd.Parameters.AddWithValue("@contraseña", user.contraseña);
                    cmd.Parameters.AddWithValue("@dni", user.dni);
                    cmd.Parameters.AddWithValue("@telefono", user.telefono);

                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToAction("Login");
        }

        public IActionResult Usuarios()
        {
            if (HttpContext.Session.GetString("usuario") == null)
            {
                return RedirectToAction("Login");
            }

            List<Usuario> lista = new List<Usuario>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string sql = "SELECT * FROM Usuarios";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Usuario
                        {
                            id = (int)reader["id"],
                            nombre = reader["nombre"].ToString(),
                            apellidos = reader["apellidos"].ToString(),
                            email = reader["email"].ToString(),
                            contraseña = reader["contraseña"].ToString(),
                            dni = reader["dni"].ToString(),
                            telefono = reader["telefono"].ToString()
                        });
                    }
                }
            }

            return View("List", lista);
        }

        public IActionResult CambiarPassword()
        {
            if (HttpContext.Session.GetString("usuario") == null)
            {
                return RedirectToAction("Login");
            }

            return View();
        }

        [HttpPost]
        public IActionResult CambiarPassword(string nuevaPassword)
        {
            string email = HttpContext.Session.GetString("usuario");

            if (email == null)
            {
                return RedirectToAction("Login");
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string sql = "UPDATE Usuarios SET contraseña = @pass WHERE email = @email";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@pass", nuevaPassword);
                    cmd.Parameters.AddWithValue("@email", email);

                    cmd.ExecuteNonQuery();
                }
            }

            ViewBag.Mensaje = "Contraseña actualizada";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace MonchApp.Pages
{
    public class DashboardModel : PageModel
    {
        private readonly ILogger<DashboardModel> _logger;
        private readonly IConfiguration _configuration;

        public List<Restaurante> Restaurantes { get; set; }

        [BindProperty]
        public Restaurante Restaurante { get; set; }

        public DashboardModel(ILogger<DashboardModel> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public async Task OnGetAsync()
        {
            Restaurantes = new List<Restaurante>();

            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"SELECT RestauranteId, Nombre, Descripcion, Direccion, Telefono, Activo 
                                 FROM Restaurantes";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        Restaurantes.Add(new Restaurante
                        {
                            RestauranteId = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2),
                            Direccion = reader.GetString(3),
                            Telefono = reader.IsDBNull(4) ? null : reader.GetString(4),
                            Activo = reader.GetBoolean(5)
                        });
                    }
                }
            }
        }

        public async Task<IActionResult> OnPostCrearRestauranteAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"INSERT INTO Restaurantes
                                (Nombre, Descripcion, Direccion, Telefono, Activo)
                                VALUES
                                (@Nombre, @Descripcion, @Direccion, @Telefono, @Activo)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Nombre", Restaurante.Nombre);
                    command.Parameters.AddWithValue("@Descripcion", (object?)Restaurante.Descripcion ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Direccion", Restaurante.Direccion);
                    command.Parameters.AddWithValue("@Telefono", (object?)Restaurante.Telefono ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Activo", Restaurante.Activo);

                    await command.ExecuteNonQueryAsync();
                }
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostActualizarRestauranteAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"UPDATE Restaurantes
                                SET Nombre = @Nombre,
                                    Descripcion = @Descripcion,
                                    Direccion = @Direccion,
                                    Telefono = @Telefono,
                                    Activo = @Activo
                                WHERE RestauranteId = @RestauranteId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@RestauranteId", Restaurante.RestauranteId);
                    command.Parameters.AddWithValue("@Nombre", Restaurante.Nombre);
                    command.Parameters.AddWithValue("@Descripcion", (object?)Restaurante.Descripcion ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Direccion", Restaurante.Direccion);
                    command.Parameters.AddWithValue("@Telefono", (object?)Restaurante.Telefono ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Activo", Restaurante.Activo);

                    await command.ExecuteNonQueryAsync();
                }
            }

            return RedirectToPage();
        }
    }

    public class Restaurante
    {
        public int RestauranteId { get; set; }

        public string Nombre { get; set; }

        public string? Descripcion { get; set; }

        public string Direccion { get; set; }

        public string? Telefono { get; set; }

        public bool Activo { get; set; }
    }
}

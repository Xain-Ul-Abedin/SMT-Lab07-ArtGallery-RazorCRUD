using ArtGalleryRazorCRUD.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace ArtGalleryRazorCRUD.Pages.Artworks
{
    public class IndexModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public IndexModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public List<Artwork> Artworks { get; set; } = new();

        public void OnGet()
        {
            string cs = _configuration.GetConnectionString("DefaultConnection")!;
            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query = "SELECT * FROM dbo.Artworks ORDER BY Id DESC";
            using SqlCommand cmd = new SqlCommand(query, con);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Artworks.Add(new Artwork
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Title = reader["Title"] as string ?? string.Empty,
                    ArtistName = reader["ArtistName"] as string ?? string.Empty,
                    Medium = reader["Medium"] as string ?? string.Empty,
                    Dimensions = reader["Dimensions"] as string ?? string.Empty,
                    Price = (decimal)reader["Price"],
                    Status = reader["Status"] as string ?? "AVAILABLE"
                });
            }
        }
    }
}

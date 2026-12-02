using ArtGalleryRazorCRUD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace ArtGalleryRazorCRUD.Pages.Artworks
{
    public class DeleteModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public DeleteModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public Artwork Artwork { get; set; } = new();

        public IActionResult OnGet(int id)
        {
            string cs = _configuration.GetConnectionString("DefaultConnection")!;
            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query = "SELECT * FROM dbo.Artworks WHERE Id = @Id";
            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", id);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (!reader.Read())
                return NotFound();

            Artwork = new Artwork
            {
                Id = (int)reader["Id"],
                Title = reader["Title"] as string ?? string.Empty,
                ArtistName = reader["ArtistName"] as string ?? string.Empty,
                Medium = reader["Medium"] as string ?? string.Empty,
                Dimensions = reader["Dimensions"] as string ?? string.Empty,
                Price = (decimal)reader["Price"],
                Status = reader["Status"] as string ?? "AVAILABLE"
            };

            return Page();
        }

        public IActionResult OnPost(int id)
        {
            string cs = _configuration.GetConnectionString("DefaultConnection")!;
            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query = "DELETE FROM dbo.Artworks WHERE Id = @Id";
            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", id);

            int rows = cmd.ExecuteNonQuery();
            if (rows == 0)
                return NotFound();

            return RedirectToPage("Index");
        }
    }
}

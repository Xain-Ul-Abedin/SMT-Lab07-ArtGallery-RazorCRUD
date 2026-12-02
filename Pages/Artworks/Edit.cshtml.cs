using ArtGalleryRazorCRUD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace ArtGalleryRazorCRUD.Pages.Artworks
{
    public class EditModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public EditModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [BindProperty]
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

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            string cs = _configuration.GetConnectionString("DefaultConnection")!;
            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query = @"
                UPDATE dbo.Artworks SET
                    Title = @Title,
                    ArtistName = @ArtistName,
                    Medium = @Medium,
                    Dimensions = @Dimensions,
                    Price = @Price,
                    Status = @Status
                WHERE Id = @Id";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", Artwork.Id);
            cmd.Parameters.AddWithValue("@Title", Artwork.Title);
            cmd.Parameters.AddWithValue("@ArtistName", Artwork.ArtistName);
            cmd.Parameters.AddWithValue("@Medium", Artwork.Medium);
            cmd.Parameters.AddWithValue("@Dimensions", Artwork.Dimensions);
            cmd.Parameters.AddWithValue("@Price", Artwork.Price);
            cmd.Parameters.AddWithValue("@Status", Artwork.Status);

            int rows = cmd.ExecuteNonQuery();
            if (rows == 0)
                return NotFound();

            return RedirectToPage("Index");
        }
    }
}

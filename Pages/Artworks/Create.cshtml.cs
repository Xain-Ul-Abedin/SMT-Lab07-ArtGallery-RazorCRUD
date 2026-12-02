using ArtGalleryRazorCRUD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace ArtGalleryRazorCRUD.Pages.Artworks
{
    public class CreateModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public CreateModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [BindProperty]
        public Artwork Artwork { get; set; } = new();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            string cs = _configuration.GetConnectionString("DefaultConnection")!;
            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query = @"
                INSERT INTO dbo.Artworks (Title, ArtistName, Medium, Dimensions, Price, Status)
                VALUES (@Title, @ArtistName, @Medium, @Dimensions, @Price, @Status)";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Title", Artwork.Title);
            cmd.Parameters.AddWithValue("@ArtistName", Artwork.ArtistName);
            cmd.Parameters.AddWithValue("@Medium", Artwork.Medium);
            cmd.Parameters.AddWithValue("@Dimensions", Artwork.Dimensions);
            cmd.Parameters.AddWithValue("@Price", Artwork.Price);
            cmd.Parameters.AddWithValue("@Status", Artwork.Status);

            cmd.ExecuteNonQuery();
            return RedirectToPage("Index");
        }
    }
}

using Microsoft.Data.SqlClient;

namespace ArtGalleryRazorCRUD.Data
{
    public static class DbInitializer
    {
        public static void EnsureDatabaseCreated(IConfiguration configuration)
        {
            string targetCs = configuration.GetConnectionString("DefaultConnection")!;
            var builder = new SqlConnectionStringBuilder(targetCs)
            {
                InitialCatalog = "master"
            };

            using (SqlConnection masterCon = new SqlConnection(builder.ConnectionString))
            {
                masterCon.Open();
                string createDbSql = @"
                    IF DB_ID('Lab07ArtGalleryDB') IS NULL
                    CREATE DATABASE Lab07ArtGalleryDB;";
                using SqlCommand cmd = new SqlCommand(createDbSql, masterCon);
                cmd.ExecuteNonQuery();
            }

            using (SqlConnection con = new SqlConnection(targetCs))
            {
                con.Open();
                string createTableSql = @"
                    IF OBJECT_ID('dbo.Artworks', 'U') IS NULL
                    BEGIN
                        CREATE TABLE [dbo].[Artworks]
                        (
                            [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
                            [Title] NVARCHAR(100) NOT NULL,
                            [ArtistName] NVARCHAR(100) NOT NULL,
                            [Medium] NVARCHAR(50) NOT NULL,
                            [Dimensions] NVARCHAR(50) NOT NULL,
                            [Price] DECIMAL(10, 2) NOT NULL,
                            [Status] NVARCHAR(30) NOT NULL
                        );
                    END";
                using (SqlCommand tblCmd = new SqlCommand(createTableSql, con))
                {
                    tblCmd.ExecuteNonQuery();
                }

                using (SqlCommand countCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Artworks", con))
                {
                    int count = (int)countCmd.ExecuteScalar()!;
                    if (count == 0)
                    {
                        string seedSql = @"
                            INSERT INTO dbo.Artworks (Title, ArtistName, Medium, Dimensions, Price, Status)
                            VALUES
                            ('Midnight Calligraphic Reverie', 'Sadequain Naqvi', 'Oil on Canvas', '36 x 48 in', 850.00, 'AVAILABLE'),
                            ('Monsoon Horizon', 'Zainab Vance', 'Acrylic', '24 x 36 in', 420.00, 'AVAILABLE'),
                            ('Indus Twilight', 'Anna Molka', 'Oil on Canvas', '30 x 40 in', 610.00, 'RESERVED'),
                            ('Walled City Heritage', 'A.R. Chughtai', 'Watercolor', '18 x 24 in', 340.00, 'SOLD');";
                        using SqlCommand seedCmd = new SqlCommand(seedSql, con);
                        seedCmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}

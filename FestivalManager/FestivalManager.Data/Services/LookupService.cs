using Microsoft.Data.SqlClient;
using FestivalManager.Data.Common;
using FestivalManager.Data.Entities;

namespace FestivalManager.Data.Services
{
    /// <summary>
    /// Data access for the fixed reference lists (Genres and Categories)
    /// used to fill the check lists on the participant form.
    /// </summary>
    public class LookupService
    {
        /// <summary>
        /// Returns all genres ordered by name (alphabetical order is easier to scan in the list).
        /// </summary>
        public List<Genre> GetAllGenres()
        {
            var results = new List<Genre>();
            string query = @"SELECT Id, Name
                              FROM Genres
                              ORDER BY Name";
            using (SqlConnection connection = new SqlConnection(Configs.ConnectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    // One Genre object per row
                    while (reader.Read())
                    {
                        var genre = new Genre
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Name = reader.GetString(reader.GetOrdinal("Name"))
                        };
                        results.Add(genre);
                    }

                }
            }
            return results;
        }
        /// <summary>
        /// Returns all product categories ordered by name.
        /// </summary>
        public List<Category> GetAllCategories()
        {
            var results = new List<Category>();
            string query = @"SELECT Id, Name
                             FROM Categories
                             ORDER BY Name";
            using (SqlConnection connection = new SqlConnection(Configs.ConnectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    // One Category object per row
                    while (reader.Read())
                    {
                        var category = new Category
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Name = reader.GetString(reader.GetOrdinal("Name"))
                        };
                        results.Add(category);
                    }
                }

            }
            return results;
        }

    }
}

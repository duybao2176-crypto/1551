using Microsoft.Data.SqlClient;
using FestivalManager.Data.Common;
using FestivalManager.Data.Entities;

namespace FestivalManager.Data.Services
{
    /// <summary>
    /// Data access for table PersonRoles. Contains all SQL for roles.
    /// Roles are read-only reference data (loaded by sampledata.sql).
    /// </summary>
    public class PersonRoleService
    {
        /// <summary>Returns all roles ordered by Id (Performer, Crew, Vendor), the business order.</summary>
        public List<PersonRole> GetAll()
        {
            var results = new List<PersonRole>();

            string query = @"SELECT Id, Name, Description
                             FROM PersonRoles
                             ORDER BY Id";

            using (SqlConnection connection = new SqlConnection(Configs.ConnectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        // Description may be NULL in the database, so check before reading it
                        var role = new PersonRole
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Name = reader.GetString(reader.GetOrdinal("Name")),
                            Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                                ? null
                                : reader.GetString(reader.GetOrdinal("Description"))
                        };
                        results.Add(role);
                    }
                }
            }
            return results;
        }
    }
}
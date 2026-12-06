using FestivalManager.Data.Entities;
using FestivalManager.Data.Services;

namespace FestivalManager.BusinessLogic.Services
{
    /// <summary>
    /// Business layer for participant roles (Performer, Crew, Vendor).
    /// Roles are fixed reference data, so this controller only reads them.
    /// </summary>
    public class PersonRoleController
    {
        // The data service that holds the SQL for the PersonRoles table
        private readonly PersonRoleService _personRoleService = new PersonRoleService();

        /// <summary>Returns all roles, used to fill the role drop-down lists.</summary>
        public List<PersonRole> GetAll()
        {
            return _personRoleService.GetAll();
        }
    }
}

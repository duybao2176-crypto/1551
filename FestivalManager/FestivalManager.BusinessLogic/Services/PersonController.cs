using System.Globalization;
using System.Text;
using FestivalManager.BusinessLogic.Common;
using FestivalManager.Data.Entities;
using FestivalManager.Data.Services;

namespace FestivalManager.BusinessLogic.Services
{
    /// <summary>
    /// Business layer (Controller in MVC) for participants.
    /// The forms only talk to this class; it applies the business rules
    /// (clean input, validation, unique email, ID must exist), calls the data layer
    /// (PersonService) and turns every outcome or error into an OperationResult
    /// with a message the user can understand. It contains no SQL.
    /// </summary>
    public class PersonController
    {
        // Data services (the only classes that contain SQL)
        private readonly PersonService _personService = new PersonService();
        private readonly LookupService _lookupService = new LookupService();

        /// <summary>Returns all participants.</summary>
        public List<Person> GetAll()
        {
            return _personService.GetAll();
        }

        /// <summary>Returns participants of one role.</summary>
        public List<Person> GetByRole(int roleId)
        {
            return _personService.GetByRole(roleId);
        }

        /// <summary>Returns one participant, or null if the Id does not exist (the form shows "does not exist").</summary>
        public Person? GetById(int id)
        {
            return _personService.GetById(id);
        }

        /// <summary>
        /// Soft-deletes a participant by Id and returns a message for the user.
        /// A missing or already deleted Id is reported instead of failing silently.
        /// </summary>
        public OperationResult Delete(int id)
        {
            try
            {
                // false = no row was changed: the Id does not exist or was already deleted
                bool deleted = _personService.Delete(id);
                if (!deleted)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = $"Person with ID {id} does not exist."
                    };
                }
                return new OperationResult
                {
                    Success = true,
                    Message = $"Person with ID {id} was deleted successfully."
                };
            }
            catch (Exception ex)
            {
                // Database errors (e.g. server not running) become a message instead of a crash
                return new OperationResult
                {
                    Success = false,
                    Message = "Could not delete the person. Please check the database connection. (" + ex.Message + ")"
                };
            }
        }
        /// <summary>
        /// Extension: searches participants by part of their name or email, optionally inside one role.
        /// showDeleted = true searches the deleted participants (for Restore).
        /// An empty keyword means "no text filter".
        /// </summary>
        public List<Person> Search(int? roleId, string? keyword, bool showDeleted)
        {
            // Business rule: ignore spaces around the keyword; an empty keyword switches the text filter off
            string? cleanKeyword = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim();
            return _personService.Search(roleId, cleanKeyword, showDeleted);
        }

        /// <summary>
        /// Extension: restores a soft-deleted participant by Id and returns a message for the user.
        /// This is possible because Delete is a soft delete: the data was never removed.
        /// </summary>
        public OperationResult Restore(int id)
        {
            try
            {
                // false = no row changed: the Id does not exist or the person is not deleted
                bool restored = _personService.Restore(id);
                if (!restored)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = $"Person with ID {id} is not in the list of deleted participants."
                    };
                }
                return new OperationResult
                {
                    Success = true,
                    Message = $"Person with ID {id} was restored successfully."
                };
            }
            catch (Exception ex)
            {
                // Database errors become a message instead of a crash
                return new OperationResult
                {
                    Success = false,
                    Message = "Could not restore the person. Please check the database connection. (" + ex.Message + ")"
                };
            }
        }

        /// <summary>
        /// Extension: exports the given participants to a CSV file that opens in Excel.
        /// Uses file output with a StreamWriter (File Input and Output, lecture L08).
        /// The file is UTF-8 with a byte order mark so Vietnamese names display correctly,
        /// and every role-specific value has its own column.
        /// </summary>
        public OperationResult ExportToCsv(List<Person> people, string filePath)
        {
            // Business rule: an empty list is reported instead of creating an empty file
            if (people.Count == 0)
            {
                return new OperationResult { Success = false, Message = "There are no participants to export." };
            }

            try
            {
                // "using" closes the file even if an error happens while writing
                using (StreamWriter writer = new StreamWriter(filePath, false, new UTF8Encoding(true)))
                {
                    // Header row
                    writer.WriteLine("Id,FullName,Role,Telephone,Email,Fee,HourlyRate,EmploymentType,WeeklyHours,Genres,Categories");

                    foreach (Person person in people)
                    {
                        // Columns that do not belong to the person's role stay empty
                        string fee = string.Empty;
                        string hourlyRate = string.Empty;
                        string employmentType = string.Empty;
                        string weeklyHours = string.Empty;
                        string genres = string.Empty;
                        string categories = string.Empty;

                        if (person is Performer performer)
                        {
                            // InvariantCulture: numbers always use "." as decimal point, whatever the computer's language
                            fee = performer.Fee.ToString(CultureInfo.InvariantCulture);
                            genres = string.Join("; ", performer.Genres.Select(g => g.Name));
                        }
                        else if (person is Crew crew)
                        {
                            hourlyRate = crew.HourlyRate.ToString(CultureInfo.InvariantCulture);
                            employmentType = crew.EmploymentType.ToString();
                            weeklyHours = crew.WeeklyHours.ToString();
                        }
                        else if (person is Vendor vendor)
                        {
                            categories = string.Join("; ", vendor.Categories.Select(c => c.Name));
                        }

                        string[] fields =
                        {
                            person.Id.ToString(), person.FullName, person.GetType().Name, person.Telephone, person.Email,
                            fee, hourlyRate, employmentType, weeklyHours, genres, categories
                        };
                        writer.WriteLine(string.Join(",", fields.Select(EscapeCsvField)));
                    }
                }

                return new OperationResult
                {
                    Success = true,
                    Message = $"{people.Count} participant(s) exported to {Path.GetFileName(filePath)}."
                };
            }
            catch (IOException ex)
            {
                // e.g. the file is open in Excel
                return new OperationResult
                {
                    Success = false,
                    Message = "Could not write the file. Close it if it is open in another program and try again. (" + ex.Message + ")"
                };
            }
            catch (UnauthorizedAccessException)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = "You do not have permission to save a file in this location. Please choose another folder."
                };
            }
        }

        /// <summary>
        /// Makes one value safe for CSV: a value that contains a comma, a quote or a line break
        /// is wrapped in quotes, and quotes inside it are doubled (standard CSV rule),
        /// so it stays in one column.
        /// </summary>
        private static string EscapeCsvField(string value)
        {
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }
            return value;
        }

        /// <summary>Returns all genres for the Performer checklist.</summary>
        public List<Genre> GetAllGenres()
        {
            return _lookupService.GetAllGenres();
        }

        /// <summary>Returns all product categories for the Vendor checklist.</summary>
        public List<Category> GetAllCategories()
        {
            return _lookupService.GetAllCategories();
        }

        /// <summary>
        /// Adds a new participant after applying business rules:
        /// clean the input, validate, and reject duplicate emails.
        /// </summary>
        public OperationResult Create(Person person)
        {
            // 1. Clean the input: remove extra spaces; emails are compared in lower case
            //    so "An@Mail.com" and "an@mail.com" count as the same email
            person.FullName = person.FullName.Trim();
            person.Telephone = person.Telephone.Trim();
            person.Email = person.Email.Trim().ToLower();

            // 2. Validate (Entity rules). Polymorphism: the correct Validate() of the subclass runs.
            //    All errors are returned together, one per line.
            List<string> errors = person.Validate();
            if (errors.Count > 0)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = string.Join("\n", errors)
                };
            }

            try
            {
                // 3. Business rule: email must be unique (needs the database, so it is checked here, not in the entity)
                if (_personService.EmailExists(person.Email, null))
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = "Email already exists (including deleted records)."
                    };
                }

                // 4. Save (one transaction in the data layer) and report the Id given by the database
                int newId = _personService.Create(person);
                return new OperationResult
                {
                    Success = true,
                    Message = $"Participant added successfully with ID {newId}."
                };
            }
            catch (Exception ex)
            {
                return new OperationResult
                {
                    Success = false,
                    // Database errors become a message instead of a crash
                    Message = "Could not save the participant. Please check the database connection. (" + ex.Message + ")"
                };
            }
        }
        /// <summary>
        /// Updates an existing participant after applying the same business rules as Create.
        /// The email may stay the same (the person's own record is excluded from the duplicate check).
        /// </summary>
        public OperationResult Update(Person person)
        {
            // 1. Clean the input (same rules as Create)
            person.FullName = person.FullName.Trim();
            person.Telephone = person.Telephone.Trim();
            person.Email = person.Email.Trim().ToLower();

            // 2. Validate (Entity rules, polymorphism)
            List<string> errors = person.Validate();
            if (errors.Count > 0)
            {
                return new OperationResult { Success = false, Message = string.Join("\n", errors) };
            }

            try
            {
                // 3. Email must be unique, but ignore this person's own record
                //    (otherwise keeping the same email would be reported as a duplicate)
                if (_personService.EmailExists(person.Email, person.Id))
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = "Email already exists (including deleted records)."
                    };
                }

                // 4. Save; false means the Id does not exist (or was deleted meanwhile)
                bool updated = _personService.Update(person);
                if (!updated)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = $"Person with ID {person.Id} does not exist."
                    };
                }
                return new OperationResult
                {
                    Success = true,
                    Message = $"Participant with ID {person.Id} was updated successfully."
                };
            }
            catch (Exception ex)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = "Could not update the participant. Please check the database connection. (" + ex.Message + ")"
                };
            }
        }
    }
}
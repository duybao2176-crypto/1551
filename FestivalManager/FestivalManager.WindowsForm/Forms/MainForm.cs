using FestivalManager.BusinessLogic.Common;
using FestivalManager.BusinessLogic.Services;
using FestivalManager.Data.Entities;

namespace FestivalManager.WindowsForm.Forms
{
    /// <summary>
    /// Main screen (View in MVC): lists participants, filters by role, and starts
    /// Add, Edit and Delete. Extensions: search by name/email, restore deleted participants
    /// and export the displayed list to a CSV file.
    /// It only talks to the Controllers and contains no SQL or business rules;
    /// it shows the messages the Controller returns.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly PersonController _personController = new PersonController();
        private readonly PersonRoleController _personRoleController = new PersonRoleController();

        // The list currently shown in the grid, so Export CSV saves exactly what the user sees
        private List<Person> _currentPeople = new List<Person>();

        /// <summary>Builds the screen and loads the participant list.</summary>
        public MainForm()
        {
            InitializeComponent();
            InitializeGridView();
            ApplyStyle();
            BuildDashboard();   // appearance only (MainForm.Dashboard.cs)
            InitializeRoleFilter();
            LoadPeople();

            // Connect events in code (after the data is loaded, so they do not fire during start-up)
            comboBoxRoleFilter.SelectedIndexChanged += comboBoxRoleFilter_SelectedIndexChanged;
            dataGridViewPeopleList.SelectionChanged += dataGridViewPeopleList_SelectionChanged;
            buttonDelete.Click += buttonDelete_Click;
            buttonAdd.Click += buttonAdd_Click;
            buttonEdit.Click += buttonEdit_Click;

            // Extension: search and restore
            buttonSearch.Click += buttonSearch_Click;
            checkBoxShowDeleted.CheckedChanged += checkBoxShowDeleted_CheckedChanged;
            buttonRestore.Click += buttonRestore_Click;
            buttonExportCsv.Click += buttonExportCsv_Click;
            AcceptButton = buttonSearch;   // pressing Enter in the search box runs the search
        }

        /// <summary>
        /// Creates the grid columns in code. Columns are created by hand (not generated from
        /// the objects) so the list shows exactly these six columns in this order.
        /// </summary>
        private void InitializeGridView()
        {
            // Column name (used in code) and header text (shown to the user)
            dataGridViewPeopleList.Columns.Add("columnId", "ID");
            dataGridViewPeopleList.Columns.Add("columnFullName", "Full name");
            dataGridViewPeopleList.Columns.Add("columnRole", "Role");
            dataGridViewPeopleList.Columns.Add("columnTelephone", "Telephone");
            dataGridViewPeopleList.Columns.Add("columnEmail", "Email");
            dataGridViewPeopleList.Columns.Add("columnDetails", "Details");
        }

        /// <summary>
        /// Appearance only: colours, buttons and column widths (see UiStyle).
        /// Called after the columns exist and before the rows are loaded.
        /// </summary>
        private void ApplyStyle()
        {
            BackColor = UiStyle.FormBack;
            StartPosition = FormStartPosition.CenterScreen;

            UiStyle.StyleGrid(dataGridViewPeopleList);

            // Relative column widths (the grid fills its width): Details needs the most room
            dataGridViewPeopleList.Columns["columnId"]!.FillWeight = 40;
            dataGridViewPeopleList.Columns["columnFullName"]!.FillWeight = 120;
            dataGridViewPeopleList.Columns["columnRole"]!.FillWeight = 70;
            dataGridViewPeopleList.Columns["columnTelephone"]!.FillWeight = 90;
            dataGridViewPeopleList.Columns["columnEmail"]!.FillWeight = 160;
            dataGridViewPeopleList.Columns["columnDetails"]!.FillWeight = 260;

            UiStyle.StyleButton(buttonSearch, UiStyle.Primary);
            UiStyle.StyleButton(buttonAdd, UiStyle.Primary);
            UiStyle.StyleButton(buttonEdit, UiStyle.Primary);
            UiStyle.StyleButton(buttonDelete, UiStyle.Danger);
            UiStyle.StyleButton(buttonExportCsv, UiStyle.Success);
            UiStyle.StyleSecondaryButton(buttonRestore);
        }

        /// <summary>Fills the role filter with "All" + roles from the database.</summary>
        private void InitializeRoleFilter()
        {
            try
            {
                // Roles come from the database; "All" is an extra item (Id 0 does not exist in the
                // database) put at the top so the user can switch the filter off
                List<PersonRole> roles = _personRoleController.GetAll();
                roles.Insert(0, new PersonRole { Id = 0, Name = "All" });
                comboBoxRoleFilter.DataSource = roles;
                comboBoxRoleFilter.DisplayMember = "Name";
                comboBoxRoleFilter.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                // e.g. the database server is not running: show a clear message instead of crashing
                MessageBox.Show("Could not load roles. Please check the database connection.\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Loads participants into the grid, using the selected role filter.</summary>
        private void LoadPeople()
        {
            try
            {
                // Id 0 is the "All" item added in InitializeRoleFilter
                int roleId = (int)comboBoxRoleFilter.SelectedValue;
                string keyword = textBoxSearch.Text.Trim();
                bool showDeleted = checkBoxShowDeleted.Checked;
                List<Person> people;

                if (keyword.Length == 0 && !showDeleted)
                {
                    // Basic requirement: "View all" or "View by role", depending on the filter
                    if (roleId == 0)
                    {
                        people = _personController.GetAll();
                    }
                    else
                    {
                        people = _personController.GetByRole(roleId);
                    }
                }
                else
                {
                    // Extension: search by name/email and/or show deleted participants,
                    // still combined with the role filter (null = all roles)
                    int? roleFilter = null;
                    if (roleId != 0)
                    {
                        roleFilter = roleId;
                    }
                    people = _personController.Search(roleFilter, keyword, showDeleted);
                }

                _currentPeople = people;   // remembered for Export CSV
                UpdateDashboard();          // statistic cards + side menu highlight

                // Rebuild the grid: one row per participant
                dataGridViewPeopleList.Rows.Clear();
                foreach (Person person in people)
                {
                    dataGridViewPeopleList.Rows.Add(
                        person.Id,
                        person.FullName,
                        person.GetType().Name,   // "Performer" / "Crew" / "Vendor"
                        person.Telephone,
                        person.Email,
                        person.GetDetails());    // polymorphism: each subclass builds its own details text
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load participants. Please check the database connection.\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Reloads the list when the user picks another role in the filter.</summary>
        private void comboBoxRoleFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadPeople();
        }

        /// <summary>When a row is selected, copy its ID into the Person ID box.</summary>
        private void dataGridViewPeopleList_SelectionChanged(object? sender, EventArgs e)
        {
            // No row selected (e.g. while the grid is being cleared): nothing to copy
            if (dataGridViewPeopleList.CurrentRow == null)
            {
                return;
            }
            numericUpDownPersonId.Value = (int)dataGridViewPeopleList.CurrentRow.Cells["columnId"].Value;
        }

        /// <summary>Deletes the person whose ID is in the Person ID box, after confirmation.</summary>
        private void buttonDelete_Click(object? sender, EventArgs e)
        {
            int id = (int)numericUpDownPersonId.Value;

            // The brief requires a confirmation before deleting
            DialogResult answer = MessageBox.Show(
                $"Are you sure you want to delete the person with ID {id}?",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            // The Controller decides the outcome (deleted / does not exist / database error);
            // the form only shows its message
            OperationResult result = _personController.Delete(id);
            MessageBox.Show(result.Message, "Delete",
                MessageBoxButtons.OK, result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (result.Success)
            {
                LoadPeople();
            }
        }

        /// <summary>Opens the Add form; reloads the grid if a participant was added.</summary>
        private void buttonAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                // ShowDialog opens the form as a dialog: the main screen waits until it is closed.
                // "using" disposes the form afterwards.
                using (PersonEditForm form = new PersonEditForm())
                {
                    // OK means the participant was saved, so the list must be refreshed
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadPeople();
                    }
                }
            }
            catch (Exception ex)
            {
                // The form loads its lists from the database; report a connection problem instead of crashing
                MessageBox.Show("Could not open the form. Please check the database connection.\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Opens the Edit form for the person whose ID is in the Person ID box.
        /// Shows a message if the ID does not exist.
        /// </summary>
        private void buttonEdit_Click(object? sender, EventArgs e)
        {
            int id = (int)numericUpDownPersonId.Value;
            try
            {
                // Load the current data of this person; null means the ID does not exist (or was deleted)
                Person? person = _personController.GetById(id);

                if (person == null)
                {
                    MessageBox.Show($"Person with ID {id} does not exist.", "Edit",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Passing the person opens the form in Edit mode (inputs filled in, role locked)
                using (PersonEditForm form = new PersonEditForm(person))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadPeople();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the participant. Please check the database connection.\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Extension: reloads the list using the text in the search box (empty = no text filter).</summary>
        private void buttonSearch_Click(object? sender, EventArgs e)
        {
            LoadPeople();
        }

        /// <summary>
        /// Extension: switches between the normal list and the list of deleted participants.
        /// In the deleted view only Restore is allowed; Add, Edit and Delete are disabled.
        /// </summary>
        private void checkBoxShowDeleted_CheckedChanged(object? sender, EventArgs e)
        {
            bool showDeleted = checkBoxShowDeleted.Checked;
            buttonRestore.Enabled = showDeleted;
            buttonAdd.Enabled = !showDeleted;
            buttonEdit.Enabled = !showDeleted;
            buttonDelete.Enabled = !showDeleted;
            LoadPeople();
        }

        /// <summary>Extension: restores the deleted participant whose ID is in the Person ID box.</summary>
        private void buttonRestore_Click(object? sender, EventArgs e)
        {
            int id = (int)numericUpDownPersonId.Value;

            // The Controller decides the outcome; the form only shows the message
            OperationResult result = _personController.Restore(id);
            MessageBox.Show(result.Message, "Restore",
                MessageBoxButtons.OK, result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (result.Success)
            {
                LoadPeople();   // the restored person disappears from the deleted list
            }
        }

        /// <summary>
        /// Extension: saves the list currently shown in the grid to a CSV file.
        /// The form only asks where to save; the Controller writes the file.
        /// </summary>
        private void buttonExportCsv_Click(object? sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv";
                dialog.FileName = "participants_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;   // the user cancelled
                }

                OperationResult result = _personController.ExportToCsv(_currentPeople, dialog.FileName);
                MessageBox.Show(result.Message, "Export CSV",
                    MessageBoxButtons.OK, result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
        }
    }
}
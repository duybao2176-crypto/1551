using FestivalManager.Data.Entities;

namespace FestivalManager.WindowsForm.Forms
{
    /// <summary>
    /// Appearance only: builds the dashboard layout of the main screen in code
    /// (dark side menu, statistic cards, coloured role names).
    /// No business rules here: the menu buttons only change the existing role filter,
    /// and the cards only count the list returned by the Controller.
    /// </summary>
    public partial class MainForm
    {
        private const int SidebarWidth = 210;
        private const int CardsHeight = 100;

        private readonly List<Button> _menuButtons = new List<Button>();
        private readonly Label _labelTotal = new Label();
        private readonly Label _labelPerformers = new Label();
        private readonly Label _labelCrew = new Label();
        private readonly Label _labelVendors = new Label();
        private Font? _roleFont;

        /// <summary>Adds the side menu and the statistic cards around the existing controls.</summary>
        private void BuildDashboard()
        {
            // Make room: the existing controls move right (side menu) and down (cards)
            UiStyle.OffsetControls(this, SidebarWidth, CardsHeight);
            MinimumSize = Size;

            BuildSidebar();

            // Four cards in a row above the list
            int left = SidebarWidth + 12;
            int cardWidth = (ClientSize.Width - left - 12 - 3 * 12) / 4;
            AddCard("Total participants", UiStyle.Primary, _labelTotal, left, cardWidth);
            AddCard("Performers", UiStyle.PerformerColor, _labelPerformers, left + (cardWidth + 12), cardWidth);
            AddCard("Crew", UiStyle.CrewColor, _labelCrew, left + 2 * (cardWidth + 12), cardWidth);
            AddCard("Vendors", UiStyle.VendorColor, _labelVendors, left + 3 * (cardWidth + 12), cardWidth);

            // Role names in the grid get the colour of their role
            _roleFont = UiStyle.HeadingFont(9F);
            dataGridViewPeopleList.CellFormatting += dataGridViewPeopleList_CellFormatting;
        }

        /// <summary>Dark side menu: application name and one button per role filter.</summary>
        private void BuildSidebar()
        {
            Panel sidebar = new Panel();
            sidebar.Location = new Point(0, 0);
            sidebar.Size = new Size(SidebarWidth, ClientSize.Height);
            sidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            sidebar.BackColor = UiStyle.SidebarBack;

            Label appName = new Label();
            appName.Text = "FestivalManager";
            appName.ForeColor = Color.White;
            appName.Font = UiStyle.HeadingFont(15F);
            appName.AutoSize = true;
            appName.Location = new Point(18, 24);
            sidebar.Controls.Add(appName);

            Label appSubtitle = new Label();
            appSubtitle.Text = "Music festival participants";
            appSubtitle.ForeColor = UiStyle.SidebarText;
            appSubtitle.AutoSize = true;
            appSubtitle.Location = new Point(20, 56);
            sidebar.Controls.Add(appSubtitle);

            Label menuTitle = new Label();
            menuTitle.Text = "VIEW";
            menuTitle.ForeColor = UiStyle.MutedText;
            menuTitle.Font = UiStyle.HeadingFont(8F);
            menuTitle.AutoSize = true;
            menuTitle.Location = new Point(20, 104);
            sidebar.Controls.Add(menuTitle);

            // Tag = role name used by the role filter ("All" is the extra item at the top)
            AddMenuButton(sidebar, "All participants", "All", 126);
            AddMenuButton(sidebar, "Performers", "Performer", 168);
            AddMenuButton(sidebar, "Crew", "Crew", 210);
            AddMenuButton(sidebar, "Vendors", "Vendor", 252);

            Label footer = new Label();
            footer.Text = "COMP1551 \u00b7 FestivalManager";
            footer.ForeColor = UiStyle.MutedText;
            footer.AutoSize = true;
            footer.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            footer.Location = new Point(20, sidebar.Height - 36);
            sidebar.Controls.Add(footer);

            Controls.Add(sidebar);
        }

        /// <summary>One flat menu button in the side menu.</summary>
        private void AddMenuButton(Panel sidebar, string caption, string roleName, int y)
        {
            Button button = new Button();
            button.Text = caption;
            button.Tag = roleName;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = UiStyle.SidebarHover;
            button.BackColor = UiStyle.SidebarBack;
            button.ForeColor = UiStyle.SidebarText;
            button.Font = UiStyle.BodyFont(10F);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(14, 0, 0, 0);
            button.Location = new Point(0, y);
            button.Size = new Size(SidebarWidth, 40);
            button.Cursor = Cursors.Hand;
            button.Click += menuButton_Click;

            _menuButtons.Add(button);
            sidebar.Controls.Add(button);
        }

        /// <summary>White card with a coloured strip, a caption and a big number.</summary>
        private void AddCard(string caption, Color accent, Label valueLabel, int x, int width)
        {
            Panel card = new Panel();
            card.Location = new Point(x, 14);
            card.Size = new Size(width, 76);
            card.BackColor = Color.White;

            Panel strip = new Panel();
            strip.Dock = DockStyle.Left;
            strip.Width = 5;
            strip.BackColor = accent;
            card.Controls.Add(strip);

            Label captionLabel = new Label();
            captionLabel.Text = caption;
            captionLabel.ForeColor = UiStyle.MutedText;
            captionLabel.AutoSize = true;
            captionLabel.Location = new Point(18, 12);
            card.Controls.Add(captionLabel);

            valueLabel.Text = "0";
            valueLabel.ForeColor = UiStyle.HeaderBack;
            valueLabel.Font = UiStyle.HeadingFont(22F);
            valueLabel.AutoSize = true;
            valueLabel.Location = new Point(14, 30);
            card.Controls.Add(valueLabel);

            Controls.Add(card);
        }

        /// <summary>A menu button only selects the matching item in the existing role filter.</summary>
        private void menuButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button button)
            {
                return;
            }

            for (int i = 0; i < comboBoxRoleFilter.Items.Count; i++)
            {
                if (comboBoxRoleFilter.Items[i] is PersonRole role && role.Name == (string?)button.Tag)
                {
                    comboBoxRoleFilter.SelectedIndex = i;   // fires the normal filter event
                    return;
                }
            }
        }

        /// <summary>
        /// Refreshes the cards (counts of active participants, whatever the filter)
        /// and highlights the menu button of the selected role.
        /// </summary>
        private void UpdateDashboard()
        {
            List<Person> all = _personController.GetAll();
            _labelTotal.Text = all.Count.ToString();
            _labelPerformers.Text = all.Count(p => p is Performer).ToString();
            _labelCrew.Text = all.Count(p => p is Crew).ToString();
            _labelVendors.Text = all.Count(p => p is Vendor).ToString();

            string selected = (comboBoxRoleFilter.SelectedItem as PersonRole)?.Name ?? "All";
            foreach (Button button in _menuButtons)
            {
                bool active = (string?)button.Tag == selected;
                button.BackColor = active ? UiStyle.Primary : UiStyle.SidebarBack;
                button.ForeColor = active ? Color.White : UiStyle.SidebarText;
            }
        }

        /// <summary>Shows each role name in the colour of its role.</summary>
        private void dataGridViewPeopleList_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == dataGridViewPeopleList.Columns["columnRole"]!.Index
                && e.Value is string role && e.CellStyle != null)
            {
                e.CellStyle.ForeColor = UiStyle.RoleColor(role);
                e.CellStyle.Font = _roleFont;
            }
        }
    }
}

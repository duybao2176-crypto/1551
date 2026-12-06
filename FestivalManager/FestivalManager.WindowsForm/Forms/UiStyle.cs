namespace FestivalManager.WindowsForm.Forms
{
    /// <summary>
    /// Shared look of the application (flat dashboard style): colours, buttons, grid and layout
    /// helpers, applied in code so the designer files stay unchanged.
    /// Only appearance is set here: no logic and no data.
    /// </summary>
    public static class UiStyle
    {
        // Colour palette used by every form
        public static readonly Color FormBack = Color.FromArgb(241, 245, 249);
        public static readonly Color Primary = Color.FromArgb(37, 99, 235);
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color Success = Color.FromArgb(22, 163, 74);
        public static readonly Color HeaderBack = Color.FromArgb(30, 41, 59);
        public static readonly Color AlternateRow = Color.FromArgb(248, 250, 252);
        public static readonly Color SelectedRow = Color.FromArgb(219, 234, 254);
        public static readonly Color Border = Color.FromArgb(226, 232, 240);
        public static readonly Color MutedText = Color.FromArgb(100, 116, 139);

        // Side menu
        public static readonly Color SidebarBack = Color.FromArgb(15, 23, 42);
        public static readonly Color SidebarHover = Color.FromArgb(30, 41, 59);
        public static readonly Color SidebarText = Color.FromArgb(203, 213, 225);

        // One colour per role (role column and statistic cards)
        public static readonly Color PerformerColor = Color.FromArgb(124, 58, 237);
        public static readonly Color CrewColor = Color.FromArgb(234, 88, 12);
        public static readonly Color VendorColor = Color.FromArgb(13, 148, 136);

        // Fonts: the newer Windows 11 font for text, a semibold font for titles and numbers.
        // If a font is not installed, the classic Segoe UI is used instead.
        public static readonly string BodyFontFamily = PickFont("Segoe UI Variable Text", "Segoe UI");
        public static readonly string HeadingFontFamily = PickFont("Segoe UI Semibold", "Segoe UI");

        /// <summary>Returns the first font family that is installed on this computer.</summary>
        private static string PickFont(string wanted, string fallback)
        {
            foreach (FontFamily family in FontFamily.Families)
            {
                if (family.Name == wanted)
                {
                    return wanted;
                }
            }
            return fallback;
        }

        /// <summary>Normal text font of the given size.</summary>
        public static Font BodyFont(float size) => new Font(BodyFontFamily, size);

        /// <summary>Semibold font for titles, numbers and column headers.</summary>
        public static Font HeadingFont(float size) => new Font(HeadingFontFamily, size);

        /// <summary>Returns the colour of a role name; other text keeps the normal colour.</summary>
        public static Color RoleColor(string role)
        {
            switch (role)
            {
                case "Performer": return PerformerColor;
                case "Crew": return CrewColor;
                case "Vendor": return VendorColor;
                default: return HeaderBack;
            }
        }

        /// <summary>
        /// Makes the window bigger by dx/dy and moves every existing control right/down by the
        /// same amount, so new panels (side menu, header) can be placed at the top or left.
        /// </summary>
        public static void OffsetControls(Form form, int dx, int dy)
        {
            // Controls anchored to the right or bottom follow the new size by themselves
            form.ClientSize = new Size(form.ClientSize.Width + dx, form.ClientSize.Height + dy);

            foreach (Control control in form.Controls)
            {
                bool left = (control.Anchor & AnchorStyles.Left) != 0;
                bool right = (control.Anchor & AnchorStyles.Right) != 0;
                bool top = (control.Anchor & AnchorStyles.Top) != 0;
                bool bottom = (control.Anchor & AnchorStyles.Bottom) != 0;

                // Horizontal: stretched controls keep their right edge, others just move
                if (left && right)
                {
                    control.Left += dx;
                    control.Width -= dx;
                }
                else if (!right)
                {
                    control.Left += dx;
                }

                // Vertical: the same rule
                if (top && bottom)
                {
                    control.Top += dy;
                    control.Height -= dy;
                }
                else if (!bottom)
                {
                    control.Top += dy;
                }
            }
        }

        /// <summary>Dark title band at the top of a dialog; its text follows the form title.</summary>
        public static void AddHeaderBand(Form form)
        {
            const int bandHeight = 56;
            OffsetControls(form, 0, bandHeight);

            Panel band = new Panel();
            band.Location = new Point(0, 0);
            band.Size = new Size(form.ClientSize.Width, bandHeight);
            band.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            band.BackColor = HeaderBack;

            Label title = new Label();
            title.Text = form.Text;
            title.ForeColor = Color.White;
            title.Font = HeadingFont(13F);
            title.AutoSize = true;
            title.Location = new Point(16, 15);
            band.Controls.Add(title);

            // Edit mode changes the form title after the constructor: keep the band in step
            form.TextChanged += (sender, e) => title.Text = form.Text;
            form.Controls.Add(band);
        }

        /// <summary>Main action button: coloured background, white text.</summary>
        public static void StyleButton(Button button, Color backColor)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.UseVisualStyleBackColor = false;
            button.BackColor = backColor;
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;
        }

        /// <summary>Secondary button: white background with a thin border.</summary>
        public static void StyleSecondaryButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            button.UseVisualStyleBackColor = false;
            button.BackColor = Color.White;
            button.ForeColor = HeaderBack;
            button.Cursor = Cursors.Hand;
        }

        /// <summary>Dark header row, light alternate rows and a soft selection colour.</summary>
        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Border;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // Header row (visual styles must be off, otherwise Windows ignores these colours)
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersDefaultCellStyle.BackColor = HeaderBack;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = HeaderBack;
            grid.ColumnHeadersDefaultCellStyle.Font = HeadingFont(9F);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);

            // Rows
            grid.RowTemplate.Height = 30;
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            grid.DefaultCellStyle.SelectionBackColor = SelectedRow;
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = AlternateRow;
        }
    }
}

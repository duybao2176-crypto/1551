namespace FestivalManager.WindowsForm.Forms
{
    partial class PersonEditForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelFullName = new Label();
            textBoxFullName = new TextBox();
            labelTelephone = new Label();
            textBoxTelephone = new TextBox();
            labelEmail = new Label();
            labelRole = new Label();
            textBoxEmail = new TextBox();
            comboBoxRole = new ComboBox();
            groupBoxPerformer = new GroupBox();
            checkedListBoxGenres = new CheckedListBox();
            labelGenres = new Label();
            numericUpDownFee = new NumericUpDown();
            labelFee = new Label();
            groupBoxCrew = new GroupBox();
            numericUpDownWeeklyHours = new NumericUpDown();
            labelWeeklyHours = new Label();
            comboBoxEmploymentType = new ComboBox();
            labelEmploymentType = new Label();
            numericUpDownHourlyRate = new NumericUpDown();
            labelHourlyRate = new Label();
            groupBoxVendor = new GroupBox();
            checkedListBoxCategories = new CheckedListBox();
            labelCategories = new Label();
            buttonSave = new Button();
            buttonCancel = new Button();
            groupBoxPerformer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownFee).BeginInit();
            groupBoxCrew.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownWeeklyHours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownHourlyRate).BeginInit();
            groupBoxVendor.SuspendLayout();
            SuspendLayout();
            // 
            // labelFullName
            // 
            labelFullName.AutoSize = true;
            labelFullName.Location = new Point(41, 53);
            labelFullName.Name = "labelFullName";
            labelFullName.Size = new Size(62, 15);
            labelFullName.TabIndex = 0;
            labelFullName.Text = "Full name:";
            // 
            // textBoxFullName
            // 
            textBoxFullName.Location = new Point(123, 50);
            textBoxFullName.MaxLength = 100;
            textBoxFullName.Name = "textBoxFullName";
            textBoxFullName.Size = new Size(250, 23);
            textBoxFullName.TabIndex = 1;
            // 
            // labelTelephone
            // 
            labelTelephone.AutoSize = true;
            labelTelephone.Location = new Point(41, 91);
            labelTelephone.Name = "labelTelephone";
            labelTelephone.Size = new Size(65, 15);
            labelTelephone.TabIndex = 2;
            labelTelephone.Text = "Telephone:";
            // 
            // textBoxTelephone
            // 
            textBoxTelephone.Location = new Point(123, 88);
            textBoxTelephone.MaxLength = 15;
            textBoxTelephone.Name = "textBoxTelephone";
            textBoxTelephone.PlaceholderText = "e.g. 0901234567 or +84901234567";
            textBoxTelephone.Size = new Size(250, 23);
            textBoxTelephone.TabIndex = 3;
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Location = new Point(41, 130);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(39, 15);
            labelEmail.TabIndex = 5;
            labelEmail.Text = "Email:";
            // 
            // labelRole
            // 
            labelRole.AutoSize = true;
            labelRole.Location = new Point(41, 163);
            labelRole.Name = "labelRole";
            labelRole.Size = new Size(33, 15);
            labelRole.TabIndex = 6;
            labelRole.Text = "Role:";
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(123, 127);
            textBoxEmail.MaxLength = 100;
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(250, 23);
            textBoxEmail.TabIndex = 7;
            // 
            // comboBoxRole
            // 
            comboBoxRole.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxRole.FormattingEnabled = true;
            comboBoxRole.Location = new Point(123, 160);
            comboBoxRole.Name = "comboBoxRole";
            comboBoxRole.Size = new Size(121, 23);
            comboBoxRole.TabIndex = 8;
            // 
            // groupBoxPerformer
            // 
            groupBoxPerformer.Controls.Add(checkedListBoxGenres);
            groupBoxPerformer.Controls.Add(labelGenres);
            groupBoxPerformer.Controls.Add(numericUpDownFee);
            groupBoxPerformer.Controls.Add(labelFee);
            groupBoxPerformer.Location = new Point(12, 200);
            groupBoxPerformer.Name = "groupBoxPerformer";
            groupBoxPerformer.Size = new Size(500, 230);
            groupBoxPerformer.TabIndex = 9;
            groupBoxPerformer.TabStop = false;
            groupBoxPerformer.Text = "Performer";
            // 
            // checkedListBoxGenres
            // 
            checkedListBoxGenres.CheckOnClick = true;
            checkedListBoxGenres.FormattingEnabled = true;
            checkedListBoxGenres.Location = new Point(100, 65);
            checkedListBoxGenres.Name = "checkedListBoxGenres";
            checkedListBoxGenres.Size = new Size(200, 130);
            checkedListBoxGenres.TabIndex = 3;
            // 
            // labelGenres
            // 
            labelGenres.AutoSize = true;
            labelGenres.Location = new Point(15, 65);
            labelGenres.Name = "labelGenres";
            labelGenres.Size = new Size(46, 15);
            labelGenres.TabIndex = 2;
            labelGenres.Text = "Genres:";
            // 
            // numericUpDownFee
            // 
            numericUpDownFee.Location = new Point(110, 28);
            numericUpDownFee.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numericUpDownFee.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownFee.Name = "numericUpDownFee";
            numericUpDownFee.Size = new Size(150, 23);
            numericUpDownFee.TabIndex = 1;
            numericUpDownFee.ThousandsSeparator = true;
            numericUpDownFee.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // labelFee
            // 
            labelFee.AutoSize = true;
            labelFee.Location = new Point(15, 30);
            labelFee.Name = "labelFee";
            labelFee.Size = new Size(28, 15);
            labelFee.TabIndex = 0;
            labelFee.Text = "Fee:";
            // 
            // groupBoxCrew
            // 
            groupBoxCrew.Controls.Add(numericUpDownWeeklyHours);
            groupBoxCrew.Controls.Add(labelWeeklyHours);
            groupBoxCrew.Controls.Add(comboBoxEmploymentType);
            groupBoxCrew.Controls.Add(labelEmploymentType);
            groupBoxCrew.Controls.Add(numericUpDownHourlyRate);
            groupBoxCrew.Controls.Add(labelHourlyRate);
            groupBoxCrew.Location = new Point(12, 200);
            groupBoxCrew.Name = "groupBoxCrew";
            groupBoxCrew.Size = new Size(500, 230);
            groupBoxCrew.TabIndex = 10;
            groupBoxCrew.TabStop = false;
            groupBoxCrew.Text = "Crew";
            // 
            // numericUpDownWeeklyHours
            // 
            numericUpDownWeeklyHours.Location = new Point(110, 98);
            numericUpDownWeeklyHours.Maximum = new decimal(new int[] { 40, 0, 0, 0 });
            numericUpDownWeeklyHours.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownWeeklyHours.Name = "numericUpDownWeeklyHours";
            numericUpDownWeeklyHours.Size = new Size(120, 23);
            numericUpDownWeeklyHours.TabIndex = 5;
            numericUpDownWeeklyHours.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // labelWeeklyHours
            // 
            labelWeeklyHours.AutoSize = true;
            labelWeeklyHours.Location = new Point(15, 100);
            labelWeeklyHours.Name = "labelWeeklyHours";
            labelWeeklyHours.Size = new Size(81, 15);
            labelWeeklyHours.TabIndex = 4;
            labelWeeklyHours.Text = "Weekly hours:";
            // 
            // comboBoxEmploymentType
            // 
            comboBoxEmploymentType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxEmploymentType.FormattingEnabled = true;
            comboBoxEmploymentType.Location = new Point(110, 62);
            comboBoxEmploymentType.Name = "comboBoxEmploymentType";
            comboBoxEmploymentType.Size = new Size(121, 23);
            comboBoxEmploymentType.TabIndex = 3;
            // 
            // labelEmploymentType
            // 
            labelEmploymentType.AutoSize = true;
            labelEmploymentType.Location = new Point(15, 65);
            labelEmploymentType.Name = "labelEmploymentType";
            labelEmploymentType.Size = new Size(78, 15);
            labelEmploymentType.TabIndex = 2;
            labelEmploymentType.Text = "Employment:";
            // 
            // numericUpDownHourlyRate
            // 
            numericUpDownHourlyRate.Location = new Point(110, 28);
            numericUpDownHourlyRate.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numericUpDownHourlyRate.Name = "numericUpDownHourlyRate";
            numericUpDownHourlyRate.Size = new Size(150, 23);
            numericUpDownHourlyRate.TabIndex = 1;
            numericUpDownHourlyRate.ThousandsSeparator = true;
            // 
            // labelHourlyRate
            // 
            labelHourlyRate.AutoSize = true;
            labelHourlyRate.Location = new Point(15, 30);
            labelHourlyRate.Name = "labelHourlyRate";
            labelHourlyRate.Size = new Size(72, 15);
            labelHourlyRate.TabIndex = 0;
            labelHourlyRate.Text = "Hourly rate:";
            // 
            // groupBoxVendor
            // 
            groupBoxVendor.Controls.Add(checkedListBoxCategories);
            groupBoxVendor.Controls.Add(labelCategories);
            groupBoxVendor.Location = new Point(12, 200);
            groupBoxVendor.Name = "groupBoxVendor";
            groupBoxVendor.Size = new Size(500, 230);
            groupBoxVendor.TabIndex = 11;
            groupBoxVendor.TabStop = false;
            groupBoxVendor.Text = "Vendor";
            // 
            // checkedListBoxCategories
            // 
            checkedListBoxCategories.CheckOnClick = true;
            checkedListBoxCategories.FormattingEnabled = true;
            checkedListBoxCategories.Location = new Point(110, 30);
            checkedListBoxCategories.Name = "checkedListBoxCategories";
            checkedListBoxCategories.Size = new Size(200, 166);
            checkedListBoxCategories.TabIndex = 1;
            // 
            // labelCategories
            // 
            labelCategories.AutoSize = true;
            labelCategories.Location = new Point(15, 30);
            labelCategories.Name = "labelCategories";
            labelCategories.Size = new Size(66, 15);
            labelCategories.TabIndex = 0;
            labelCategories.Text = "Categories:";
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(330, 440);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(75, 23);
            buttonSave.TabIndex = 12;
            buttonSave.Text = "Save";
            buttonSave.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(425, 440);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(75, 23);
            buttonCancel.TabIndex = 13;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // PersonEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 481);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(groupBoxVendor);
            Controls.Add(groupBoxCrew);
            Controls.Add(groupBoxPerformer);
            Controls.Add(comboBoxRole);
            Controls.Add(textBoxEmail);
            Controls.Add(labelRole);
            Controls.Add(labelEmail);
            Controls.Add(textBoxTelephone);
            Controls.Add(labelTelephone);
            Controls.Add(textBoxFullName);
            Controls.Add(labelFullName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            Name = "PersonEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add participant";
            groupBoxPerformer.ResumeLayout(false);
            groupBoxPerformer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownFee).EndInit();
            groupBoxCrew.ResumeLayout(false);
            groupBoxCrew.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownWeeklyHours).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownHourlyRate).EndInit();
            groupBoxVendor.ResumeLayout(false);
            groupBoxVendor.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelFullName;
        private TextBox textBoxFullName;
        private Label labelTelephone;
        private TextBox textBoxTelephone;
        private Label labelEmail;
        private Label labelRole;
        private TextBox textBoxEmail;
        private ComboBox comboBoxRole;
        private GroupBox groupBoxPerformer;
        private GroupBox groupBoxCrew;
        private GroupBox groupBoxVendor;
        private Label labelFee;
        private CheckedListBox checkedListBoxGenres;
        private Label labelGenres;
        private NumericUpDown numericUpDownFee;
        private NumericUpDown numericUpDownHourlyRate;
        private Label labelHourlyRate;
        private Label labelWeeklyHours;
        private ComboBox comboBoxEmploymentType;
        private Label labelEmploymentType;
        private NumericUpDown numericUpDownWeeklyHours;
        private CheckedListBox checkedListBoxCategories;
        private Label labelCategories;
        private Button buttonSave;
        private Button buttonCancel;
    }
}
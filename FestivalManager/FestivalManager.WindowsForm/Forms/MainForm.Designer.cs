namespace FestivalManager.WindowsForm.Forms
{
    partial class MainForm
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
            labelRoleFilter = new Label();
            comboBoxRoleFilter = new ComboBox();
            dataGridViewPeopleList = new DataGridView();
            labelPersonId = new Label();
            numericUpDownPersonId = new NumericUpDown();
            buttonDelete = new Button();
            buttonAdd = new Button();
            buttonEdit = new Button();
            labelSearch = new Label();
            textBoxSearch = new TextBox();
            buttonSearch = new Button();
            checkBoxShowDeleted = new CheckBox();
            buttonRestore = new Button();
            buttonExportCsv = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPeopleList).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPersonId).BeginInit();
            SuspendLayout();
            // 
            // labelRoleFilter
            // 
            labelRoleFilter.AutoSize = true;
            labelRoleFilter.Location = new Point(12, 15);
            labelRoleFilter.Name = "labelRoleFilter";
            labelRoleFilter.Size = new Size(33, 15);
            labelRoleFilter.TabIndex = 1;
            labelRoleFilter.Text = "Role:";
            // 
            // comboBoxRoleFilter
            // 
            comboBoxRoleFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxRoleFilter.FormattingEnabled = true;
            comboBoxRoleFilter.Location = new Point(60, 12);
            comboBoxRoleFilter.Name = "comboBoxRoleFilter";
            comboBoxRoleFilter.Size = new Size(160, 23);
            comboBoxRoleFilter.TabIndex = 2;
            // 
            // dataGridViewPeopleList
            // 
            dataGridViewPeopleList.AllowUserToAddRows = false;
            dataGridViewPeopleList.AllowUserToDeleteRows = false;
            dataGridViewPeopleList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewPeopleList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPeopleList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPeopleList.Location = new Point(12, 45);
            dataGridViewPeopleList.MultiSelect = false;
            dataGridViewPeopleList.Name = "dataGridViewPeopleList";
            dataGridViewPeopleList.ReadOnly = true;
            dataGridViewPeopleList.RowHeadersVisible = false;
            dataGridViewPeopleList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPeopleList.Size = new Size(860, 427);
            dataGridViewPeopleList.TabIndex = 3;
            // 
            // labelPersonId
            // 
            labelPersonId.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelPersonId.AutoSize = true;
            labelPersonId.Location = new Point(12, 482);
            labelPersonId.Name = "labelPersonId";
            labelPersonId.Size = new Size(57, 15);
            labelPersonId.TabIndex = 4;
            labelPersonId.Text = "Person ID:";
            // 
            // numericUpDownPersonId
            // 
            numericUpDownPersonId.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            numericUpDownPersonId.Location = new Point(80, 479);
            numericUpDownPersonId.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numericUpDownPersonId.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownPersonId.Name = "numericUpDownPersonId";
            numericUpDownPersonId.Size = new Size(100, 23);
            numericUpDownPersonId.TabIndex = 5;
            numericUpDownPersonId.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // buttonDelete
            // 
            buttonDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonDelete.Location = new Point(195, 478);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(75, 23);
            buttonDelete.TabIndex = 6;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            // 
            // buttonAdd
            // 
            buttonAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonAdd.Location = new Point(286, 479);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(75, 23);
            buttonAdd.TabIndex = 7;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = true;
            // 
            // buttonEdit
            // 
            buttonEdit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonEdit.Location = new Point(377, 479);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Size = new Size(75, 23);
            buttonEdit.TabIndex = 8;
            buttonEdit.Text = "Edit";
            buttonEdit.UseVisualStyleBackColor = true;
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.Location = new Point(240, 15);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(45, 15);
            labelSearch.TabIndex = 9;
            labelSearch.Text = "Search:";
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(292, 12);
            textBoxSearch.MaxLength = 100;
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.PlaceholderText = "Name or email";
            textBoxSearch.Size = new Size(200, 23);
            textBoxSearch.TabIndex = 10;
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(500, 11);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(75, 25);
            buttonSearch.TabIndex = 11;
            buttonSearch.Text = "Search";
            buttonSearch.UseVisualStyleBackColor = true;
            // 
            // checkBoxShowDeleted
            // 
            checkBoxShowDeleted.AutoSize = true;
            checkBoxShowDeleted.Location = new Point(595, 14);
            checkBoxShowDeleted.Name = "checkBoxShowDeleted";
            checkBoxShowDeleted.Size = new Size(98, 19);
            checkBoxShowDeleted.TabIndex = 12;
            checkBoxShowDeleted.Text = "Show deleted";
            checkBoxShowDeleted.UseVisualStyleBackColor = true;
            // 
            // buttonRestore
            // 
            buttonRestore.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonRestore.Enabled = false;
            buttonRestore.Location = new Point(468, 479);
            buttonRestore.Name = "buttonRestore";
            buttonRestore.Size = new Size(75, 23);
            buttonRestore.TabIndex = 13;
            buttonRestore.Text = "Restore";
            buttonRestore.UseVisualStyleBackColor = true;
            // 
            // buttonExportCsv
            // 
            buttonExportCsv.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonExportCsv.Location = new Point(559, 479);
            buttonExportCsv.Name = "buttonExportCsv";
            buttonExportCsv.Size = new Size(90, 23);
            buttonExportCsv.TabIndex = 14;
            buttonExportCsv.Text = "Export CSV";
            buttonExportCsv.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 521);
            Controls.Add(buttonExportCsv);
            Controls.Add(buttonRestore);
            Controls.Add(checkBoxShowDeleted);
            Controls.Add(buttonSearch);
            Controls.Add(textBoxSearch);
            Controls.Add(labelSearch);
            Controls.Add(buttonEdit);
            Controls.Add(buttonAdd);
            Controls.Add(buttonDelete);
            Controls.Add(numericUpDownPersonId);
            Controls.Add(labelPersonId);
            Controls.Add(dataGridViewPeopleList);
            Controls.Add(comboBoxRoleFilter);
            Controls.Add(labelRoleFilter);
            Name = "MainForm";
            Text = "Festival Participants";
            ((System.ComponentModel.ISupportInitialize)dataGridViewPeopleList).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPersonId).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelRoleFilter;
        private ComboBox comboBoxRoleFilter;
        private DataGridView dataGridViewPeopleList;
        private Label labelPersonId;
        private NumericUpDown numericUpDownPersonId;
        private Button buttonDelete;
        private Button buttonAdd;
        private Button buttonEdit;
        private Label labelSearch;
        private TextBox textBoxSearch;
        private Button buttonSearch;
        private CheckBox checkBoxShowDeleted;
        private Button buttonRestore;
        private Button buttonExportCsv;
    }
}

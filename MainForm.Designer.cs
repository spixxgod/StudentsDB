namespace StudentsDB.UI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dataGridViewGrades;
        private DataGridView dataGridViewBackups;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClearSearch;
        private TextBox txtSearch;
        private Button btnReport;
        private Button btnExportDb;
        private Button btnImportDb;
        private Button btnCreateDb;
        private Button btnDeleteDb;
        private Button btnOpenBackup;
        private ComboBox cmbFilterField;
        private ComboBox cmbFilterValue;
        private Button btnApplyFilter;
        private Button btnClearFilter;
        private Label label1;
        private Label label2;
        private Label label3;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridViewGrades = new DataGridView();
            this.dataGridViewBackups = new DataGridView();
            this.btnAdd = new Button();
            this.btnEdit = new Button();
            this.btnDelete = new Button();
            this.btnSearch = new Button();
            this.btnClearSearch = new Button();
            this.txtSearch = new TextBox();
            this.btnReport = new Button();
            this.btnExportDb = new Button();
            this.btnImportDb = new Button();
            this.btnCreateDb = new Button();
            this.btnDeleteDb = new Button();
            this.btnOpenBackup = new Button();
            this.cmbFilterField = new ComboBox();
            this.cmbFilterValue = new ComboBox();
            this.btnApplyFilter = new Button();
            this.btnClearFilter = new Button();
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewGrades)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBackups)).BeginInit();
            this.SuspendLayout();

            this.dataGridViewGrades.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom)
                | AnchorStyles.Left)
                | AnchorStyles.Right)));
            this.dataGridViewGrades.ColumnHeadersHeight = 29;
            this.dataGridViewGrades.Location = new System.Drawing.Point(220, 120);
            this.dataGridViewGrades.Name = "dataGridViewGrades";
            this.dataGridViewGrades.RowHeadersWidth = 51;
            this.dataGridViewGrades.Size = new System.Drawing.Size(550, 360);
            this.dataGridViewGrades.TabIndex = 0;
            this.dataGridViewGrades.TabStop = false;

            this.dataGridViewBackups.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Bottom)
                | AnchorStyles.Right)));
            this.dataGridViewBackups.ColumnHeadersHeight = 29;
            this.dataGridViewBackups.Location = new System.Drawing.Point(780, 120);
            this.dataGridViewBackups.Name = "dataGridViewBackups";
            this.dataGridViewBackups.RowHeadersWidth = 10;
            this.dataGridViewBackups.Size = new System.Drawing.Size(250, 160);
            this.dataGridViewBackups.TabIndex = 1;
            this.dataGridViewBackups.TabStop = false;
            this.dataGridViewBackups.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewBackups.MultiSelect = false;
            this.dataGridViewBackups.ReadOnly = true;

            this.btnAdd.Location = new System.Drawing.Point(20, 80);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(180, 30);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "Добавить запись";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new EventHandler(this.btnAdd_Click);

            this.btnEdit.Location = new System.Drawing.Point(20, 120);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(180, 30);
            this.btnEdit.TabIndex = 3;
            this.btnEdit.Text = "Редактировать запись";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new EventHandler(this.btnEdit_Click);

            this.btnDelete.Location = new System.Drawing.Point(20, 160);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(180, 30);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "Удалить запись";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new EventHandler(this.btnDelete_Click);

            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtSearch.Location = new System.Drawing.Point(220, 40);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(300, 26);
            this.txtSearch.TabIndex = 5;

            this.btnSearch.Location = new System.Drawing.Point(530, 40);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 26);
            this.btnSearch.TabIndex = 6;
            this.btnSearch.Text = "Найти";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new EventHandler(this.btnSearch_Click);

            this.btnClearSearch.Location = new System.Drawing.Point(640, 40);
            this.btnClearSearch.Name = "btnClearSearch";
            this.btnClearSearch.Size = new System.Drawing.Size(100, 26);
            this.btnClearSearch.TabIndex = 7;
            this.btnClearSearch.Text = "Очистить";
            this.btnClearSearch.UseVisualStyleBackColor = true;
            this.btnClearSearch.Click += new EventHandler(this.btnClearSearch_Click);

            this.cmbFilterField.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFilterField.Location = new System.Drawing.Point(220, 80);
            this.cmbFilterField.Size = new System.Drawing.Size(120, 24);
            this.cmbFilterField.TabIndex = 8;
            this.cmbFilterField.Items.AddRange(new object[] {
                "Факультет",
                "Семестр",
                "Специальность",
                "Предмет",
                "Оценка"
            });
            this.cmbFilterField.SelectedIndex = 0;
            this.cmbFilterField.SelectedIndexChanged += new EventHandler(this.cmbFilterField_SelectedIndexChanged);

            this.cmbFilterValue.DropDownStyle = ComboBoxStyle.DropDown;
            this.cmbFilterValue.Location = new System.Drawing.Point(350, 80);
            this.cmbFilterValue.Size = new System.Drawing.Size(150, 24);
            this.cmbFilterValue.TabIndex = 9;

            this.btnApplyFilter.Location = new System.Drawing.Point(510, 80);
            this.btnApplyFilter.Size = new System.Drawing.Size(80, 26);
            this.btnApplyFilter.TabIndex = 10;
            this.btnApplyFilter.Text = "Фильтр";
            this.btnApplyFilter.Click += new EventHandler(this.btnApplyFilter_Click);

            this.btnClearFilter.Location = new System.Drawing.Point(600, 80);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(80, 26);
            this.btnClearFilter.TabIndex = 11;
            this.btnClearFilter.Text = "Сброс";
            this.btnClearFilter.Click += new EventHandler(this.btnClearFilter_Click);

            this.btnReport.Location = new System.Drawing.Point(20, 210);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(180, 30);
            this.btnReport.TabIndex = 12;
            this.btnReport.Text = "PDF Отчет";
            this.btnReport.Click += new EventHandler(this.btnReport_Click);

            this.btnExportDb.Location = new System.Drawing.Point(20, 260);
            this.btnExportDb.Name = "btnExportDb";
            this.btnExportDb.Size = new System.Drawing.Size(180, 30);
            this.btnExportDb.TabIndex = 13;
            this.btnExportDb.Text = "Экспорт БД";
            this.btnExportDb.Click += new EventHandler(this.btnExportDb_Click);

            this.btnImportDb.Location = new System.Drawing.Point(20, 300);
            this.btnImportDb.Name = "btnImportDb";
            this.btnImportDb.Size = new System.Drawing.Size(180, 30);
            this.btnImportDb.TabIndex = 14;
            this.btnImportDb.Text = "Импорт БД";
            this.btnImportDb.Click += new EventHandler(this.btnImportDb_Click);

            this.btnCreateDb.Location = new System.Drawing.Point(20, 350);
            this.btnCreateDb.Name = "btnCreateDb";
            this.btnCreateDb.Size = new System.Drawing.Size(180, 30);
            this.btnCreateDb.TabIndex = 15;
            this.btnCreateDb.Text = "Создать БД";
            this.btnCreateDb.Click += new EventHandler(this.btnCreateDb_Click);

            this.btnDeleteDb.Location = new System.Drawing.Point(20, 390);
            this.btnDeleteDb.Name = "btnDeleteDb";
            this.btnDeleteDb.Size = new System.Drawing.Size(180, 30);
            this.btnDeleteDb.TabIndex = 16;
            this.btnDeleteDb.Text = "Удалить БД";
            this.btnDeleteDb.Click += new EventHandler(this.btnDeleteDb_Click);

            this.btnOpenBackup.Location = new System.Drawing.Point(20, 430);
            this.btnOpenBackup.Name = "btnOpenBackup";
            this.btnOpenBackup.Size = new System.Drawing.Size(180, 30);
            this.btnOpenBackup.TabIndex = 17;
            this.btnOpenBackup.Text = "Открыть бэкап";
            this.btnOpenBackup.Click += new EventHandler(this.btnOpenBackup_Click);

            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(220, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 18);
            this.label1.TabIndex = 18;
            this.label1.Text = "Успеваемость";

            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(20, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 18);
            this.label2.TabIndex = 19;
            this.label2.Text = "Действия";

            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(780, 100);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 18);
            this.label3.TabIndex = 20;
            this.label3.Text = "Бэкапы";

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1050, 500);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnOpenBackup);
            this.Controls.Add(this.btnDeleteDb);
            this.Controls.Add(this.btnCreateDb);
            this.Controls.Add(this.btnImportDb);
            this.Controls.Add(this.btnExportDb);
            this.Controls.Add(this.btnReport);
            this.Controls.Add(this.btnClearFilter);
            this.Controls.Add(this.btnApplyFilter);
            this.Controls.Add(this.cmbFilterValue);
            this.Controls.Add(this.cmbFilterField);
            this.Controls.Add(this.btnClearSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dataGridViewBackups);
            this.Controls.Add(this.dataGridViewGrades);
            this.MinimumSize = new System.Drawing.Size(1066, 539);
            this.Name = "MainForm";
            this.Text = "Успеваемость студентов";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewGrades)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBackups)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
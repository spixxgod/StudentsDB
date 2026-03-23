namespace StudentsDB.UI
{
    partial class AddEditStudentForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox textBoxFullName;
        private TextBox textBoxFaculty;
        private ComboBox comboBoxSemester;
        private TextBox textBoxSpeciality;
        private TextBox textBoxSubject;
        private ComboBox comboBoxGrade;
        private Button btnSave;
        private Button btnCancel;

        private Label labelFullName;
        private Label labelFaculty;
        private Label labelSemester;
        private Label labelSpeciality;
        private Label labelSubject;
        private Label labelGrade;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.textBoxFullName = new TextBox();
            this.textBoxFaculty = new TextBox();
            this.comboBoxSemester = new ComboBox();
            this.textBoxSpeciality = new TextBox();
            this.textBoxSubject = new TextBox();
            this.comboBoxGrade = new ComboBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            this.labelFullName = new Label();
            this.labelFaculty = new Label();
            this.labelSemester = new Label();
            this.labelSpeciality = new Label();
            this.labelSubject = new Label();
            this.labelGrade = new Label();

            this.SuspendLayout();

            // labelFullName
            this.labelFullName.AutoSize = true;
            this.labelFullName.Location = new System.Drawing.Point(30, 30);
            this.labelFullName.Name = "labelFullName";
            this.labelFullName.Size = new System.Drawing.Size(97, 16);
            this.labelFullName.TabIndex = 0;
            this.labelFullName.Text = "ФИО студента:";

            // textBoxFullName
            this.textBoxFullName.Location = new System.Drawing.Point(150, 27);
            this.textBoxFullName.Name = "textBoxFullName";
            this.textBoxFullName.Size = new System.Drawing.Size(250, 22);
            this.textBoxFullName.TabIndex = 1;

            // labelFaculty
            this.labelFaculty.AutoSize = true;
            this.labelFaculty.Location = new System.Drawing.Point(30, 70);
            this.labelFaculty.Name = "labelFaculty";
            this.labelFaculty.Size = new System.Drawing.Size(77, 16);
            this.labelFaculty.TabIndex = 2;
            this.labelFaculty.Text = "Факультет:";

            // textBoxFaculty
            this.textBoxFaculty.Location = new System.Drawing.Point(150, 67);
            this.textBoxFaculty.Name = "textBoxFaculty";
            this.textBoxFaculty.Size = new System.Drawing.Size(250, 22);
            this.textBoxFaculty.TabIndex = 3;

            // labelSemester
            this.labelSemester.AutoSize = true;
            this.labelSemester.Location = new System.Drawing.Point(30, 110);
            this.labelSemester.Name = "labelSemester";
            this.labelSemester.Size = new System.Drawing.Size(65, 16);
            this.labelSemester.TabIndex = 4;
            this.labelSemester.Text = "Семестр:";

            // comboBoxSemester
            this.comboBoxSemester.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBoxSemester.Location = new System.Drawing.Point(150, 107);
            this.comboBoxSemester.Name = "comboBoxSemester";
            this.comboBoxSemester.Size = new System.Drawing.Size(100, 24);
            this.comboBoxSemester.TabIndex = 5;

            // labelSpeciality
            this.labelSpeciality.AutoSize = true;
            this.labelSpeciality.Location = new System.Drawing.Point(30, 150);
            this.labelSpeciality.Name = "labelSpeciality";
            this.labelSpeciality.Size = new System.Drawing.Size(101, 16);
            this.labelSpeciality.TabIndex = 6;
            this.labelSpeciality.Text = "Специальность:";

            // textBoxSpeciality
            this.textBoxSpeciality.Location = new System.Drawing.Point(150, 147);
            this.textBoxSpeciality.Name = "textBoxSpeciality";
            this.textBoxSpeciality.Size = new System.Drawing.Size(250, 22);
            this.textBoxSpeciality.TabIndex = 7;

            // labelSubject
            this.labelSubject.AutoSize = true;
            this.labelSubject.Location = new System.Drawing.Point(30, 190);
            this.labelSubject.Name = "labelSubject";
            this.labelSubject.Size = new System.Drawing.Size(62, 16);
            this.labelSubject.TabIndex = 8;
            this.labelSubject.Text = "Предмет:";

            // textBoxSubject
            this.textBoxSubject.Location = new System.Drawing.Point(150, 187);
            this.textBoxSubject.Name = "textBoxSubject";
            this.textBoxSubject.Size = new System.Drawing.Size(250, 22);
            this.textBoxSubject.TabIndex = 9;

            // labelGrade
            this.labelGrade.AutoSize = true;
            this.labelGrade.Location = new System.Drawing.Point(30, 230);
            this.labelGrade.Name = "labelGrade";
            this.labelGrade.Size = new System.Drawing.Size(58, 16);
            this.labelGrade.TabIndex = 10;
            this.labelGrade.Text = "Оценка:";

            // comboBoxGrade
            this.comboBoxGrade.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBoxGrade.Location = new System.Drawing.Point(150, 227);
            this.comboBoxGrade.Name = "comboBoxGrade";
            this.comboBoxGrade.Size = new System.Drawing.Size(100, 24);
            this.comboBoxGrade.TabIndex = 11;

            // btnSave
            this.btnSave.Location = new System.Drawing.Point(150, 280);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 35);
            this.btnSave.TabIndex = 12;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new EventHandler(this.btnSave_Click);

            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(260, 280);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 35);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new EventHandler(this.btnCancel_Click);

            // AddEditStudentForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(450, 340);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.comboBoxGrade);
            this.Controls.Add(this.labelGrade);
            this.Controls.Add(this.textBoxSubject);
            this.Controls.Add(this.labelSubject);
            this.Controls.Add(this.textBoxSpeciality);
            this.Controls.Add(this.labelSpeciality);
            this.Controls.Add(this.comboBoxSemester);
            this.Controls.Add(this.labelSemester);
            this.Controls.Add(this.textBoxFaculty);
            this.Controls.Add(this.labelFaculty);
            this.Controls.Add(this.textBoxFullName);
            this.Controls.Add(this.labelFullName);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddEditStudentForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Добавление записи";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
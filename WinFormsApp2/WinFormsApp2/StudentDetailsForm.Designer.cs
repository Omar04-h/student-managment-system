namespace WinFormsApp2
{
    partial class StudentDetailsForm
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
            label1 = new Label();
            lblID = new Label();
            label2 = new Label();
            lblName = new Label();
            lblGradeTitle = new Label();
            lblGrade = new Label();
            label4 = new Label();
            lblPhone = new Label();
            btnClose = new Button();
            label5 = new Label();
            lblAge = new Label();
            lbldepartmentTitle = new Label();
            lblDepartment = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.BlanchedAlmond;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label1.Location = new Point(202, 35);
            label1.Name = "label1";
            label1.Size = new Size(44, 31);
            label1.TabIndex = 0;
            label1.Text = "ID:";
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.BackColor = Color.Tan;
            lblID.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            lblID.Location = new Point(357, 35);
            lblID.Name = "lblID";
            lblID.Size = new Size(0, 25);
            lblID.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.BlanchedAlmond;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label2.Location = new Point(202, 79);
            label2.Name = "label2";
            label2.Size = new Size(83, 31);
            label2.TabIndex = 2;
            label2.Text = "Name:";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = Color.Tan;
            lblName.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            lblName.Location = new Point(357, 79);
            lblName.Name = "lblName";
            lblName.Size = new Size(0, 25);
            lblName.TabIndex = 3;
            // 
            // lblGradeTitle
            // 
            lblGradeTitle.AutoSize = true;
            lblGradeTitle.BackColor = Color.BlanchedAlmond;
            lblGradeTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            lblGradeTitle.Location = new Point(200, 215);
            lblGradeTitle.Name = "lblGradeTitle";
            lblGradeTitle.Size = new Size(83, 31);
            lblGradeTitle.TabIndex = 4;
            lblGradeTitle.Text = "Grade:";
            // 
            // lblGrade
            // 
            lblGrade.AutoSize = true;
            lblGrade.BackColor = Color.Tan;
            lblGrade.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            lblGrade.Location = new Point(357, 215);
            lblGrade.Name = "lblGrade";
            lblGrade.Size = new Size(0, 25);
            lblGrade.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.BlanchedAlmond;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label4.Location = new Point(200, 262);
            label4.Name = "label4";
            label4.Size = new Size(88, 31);
            label4.TabIndex = 6;
            label4.Text = "Phone:";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.BackColor = Color.Tan;
            lblPhone.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            lblPhone.Location = new Point(357, 262);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(0, 25);
            lblPhone.TabIndex = 7;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.LemonChiffon;
            btnClose.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = SystemColors.ControlText;
            btnClose.Location = new Point(290, 327);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(94, 29);
            btnClose.TabIndex = 8;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.BlanchedAlmond;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label5.Location = new Point(202, 123);
            label5.Name = "label5";
            label5.Size = new Size(62, 31);
            label5.TabIndex = 9;
            label5.Text = "Age:";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.BackColor = Color.Tan;
            lblAge.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            lblAge.Location = new Point(357, 123);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(0, 25);
            lblAge.TabIndex = 10;
            // 
            // lbldepartmentTitle
            // 
            lbldepartmentTitle.AutoSize = true;
            lbldepartmentTitle.BackColor = Color.BlanchedAlmond;
            lbldepartmentTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            lbldepartmentTitle.Location = new Point(200, 171);
            lbldepartmentTitle.Name = "lbldepartmentTitle";
            lbldepartmentTitle.Size = new Size(150, 31);
            lbldepartmentTitle.TabIndex = 11;
            lbldepartmentTitle.Text = "Department:";
            // 
            // lblDepartment
            // 
            lblDepartment.BackColor = Color.Tan;
            lblDepartment.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            lblDepartment.Location = new Point(366, 179);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(75, 23);
            lblDepartment.TabIndex = 0;
            // 
            // StudentDetailsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.high_school_hallway_with_lockers_ai_generated_photo;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(891, 484);
            Controls.Add(lblDepartment);
            Controls.Add(lbldepartmentTitle);
            Controls.Add(lblAge);
            Controls.Add(label5);
            Controls.Add(btnClose);
            Controls.Add(lblPhone);
            Controls.Add(label4);
            Controls.Add(lblGrade);
            Controls.Add(lblGradeTitle);
            Controls.Add(lblName);
            Controls.Add(label2);
            Controls.Add(lblID);
            Controls.Add(label1);
            Name = "StudentDetailsForm";
            Text = "StudentDetailsForm";
            Load += StudentDetailsForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblID;
        private Label label2;
        private Label lblName;
        private Label lblGradeTitle;
        private Label lblGrade;
        private Label label4;
        private Label lblPhone;
        private Button btnClose;
        private Label label5;
        private Label lblAge;
        private Label lbldepartmentTitle;
        private Label lblDepartment;
    }
}
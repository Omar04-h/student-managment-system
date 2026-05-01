namespace WinFormsApp2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnOptions = new Button();
            comboBox1 = new ComboBox();
            label1 = new Label();
            txtSearchID = new TextBox();
            btnSearch = new Button();
            SuspendLayout();
            // 
            // btnOptions
            // 
            btnOptions.BackColor = Color.FromArgb(0, 0, 192);
            btnOptions.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOptions.ForeColor = Color.White;
            btnOptions.Location = new Point(889, 12);
            btnOptions.Name = "btnOptions";
            btnOptions.Size = new Size(94, 29);
            btnOptions.TabIndex = 0;
            btnOptions.Text = "Options";
            btnOptions.UseVisualStyleBackColor = false;
            btnOptions.Click += btnOptions_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Add Student", "Delete Student", "Display All", "Reset" });
            comboBox1.Location = new Point(889, 47);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(94, 28);
            comboBox1.TabIndex = 1;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(192, 192, 255);
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(405, 101);
            label1.Name = "label1";
            label1.Size = new Size(129, 30);
            label1.TabIndex = 2;
            label1.Text = "Student's ID";
            // 
            // txtSearchID
            // 
            txtSearchID.Location = new Point(405, 134);
            txtSearchID.Name = "txtSearchID";
            txtSearchID.Size = new Size(133, 27);
            txtSearchID.TabIndex = 3;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(128, 128, 255);
            btnSearch.BackgroundImageLayout = ImageLayout.Zoom;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(424, 167);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.istockphoto_173761967_612x612;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(995, 676);
            Controls.Add(btnSearch);
            Controls.Add(txtSearchID);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Controls.Add(btnOptions);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnOptions;
        private ComboBox comboBox1;
        private Label label1;
        private TextBox txtSearchID;
        private Button btnSearch;
    }
}

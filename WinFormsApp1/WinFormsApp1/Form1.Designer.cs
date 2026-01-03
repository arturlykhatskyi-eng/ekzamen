namespace StudentsLanguages
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.ComboBox cmbGroup;
        private System.Windows.Forms.CheckedListBox clbLanguages;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnShow;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtName = new System.Windows.Forms.TextBox();
            this.cmbGroup = new System.Windows.Forms.ComboBox();
            this.clbLanguages = new System.Windows.Forms.CheckedListBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnShow = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.txtName.Location = new System.Drawing.Point(20, 20);
            this.txtName.Size = new System.Drawing.Size(250, 23);
            this.txtName.PlaceholderText = "ПІБ";

            this.cmbGroup.Location = new System.Drawing.Point(20, 60);
            this.cmbGroup.Size = new System.Drawing.Size(250, 23);
            this.cmbGroup.Items.AddRange(new object[] {
                "П-21",
                "П-22",
                "Е-23"
            });

            this.clbLanguages.Location = new System.Drawing.Point(20, 100);
            this.clbLanguages.Size = new System.Drawing.Size(250, 100);
            this.clbLanguages.Items.AddRange(new object[] {
                "C#",
                "Java",
                "Python",
                "JavaScript",
                "PHP",
                "SQL"
            });

            this.btnAdd.Location = new System.Drawing.Point(20, 220);
            this.btnAdd.Size = new System.Drawing.Size(120, 30);
            this.btnAdd.Text = "Додати";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnShow.Location = new System.Drawing.Point(150, 220);
            this.btnShow.Size = new System.Drawing.Size(120, 30);
            this.btnShow.Text = "Показати";
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);

            this.ClientSize = new System.Drawing.Size(300, 280);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.cmbGroup);
            this.Controls.Add(this.clbLanguages);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnShow);
            this.Text = "Введення студентів";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
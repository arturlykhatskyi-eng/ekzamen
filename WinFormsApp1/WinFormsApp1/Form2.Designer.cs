namespace StudentsLanguages
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.CheckedListBox clbFilter;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.DataGridView dgv;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.clbFilter = new System.Windows.Forms.CheckedListBox();
            this.btnFilter = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();

            this.clbFilter.Location = new System.Drawing.Point(20, 20);
            this.clbFilter.Size = new System.Drawing.Size(200, 100);
            this.clbFilter.Items.AddRange(new object[] {
                "C#",
                "Java",
                "Python",
                "JavaScript",
                "PHP",
                "SQL"
            });

            this.btnFilter.Location = new System.Drawing.Point(240, 20);
            this.btnFilter.Size = new System.Drawing.Size(120, 30);
            this.btnFilter.Text = "Фільтр";
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);

            this.dgv.Location = new System.Drawing.Point(20, 140);
            this.dgv.Size = new System.Drawing.Size(500, 200);

            this.ClientSize = new System.Drawing.Size(550, 360);
            this.Controls.Add(this.clbFilter);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.dgv);
            this.Text = "Результати";
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
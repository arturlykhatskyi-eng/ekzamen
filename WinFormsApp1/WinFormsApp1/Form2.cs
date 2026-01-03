using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace StudentsLanguages
{
    // Форма Form2 призначена для фільтрації та відображення студентів
    // за вибраними мовами у таблиці DataGridView
    public partial class Form2 : Form
    {
        private List<Student> students;

        // Конструктор форми, приймає список студентів
        public Form2(List<Student> students)
        {
            InitializeComponent();
            this.students = students;
            dgv.AutoGenerateColumns = true;
        }

        private void btnFilter_Click(object sender, System.EventArgs e)
        {
            // Обробник натискання кнопки фільтрації
            var selectedLangs = clbFilter.CheckedItems
                .Cast<string>()
                .ToList();

            var result = students
                .Where(s => selectedLangs.All(l => s.Languages.Contains(l)))
                .ToList();

            dgv.DataSource = result;
        }
    }
}
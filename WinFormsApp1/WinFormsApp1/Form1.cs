using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using System.Xml.Linq;

namespace StudentsLanguages
{
    public partial class Form1 : Form
    {
        private const string FileName = "students.json";
        private List<Student> students = new();

        public Form1()
        {
            InitializeComponent();

            // Починаємо роботу з порожнього списку студентів
            students = new List<Student>();
        }

        private void LoadStudents()
        {
            if (File.Exists(FileName))
            {
                string json = File.ReadAllText(FileName);
                students = JsonSerializer.Deserialize<List<Student>>(json) ?? new();
            }
        }

        private void SaveStudents()
        {
            string json = JsonSerializer.Serialize(students, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(FileName, json);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || cmbGroup.SelectedIndex == -1)
            {
                MessageBox.Show("Заповніть всі поля");
                return;
            }

            var langs = new List<string>();
            foreach (var item in clbLanguages.CheckedItems)
                langs.Add(item.ToString());

            if (langs.Count == 0)
            {
                MessageBox.Show("Оберіть хоча б одну мову");
                return;
            }

            students.Add(new Student
            {
                FullName = txtName.Text,
                Group = cmbGroup.SelectedItem.ToString(),
                Languages = langs
            });

            SaveStudents();
            MessageBox.Show("Студента додано");

            txtName.Clear();
            cmbGroup.SelectedIndex = -1;
            for (int i = 0; i < clbLanguages.Items.Count; i++)
                clbLanguages.SetItemChecked(i, false);
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            new Form2(students).ShowDialog();
        }
    }
}

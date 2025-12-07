using ORMSchoolLIst.Data;
using ORMSchoolLIst.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ORMSchoolLIst
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadData();
        }
        private void LoadData()
        {
            using (var db = new SchoolContext())
            {
                dataGridView1.DataSource = db.Students.ToList();
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Името не може да е празно.");
                return;
            }

            using (var db = new SchoolContext())
            {
                var student = new Student
                {
                    Name = txtName.Text,
                    Age = int.TryParse(txtAge.Text, out int age) ? age : (int?)null,
                    Class = txtClass.Text
                };
                db.Students.Add(student);
                db.SaveChanges();
            }
            LoadData();
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            int id = (int)dataGridView1.SelectedRows[0].Cells["Id"].Value;
            using (var db = new SchoolContext())
            {
                var student = db.Students.Find(id);
                if (student != null)
                {
                    student.Name = txtName.Text;
                    student.Age = int.TryParse(txtAge.Text, out int age) ? age : (int?)null;
                    student.Class = txtClass.Text;
                    db.SaveChanges();
                }
            }
            LoadData();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            int id = (int)dataGridView1.SelectedRows[0].Cells["Id"].Value;
            using (var db = new SchoolContext())
            {
                var student = db.Students.Find(id);
                if (student != null)
                {
                    db.Students.Remove(student);
                    db.SaveChanges();
                }
            }
            LoadData();
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;
            var row = dataGridView1.SelectedRows[0];
            txtName.Text = row.Cells["Name"].Value.ToString();
            txtAge.Text = row.Cells["Age"].Value?.ToString() ?? "";
            txtClass.Text = row.Cells["Class"].Value?.ToString() ?? "";
        }
    }
}
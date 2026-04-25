using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvEmployeeList.ColumnCount = 4;

            dgvEmployeeList.Columns[0].Name = "Employee ID";
            dgvEmployeeList.Columns[1].Name = "First Name";
            dgvEmployeeList.Columns[2].Name = "Last Name";
            dgvEmployeeList.Columns[3].Name = "Position";
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            Employee emp = new Employee(
                txtEmployeeID.Text,
                txtFirstName.Text,
                txtLastName.Text,
                txtPosition.Text);

            dgvEmployeeList.Rows.Add(
                emp.EmpID,
                emp.FirstName,
                emp.LastName,
                emp.Position);

            txtEmployeeID.Clear();
            txtEmployeeID.Clear();
            txtEmployeeID.Clear();
            txtEmployeeID.Clear();
        }
    }
}

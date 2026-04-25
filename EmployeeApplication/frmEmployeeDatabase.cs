using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


using EmployeeNamespace;
namespace EmployeeApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frmEmployeeDatabase_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnCount = 4;
            dataGridView1.Columns[0].Name = "Employee ID";
            dataGridView1.Columns[1].Name = "First Name";
            dataGridView1.Columns[2].Name = "Last Name";
            dataGridView1.Columns[3].Name = "Position";
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            Employee emp = new Employee(
                txtEmployeeID.Text,
                txtFirstName.Text,
                txtLastName.Text,
                txtPosition.Text
            );

            dataGridView1.Rows.Add(
 
                emp.EmployeeID,
                emp.FirstName,
                emp.LastName,
                emp.Position
);

            txtEmployeeID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPosition.Clear();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}

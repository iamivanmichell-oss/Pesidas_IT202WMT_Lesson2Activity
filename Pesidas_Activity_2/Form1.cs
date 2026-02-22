using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pesidas_Activity_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        //Question 2:
        private void button1_Click(object sender, EventArgs e)
        {
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = "Image Files (.jpg; *.jpeg; *.png; *.gif; *.bmp)|.jpg; .jpeg; *.png; *.gif; *.bmp|All files (.*)|*.*";
				openFileDialog.Title = "Select an Image File";

				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					try
					{
						pictureBox1.Image = Image.FromFile(openFileDialog.FileName); 
					}
					catch (Exception ex)
					{
						MessageBox.Show("Error loading image: " + ex.Message);
					}
				}
		}

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lblTotalUnits_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label7_Click_1(object sender, EventArgs e)
        {

        }

        //Question 4:
        private void btmNew_Click(object sender, EventArgs e)
        {
            txtBooklet.Clear();
            txtBookletFee.Clear();
            txtCiscoFee.Clear();
            txtCiscoLabFee.Clear();
            txtComLabFee.Clear();
            txtCoursecode.Clear();
            txtCoursedesc.Clear();
            txtCoursenum.Clear();
            txtCreditUnit.Clear();
            txtDay.Clear();
            txtLabFee.Clear();
            txtMisc.Clear();
            txtName.Clear();
            txtScholar.Clear();
            txtStudnum.Clear(); 
            txtTime.Clear();
            txtTotalAll.Clear();
            txtTotalFee.Clear();
            txtTotalMiscFee.Clear();
            txtTotalOther.Clear();
            txtTotalTuitionFee.Clear();
            txtTotalUnits.Clear();
            txtTuition.Clear();
            txtUnitLab.Clear();
            txtUnitLec.Clear();
            txtUnits.Clear();
            txtYear.Clear();
            cmbPrograms.Text = "";
            dtpDate.Value = DateTime.Now;

		}

        private void cmbPrograms_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
			// 1. Add data to a DataGridView (better for tables like yours)
			dgvData.Rows.Add(
				txtCoursenum.Text,
                txtCoursecode.Text,
				txtCoursedesc.Text,
				txtUnitLec.Text,
				txtUnitLab.Text,
				txtCreditUnit.Text,
				txtTime.Text,
				txtDay.Text
			);

			
		}
    }
}

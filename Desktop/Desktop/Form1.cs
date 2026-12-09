using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Desktop
{
    public partial class Form1 : Form
    {
        DataOperation clsDataOperation = new DataOperation();
        BindingSource bindingSource = new BindingSource();

        public Form1()
        {
            InitializeComponent();
            bindingSource.PositionChanged += BindingSource_PositionChanged;
        }

        private void frmStudentData_Load(object sender, EventArgs e)
        {
            GetData("");
        }

        void GetData(string Condetion)
        {
            bindingSource.DataSource = clsDataOperation.GetData("Select * from Students " + Condetion);
            txtBindingCounter.Text = $"{1} from {bindingSource.Count}";
            dataGridViewStudents.DataSource = bindingSource;
            txtId.DataBindings.Clear();
            txtname.DataBindings.Clear();
            txtCountry.DataBindings.Clear();
            dtBirthDate.DataBindings.Clear();

            txtId.DataBindings.Add("Text", bindingSource, "Id");
            txtname.DataBindings.Add("Text", bindingSource, "Name");
            txtCountry.DataBindings.Add("Text", bindingSource, "Country");
            dtBirthDate.DataBindings.Add("Text", bindingSource, "BirthDate");

            UpdateGenderCheckboxes();
        }
        private void BindingSource_PositionChanged(object sender, EventArgs e)
        {
            UpdateGenderCheckboxes();
        }

        private void UpdateGenderCheckboxes()
        {
            if (bindingSource.Current is DataRowView rowView)
            {
                if (rowView["Gender"] != DBNull.Value)
                {
                    int gender = Convert.ToInt32(rowView["Gender"]);
                    GenderCheckMale.Checked = (gender == 1);
                    GenderCheckFemale.Checked = (gender == 0);
                }
                else
                {
                    GenderCheckMale.Checked = false;
                    GenderCheckFemale.Checked = false;
                }
            }
        }
        private void SetGenderValue(int value)
        {
            if (bindingSource.Current is DataRowView rowView)
            {
                rowView["Gender"] = value;
            }
        }

        private void GenderCheckMale_CheckedChanged(object sender, EventArgs e)
        {
            if (GenderCheckMale.Checked)
            {
                GenderCheckFemale.Checked = false;
                SetGenderValue(1);
            }
        }

        private void GenderCheckFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (GenderCheckFemale.Checked)
            {
                GenderCheckMale.Checked = false;
                SetGenderValue(0); 
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            bindingSource.AddNew();
            GenderCheckMale.Checked = true; 
            SetGenderValue(1);
            txtBindingCounter.Text = $"{bindingSource.Position + 1} from {bindingSource.Count}";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            this.Validate();
            bindingSource.EndEdit();
            clsDataOperation.SaveAll();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridViewStudents.Rows.RemoveAt(dataGridViewStudents.CurrentRow.Index);
                clsDataOperation.SaveAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка");
                GetData("");
            }
        }

        private void btnLeftEnd_Click(object sender, EventArgs e)
        {
            bindingSource.Position = 0;
            txtBindingCounter.Text = $"{bindingSource.Position + 1} from {bindingSource.Count}";
        }

        private void btnLeft_Click(object sender, EventArgs e)
        {
            bindingSource.Position -= 1;
            txtBindingCounter.Text = $"{bindingSource.Position + 1} from {bindingSource.Count}";
        }

        private void btnRight_Click(object sender, EventArgs e)
        {
            bindingSource.Position += 1;
            txtBindingCounter.Text = $"{bindingSource.Position + 1} from {bindingSource.Count}";
        }

        private void btnRightEnd_Click(object sender, EventArgs e)
        {
            bindingSource.Position = bindingSource.Count - 1;
            txtBindingCounter.Text = $"{bindingSource.Position + 1} from {bindingSource.Count}";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            GetData("");
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            GetData("where Name like '%" + txtFind.Text + "%'");
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}

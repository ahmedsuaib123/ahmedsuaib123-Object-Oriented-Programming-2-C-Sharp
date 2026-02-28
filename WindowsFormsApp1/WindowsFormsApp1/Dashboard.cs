using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace WindowsFormsApp1
{
    public partial class Dashboard : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-HOP36BN\\SQLEXPRESS;Initial Catalog=DemoDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
        public Dashboard()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {
            
        }

       

        private void Clear_Button_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox1.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {



            //if(textBox1.Text=="admin" && textBox2.Text == "admin")
            //{
            //    Form1 f1=new Form1();
            //    f1.Show();
            //    this.Hide();
            //}
            //else
            //{
            //    MessageBox.Show("Wrong Credentials!! \n Try Again.");
            //}

            string query = "select * from Logininfo where Username='" + textBox1.Text + "' and Password='" + textBox2.Text + "'";


            SqlDataAdapter sda = new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            sda.Fill(dt);

            if (dt.Rows.Count == 1)
            {
                if (dt.Rows[0][4].ToString() == "1")
                {
                    if (dt.Rows[0][3].ToString() == "admin")
                    {
                        //new AdminDashboard().Show();
                        this.Hide();
                    }
                    else if (dt.Rows[0][3].ToString() == "employee")
                    {
                        //new PatientDashboard().Show();
                        this.Hide();
                    }
                    else if (dt.Rows[0][3].ToString() == "buyer")
                    {
                        //new DoctorDashboard().Show();
                        this.Hide();
                    }
                    else if (dt.Rows[0][3].ToString() == "seller")
                    {
                        //new DoctorDashboard().Show();
                        this.Hide();
                    }
                }
                else
                {
                    MessageBox.Show("Account is disabled. Contact with admin");
                }
            }
            else
            {
                MessageBox.Show("Wrong Credentials!! \n Try Again.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult dr=MessageBox.Show("Do you really want to close the application?","Closing Window",MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question);
            if (dr==DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {


            string Insert_query = "insert into Logininfo values('"+textBox1.Text+ "','"+textBox2.Text+ "','"+comboBox1.Text+"','0')";
            
            
            SqlCommand cmd = new SqlCommand(Insert_query,con); 

            con.Open();

            if (con.State == ConnectionState.Open)
            {
                int result = cmd.ExecuteNonQuery(); // query execute

                if (result >0) {
                    MessageBox.Show("Insertion query is successfull");
                }
                else
                {
                    MessageBox.Show("Insertion query is not successfull");
                }
            }
            else
            {
                MessageBox.Show("Database Connection is not  valid");
            }
            
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            string update_query = "update Logininfo set Password =  '"+textBox3.Text+"' where Username = '"+textBox1.Text+"' and Password = '"+textBox2.Text+"'";

            SqlCommand cmd = new SqlCommand(update_query, con);

            con.Open();

            if (con.State == ConnectionState.Open)
            {
                int result = cmd.ExecuteNonQuery(); // query execute

                if (result > 0)
                {
                    MessageBox.Show("Update query is successfull");
                }
                else
                {
                    MessageBox.Show("Update query is not successfull");
                }
            }
            else
            {
                MessageBox.Show("Database Connection is not  valid");
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string delete_query = "DELETE  Logininfo where Username = '" + textBox1.Text + "' AND Password = '" + textBox2.Text + "'";


            SqlCommand cmd = new SqlCommand(delete_query, con);

            con.Open();

            if (con.State == ConnectionState.Open)
            {
                
                int result = cmd.ExecuteNonQuery();
                

                if (result > 0)
                {
                    MessageBox.Show("Delete query is successfull");
                }
                else
                {
                    MessageBox.Show("Delete query is not successfull");
                }
            }
            else
            {
                MessageBox.Show("Database Connection is not  valid");
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            //string query = "select ID,Username,Role,Status from Logininfo ";
            string query = "select * from Logininfo ";


            SqlDataAdapter sda = new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            sda.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            string query = "select ID,Username,Role,Status from Logininfo where Username like '" + textBox4.Text + "%'";


            SqlDataAdapter sda = new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            sda.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];
            textBox1.Text = selectedRow.Cells[1].Value.ToString();
            textBox2.Text=selectedRow.Cells[2].Value.ToString();
        }
    }
}

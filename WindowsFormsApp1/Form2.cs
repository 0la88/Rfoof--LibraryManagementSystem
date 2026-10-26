using System;

using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string conString = "Server=DESKTOP-4KC9IT6\\SQLEXPRESS;Database=RfoofDb;Integrated Security=True;TrustServerCertificate=True;";
            using (SqlConnection con = new SqlConnection(conString))
            {
            
                    // الكود بقى مجهز يبعت الاسم، الجنسية، وسنة الميلاد
                    string query = "INSERT INTO Authors (Name, Nationality, DateOfBirth) VALUES (@Name, @Nationality, @DateOfBirth)";
                    System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@Name", textBox1.Text);        // بياخد الاسم من المربع الأول
                    cmd.Parameters.AddWithValue("@Nationality", textBox2.Text); // بياخد الجنسية من المربع التاني
                    cmd.Parameters.AddWithValue("@DateOfBirth", textBox3.Text); // بياخد سنة الميلاد من المربع التالت

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("تم الحفظ بنجاح!");
                    this.Close();
                }
            }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
    }

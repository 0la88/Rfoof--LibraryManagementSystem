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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string conString = "Server=DESKTOP-4KC9IT6\\SQLEXPRESS;Database=RfoofDb;Integrated Security=True;TrustServerCertificate=True;";
            using (SqlConnection con = new SqlConnection(conString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Authors", con);
                System.Data.DataTable dt = new System.Data.DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
       Form2 f2 = new Form2();
        f2.ShowDialog(); 

string conString = "Server=DESKTOP-4KC9IT6\\SQLEXPRESS;Database=RfoofDb;Integrated Security=True;TrustServerCertificate=True;";
using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(conString))
{
    System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter("SELECT * FROM Authors", con);
    System.Data.DataTable dt = new System.Data.DataTable();
    da.Fill(dt);
    dataGridView1.DataSource = dt; 
}
        }
 
    }
}

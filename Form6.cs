using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;

namespace Software_Engineering__Project
{
    public partial class Form6 : Form
    {
        OracleConnection conn;
        string ordb = "Data Source = orcl;User Id = railway ; Password = 1234";
        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            conn = new OracleConnection(ordb);
            conn.Open();
        }

        private void btn_login_Click(object sender, EventArgs e)
        {


            string query = "SELECT COUNT(*) FROM Users WHERE Username = :u1 AND Password = :p1";
            OracleCommand cmd = new OracleCommand(query, conn);
            cmd.BindByName = true;
            cmd.Parameters.Clear();

            cmd.Parameters.Add("u1", OracleDbType.Varchar2).Value = txt_username.Text;
            cmd.Parameters.Add("p1", OracleDbType.Varchar2).Value = txt_password.Text;

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            if (count > 0)
            {
                MessageBox.Show("تم تسجيل الدخول بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة!", "فشل الدخول",
                     MessageBoxButtons.OK, MessageBoxIcon.Error);


                txt_password.Clear();
                txt_password.Focus();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void txt_password_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

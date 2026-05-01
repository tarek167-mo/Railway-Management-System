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
    public partial class Form5 : Form
    {

        string ordb = "Data Source = orcl;User Id = railway ; Password = 1234";

        OracleDataAdapter da;
        DataTable dt;
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            string cmdstr = "SELECT schedule_id, train_id, source_station_id, dest_station_id, departure_time, arrival_time, ticket_price, available_seats, status FROM Train_Schedules WHERE status = :status";

            da = new OracleDataAdapter(cmdstr, ordb);
            da.SelectCommand.Parameters.Add("status", txtFilter.Text);
            OracleCommandBuilder builder = new OracleCommandBuilder(da);

            dt = new DataTable();
            da.Fill(dt);

            dgvSchedules.DataSource = dt;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            da.Update(dt);

            MessageBox.Show("Changes saved successfully!");
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}

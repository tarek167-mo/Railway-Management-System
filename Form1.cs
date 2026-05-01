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
using Microsoft.VisualBasic;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace Software_Engineering__Project
{
    public partial class Form1 : Form
    {
        OracleConnection conn;
        string ordb = "Data Source = orcl;User Id = railway ; Password = 1234";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            conn = new OracleConnection(ordb);
                conn.Open();
        }

        private void Ticket_Booking_Click(object sender, EventArgs e)
        {
            Form4 f1 = new Form4();
           
            f1.Show();
        }

        private void Schedule_Mangement_Click(object sender, EventArgs e)
        {
            Form5 f2 = new Form5();
            f2.Show();
        }

        private void Booking_Report_Click(object sender, EventArgs e)
        {
            BookingsReport report = new BookingsReport();

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter Passenger ID (0 for all):", "Parameter", "0");

            if (input != "0" && !string.IsNullOrEmpty(input))
            {
                report.SetParameterValue("PassengerId", int.Parse(input));
            }

            Form2 viewer = new Form2();
            viewer.crystalReportViewer1.ReportSource = report;
            viewer.Show();
        }

        private void Schedule_Report_Click(object sender, EventArgs e)
        {

            // Create the report object

            SchedulesReport report = new SchedulesReport();

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter Station Name (leave blank for all):", "Parameter", "");

            // Only set filter if user typed something
            if (input != "")
                report.SetParameterValue("StationName", input);

            Form2 viewer = new Form2();
            viewer.crystalReportViewer1.ReportSource = report;
            viewer.Show();


        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}

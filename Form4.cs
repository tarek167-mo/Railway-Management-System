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
    public partial class Form4 : Form
    {
        string ordb = "Data Source = orcl;User Id = scott ; Password = tiger";
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
           
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            OracleConnection conn = new OracleConnection(ordb);
            conn.Open();


            int numSeats = int.Parse(txtSeats.Text);
            decimal price = decimal.Parse(txtPrice.Text); // user fills price from search results
            decimal total = numSeats * price;

            string bookRef = "RMS-" + DateTime.Now.ToString("yyyyMMddHHmm");

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "INSERT INTO Bookings (booking_id, passenger_id, schedule_id, booking_ref, booking_date, num_seats, total_amount, booking_status) VALUES (seq_booking_id.NEXTVAL, :pid, :sid, :ref, SYSDATE, :seats, :total, 'Confirmed') RETURNING booking_id INTO :newid";
            cmd.Parameters.Add("pid", txtPassengerId.Text);
            cmd.Parameters.Add("sid", txtScheduleId.Text);
            cmd.Parameters.Add("ref", bookRef);
            cmd.Parameters.Add("seats", numSeats);
            cmd.Parameters.Add("total", total);
            cmd.Parameters.Add("newid", OracleDbType.Int32).Direction = ParameterDirection.Output;
            cmd.CommandType = CommandType.Text;

            cmd.ExecuteNonQuery();


            int newBookingId = int.Parse(cmd.Parameters["newid"].Value.ToString());
            MessageBox.Show("Booking done! Booking ID = " + newBookingId + " Reference = " + bookRef);
        }

        private void btnGetOne_Click(object sender, EventArgs e)
        {
            OracleConnection conn = new OracleConnection(ordb);
            conn.Open();

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "sp_get_booking";
            cmd.Parameters.Add("p_booking_id", txtBookingId.Text);
            cmd.Parameters.Add("p_passenger_id", OracleDbType.Int32, ParameterDirection.Output);
            cmd.Parameters.Add("p_schedule_id", OracleDbType.Int32, ParameterDirection.Output);
            cmd.Parameters.Add("p_num_seats", OracleDbType.Int32, ParameterDirection.Output);
            cmd.Parameters.Add("p_total_amount", OracleDbType.Decimal, ParameterDirection.Output);
            cmd.Parameters.Add("p_status", OracleDbType.Varchar2, 20).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("p_found", OracleDbType.Int32, ParameterDirection.Output);
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.ExecuteNonQuery();

            if (cmd.Parameters["p_found"].Value.ToString() == "1")
            {
                lblPasId.Text = cmd.Parameters["p_passenger_id"].Value.ToString();
                lblSchedId.Text = cmd.Parameters["p_schedule_id"].Value.ToString();
                lblSeats.Text = cmd.Parameters["p_num_seats"].Value.ToString();
                lblTotal.Text = cmd.Parameters["p_total_amount"].Value.ToString();
                lblStatus.Text = cmd.Parameters["p_status"].Value.ToString();
            }
            else
            {
                MessageBox.Show("Booking not found.");
            }
        }

        private void btnGetAll_Click(object sender, EventArgs e)
        {
            OracleConnection conn = new OracleConnection(ordb);
            conn.Open();


            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "sp_get_passenger_bookings";
            cmd.Parameters.Add("p_passenger_id", txtPassId.Text);
            cmd.Parameters.Add("p_results", OracleDbType.RefCursor, ParameterDirection.Output);
            cmd.CommandType = CommandType.StoredProcedure;

            OracleDataReader dr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(dr);
            dgvBookings.DataSource = dt;
        }

        OracleDataAdapter adapter;
        DataTable dt;

        private void btnCancel_Click(object sender, EventArgs e)
        {
            OracleConnection conn = new OracleConnection(ordb);
            conn.Open();


            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = @"SELECT ts.schedule_id, t.train_number, s1.station_name AS From_Station, s2.station_name AS To_Station, ts.departure_time, ts.arrival_time, ts.ticket_price, ts.available_seats
                                FROM Train_Schedules ts, Trains t, Stations s1, Stations s2
                                WHERE ts.train_id = t.train_id
                                AND ts.source_station_id = s1.station_id
                                AND ts.dest_station_id = s2.station_id
                                AND ts.source_station_id = :src
                                AND ts.dest_station_id = :dst
                                AND ts.available_seats > 0 ";
            cmd.Parameters.Add("src", txtSourceId.Text);
            cmd.Parameters.Add("dst", txtDestId.Text);
            cmd.CommandType = CommandType.Text;

            OracleDataReader dr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(dr);
            dgvTrains.DataSource = dt;

        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            OracleConnection conn = new OracleConnection(ordb);
            conn.Open();



            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = @"SELECT ts.schedule_id, t.train_number, s1.station_name AS From_Station, s2.station_name AS To_Station, ts.departure_time, ts.arrival_time, ts.ticket_price, ts.available_seats
                                FROM Train_Schedules ts, Trains t, Stations s1, Stations s2
                                WHERE ts.train_id = t.train_id
                                AND ts.source_station_id = s1.station_id
                                AND ts.dest_station_id = s2.station_id
                                AND ts.source_station_id = :src
                                AND ts.dest_station_id = :dst
                                AND ts.available_seats > 0 ";
            cmd.Parameters.Add("src", txtSourceId.Text);
            cmd.Parameters.Add("dst", txtDestId.Text);
            cmd.CommandType = CommandType.Text;

            OracleDataReader dr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(dr);
            dgvTrains.DataSource = dt;
        }
    }
}

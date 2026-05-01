
namespace Software_Engineering__Project
{
    partial class Form4
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblSeats = new System.Windows.Forms.Label();
            this.lblSchedId = new System.Windows.Forms.Label();
            this.lblPassId = new System.Windows.Forms.Label();
            this.btnGetOne = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.btnBook = new System.Windows.Forms.Button();
            this.dgvBookings = new System.Windows.Forms.DataGridView();
            this.btnGetAll = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtSeats = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtScheduleId = new System.Windows.Forms.TextBox();
            this.txtPassId = new System.Windows.Forms.TextBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.txtBookingId = new System.Windows.Forms.TextBox();
            this.txtCancelId = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblPasId = new System.Windows.Forms.Label();
            this.txtPassengerId = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvTrains = new System.Windows.Forms.DataGridView();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtDestId = new System.Windows.Forms.TextBox();
            this.txtSourceId = new System.Windows.Forms.TextBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrains)).BeginInit();
            this.groupBox4.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(734, 223);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(24, 19);
            this.lblStatus.TabIndex = 7;
            this.lblStatus.Text = "—";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(582, 223);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(24, 19);
            this.lblTotal.TabIndex = 6;
            this.lblTotal.Text = "—";
            // 
            // lblSeats
            // 
            this.lblSeats.AutoSize = true;
            this.lblSeats.Location = new System.Drawing.Point(408, 223);
            this.lblSeats.Name = "lblSeats";
            this.lblSeats.Size = new System.Drawing.Size(24, 19);
            this.lblSeats.TabIndex = 5;
            this.lblSeats.Text = "—";
            // 
            // lblSchedId
            // 
            this.lblSchedId.AutoSize = true;
            this.lblSchedId.Location = new System.Drawing.Point(245, 223);
            this.lblSchedId.Name = "lblSchedId";
            this.lblSchedId.Size = new System.Drawing.Size(24, 19);
            this.lblSchedId.TabIndex = 4;
            this.lblSchedId.Text = "—";
            // 
            // lblPassId
            // 
            this.lblPassId.AutoSize = true;
            this.lblPassId.Location = new System.Drawing.Point(69, 223);
            this.lblPassId.Name = "lblPassId";
            this.lblPassId.Size = new System.Drawing.Size(0, 19);
            this.lblPassId.TabIndex = 3;
            // 
            // btnGetOne
            // 
            this.btnGetOne.Location = new System.Drawing.Point(286, 122);
            this.btnGetOne.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnGetOne.Name = "btnGetOne";
            this.btnGetOne.Size = new System.Drawing.Size(202, 45);
            this.btnGetOne.TabIndex = 2;
            this.btnGetOne.Text = "Get Booking";
            this.btnGetOne.UseVisualStyleBackColor = true;
            this.btnGetOne.Click += new System.EventHandler(this.btnGetOne_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(75, 39);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(165, 19);
            this.label7.TabIndex = 1;
            this.label7.Text = "Booking ID to look up";
            // 
            // btnBook
            // 
            this.btnBook.Location = new System.Drawing.Point(286, 247);
            this.btnBook.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnBook.Name = "btnBook";
            this.btnBook.Size = new System.Drawing.Size(202, 44);
            this.btnBook.TabIndex = 8;
            this.btnBook.Text = "Book Ticket";
            this.btnBook.UseVisualStyleBackColor = true;
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            // 
            // dgvBookings
            // 
            this.dgvBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBookings.Location = new System.Drawing.Point(84, 167);
            this.dgvBookings.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvBookings.Name = "dgvBookings";
            this.dgvBookings.RowHeadersWidth = 51;
            this.dgvBookings.RowTemplate.Height = 24;
            this.dgvBookings.Size = new System.Drawing.Size(575, 135);
            this.dgvBookings.TabIndex = 3;
            // 
            // btnGetAll
            // 
            this.btnGetAll.Location = new System.Drawing.Point(304, 119);
            this.btnGetAll.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnGetAll.Name = "btnGetAll";
            this.btnGetAll.Size = new System.Drawing.Size(141, 39);
            this.btnGetAll.TabIndex = 2;
            this.btnGetAll.Text = "Get All Bookings";
            this.btnGetAll.UseVisualStyleBackColor = true;
            this.btnGetAll.Click += new System.EventHandler(this.btnGetAll_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(84, 37);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(180, 19);
            this.label8.TabIndex = 1;
            this.label8.Text = "Passenger ID for history";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(484, 141);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(43, 19);
            this.label6.TabIndex = 7;
            this.label6.Text = "Price";
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(484, 169);
            this.txtPrice.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(224, 27);
            this.txtPrice.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(72, 142);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(127, 19);
            this.label5.TabIndex = 5;
            this.label5.Text = "Number of Seats";
            // 
            // txtSeats
            // 
            this.txtSeats.Location = new System.Drawing.Point(69, 170);
            this.txtSeats.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSeats.Name = "txtSeats";
            this.txtSeats.Size = new System.Drawing.Size(228, 27);
            this.txtSeats.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(484, 48);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 19);
            this.label4.TabIndex = 3;
            this.label4.Text = "schdule ID";
            // 
            // txtScheduleId
            // 
            this.txtScheduleId.Location = new System.Drawing.Point(484, 74);
            this.txtScheduleId.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtScheduleId.Name = "txtScheduleId";
            this.txtScheduleId.Size = new System.Drawing.Size(224, 27);
            this.txtScheduleId.TabIndex = 2;
            // 
            // txtPassId
            // 
            this.txtPassId.Location = new System.Drawing.Point(84, 64);
            this.txtPassId.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPassId.Name = "txtPassId";
            this.txtPassId.Size = new System.Drawing.Size(532, 27);
            this.txtPassId.TabIndex = 0;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(304, 122);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(141, 45);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel Booking";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // txtBookingId
            // 
            this.txtBookingId.Location = new System.Drawing.Point(72, 66);
            this.txtBookingId.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtBookingId.Name = "txtBookingId";
            this.txtBookingId.Size = new System.Drawing.Size(636, 27);
            this.txtBookingId.TabIndex = 0;
            // 
            // txtCancelId
            // 
            this.txtCancelId.Location = new System.Drawing.Point(91, 66);
            this.txtCancelId.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCancelId.Name = "txtCancelId";
            this.txtCancelId.Size = new System.Drawing.Size(525, 27);
            this.txtCancelId.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(69, 48);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(102, 19);
            this.label3.TabIndex = 1;
            this.label3.Text = "Passenger ID";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblPasId);
            this.groupBox3.Controls.Add(this.lblStatus);
            this.groupBox3.Controls.Add(this.lblTotal);
            this.groupBox3.Controls.Add(this.lblSeats);
            this.groupBox3.Controls.Add(this.lblSchedId);
            this.groupBox3.Controls.Add(this.lblPassId);
            this.groupBox3.Controls.Add(this.btnGetOne);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.txtBookingId);
            this.groupBox3.Location = new System.Drawing.Point(178, 749);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox3.Size = new System.Drawing.Size(826, 262);
            this.groupBox3.TabIndex = 8;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "get one booking";
            // 
            // lblPasId
            // 
            this.lblPasId.AutoSize = true;
            this.lblPasId.Location = new System.Drawing.Point(65, 223);
            this.lblPasId.Name = "lblPasId";
            this.lblPasId.Size = new System.Drawing.Size(24, 19);
            this.lblPasId.TabIndex = 8;
            this.lblPasId.Text = "—";
            // 
            // txtPassengerId
            // 
            this.txtPassengerId.Location = new System.Drawing.Point(69, 74);
            this.txtPassengerId.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPassengerId.Name = "txtPassengerId";
            this.txtPassengerId.Size = new System.Drawing.Size(228, 27);
            this.txtPassengerId.TabIndex = 0;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(91, 38);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(146, 19);
            this.label10.TabIndex = 1;
            this.label10.Text = "Bookin ID to cancel";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(480, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(164, 19);
            this.label2.TabIndex = 5;
            this.label2.Text = "Destination Station ID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(69, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(131, 19);
            this.label1.TabIndex = 4;
            this.label1.Text = "Source station ID";
            // 
            // dgvTrains
            // 
            this.dgvTrains.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTrains.Location = new System.Drawing.Point(48, 167);
            this.dgvTrains.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvTrains.Name = "dgvTrains";
            this.dgvTrains.RowHeadersWidth = 51;
            this.dgvTrains.RowTemplate.Height = 24;
            this.dgvTrains.Size = new System.Drawing.Size(703, 135);
            this.dgvTrains.TabIndex = 3;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(286, 116);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(202, 42);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Search Trains";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click_1);
            // 
            // txtDestId
            // 
            this.txtDestId.Location = new System.Drawing.Point(480, 64);
            this.txtDestId.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtDestId.Name = "txtDestId";
            this.txtDestId.Size = new System.Drawing.Size(228, 27);
            this.txtDestId.TabIndex = 1;
            // 
            // txtSourceId
            // 
            this.txtSourceId.Location = new System.Drawing.Point(69, 64);
            this.txtSourceId.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSourceId.Name = "txtSourceId";
            this.txtSourceId.Size = new System.Drawing.Size(228, 27);
            this.txtSourceId.TabIndex = 0;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.dgvBookings);
            this.groupBox4.Controls.Add(this.btnGetAll);
            this.groupBox4.Controls.Add(this.label8);
            this.groupBox4.Controls.Add(this.txtPassId);
            this.groupBox4.Location = new System.Drawing.Point(1034, 40);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox4.Size = new System.Drawing.Size(713, 332);
            this.groupBox4.TabIndex = 9;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "All Bookings";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnBook);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.txtPrice);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.txtSeats);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txtScheduleId);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.txtPassengerId);
            this.groupBox2.Location = new System.Drawing.Point(178, 397);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox2.Size = new System.Drawing.Size(826, 316);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Book a Ticket";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.dgvTrains);
            this.groupBox1.Controls.Add(this.btnSearch);
            this.groupBox1.Controls.Add(this.txtDestId);
            this.groupBox1.Controls.Add(this.txtSourceId);
            this.groupBox1.Location = new System.Drawing.Point(178, 40);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Size = new System.Drawing.Size(826, 332);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Search Trains";
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.btnCancel);
            this.groupBox6.Controls.Add(this.label10);
            this.groupBox6.Controls.Add(this.txtCancelId);
            this.groupBox6.Location = new System.Drawing.Point(1034, 397);
            this.groupBox6.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox6.Size = new System.Drawing.Size(713, 316);
            this.groupBox6.TabIndex = 10;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Cancel Booking";
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1050);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox6);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form4";
            this.Text = "Ticket Booking";
            this.Load += new System.EventHandler(this.Form4_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrains)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblSeats;
        private System.Windows.Forms.Label lblSchedId;
        private System.Windows.Forms.Label lblPassId;
        private System.Windows.Forms.Button btnGetOne;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.DataGridView dgvBookings;
        private System.Windows.Forms.Button btnGetAll;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtSeats;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtScheduleId;
        private System.Windows.Forms.TextBox txtPassId;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TextBox txtBookingId;
        private System.Windows.Forms.TextBox txtCancelId;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lblPasId;
        private System.Windows.Forms.TextBox txtPassengerId;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvTrains;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtDestId;
        private System.Windows.Forms.TextBox txtSourceId;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox6;
    }
}

namespace Software_Engineering__Project
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.Forms = new System.Windows.Forms.ToolStripMenuItem();
            this.Ticket_Booking = new System.Windows.Forms.ToolStripMenuItem();
            this.Schedule_Mangement = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.Booking_Report = new System.Windows.Forms.ToolStripMenuItem();
            this.Schedule_Report = new System.Windows.Forms.ToolStripMenuItem();
            this.Exit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Forms,
            this.toolStripMenuItem2,
            this.Exit});
            this.menuStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Flow;
            this.menuStrip1.Location = new System.Drawing.Point(0, 10);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(11, 4, 0, 4);
            this.menuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.menuStrip1.Size = new System.Drawing.Size(978, 37);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // Forms
            // 
            this.Forms.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Ticket_Booking,
            this.Schedule_Mangement});
            this.Forms.Name = "Forms";
            this.Forms.Size = new System.Drawing.Size(78, 29);
            this.Forms.Text = "Forms";
            // 
            // Ticket_Booking
            // 
            this.Ticket_Booking.Name = "Ticket_Booking";
            this.Ticket_Booking.Size = new System.Drawing.Size(286, 34);
            this.Ticket_Booking.Text = "Ticket Booking";
            this.Ticket_Booking.Click += new System.EventHandler(this.Ticket_Booking_Click);
            // 
            // Schedule_Mangement
            // 
            this.Schedule_Mangement.Name = "Schedule_Mangement";
            this.Schedule_Mangement.Size = new System.Drawing.Size(286, 34);
            this.Schedule_Mangement.Text = "Schedule Mangement";
            this.Schedule_Mangement.Click += new System.EventHandler(this.Schedule_Mangement_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Booking_Report,
            this.Schedule_Report});
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(89, 29);
            this.toolStripMenuItem2.Text = "Reports";
            // 
            // Booking_Report
            // 
            this.Booking_Report.Name = "Booking_Report";
            this.Booking_Report.Size = new System.Drawing.Size(243, 34);
            this.Booking_Report.Text = "Booking Report";
            this.Booking_Report.Click += new System.EventHandler(this.Booking_Report_Click);
            // 
            // Schedule_Report
            // 
            this.Schedule_Report.Name = "Schedule_Report";
            this.Schedule_Report.Size = new System.Drawing.Size(243, 34);
            this.Schedule_Report.Text = "Schedule Report";
            this.Schedule_Report.Click += new System.EventHandler(this.Schedule_Report_Click);
            // 
            // Exit
            // 
            this.Exit.Name = "Exit";
            this.Exit.Size = new System.Drawing.Size(55, 29);
            this.Exit.Text = "Exit";
            this.Exit.Click += new System.EventHandler(this.Exit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(5)))), ((int)(((byte)(54)))));
            this.ClientSize = new System.Drawing.Size(978, 365);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.ForeColor = System.Drawing.Color.White;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Padding = new System.Windows.Forms.Padding(0, 10, 0, 10);
            this.Text = "MainForm";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem Forms;
        private System.Windows.Forms.ToolStripMenuItem Ticket_Booking;
        private System.Windows.Forms.ToolStripMenuItem Schedule_Mangement;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem Booking_Report;
        private System.Windows.Forms.ToolStripMenuItem Schedule_Report;
        private System.Windows.Forms.ToolStripMenuItem Exit;
    }
}


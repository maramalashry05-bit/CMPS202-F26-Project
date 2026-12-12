namespace DBapplication
{
    partial class MyBookingsForm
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
            this.lblBookings = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvBookings = new System.Windows.Forms.DataGridView();
            this.lblTickets = new System.Windows.Forms.Label();
            this.dgvTickets = new System.Windows.Forms.DataGridView();
            this.lblBaggage = new System.Windows.Forms.Label();
            this.dgvBaggage = new System.Windows.Forms.DataGridView();
            this.lblBagHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTickets)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaggage)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBookings
            // 
            this.lblBookings.AutoSize = true;
            this.lblBookings.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBookings.Location = new System.Drawing.Point(12, 14);
            this.lblBookings.Name = "lblBookings";
            this.lblBookings.TabIndex = 0;
            this.lblBookings.Text = "My bookings";
            // 
            // btnRefresh
            // 
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Location = new System.Drawing.Point(1088, 8);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 34);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dgvBookings
            // 
            this.dgvBookings.AllowUserToAddRows = false;
            this.dgvBookings.AllowUserToDeleteRows = false;
            this.dgvBookings.AllowUserToResizeRows = false;
            this.dgvBookings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBookings.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBookings.MultiSelect = false;
            this.dgvBookings.ReadOnly = true;
            this.dgvBookings.RowHeadersVisible = false;
            this.dgvBookings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBookings.Location = new System.Drawing.Point(12, 48);
            this.dgvBookings.Name = "dgvBookings";
            this.dgvBookings.Size = new System.Drawing.Size(1176, 200);
            this.dgvBookings.TabIndex = 2;
            this.dgvBookings.SelectionChanged += new System.EventHandler(this.dgvBookings_SelectionChanged);
            // 
            // lblTickets
            // 
            this.lblTickets.AutoSize = true;
            this.lblTickets.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTickets.Location = new System.Drawing.Point(12, 262);
            this.lblTickets.Name = "lblTickets";
            this.lblTickets.TabIndex = 3;
            this.lblTickets.Text = "Tickets in the selected booking";
            // 
            // dgvTickets
            // 
            this.dgvTickets.AllowUserToAddRows = false;
            this.dgvTickets.AllowUserToDeleteRows = false;
            this.dgvTickets.AllowUserToResizeRows = false;
            this.dgvTickets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTickets.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvTickets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTickets.MultiSelect = false;
            this.dgvTickets.ReadOnly = true;
            this.dgvTickets.RowHeadersVisible = false;
            this.dgvTickets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTickets.Location = new System.Drawing.Point(12, 288);
            this.dgvTickets.Name = "dgvTickets";
            this.dgvTickets.Size = new System.Drawing.Size(1176, 180);
            this.dgvTickets.TabIndex = 4;
            this.dgvTickets.SelectionChanged += new System.EventHandler(this.dgvTickets_SelectionChanged);
            // 
            // lblBaggage
            // 
            this.lblBaggage.AutoSize = true;
            this.lblBaggage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBaggage.Location = new System.Drawing.Point(12, 482);
            this.lblBaggage.Name = "lblBaggage";
            this.lblBaggage.TabIndex = 5;
            this.lblBaggage.Text = "Checked bags of the selected ticket";
            // 
            // dgvBaggage
            // 
            this.dgvBaggage.AllowUserToAddRows = false;
            this.dgvBaggage.AllowUserToDeleteRows = false;
            this.dgvBaggage.AllowUserToResizeRows = false;
            this.dgvBaggage.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBaggage.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvBaggage.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBaggage.MultiSelect = false;
            this.dgvBaggage.ReadOnly = true;
            this.dgvBaggage.RowHeadersVisible = false;
            this.dgvBaggage.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBaggage.Location = new System.Drawing.Point(12, 508);
            this.dgvBaggage.Name = "dgvBaggage";
            this.dgvBaggage.Size = new System.Drawing.Size(1176, 120);
            this.dgvBaggage.TabIndex = 6;
            // 
            // lblBagHint
            // 
            this.lblBagHint.AutoSize = true;
            this.lblBagHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblBagHint.Location = new System.Drawing.Point(12, 638);
            this.lblBagHint.Name = "lblBagHint";
            this.lblBagHint.TabIndex = 7;
            this.lblBagHint.Text = "Free allowance per bag: 23 kg in Economy, 32 kg in Business and First. Extra weight is charged at the airline's rate per kg.";
            // 
            // MyBookingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1200, 668);
            this.Controls.Add(this.lblBagHint);
            this.Controls.Add(this.dgvBaggage);
            this.Controls.Add(this.lblBaggage);
            this.Controls.Add(this.dgvTickets);
            this.Controls.Add(this.lblTickets);
            this.Controls.Add(this.dgvBookings);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblBookings);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "MyBookingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "My bookings";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MyBookingsForm_FormClosing);
            this.Load += new System.EventHandler(this.MyBookingsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTickets)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaggage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBookings;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvBookings;
        private System.Windows.Forms.Label lblTickets;
        private System.Windows.Forms.DataGridView dgvTickets;
        private System.Windows.Forms.Label lblBaggage;
        private System.Windows.Forms.DataGridView dgvBaggage;
        private System.Windows.Forms.Label lblBagHint;
    }
}

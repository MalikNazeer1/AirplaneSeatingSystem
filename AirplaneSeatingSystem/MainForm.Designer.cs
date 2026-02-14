namespace AirplaneSeatingSystem
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.groupBoxAssign = new System.Windows.Forms.GroupBox();
            this.btnAssign = new System.Windows.Forms.Button();
            this.txtPassenger3 = new System.Windows.Forms.TextBox();
            this.txtPassenger2 = new System.Windows.Forms.TextBox();
            this.txtPassenger1 = new System.Windows.Forms.TextBox();
            this.lblPassenger3 = new System.Windows.Forms.Label();
            this.lblPassenger2 = new System.Windows.Forms.Label();
            this.lblPassenger1 = new System.Windows.Forms.Label();
            this.numPassengers = new System.Windows.Forms.NumericUpDown();
            this.lblNumPassengers = new System.Windows.Forms.Label();
            this.cmbClass = new System.Windows.Forms.ComboBox();
            this.lblClass = new System.Windows.Forms.Label();
            this.groupBoxDisplay = new System.Windows.Forms.GroupBox();
            this.lblStatistics = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.cmbSortOrder = new System.Windows.Forms.ComboBox();
            this.lblSortBy = new System.Windows.Forms.Label();
            this.dataGridViewSeats = new System.Windows.Forms.DataGridView();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnClearAll = new System.Windows.Forms.Button();
            this.groupBoxAssign.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPassengers)).BeginInit();
            this.groupBoxDisplay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSeats)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxAssign
            // 
            this.groupBoxAssign.Controls.Add(this.btnAssign);
            this.groupBoxAssign.Controls.Add(this.txtPassenger3);
            this.groupBoxAssign.Controls.Add(this.txtPassenger2);
            this.groupBoxAssign.Controls.Add(this.txtPassenger1);
            this.groupBoxAssign.Controls.Add(this.lblPassenger3);
            this.groupBoxAssign.Controls.Add(this.lblPassenger2);
            this.groupBoxAssign.Controls.Add(this.lblPassenger1);
            this.groupBoxAssign.Controls.Add(this.numPassengers);
            this.groupBoxAssign.Controls.Add(this.lblNumPassengers);
            this.groupBoxAssign.Controls.Add(this.cmbClass);
            this.groupBoxAssign.Controls.Add(this.lblClass);
            this.groupBoxAssign.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.groupBoxAssign.Location = new System.Drawing.Point(12, 60);
            this.groupBoxAssign.Name = "groupBoxAssign";
            this.groupBoxAssign.Size = new System.Drawing.Size(350, 320);
            this.groupBoxAssign.TabIndex = 0;
            this.groupBoxAssign.TabStop = false;
            this.groupBoxAssign.Text = "Assign Seats";
            // 
            // btnAssign
            // 
            this.btnAssign.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnAssign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssign.ForeColor = System.Drawing.Color.White;
            this.btnAssign.Location = new System.Drawing.Point(20, 270);
            this.btnAssign.Name = "btnAssign";
            this.btnAssign.Size = new System.Drawing.Size(310, 35);
            this.btnAssign.TabIndex = 10;
            this.btnAssign.Text = "Assign Seats";
            this.btnAssign.UseVisualStyleBackColor = false;
            this.btnAssign.Click += new System.EventHandler(this.btnAssign_Click);
            // 
            // txtPassenger3
            // 
            this.txtPassenger3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtPassenger3.Location = new System.Drawing.Point(150, 225);
            this.txtPassenger3.Name = "txtPassenger3";
            this.txtPassenger3.Size = new System.Drawing.Size(180, 21);
            this.txtPassenger3.TabIndex = 9;
            this.txtPassenger3.Visible = false;
            // 
            // txtPassenger2
            // 
            this.txtPassenger2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtPassenger2.Location = new System.Drawing.Point(150, 190);
            this.txtPassenger2.Name = "txtPassenger2";
            this.txtPassenger2.Size = new System.Drawing.Size(180, 21);
            this.txtPassenger2.TabIndex = 8;
            this.txtPassenger2.Visible = false;
            // 
            // txtPassenger1
            // 
            this.txtPassenger1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtPassenger1.Location = new System.Drawing.Point(150, 155);
            this.txtPassenger1.Name = "txtPassenger1";
            this.txtPassenger1.Size = new System.Drawing.Size(180, 21);
            this.txtPassenger1.TabIndex = 7;
            // 
            // lblPassenger3
            // 
            this.lblPassenger3.AutoSize = true;
            this.lblPassenger3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPassenger3.Location = new System.Drawing.Point(20, 228);
            this.lblPassenger3.Name = "lblPassenger3";
            this.lblPassenger3.Size = new System.Drawing.Size(86, 15);
            this.lblPassenger3.TabIndex = 6;
            this.lblPassenger3.Text = "Passenger 3:";
            this.lblPassenger3.Visible = false;
            // 
            // lblPassenger2
            // 
            this.lblPassenger2.AutoSize = true;
            this.lblPassenger2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPassenger2.Location = new System.Drawing.Point(20, 193);
            this.lblPassenger2.Name = "lblPassenger2";
            this.lblPassenger2.Size = new System.Drawing.Size(86, 15);
            this.lblPassenger2.TabIndex = 5;
            this.lblPassenger2.Text = "Passenger 2:";
            this.lblPassenger2.Visible = false;
            // 
            // lblPassenger1
            // 
            this.lblPassenger1.AutoSize = true;
            this.lblPassenger1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPassenger1.Location = new System.Drawing.Point(20, 158);
            this.lblPassenger1.Name = "lblPassenger1";
            this.lblPassenger1.Size = new System.Drawing.Size(86, 15);
            this.lblPassenger1.TabIndex = 4;
            this.lblPassenger1.Text = "Passenger 1:";
            // 
            // numPassengers
            // 
            this.numPassengers.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.numPassengers.Location = new System.Drawing.Point(150, 90);
            this.numPassengers.Maximum = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.numPassengers.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPassengers.Name = "numPassengers";
            this.numPassengers.Size = new System.Drawing.Size(180, 21);
            this.numPassengers.TabIndex = 3;
            this.numPassengers.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPassengers.ValueChanged += new System.EventHandler(this.numPassengers_ValueChanged);
            // 
            // lblNumPassengers
            // 
            this.lblNumPassengers.AutoSize = true;
            this.lblNumPassengers.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNumPassengers.Location = new System.Drawing.Point(20, 92);
            this.lblNumPassengers.Name = "lblNumPassengers";
            this.lblNumPassengers.Size = new System.Drawing.Size(124, 15);
            this.lblNumPassengers.TabIndex = 2;
            this.lblNumPassengers.Text = "Number of Passengers:";
            // 
            // cmbClass
            // 
            this.cmbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClass.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmbClass.FormattingEnabled = true;
            this.cmbClass.Items.AddRange(new object[] {
            "First",
            "Economy"});
            this.cmbClass.Location = new System.Drawing.Point(150, 40);
            this.cmbClass.Name = "cmbClass";
            this.cmbClass.Size = new System.Drawing.Size(180, 23);
            this.cmbClass.TabIndex = 1;
            this.cmbClass.SelectedIndexChanged += new System.EventHandler(this.cmbClass_SelectedIndexChanged);
            // 
            // lblClass
            // 
            this.lblClass.AutoSize = true;
            this.lblClass.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblClass.Location = new System.Drawing.Point(20, 43);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(42, 15);
            this.lblClass.TabIndex = 0;
            this.lblClass.Text = "Class:";
            // 
            // groupBoxDisplay
            // 
            this.groupBoxDisplay.Controls.Add(this.lblStatistics);
            this.groupBoxDisplay.Controls.Add(this.btnRefresh);
            this.groupBoxDisplay.Controls.Add(this.cmbSortOrder);
            this.groupBoxDisplay.Controls.Add(this.lblSortBy);
            this.groupBoxDisplay.Controls.Add(this.dataGridViewSeats);
            this.groupBoxDisplay.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.groupBoxDisplay.Location = new System.Drawing.Point(380, 60);
            this.groupBoxDisplay.Name = "groupBoxDisplay";
            this.groupBoxDisplay.Size = new System.Drawing.Size(620, 520);
            this.groupBoxDisplay.TabIndex = 1;
            this.groupBoxDisplay.TabStop = false;
            this.groupBoxDisplay.Text = "Seating Status";
            // 
            // lblStatistics
            // 
            this.lblStatistics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.lblStatistics.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStatistics.Location = new System.Drawing.Point(20, 460);
            this.lblStatistics.Name = "lblStatistics";
            this.lblStatistics.Size = new System.Drawing.Size(580, 50);
            this.lblStatistics.TabIndex = 4;
            this.lblStatistics.Text = "Statistics will appear here";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(450, 35);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(150, 30);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Refresh Display";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // cmbSortOrder
            // 
            this.cmbSortOrder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSortOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmbSortOrder.FormattingEnabled = true;
            this.cmbSortOrder.Items.AddRange(new object[] {
            "Seat Number",
            "Passenger Name",
            "Status"});
            this.cmbSortOrder.Location = new System.Drawing.Point(100, 40);
            this.cmbSortOrder.Name = "cmbSortOrder";
            this.cmbSortOrder.Size = new System.Drawing.Size(180, 23);
            this.cmbSortOrder.TabIndex = 2;
            // 
            // lblSortBy
            // 
            this.lblSortBy.AutoSize = true;
            this.lblSortBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSortBy.Location = new System.Drawing.Point(20, 43);
            this.lblSortBy.Name = "lblSortBy";
            this.lblSortBy.Size = new System.Drawing.Size(50, 15);
            this.lblSortBy.TabIndex = 1;
            this.lblSortBy.Text = "Sort By:";
            // 
            // dataGridViewSeats
            // 
            this.dataGridViewSeats.AllowUserToAddRows = false;
            this.dataGridViewSeats.AllowUserToDeleteRows = false;
            this.dataGridViewSeats.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewSeats.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSeats.Location = new System.Drawing.Point(20, 80);
            this.dataGridViewSeats.Name = "dataGridViewSeats";
            this.dataGridViewSeats.ReadOnly = true;
            this.dataGridViewSeats.Size = new System.Drawing.Size(580, 365);
            this.dataGridViewSeats.TabIndex = 0;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(12, 400);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(170, 40);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "Save Data";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnLoad
            // 
            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnLoad.ForeColor = System.Drawing.Color.White;
            this.btnLoad.Location = new System.Drawing.Point(192, 400);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(170, 40);
            this.btnLoad.TabIndex = 3;
            this.btnLoad.Text = "Load Data";
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(12, 540);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(350, 40);
            this.btnExit.TabIndex = 4;
            this.btnExit.Text = "Exit Application";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(988, 40);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "Airplane Seating Management System";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnClearAll
            // 
            this.btnClearAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(39)))), ((int)(((byte)(176)))));
            this.btnClearAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnClearAll.ForeColor = System.Drawing.Color.White;
            this.btnClearAll.Location = new System.Drawing.Point(12, 460);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(350, 40);
            this.btnClearAll.TabIndex = 6;
            this.btnClearAll.Text = "Clear All Bookings";
            this.btnClearAll.UseVisualStyleBackColor = false;
            this.btnClearAll.Click += new System.EventHandler(this.btnClearAll_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1012, 593);
            this.Controls.Add(this.btnClearAll);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.groupBoxDisplay);
            this.Controls.Add(this.groupBoxAssign);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Airplane Seating System";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.groupBoxAssign.ResumeLayout(false);
            this.groupBoxAssign.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPassengers)).EndInit();
            this.groupBoxDisplay.ResumeLayout(false);
            this.groupBoxDisplay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSeats)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxAssign;
        private System.Windows.Forms.GroupBox groupBoxDisplay;
        private System.Windows.Forms.ComboBox cmbClass;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.NumericUpDown numPassengers;
        private System.Windows.Forms.Label lblNumPassengers;
        private System.Windows.Forms.Label lblPassenger1;
        private System.Windows.Forms.TextBox txtPassenger1;
        private System.Windows.Forms.TextBox txtPassenger2;
        private System.Windows.Forms.Label lblPassenger2;
        private System.Windows.Forms.TextBox txtPassenger3;
        private System.Windows.Forms.Label lblPassenger3;
        private System.Windows.Forms.Button btnAssign;
        private System.Windows.Forms.DataGridView dataGridViewSeats;
        private System.Windows.Forms.Label lblSortBy;
        private System.Windows.Forms.ComboBox cmbSortOrder;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStatistics;
        private System.Windows.Forms.Button btnClearAll;
    }
}
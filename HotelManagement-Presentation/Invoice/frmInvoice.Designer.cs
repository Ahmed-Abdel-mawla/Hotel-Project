namespace WindowsFormsApp1
{
    partial class frmInvoice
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCapClient = new System.Windows.Forms.Label();
            this.lblCapInvoiceNo = new System.Windows.Forms.Label();
            this.lblCapRoom = new System.Windows.Forms.Label();
            this.lblCapCheckOut = new System.Windows.Forms.Label();
            this.lblCapCheckIn = new System.Windows.Forms.Label();
            this.lblCapNights = new System.Windows.Forms.Label();
            this.lblCapTotal = new System.Windows.Forms.Label();
            this.lblInvoiceNo = new System.Windows.Forms.Label();
            this.lblClient = new System.Windows.Forms.Label();
            this.lblCheckIn = new System.Windows.Forms.Label();
            this.lblRoom = new System.Windows.Forms.Label();
            this.lblCheckOut = new System.Windows.Forms.Label();
            this.lblNights = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnIssue = new System.Windows.Forms.Button();
            this.Close = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(81)))), ((int)(((byte)(76)))));
            this.lblTitle.Location = new System.Drawing.Point(24, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(84, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Invoice";
            // 
            // lblCapClient
            // 
            this.lblCapClient.AutoSize = true;
            this.lblCapClient.Location = new System.Drawing.Point(24, 110);
            this.lblCapClient.Name = "lblCapClient";
            this.lblCapClient.Size = new System.Drawing.Size(44, 19);
            this.lblCapClient.TabIndex = 1;
            this.lblCapClient.Text = "Client";
            // 
            // lblCapInvoiceNo
            // 
            this.lblCapInvoiceNo.AutoSize = true;
            this.lblCapInvoiceNo.Location = new System.Drawing.Point(25, 75);
            this.lblCapInvoiceNo.Name = "lblCapInvoiceNo";
            this.lblCapInvoiceNo.Size = new System.Drawing.Size(74, 19);
            this.lblCapInvoiceNo.TabIndex = 2;
            this.lblCapInvoiceNo.Text = "Invoice No";
            // 
            // lblCapRoom
            // 
            this.lblCapRoom.AutoSize = true;
            this.lblCapRoom.Location = new System.Drawing.Point(24, 150);
            this.lblCapRoom.Name = "lblCapRoom";
            this.lblCapRoom.Size = new System.Drawing.Size(45, 19);
            this.lblCapRoom.TabIndex = 3;
            this.lblCapRoom.Text = "Room";
            // 
            // lblCapCheckOut
            // 
            this.lblCapCheckOut.AutoSize = true;
            this.lblCapCheckOut.Location = new System.Drawing.Point(24, 230);
            this.lblCapCheckOut.Name = "lblCapCheckOut";
            this.lblCapCheckOut.Size = new System.Drawing.Size(73, 19);
            this.lblCapCheckOut.TabIndex = 4;
            this.lblCapCheckOut.Text = "Check-out";
            // 
            // lblCapCheckIn
            // 
            this.lblCapCheckIn.AutoSize = true;
            this.lblCapCheckIn.Location = new System.Drawing.Point(24, 190);
            this.lblCapCheckIn.Name = "lblCapCheckIn";
            this.lblCapCheckIn.Size = new System.Drawing.Size(63, 19);
            this.lblCapCheckIn.TabIndex = 5;
            this.lblCapCheckIn.Text = "Check-in";
            // 
            // lblCapNights
            // 
            this.lblCapNights.AutoSize = true;
            this.lblCapNights.Location = new System.Drawing.Point(24, 270);
            this.lblCapNights.Name = "lblCapNights";
            this.lblCapNights.Size = new System.Drawing.Size(49, 19);
            this.lblCapNights.TabIndex = 6;
            this.lblCapNights.Text = "Nights";
            // 
            // lblCapTotal
            // 
            this.lblCapTotal.AutoSize = true;
            this.lblCapTotal.Location = new System.Drawing.Point(24, 320);
            this.lblCapTotal.Name = "lblCapTotal";
            this.lblCapTotal.Size = new System.Drawing.Size(38, 19);
            this.lblCapTotal.TabIndex = 7;
            this.lblCapTotal.Text = "Total";
            // 
            // lblInvoiceNo
            // 
            this.lblInvoiceNo.AutoSize = true;
            this.lblInvoiceNo.Location = new System.Drawing.Point(170, 70);
            this.lblInvoiceNo.Name = "lblInvoiceNo";
            this.lblInvoiceNo.Size = new System.Drawing.Size(15, 19);
            this.lblInvoiceNo.TabIndex = 8;
            this.lblInvoiceNo.Text = "-";
            // 
            // lblClient
            // 
            this.lblClient.AutoSize = true;
            this.lblClient.Location = new System.Drawing.Point(170, 110);
            this.lblClient.Name = "lblClient";
            this.lblClient.Size = new System.Drawing.Size(15, 19);
            this.lblClient.TabIndex = 9;
            this.lblClient.Text = "-";
            // 
            // lblCheckIn
            // 
            this.lblCheckIn.AutoSize = true;
            this.lblCheckIn.Location = new System.Drawing.Point(170, 190);
            this.lblCheckIn.Name = "lblCheckIn";
            this.lblCheckIn.Size = new System.Drawing.Size(15, 19);
            this.lblCheckIn.TabIndex = 10;
            this.lblCheckIn.Text = "-";
            // 
            // lblRoom
            // 
            this.lblRoom.AutoSize = true;
            this.lblRoom.Location = new System.Drawing.Point(170, 150);
            this.lblRoom.Name = "lblRoom";
            this.lblRoom.Size = new System.Drawing.Size(15, 19);
            this.lblRoom.TabIndex = 11;
            this.lblRoom.Text = "-";
            // 
            // lblCheckOut
            // 
            this.lblCheckOut.AutoSize = true;
            this.lblCheckOut.Location = new System.Drawing.Point(170, 230);
            this.lblCheckOut.Name = "lblCheckOut";
            this.lblCheckOut.Size = new System.Drawing.Size(15, 19);
            this.lblCheckOut.TabIndex = 12;
            this.lblCheckOut.Text = "-";
            // 
            // lblNights
            // 
            this.lblNights.AutoSize = true;
            this.lblNights.Location = new System.Drawing.Point(170, 270);
            this.lblNights.Name = "lblNights";
            this.lblNights.Size = new System.Drawing.Size(15, 19);
            this.lblNights.TabIndex = 13;
            this.lblNights.Text = "-";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(170, 318);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(15, 19);
            this.lblTotal.TabIndex = 14;
            this.lblTotal.Text = "-";
            // 
            // btnIssue
            // 
            this.btnIssue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(81)))), ((int)(((byte)(76)))));
            this.btnIssue.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIssue.FlatAppearance.BorderSize = 0;
            this.btnIssue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIssue.ForeColor = System.Drawing.Color.White;
            this.btnIssue.Location = new System.Drawing.Point(170, 380);
            this.btnIssue.Name = "btnIssue";
            this.btnIssue.Size = new System.Drawing.Size(130, 36);
            this.btnIssue.TabIndex = 15;
            this.btnIssue.Text = "Issue Invoice";
            this.btnIssue.UseVisualStyleBackColor = false;
            this.btnIssue.Click += new System.EventHandler(this.btnIssue_Click);
            // 
            // Close
            // 
            this.Close.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(81)))), ((int)(((byte)(76)))));
            this.Close.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Close.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close.FlatAppearance.BorderSize = 0;
            this.Close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Close.ForeColor = System.Drawing.Color.White;
            this.Close.Location = new System.Drawing.Point(310, 380);
            this.Close.Name = "Close";
            this.Close.Size = new System.Drawing.Size(130, 36);
            this.Close.TabIndex = 16;
            this.Close.Text = "Close";
            this.Close.UseVisualStyleBackColor = false;
            this.Close.Click += new System.EventHandler(this.Close_Click);
            // 
            // frmInvoice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(444, 441);
            this.Controls.Add(this.Close);
            this.Controls.Add(this.btnIssue);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblNights);
            this.Controls.Add(this.lblCheckOut);
            this.Controls.Add(this.lblRoom);
            this.Controls.Add(this.lblCheckIn);
            this.Controls.Add(this.lblClient);
            this.Controls.Add(this.lblInvoiceNo);
            this.Controls.Add(this.lblCapTotal);
            this.Controls.Add(this.lblCapNights);
            this.Controls.Add(this.lblCapCheckIn);
            this.Controls.Add(this.lblCapCheckOut);
            this.Controls.Add(this.lblCapRoom);
            this.Controls.Add(this.lblCapInvoiceNo);
            this.Controls.Add(this.lblCapClient);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmInvoice";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Invoice";
            this.Load += new System.EventHandler(this.frmInvoice_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCapClient;
        private System.Windows.Forms.Label lblCapInvoiceNo;
        private System.Windows.Forms.Label lblCapRoom;
        private System.Windows.Forms.Label lblCapCheckOut;
        private System.Windows.Forms.Label lblCapCheckIn;
        private System.Windows.Forms.Label lblCapNights;
        private System.Windows.Forms.Label lblCapTotal;
        private System.Windows.Forms.Label lblInvoiceNo;
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.Label lblCheckIn;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.Label lblCheckOut;
        private System.Windows.Forms.Label lblNights;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnIssue;
        private System.Windows.Forms.Button Close;
    }
}
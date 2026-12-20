namespace SvcOktTester
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            w_lblConnections = new Label();
            w_lblBytesIn = new Label();
            label3 = new Label();
            w_lblZeroBytesConnections = new Label();
            label4 = new Label();
            w_lblTimeOut = new Label();
            w_lblTimeouts = new Label();
            w_lblConnExcpt = new Label();
            label5 = new Label();
            w_btnExit = new Button();
            w_btnLogs = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(12, 19);
            label1.Name = "label1";
            label1.Size = new Size(74, 21);
            label1.TabIndex = 0;
            label1.Text = "Connections";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // w_lblConnections
            // 
            w_lblConnections.BorderStyle = BorderStyle.FixedSingle;
            w_lblConnections.Location = new Point(100, 18);
            w_lblConnections.Name = "w_lblConnections";
            w_lblConnections.Size = new Size(205, 22);
            w_lblConnections.TabIndex = 1;
            // 
            // w_lblBytesIn
            // 
            w_lblBytesIn.BorderStyle = BorderStyle.FixedSingle;
            w_lblBytesIn.Location = new Point(100, 51);
            w_lblBytesIn.Name = "w_lblBytesIn";
            w_lblBytesIn.Size = new Size(205, 22);
            w_lblBytesIn.TabIndex = 3;
            // 
            // label3
            // 
            label3.Location = new Point(12, 52);
            label3.Name = "label3";
            label3.Size = new Size(82, 21);
            label3.TabIndex = 2;
            label3.Text = "Bytes received";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // w_lblZeroBytesConnections
            // 
            w_lblZeroBytesConnections.BorderStyle = BorderStyle.FixedSingle;
            w_lblZeroBytesConnections.Location = new Point(132, 84);
            w_lblZeroBytesConnections.Name = "w_lblZeroBytesConnections";
            w_lblZeroBytesConnections.Size = new Size(173, 22);
            w_lblZeroBytesConnections.TabIndex = 5;
            // 
            // label4
            // 
            label4.Location = new Point(12, 84);
            label4.Name = "label4";
            label4.Size = new Size(114, 22);
            label4.TabIndex = 4;
            label4.Text = "0 bytes connections";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // w_lblTimeOut
            // 
            w_lblTimeOut.BorderStyle = BorderStyle.FixedSingle;
            w_lblTimeOut.Location = new Point(100, 119);
            w_lblTimeOut.Name = "w_lblTimeOut";
            w_lblTimeOut.Size = new Size(205, 22);
            w_lblTimeOut.TabIndex = 7;
            // 
            // w_lblTimeouts
            // 
            w_lblTimeouts.Location = new Point(12, 119);
            w_lblTimeouts.Name = "w_lblTimeouts";
            w_lblTimeouts.Size = new Size(82, 22);
            w_lblTimeouts.TabIndex = 6;
            w_lblTimeouts.Text = "Timeouts";
            w_lblTimeouts.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // w_lblConnExcpt
            // 
            w_lblConnExcpt.BorderStyle = BorderStyle.FixedSingle;
            w_lblConnExcpt.Location = new Point(100, 155);
            w_lblConnExcpt.Name = "w_lblConnExcpt";
            w_lblConnExcpt.Size = new Size(205, 22);
            w_lblConnExcpt.TabIndex = 9;
            // 
            // label5
            // 
            label5.Location = new Point(12, 155);
            label5.Name = "label5";
            label5.Size = new Size(82, 22);
            label5.TabIndex = 8;
            label5.Text = "Exceptions";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // w_btnExit
            // 
            w_btnExit.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            w_btnExit.Location = new Point(188, 196);
            w_btnExit.Name = "w_btnExit";
            w_btnExit.Size = new Size(116, 25);
            w_btnExit.TabIndex = 10;
            w_btnExit.Text = "Exit";
            w_btnExit.UseVisualStyleBackColor = true;
            w_btnExit.Click += w_btnExit_Click;
            // 
            // w_btnLogs
            // 
            w_btnLogs.Location = new Point(15, 191);
            w_btnLogs.Name = "w_btnLogs";
            w_btnLogs.Size = new Size(59, 30);
            w_btnLogs.TabIndex = 11;
            w_btnLogs.Text = "LOGS";
            w_btnLogs.UseVisualStyleBackColor = true;
            w_btnLogs.Click += w_btnLogs_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(323, 233);
            Controls.Add(w_btnLogs);
            Controls.Add(w_btnExit);
            Controls.Add(w_lblConnExcpt);
            Controls.Add(label5);
            Controls.Add(w_lblTimeOut);
            Controls.Add(w_lblTimeouts);
            Controls.Add(w_lblZeroBytesConnections);
            Controls.Add(label4);
            Controls.Add(w_lblBytesIn);
            Controls.Add(label3);
            Controls.Add(w_lblConnections);
            Controls.Add(label1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainForm";
            ShowInTaskbar = false;
            Text = "Service Orchestrator tester";
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label w_lblConnections;
        private Label w_lblBytesIn;
        private Label label3;
        private Label w_lblZeroBytesConnections;
        private Label label4;
        private Label w_lblTimeOut;
        private Label w_lblTimeouts;
        private Label w_lblConnExcpt;
        private Label label5;
        private Button w_btnExit;
        private Button w_btnLogs;
    }
}

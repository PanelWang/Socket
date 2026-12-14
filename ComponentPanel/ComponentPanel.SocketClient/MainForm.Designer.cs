namespace ComponentPanel.SocketClient
{
    partial class MainForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.Ss_Status = new System.Windows.Forms.StatusStrip();
            this.Tssi_Tip = new System.Windows.Forms.ToolStripStatusLabel();
            this.Tspb_Progress = new System.Windows.Forms.ToolStripProgressBar();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.Btn_Send = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.Rtb_Message = new System.Windows.Forms.RichTextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Lv_Clients = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Rtb_Log = new System.Windows.Forms.RichTextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Btn_Clear = new System.Windows.Forms.Button();
            this.Btn_DisConnect = new System.Windows.Forms.Button();
            this.Btn_Connect = new System.Windows.Forms.Button();
            this.Tb_Port = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Tb_IP = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Ss_Status.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Ss_Status
            // 
            this.Ss_Status.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Tssi_Tip,
            this.Tspb_Progress});
            this.Ss_Status.Location = new System.Drawing.Point(0, 719);
            this.Ss_Status.Name = "Ss_Status";
            this.Ss_Status.Size = new System.Drawing.Size(602, 22);
            this.Ss_Status.SizingGrip = false;
            this.Ss_Status.TabIndex = 9;
            this.Ss_Status.Text = "statusStrip1";
            // 
            // Tssi_Tip
            // 
            this.Tssi_Tip.Margin = new System.Windows.Forms.Padding(15, 3, 0, 2);
            this.Tssi_Tip.Name = "Tssi_Tip";
            this.Tssi_Tip.Size = new System.Drawing.Size(430, 17);
            this.Tssi_Tip.Spring = true;
            this.Tssi_Tip.Text = "服务未连接";
            this.Tssi_Tip.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Tspb_Progress
            // 
            this.Tspb_Progress.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.Tspb_Progress.Name = "Tspb_Progress";
            this.Tspb_Progress.Size = new System.Drawing.Size(140, 16);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.Btn_Send);
            this.groupBox4.Controls.Add(this.panel3);
            this.groupBox4.Location = new System.Drawing.Point(13, 642);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(580, 66);
            this.groupBox4.TabIndex = 8;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "消息发送";
            // 
            // Btn_Send
            // 
            this.Btn_Send.Location = new System.Drawing.Point(517, 17);
            this.Btn_Send.Name = "Btn_Send";
            this.Btn_Send.Size = new System.Drawing.Size(53, 40);
            this.Btn_Send.TabIndex = 7;
            this.Btn_Send.Text = "发 送";
            this.Btn_Send.UseVisualStyleBackColor = true;
            this.Btn_Send.Click += new System.EventHandler(this.Btn_Send_Click);
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.Rtb_Message);
            this.panel3.Location = new System.Drawing.Point(9, 17);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(502, 40);
            this.panel3.TabIndex = 0;
            // 
            // Rtb_Message
            // 
            this.Rtb_Message.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Rtb_Message.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Rtb_Message.Location = new System.Drawing.Point(0, 0);
            this.Rtb_Message.Name = "Rtb_Message";
            this.Rtb_Message.Size = new System.Drawing.Size(500, 38);
            this.Rtb_Message.TabIndex = 1;
            this.Rtb_Message.Text = "";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.panel2);
            this.groupBox3.Location = new System.Drawing.Point(387, 72);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(206, 563);
            this.groupBox3.TabIndex = 7;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "好友列表";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.Lv_Clients);
            this.panel2.Location = new System.Drawing.Point(11, 23);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(185, 527);
            this.panel2.TabIndex = 1;
            // 
            // Lv_Clients
            // 
            this.Lv_Clients.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Lv_Clients.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.Lv_Clients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Lv_Clients.HideSelection = false;
            this.Lv_Clients.Location = new System.Drawing.Point(0, 0);
            this.Lv_Clients.Name = "Lv_Clients";
            this.Lv_Clients.Size = new System.Drawing.Size(183, 525);
            this.Lv_Clients.TabIndex = 0;
            this.Lv_Clients.UseCompatibleStateImageBehavior = false;
            this.Lv_Clients.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "好友名";
            this.columnHeader1.Width = 110;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "在线状态";
            this.columnHeader2.Width = 100;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.panel1);
            this.groupBox2.Location = new System.Drawing.Point(13, 72);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(358, 563);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "日志记录";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.Rtb_Log);
            this.panel1.Location = new System.Drawing.Point(9, 23);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(339, 527);
            this.panel1.TabIndex = 0;
            // 
            // Rtb_Log
            // 
            this.Rtb_Log.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Rtb_Log.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Rtb_Log.Location = new System.Drawing.Point(0, 0);
            this.Rtb_Log.Name = "Rtb_Log";
            this.Rtb_Log.ReadOnly = true;
            this.Rtb_Log.Size = new System.Drawing.Size(337, 525);
            this.Rtb_Log.TabIndex = 0;
            this.Rtb_Log.Text = "";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.Btn_Clear);
            this.groupBox1.Controls.Add(this.Btn_DisConnect);
            this.groupBox1.Controls.Add(this.Btn_Connect);
            this.groupBox1.Controls.Add(this.Tb_Port);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.Tb_IP);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(13, 10);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(580, 55);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "客户端配置";
            // 
            // Btn_Clear
            // 
            this.Btn_Clear.Location = new System.Drawing.Point(444, 22);
            this.Btn_Clear.Name = "Btn_Clear";
            this.Btn_Clear.Size = new System.Drawing.Size(75, 23);
            this.Btn_Clear.TabIndex = 6;
            this.Btn_Clear.Text = "清空日志";
            this.Btn_Clear.UseVisualStyleBackColor = true;
            this.Btn_Clear.Click += new System.EventHandler(this.Btn_Clear_Click);
            // 
            // Btn_DisConnect
            // 
            this.Btn_DisConnect.Location = new System.Drawing.Point(356, 21);
            this.Btn_DisConnect.Name = "Btn_DisConnect";
            this.Btn_DisConnect.Size = new System.Drawing.Size(75, 23);
            this.Btn_DisConnect.TabIndex = 5;
            this.Btn_DisConnect.Text = "关闭连接";
            this.Btn_DisConnect.UseVisualStyleBackColor = true;
            this.Btn_DisConnect.Click += new System.EventHandler(this.Btn_DisConnect_Click);
            // 
            // Btn_Connect
            // 
            this.Btn_Connect.Location = new System.Drawing.Point(271, 21);
            this.Btn_Connect.Name = "Btn_Connect";
            this.Btn_Connect.Size = new System.Drawing.Size(75, 23);
            this.Btn_Connect.TabIndex = 4;
            this.Btn_Connect.Text = "开启连接";
            this.Btn_Connect.UseVisualStyleBackColor = true;
            this.Btn_Connect.Click += new System.EventHandler(this.Btn_Connect_Click);
            // 
            // Tb_Port
            // 
            this.Tb_Port.Location = new System.Drawing.Point(208, 22);
            this.Tb_Port.Name = "Tb_Port";
            this.Tb_Port.Size = new System.Drawing.Size(49, 21);
            this.Tb_Port.TabIndex = 3;
            this.Tb_Port.Text = "8956";
            this.Tb_Port.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(164, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "Port：";
            // 
            // Tb_IP
            // 
            this.Tb_IP.Location = new System.Drawing.Point(61, 21);
            this.Tb_IP.Name = "Tb_IP";
            this.Tb_IP.Size = new System.Drawing.Size(100, 21);
            this.Tb_IP.TabIndex = 1;
            this.Tb_IP.Text = "172.16.168.46";
            this.Tb_IP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "IP：";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(602, 741);
            this.Controls.Add(this.Ss_Status);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Socket客户端";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Ss_Status.ResumeLayout(false);
            this.Ss_Status.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip Ss_Status;
        private System.Windows.Forms.ToolStripStatusLabel Tssi_Tip;
        private System.Windows.Forms.ToolStripProgressBar Tspb_Progress;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button Btn_Send;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.RichTextBox Rtb_Message;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ListView Lv_Clients;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RichTextBox Rtb_Log;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button Btn_Clear;
        private System.Windows.Forms.Button Btn_DisConnect;
        private System.Windows.Forms.Button Btn_Connect;
        private System.Windows.Forms.TextBox Tb_Port;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox Tb_IP;
        private System.Windows.Forms.Label label1;
    }
}


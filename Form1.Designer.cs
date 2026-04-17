namespace Proxy_ONOFF
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            Proxy_ON = new Button();
            Proxy_OFF = new Button();
            Proxy_Address = new TextBox();
            Proxy_Settings = new Label();
            Proxy_Port = new TextBox();
            Proxy_Settings_Apply = new Button();
            SuspendLayout();
            // 
            // Proxy_ON
            // 
            Proxy_ON.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Proxy_ON.BackColor = Color.LightGray;
            Proxy_ON.Font = new Font("Yu Gothic UI", 30F, FontStyle.Bold);
            Proxy_ON.ForeColor = Color.Black;
            Proxy_ON.Location = new Point(12, 196);
            Proxy_ON.Name = "Proxy_ON";
            Proxy_ON.Size = new Size(281, 94);
            Proxy_ON.TabIndex = 0;
            Proxy_ON.Text = "ON";
            Proxy_ON.UseVisualStyleBackColor = false;
            Proxy_ON.Click += button1_Click;
            // 
            // Proxy_OFF
            // 
            Proxy_OFF.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Proxy_OFF.BackColor = Color.LightBlue;
            Proxy_OFF.Font = new Font("Yu Gothic UI", 30F, FontStyle.Bold);
            Proxy_OFF.ForeColor = Color.Black;
            Proxy_OFF.Location = new Point(12, 296);
            Proxy_OFF.Name = "Proxy_OFF";
            Proxy_OFF.Size = new Size(281, 95);
            Proxy_OFF.TabIndex = 1;
            Proxy_OFF.Text = "OFF";
            Proxy_OFF.UseVisualStyleBackColor = false;
            Proxy_OFF.Click += Proxy_OFF_Click;
            // 
            // Proxy_Address
            // 
            Proxy_Address.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Proxy_Address.Location = new Point(12, 66);
            Proxy_Address.Name = "Proxy_Address";
            Proxy_Address.Size = new Size(281, 31);
            Proxy_Address.TabIndex = 2;
            Proxy_Address.Text = "プロキシアドレス";
            Proxy_Address.TextAlign = HorizontalAlignment.Center;
            Proxy_Address.TextChanged += textBox1_TextChanged;
            // 
            // Proxy_Settings
            // 
            Proxy_Settings.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Proxy_Settings.Font = new Font("Yu Gothic UI", 16F, FontStyle.Bold);
            Proxy_Settings.Location = new Point(12, 9);
            Proxy_Settings.Name = "Proxy_Settings";
            Proxy_Settings.Size = new Size(281, 50);
            Proxy_Settings.TabIndex = 3;
            Proxy_Settings.Text = "プロキシ設定";
            Proxy_Settings.TextAlign = ContentAlignment.MiddleCenter;
            Proxy_Settings.Click += label1_Click;
            // 
            // Proxy_Port
            // 
            Proxy_Port.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Proxy_Port.Location = new Point(12, 103);
            Proxy_Port.Name = "Proxy_Port";
            Proxy_Port.Size = new Size(281, 31);
            Proxy_Port.TabIndex = 4;
            Proxy_Port.Text = "ポート番号";
            Proxy_Port.TextAlign = HorizontalAlignment.Center;
            // 
            // Proxy_Settings_Apply
            // 
            Proxy_Settings_Apply.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Proxy_Settings_Apply.BackColor = Color.Gray;
            Proxy_Settings_Apply.Cursor = Cursors.Hand;
            Proxy_Settings_Apply.Font = new Font("Yu Gothic UI", 15F);
            Proxy_Settings_Apply.Location = new Point(12, 140);
            Proxy_Settings_Apply.Name = "Proxy_Settings_Apply";
            Proxy_Settings_Apply.Size = new Size(281, 50);
            Proxy_Settings_Apply.TabIndex = 5;
            Proxy_Settings_Apply.Text = "プロキシ設定適用";
            Proxy_Settings_Apply.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(310, 403);
            Controls.Add(Proxy_Settings_Apply);
            Controls.Add(Proxy_Port);
            Controls.Add(Proxy_Settings);
            Controls.Add(Proxy_Address);
            Controls.Add(Proxy_OFF);
            Controls.Add(Proxy_ON);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(320, 400);
            Name = "Form1";
            Text = "プロキシ設定";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Proxy_ON;
        private Button Proxy_OFF;
        private TextBox Proxy_Address;
        private Label Proxy_Settings;
        private TextBox Proxy_Port;
        private Button Proxy_Settings_Apply;
    }
}

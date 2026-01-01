namespace MistralChatbot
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
            txtConversation = new RichTextBox();
            txtMessage = new TextBox();
            btnSend = new Button();
            btnClear = new Button();
            btnSaveChat = new Button();
            txtApiKey = new TextBox();
            label1 = new Label();
            cmbModel = new ComboBox();
            label2 = new Label();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblModelInfo = new Label();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // txtConversation
            // 
            txtConversation.Location = new Point(15, 54);
            txtConversation.Margin = new Padding(4, 3, 4, 3);
            txtConversation.Name = "txtConversation";
            txtConversation.ReadOnly = true;
            txtConversation.ScrollBars = RichTextBoxScrollBars.Vertical;
            txtConversation.Size = new Size(969, 325);
            txtConversation.TabIndex = 0;
            txtConversation.Text = "";
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(15, 402);
            txtMessage.Margin = new Padding(4, 3, 4, 3);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(782, 67);
            txtMessage.TabIndex = 1;
            txtMessage.KeyPress += txtMessage_KeyPress;
            // 
            // btnSend
            // 
            btnSend.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSend.Location = new Point(849, 402);
            btnSend.Margin = new Padding(4, 3, 4, 3);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(118, 67);
            btnSend.TabIndex = 2;
            btnSend.Text = "Kirim";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnClear.Location = new Point(15, 476);
            btnClear.Margin = new Padding(4, 3, 4, 3);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(118, 30);
            btnClear.TabIndex = 3;
            btnClear.Text = "Bersihkan";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnSaveChat
            // 
            btnSaveChat.Location = new Point(849, 476);
            btnSaveChat.Margin = new Padding(4, 3, 4, 3);
            btnSaveChat.Name = "btnSaveChat";
            btnSaveChat.Size = new Size(118, 30);
            btnSaveChat.TabIndex = 4;
            btnSaveChat.Text = "Simpan";
            btnSaveChat.UseVisualStyleBackColor = true;
            btnSaveChat.Click += btnSaveChat_Click;
            // 
            // txtApiKey
            // 
            txtApiKey.Location = new Point(691, 13);
            txtApiKey.Margin = new Padding(4, 3, 4, 3);
            txtApiKey.Name = "txtApiKey";
            txtApiKey.PasswordChar = '*';
            txtApiKey.Size = new Size(293, 28);
            txtApiKey.TabIndex = 5;
            txtApiKey.TextChanged += txtApiKey_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(606, 15);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(77, 21);
            label1.TabIndex = 6;
            label1.Text = "API Key:";
            // 
            // cmbModel
            // 
            cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModel.FormattingEnabled = true;
            cmbModel.Location = new Point(410, 12);
            cmbModel.Margin = new Padding(4, 3, 4, 3);
            cmbModel.Name = "cmbModel";
            cmbModel.Size = new Size(188, 29);
            cmbModel.TabIndex = 7;
            cmbModel.SelectedIndexChanged += cmbModel_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(333, 15);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(69, 21);
            label2.TabIndex = 8;
            label2.Text = "Model:";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStrip1.Location = new Point(0, 516);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 18, 0);
            statusStrip1.Size = new Size(1000, 27);
            statusStrip1.TabIndex = 9;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Century Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(45, 21);
            lblStatus.Text = "Siap";
            // 
            // lblModelInfo
            // 
            lblModelInfo.AutoSize = true;
            lblModelInfo.Location = new Point(15, 15);
            lblModelInfo.Margin = new Padding(4, 0, 4, 0);
            lblModelInfo.Name = "lblModelInfo";
            lblModelInfo.Size = new Size(69, 21);
            lblModelInfo.TabIndex = 10;
            lblModelInfo.Text = "Model:";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 543);
            Controls.Add(lblModelInfo);
            Controls.Add(statusStrip1);
            Controls.Add(label2);
            Controls.Add(cmbModel);
            Controls.Add(label1);
            Controls.Add(txtApiKey);
            Controls.Add(btnSaveChat);
            Controls.Add(btnClear);
            Controls.Add(btnSend);
            Controls.Add(txtMessage);
            Controls.Add(txtConversation);
            Font = new Font("Century Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mistral AI ChatBot";
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox txtConversation;
        private TextBox txtMessage;
        private Button btnSend;
        private Button btnClear;
        private Button btnSaveChat;
        private TextBox txtApiKey;
        private Label label1;
        private ComboBox cmbModel;
        private Label label2;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatus;
        private Label lblModelInfo;
    }
}

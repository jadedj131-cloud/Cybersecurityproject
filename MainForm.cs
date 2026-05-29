
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CyberSecurityChatbot
{
    public class MainForm : Form
    {
        private RichTextBox rtbChat;
        private TextBox txtUserInput;
        private Button btnSend;
        private Label lblTitle;

        private ChatbotEngine chatbot;

        public MainForm()
        {
            chatbot = new ChatbotEngine();
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Cybersecurity Awareness Chatbot";
            this.Size = new Size(800, 600);
            this.BackColor = Color.Black;

            lblTitle = new Label();
            lblTitle.Text = "Cybersecurity Awareness Chatbot";
            lblTitle.ForeColor = Color.Lime;
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.AutoSize = true;

            rtbChat = new RichTextBox();
            rtbChat.Location = new Point(20, 60);
            rtbChat.Size = new Size(740, 380);
            rtbChat.BackColor = Color.White;
            rtbChat.ReadOnly = true;

            txtUserInput = new TextBox();
            txtUserInput.Location = new Point(20, 470);
            txtUserInput.Size = new Size(600, 30);

            btnSend = new Button();
            btnSend.Text = "Send";
            btnSend.Location = new Point(640, 465);
            btnSend.Size = new Size(120, 40);
            btnSend.BackColor = Color.Lime;
            btnSend.Click += BtnSend_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(rtbChat);
            this.Controls.Add(txtUserInput);
            this.Controls.Add(btnSend);

            rtbChat.AppendText("Bot: Welcome to the Cybersecurity Awareness Chatbot!\n");
        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            string userMessage = txtUserInput.Text;

            if (!string.IsNullOrWhiteSpace(userMessage))
            {
                rtbChat.AppendText("You: " + userMessage + "\n");

                string response = chatbot.GetResponse(userMessage);

                rtbChat.AppendText("Bot: " + response + "\n\n");

                txtUserInput.Clear();
            }
        }
    }
}

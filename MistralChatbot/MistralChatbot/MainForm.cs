using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace MistralChatbot
{
    public partial class MainForm : Form
    {
        private readonly HttpClient _httpClient;
        private List<ChatMessage> _conversationHistory;
        private const string MistralApiUrl = "https://api.mistral.ai/v1/chat/completions";

        // Model Mistral yang tersedia 
        private readonly Dictionary<string, string> _mistralModels = new Dictionary<string, string>
        {
            { "mistral-tiny", "Mistral 7B Instruct" },
            { "mistral-small", "Mixtral 8x7B Instruct" },
            { "mistral-medium", "Mistral Medium" },
            { "open-mistral-7b", "Open Mistral 7B" },
            { "open-mixtral-8x7b", "Open Mixtral 8x7B" }
        };

        public MainForm()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
            _conversationHistory = new List<ChatMessage>();

            InitializeConversation();
            InitializeModelDropdown();
        }

        private void InitializeModelDropdown()
        {
            cmbModel.Items.Clear();
            foreach (var model in _mistralModels)
            {
                cmbModel.Items.Add($"{model.Key} - {model.Value}");
            }
            cmbModel.SelectedIndex = 0; // Pilih model pertama secara default
        }

        private void InitializeConversation()
        {
            // System prompt untuk Mistral 
            _conversationHistory.Add(new ChatMessage
            {
                role = "system",
                content = "Anda adalah Mistral AI, asisten AI yang membantu dan ramah. Gunakan bahasa Indonesia yang baik dan benar. Jawablah dengan jelas dan informatif."
            });
            UpdateConversationDisplay();
        }

        // --- Event Handlers ---

        private async void btnSend_Click(object sender, EventArgs e)
        {
            await SendMessage();
        }

        private async void txtMessage_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Kirim pesan saat menekan Enter (tanpa Shift) 
            if (e.KeyChar == (char)Keys.Enter && !ModifierKeys.HasFlag(Keys.Shift))
            {
                e.Handled = true;
                await SendMessage();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Apakah Anda yakin ingin membersihkan percakapan?",
                "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _conversationHistory.Clear();
                InitializeConversation(); // Reset ke prompt awal
                txtMessage.Clear();
                lblStatus.Text = "Percakapan dibersihkan";
            }
        }

        private void txtApiKey_TextChanged(object sender, EventArgs e)
        {
            // Validasi visual sederhana panjang API Key 
            if (txtApiKey.Text.Length > 10)
                txtApiKey.BackColor = Color.LightGreen;
            else
                txtApiKey.BackColor = Color.White;
        }

        // Update label saat model dipilih
        private void cmbModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedModel = GetSelectedModel();
            lblModelInfo.Text = "Model: " + selectedModel;
        }

        private void btnSaveChat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Text Files (*.txt)|*.txt|JSON Files (*.json)|*.json";
            saveDialog.Title = "Simpan Percakapan";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string content = "";
                    if (saveDialog.FilterIndex == 2) // JSON
                    {
                        content = JsonConvert.SerializeObject(_conversationHistory, Formatting.Indented);
                    }
                    else // TXT
                    {
                        foreach (var message in _conversationHistory)
                        {
                            if (message.role == "system") continue;
                            content += $"{message.role.ToUpper()}: {message.content}\n\n";
                        }
                    }
                    System.IO.File.WriteAllText(saveDialog.FileName, content);
                    MessageBox.Show("Percakapan berhasil disimpan!", "Sukses",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Gagal menyimpan: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // --- Logika Utama Chatbot ---
        private async Task SendMessage()
        {
            string userMessage = txtMessage.Text.Trim();

            if (string.IsNullOrEmpty(userMessage))
            {
                MessageBox.Show("Silakan ketik pesan terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtApiKey.Text))
            {
                MessageBox.Show("Masukkan Mistral API Key terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Tambahkan pesan user ke history
            _conversationHistory.Add(new ChatMessage
            {
                role = "user",
                content = userMessage
            });

            UpdateConversationDisplay();

            // Simpan pesan original dan bersihkan input
            string originalMessage = userMessage;
            txtMessage.Clear();
            txtMessage.Focus();

            try
            {
                // 2. Kirim ke API Mistral
                string response = await GetMistralResponse(originalMessage);

                // 3. Tambahkan respon AI ke history
                _conversationHistory.Add(new ChatMessage
                {
                    role = "assistant",
                    content = response
                });

                UpdateConversationDisplay();
                lblStatus.Text = "Siap";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Error terjadi";

                // Hapus pesan user terakhir dari history visual agar tidak membingungkan
                _conversationHistory.RemoveAt(_conversationHistory.Count - 1);

                // Tampilkan pesan error di chat area (opsional)
                _conversationHistory.Add(new ChatMessage
                {
                    role = "assistant",
                    content = $"❌ Gagal mendapatkan respons: {ex.Message}"
                });
                UpdateConversationDisplay();
            }
        }

        private async Task<string> GetMistralResponse(string userMessage)
        {
            lblStatus.Text = "Mengirim ke Mistral AI...";
            string selectedModel = GetSelectedModel();

            var requestData = new
            {
                model = selectedModel,
                messages = _conversationHistory,
                max_tokens = 2000,
                temperature = 0.7,
                top_p = 0.9,
                stream = false
            };

            string jsonData = JsonConvert.SerializeObject(requestData);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {txtApiKey.Text}");

            HttpResponseMessage response = await _httpClient.PostAsync(MistralApiUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                string errorContent = await response.Content.ReadAsStringAsync();

                // Handle error structure
                var errorResponse = JsonConvert.DeserializeObject<ErrorResponse>(errorContent);
                string errorMessage = errorResponse?.error?.message ?? "Unknown error";

                throw new Exception($"Mistral API Error ({response.StatusCode}): {errorMessage}");
            }

            string responseContent = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonConvert.DeserializeObject<MistralApiResponse>(responseContent);

            lblStatus.Text = "Menerima respons dari Mistral...";
            return apiResponse.choices[0].message.content;
        }

        private string GetSelectedModel()
        {
            if (cmbModel.SelectedItem == null) return "mistral-tiny";

            string selected = cmbModel.SelectedItem.ToString();
            string[] parts = selected.Split(new string[] { " - " }, StringSplitOptions.None);

            return parts[0].Trim();
        }

        private void UpdateConversationDisplay()
        {
            txtConversation.Clear();
            foreach (var message in _conversationHistory)
            {
                if (message.role == "system") continue; // Sembunyikan prompt sistem

                string prefix = message.role == "user" ? " 👤 Anda: " : " 🤖 Mistral: ";
                Color color = message.role == "user" ? Color.DarkBlue : Color.DarkGreen;
                FontStyle style = message.role == "user" ? FontStyle.Regular : FontStyle.Bold;

                // Set style text
                txtConversation.SelectionColor = color;
                txtConversation.SelectionFont = new Font(txtConversation.Font, style);
                txtConversation.AppendText($"{prefix}{message.content}\n\n");

                // Reset ke font normal
                txtConversation.SelectionFont = new Font(txtConversation.Font, FontStyle.Regular);
            }
            txtConversation.ScrollToCaret();
        }

        // --- Struktur Data (Classes) --- 

        public class ChatMessage
        {
            public string role { get; set; }
            public string content { get; set; }
        }

        public class MistralApiResponse
        {
            public string id { get; set; }
            public string model { get; set; }
            public List<Choice> choices { get; set; }
        }

        public class Choice
        {
            public int index { get; set; }
            public ChatMessage message { get; set; }
            public string finish_reason { get; set; }
        }

        public class ErrorResponse
        {
            public ErrorDetail error { get; set; }
        }

        public class ErrorDetail
        {
            public string message { get; set; }
            public string type { get; set; }
            public string code { get; set; }
        }
    }
}
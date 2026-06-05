using System;
using System.Net.Http;
using System.Windows.Forms;

namespace WinFormsApp29
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string uri = txtUri.Text.Trim();

            if (string.IsNullOrEmpty(uri))
            {
                MessageBox.Show("введіть URI!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnSend.Enabled = false;
            txtResult.Clear();

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string html = await client.GetStringAsync(uri);
                    txtResult.Text = html;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Сталася помилка при виконанні запиту:\n{ex.Message}", "Помилка запиту", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    btnSend.Enabled = true;
                }
            }
        }
    }
}
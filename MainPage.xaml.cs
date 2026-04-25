

namespace TCP_Game_Client
{
    public partial class MainPage : ContentPage
    {

        private MyTcpClient _client = new MyTcpClient();

        public MainPage()
        {
            InitializeComponent();
            MyTcpClient.OnLog += (message) =>
            {
                MainThread.BeginInvokeOnMainThread(() => {
                    ContentEditor.Text += $"{message}\n";
                    MessageEntry.IsVisible = true;
                    SendBtn.IsVisible = true;
                });

            };
        }

        private async void OnConnectClicked(object sender, EventArgs e)
        {
      
            string? url = UrlEntry.Text;
            if (Int32.TryParse(PortEntry.Text, out int port) == true)
            {
                await _client.ConnectClientToServerAsync(url, port);

            }

            ((Button)sender).IsEnabled = false;
        }

        private async void OnSendMessageClecked(object sender, EventArgs e)
        {
           
                await _client.SendAsync(MessageEntry.Text);
                MessageEntry.Text = string.Empty;

        }

    }

    
}

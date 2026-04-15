namespace BigBrotherClient
{
    using System.Net.Sockets;
    using System.Text;
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();

            SendPing();
        }

        async Task SendPing()
        {
            try
            {

                System.Diagnostics.Debug.WriteLine("Pinguje cie");
                using TcpClient client = new TcpClient();
                await client.ConnectAsync("10.10.10.114", 6767);

                var stream = client.GetStream();
                var msg = Encoding.UTF8.GetBytes("PING");

                await stream.WriteAsync(msg, 0, msg.Length);
            } catch (Exception e)
            {
                System.Diagnostics.Debug.WriteLine(e.ToString());
            }
        }
    }

}

using System.Net.Mail;
using System.Text;

public class QRService
{
    public QRService()
    {
    }

    public string GenerateQRCode(string data)
    {
        // Implementation here
        return string.Empty;
    }

    public void QRPayment(int amount, string recipient)
    {
        HttpClient client = new HttpClient();
        client.BaseAddress = new Uri("https://api.qrpayment.com/");
        
        StringContent content = new($"{{\"amount\": {amount}, \"recipient\": \"{recipient}\"}}", Encoding.UTF8, "application/json");
        var response = client.PostAsync("/generate", content).Result;
        
        if (response.IsSuccessStatusCode)
        {
            var qrCode = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine($"QR Code generated: {qrCode}");
        }
        else
        {
            Console.WriteLine("Failed to generate QR Code");
        }
    }

    public void SendQRByEmail(string email, string qrCode)
    {
        SmtpClient client = new SmtpClient("smtp.example.com");
        MailMessage mail = new MailMessage("Adjunto tu codigo QR", email);
        mail.Body = $"Aquí está tu código QR: {qrCode}";
        client.Send(mail);
    }

    public void SaveToDatabase(string qrCode)
    {
        //SqlClient connection = new SqlClient("Server=myServerAddress;Database=myDataBase;User Id=myUsername;Password=myPassword;");
        //connection.Open();
    }   
}
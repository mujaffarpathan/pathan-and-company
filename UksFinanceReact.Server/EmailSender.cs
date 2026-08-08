using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Identity.UI.Services;
using MimeKit;
namespace UksFinanceReact.Server
{
	public class EmailSender(IConfiguration config) : IEmailSender
	{
		//private readonly ILogger _logger;
		//public EmailSender(ILogger<EmailSender> logger){_logger = logger;}

		public async Task SendEmailAsync(string toEmail, string subject, string htmlBody)
		{
			try
			{
				string from = config["Mail:DefaultSender"] ?? "",
					host = config["Mail:SmtpHost"] ?? "",
					username = config["Mail:Username"] ?? "",
					password = config["Mail:Password"] ?? "";
				int port = Convert.ToInt32(config["Mail:Port"] ?? "0");

				using var client = new SmtpClient();

				await client.ConnectAsync(host, port, true);
				await client.AuthenticateAsync(username, password);

				var bodyBuilder = new BodyBuilder { HtmlBody = htmlBody };

				var message = new MimeMessage();
				message.From.Add(new MailboxAddress("UKS", from));
				message.To.Add(new MailboxAddress("UKS's User", toEmail));
				message.Subject = subject;
				message.Body = bodyBuilder.ToMessageBody();
				message.ReplyTo.Add(new MailboxAddress("Reply to UKS", from));

				await client.SendAsync(message);
				await client.DisconnectAsync(true);
				client.Dispose();

				string content = "\n" + subject + " " + message + " " + toEmail;
				WriteTextFile.WriteTextToFile("mail.txt", content);
			}
			catch (Exception ex)
			{
				string date = string.Format("{0:dd/MM/yyyy hh:mm:sss tt}", DateTime.Now);
				string content = "\n" + date + ex.Message + "\n" + ex.StackTrace;
				WriteTextFile.WriteTextToFile("mail.txt", content);
			}
		}
	}
}
using System;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace YunEdu.Common
{
	// Token: 0x02000030 RID: 48
	public class MailSender
	{
		// Token: 0x0600019C RID: 412 RVA: 0x00010880 File Offset: 0x0000F880
		public static void Send(string server, int port, string sender, string pwd, string displayName, string to, string subject, string body, bool isBodyHtml, Encoding encoding, params string[] files)
		{
			SmtpClient smtpClient = new SmtpClient();
			MailAddress from = new MailAddress(sender, displayName, encoding);
			MailMessage mailMessage = new MailMessage(sender, to);
			mailMessage.IsBodyHtml = isBodyHtml;
			mailMessage.SubjectEncoding = encoding;
			mailMessage.BodyEncoding = encoding;
			mailMessage.Subject = subject;
			mailMessage.Body = body;
			mailMessage.To.Add(to);
			mailMessage.From = from;
			mailMessage.Priority = MailPriority.High;
			mailMessage.Attachments.Clear();
			bool flag = files != null && files.Length != 0;
			if (flag)
			{
				for (int i = 0; i < files.Length; i++)
				{
					Attachment item = new Attachment(files[i]);
					mailMessage.Attachments.Add(item);
				}
			}
			smtpClient.Host = server;
			smtpClient.Port = port;
			smtpClient.Credentials = new NetworkCredential(sender, pwd);
			smtpClient.Send(mailMessage);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00010970 File Offset: 0x0000F970
		public static bool SendForQQ(string sender, string pwd, string displayName, string to, string subject, string body, bool isBodyHtml, params string[] files)
		{
			string host = "smtp.exmail.qq.com";
			SmtpClient smtpClient = new SmtpClient();
			smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
			smtpClient.Host = host;
			smtpClient.Credentials = new NetworkCredential(sender, pwd);
			MailMessage mailMessage = new MailMessage(sender, to);
			MailAddress from = new MailAddress(sender, displayName, Encoding.UTF8);
			mailMessage.From = from;
			mailMessage.Subject = subject;
			mailMessage.Body = body;
			mailMessage.BodyEncoding = Encoding.UTF8;
			mailMessage.IsBodyHtml = true;
			mailMessage.Priority = MailPriority.Normal;
			bool result;
			try
			{
				smtpClient.Send(mailMessage);
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}
	}
}

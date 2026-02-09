using System;

namespace System.Net.Mail
{
	// Token: 0x02000284 RID: 644
	internal static class MailCommand
	{
		// Token: 0x0600180F RID: 6159 RVA: 0x0007A98B File Offset: 0x00078B8B
		internal static IAsyncResult BeginSend(SmtpConnection conn, byte[] command, MailAddress from, bool allowUnicode, AsyncCallback callback, object state)
		{
			MailCommand.PrepareCommand(conn, command, from, allowUnicode);
			return CheckCommand.BeginSend(conn, callback, state);
		}

		// Token: 0x06001810 RID: 6160 RVA: 0x0007A9A0 File Offset: 0x00078BA0
		private static void CheckResponse(SmtpStatusCode statusCode, string response)
		{
			if (statusCode == SmtpStatusCode.Ok)
			{
				return;
			}
			if (statusCode - SmtpStatusCode.LocalErrorInProcessing > 1 && statusCode != SmtpStatusCode.ExceededStorageAllocation)
			{
			}
			if (statusCode < (SmtpStatusCode)400)
			{
				throw new SmtpException(SR.GetString("net_webstatus_ServerProtocolViolation"), response);
			}
			throw new SmtpException(statusCode, response, true);
		}

		// Token: 0x06001811 RID: 6161 RVA: 0x0007A9E0 File Offset: 0x00078BE0
		internal static void EndSend(IAsyncResult result)
		{
			string response;
			SmtpStatusCode statusCode = (SmtpStatusCode)CheckCommand.EndSend(result, out response);
			MailCommand.CheckResponse(statusCode, response);
		}

		// Token: 0x06001812 RID: 6162 RVA: 0x0007AA04 File Offset: 0x00078C04
		private static void PrepareCommand(SmtpConnection conn, byte[] command, MailAddress from, bool allowUnicode)
		{
			if (conn.IsStreamOpen)
			{
				throw new InvalidOperationException(SR.GetString("SmtpDataStreamOpen"));
			}
			conn.BufferBuilder.Append(command);
			string smtpAddress = from.GetSmtpAddress(allowUnicode);
			conn.BufferBuilder.Append(smtpAddress, allowUnicode);
			if (allowUnicode)
			{
				conn.BufferBuilder.Append(" BODY=8BITMIME SMTPUTF8");
			}
			conn.BufferBuilder.Append(SmtpCommands.CRLF);
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x0007AA70 File Offset: 0x00078C70
		internal static void Send(SmtpConnection conn, byte[] command, MailAddress from, bool allowUnicode)
		{
			MailCommand.PrepareCommand(conn, command, from, allowUnicode);
			string response;
			SmtpStatusCode statusCode = CheckCommand.Send(conn, out response);
			MailCommand.CheckResponse(statusCode, response);
		}
	}
}

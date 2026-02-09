using System;

namespace System.Net.Mail
{
	// Token: 0x02000283 RID: 643
	internal static class StartTlsCommand
	{
		// Token: 0x0600180A RID: 6154 RVA: 0x0007A8C4 File Offset: 0x00078AC4
		internal static IAsyncResult BeginSend(SmtpConnection conn, AsyncCallback callback, object state)
		{
			StartTlsCommand.PrepareCommand(conn);
			return CheckCommand.BeginSend(conn, callback, state);
		}

		// Token: 0x0600180B RID: 6155 RVA: 0x0007A8D4 File Offset: 0x00078AD4
		private static void CheckResponse(SmtpStatusCode statusCode, string response)
		{
			if (statusCode == SmtpStatusCode.ServiceReady)
			{
				return;
			}
			if (statusCode != SmtpStatusCode.ClientNotPermitted)
			{
			}
			if (statusCode < (SmtpStatusCode)400)
			{
				throw new SmtpException(SR.GetString("net_webstatus_ServerProtocolViolation"), response);
			}
			throw new SmtpException(statusCode, response, true);
		}

		// Token: 0x0600180C RID: 6156 RVA: 0x0007A90C File Offset: 0x00078B0C
		internal static void EndSend(IAsyncResult result)
		{
			string response;
			SmtpStatusCode statusCode = (SmtpStatusCode)CheckCommand.EndSend(result, out response);
			StartTlsCommand.CheckResponse(statusCode, response);
		}

		// Token: 0x0600180D RID: 6157 RVA: 0x0007A92E File Offset: 0x00078B2E
		private static void PrepareCommand(SmtpConnection conn)
		{
			if (conn.IsStreamOpen)
			{
				throw new InvalidOperationException(SR.GetString("SmtpDataStreamOpen"));
			}
			conn.BufferBuilder.Append(SmtpCommands.StartTls);
			conn.BufferBuilder.Append(SmtpCommands.CRLF);
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x0007A968 File Offset: 0x00078B68
		internal static void Send(SmtpConnection conn)
		{
			StartTlsCommand.PrepareCommand(conn);
			string response;
			SmtpStatusCode statusCode = CheckCommand.Send(conn, out response);
			StartTlsCommand.CheckResponse(statusCode, response);
		}
	}
}

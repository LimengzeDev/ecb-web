using System;

namespace System.Net.Mail
{
	// Token: 0x02000282 RID: 642
	internal static class HelloCommand
	{
		// Token: 0x06001805 RID: 6149 RVA: 0x0007A7E9 File Offset: 0x000789E9
		internal static IAsyncResult BeginSend(SmtpConnection conn, string domain, AsyncCallback callback, object state)
		{
			HelloCommand.PrepareCommand(conn, domain);
			return CheckCommand.BeginSend(conn, callback, state);
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x0007A7FA File Offset: 0x000789FA
		private static void CheckResponse(SmtpStatusCode statusCode, string serverResponse)
		{
			if (statusCode == SmtpStatusCode.Ok)
			{
				return;
			}
			if (statusCode < (SmtpStatusCode)400)
			{
				throw new SmtpException(SR.GetString("net_webstatus_ServerProtocolViolation"), serverResponse);
			}
			throw new SmtpException(statusCode, serverResponse, true);
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x0007A828 File Offset: 0x00078A28
		internal static void EndSend(IAsyncResult result)
		{
			string serverResponse;
			SmtpStatusCode statusCode = (SmtpStatusCode)CheckCommand.EndSend(result, out serverResponse);
			HelloCommand.CheckResponse(statusCode, serverResponse);
		}

		// Token: 0x06001808 RID: 6152 RVA: 0x0007A84C File Offset: 0x00078A4C
		private static void PrepareCommand(SmtpConnection conn, string domain)
		{
			if (conn.IsStreamOpen)
			{
				throw new InvalidOperationException(SR.GetString("SmtpDataStreamOpen"));
			}
			conn.BufferBuilder.Append(SmtpCommands.Hello);
			conn.BufferBuilder.Append(domain);
			conn.BufferBuilder.Append(SmtpCommands.CRLF);
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x0007A8A0 File Offset: 0x00078AA0
		internal static void Send(SmtpConnection conn, string domain)
		{
			HelloCommand.PrepareCommand(conn, domain);
			string serverResponse;
			SmtpStatusCode statusCode = CheckCommand.Send(conn, out serverResponse);
			HelloCommand.CheckResponse(statusCode, serverResponse);
		}
	}
}

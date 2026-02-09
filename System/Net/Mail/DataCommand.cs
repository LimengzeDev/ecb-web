using System;

namespace System.Net.Mail
{
	// Token: 0x0200027F RID: 639
	internal static class DataCommand
	{
		// Token: 0x060017F8 RID: 6136 RVA: 0x0007A549 File Offset: 0x00078749
		internal static IAsyncResult BeginSend(SmtpConnection conn, AsyncCallback callback, object state)
		{
			DataCommand.PrepareCommand(conn);
			return CheckCommand.BeginSend(conn, callback, state);
		}

		// Token: 0x060017F9 RID: 6137 RVA: 0x0007A559 File Offset: 0x00078759
		private static void CheckResponse(SmtpStatusCode statusCode, string serverResponse)
		{
			if (statusCode == SmtpStatusCode.StartMailInput)
			{
				return;
			}
			if (statusCode != SmtpStatusCode.LocalErrorInProcessing && statusCode != SmtpStatusCode.TransactionFailed)
			{
			}
			if (statusCode < (SmtpStatusCode)400)
			{
				throw new SmtpException(SR.GetString("net_webstatus_ServerProtocolViolation"), serverResponse);
			}
			throw new SmtpException(statusCode, serverResponse, true);
		}

		// Token: 0x060017FA RID: 6138 RVA: 0x0007A598 File Offset: 0x00078798
		internal static void EndSend(IAsyncResult result)
		{
			string serverResponse;
			SmtpStatusCode statusCode = (SmtpStatusCode)CheckCommand.EndSend(result, out serverResponse);
			DataCommand.CheckResponse(statusCode, serverResponse);
		}

		// Token: 0x060017FB RID: 6139 RVA: 0x0007A5BA File Offset: 0x000787BA
		private static void PrepareCommand(SmtpConnection conn)
		{
			if (conn.IsStreamOpen)
			{
				throw new InvalidOperationException(SR.GetString("SmtpDataStreamOpen"));
			}
			conn.BufferBuilder.Append(SmtpCommands.Data);
		}

		// Token: 0x060017FC RID: 6140 RVA: 0x0007A5E4 File Offset: 0x000787E4
		internal static void Send(SmtpConnection conn)
		{
			DataCommand.PrepareCommand(conn);
			string serverResponse;
			SmtpStatusCode statusCode = CheckCommand.Send(conn, out serverResponse);
			DataCommand.CheckResponse(statusCode, serverResponse);
		}
	}
}

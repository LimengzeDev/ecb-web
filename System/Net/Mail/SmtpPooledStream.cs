using System;

namespace System.Net.Mail
{
	// Token: 0x02000297 RID: 663
	internal class SmtpPooledStream : PooledStream
	{
		// Token: 0x06001892 RID: 6290 RVA: 0x0007CD1B File Offset: 0x0007AF1B
		internal SmtpPooledStream(ConnectionPool connectionPool, TimeSpan lifetime, bool checkLifetime) : base(connectionPool, lifetime, checkLifetime)
		{
		}

		// Token: 0x06001893 RID: 6291 RVA: 0x0007CD28 File Offset: 0x0007AF28
		protected override void Dispose(bool disposing)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Web, "SmtpPooledStream::Dispose #" + ValidationHelper.HashString(this));
			}
			if (disposing && base.NetworkStream.Connected)
			{
				this.Write(SmtpCommands.Quit, 0, SmtpCommands.Quit.Length);
				this.Flush();
				byte[] buffer = new byte[80];
				int num = this.Read(buffer, 0, 80);
			}
			base.Dispose(disposing);
			if (Logging.On)
			{
				Logging.Exit(Logging.Web, "SmtpPooledStream::Dispose #" + ValidationHelper.HashString(this));
			}
		}

		// Token: 0x04001871 RID: 6257
		internal bool previouslyUsed;

		// Token: 0x04001872 RID: 6258
		internal bool dsnEnabled;

		// Token: 0x04001873 RID: 6259
		internal bool serverSupportsEai;

		// Token: 0x04001874 RID: 6260
		internal ICredentialsByHost creds;

		// Token: 0x04001875 RID: 6261
		private const int safeBufferLength = 80;
	}
}

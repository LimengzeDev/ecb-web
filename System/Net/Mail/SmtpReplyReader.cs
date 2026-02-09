using System;

namespace System.Net.Mail
{
	// Token: 0x02000293 RID: 659
	internal class SmtpReplyReader
	{
		// Token: 0x0600187C RID: 6268 RVA: 0x0007C711 File Offset: 0x0007A911
		internal SmtpReplyReader(SmtpReplyReaderFactory reader)
		{
			this.reader = reader;
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x0007C720 File Offset: 0x0007A920
		internal IAsyncResult BeginReadLines(AsyncCallback callback, object state)
		{
			return this.reader.BeginReadLines(this, callback, state);
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x0007C730 File Offset: 0x0007A930
		internal IAsyncResult BeginReadLine(AsyncCallback callback, object state)
		{
			return this.reader.BeginReadLine(this, callback, state);
		}

		// Token: 0x0600187F RID: 6271 RVA: 0x0007C740 File Offset: 0x0007A940
		public void Close()
		{
			this.reader.Close(this);
		}

		// Token: 0x06001880 RID: 6272 RVA: 0x0007C74E File Offset: 0x0007A94E
		internal LineInfo[] EndReadLines(IAsyncResult result)
		{
			return this.reader.EndReadLines(result);
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x0007C75C File Offset: 0x0007A95C
		internal LineInfo EndReadLine(IAsyncResult result)
		{
			return this.reader.EndReadLine(result);
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x0007C76A File Offset: 0x0007A96A
		internal LineInfo[] ReadLines()
		{
			return this.reader.ReadLines(this);
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x0007C778 File Offset: 0x0007A978
		internal LineInfo ReadLine()
		{
			return this.reader.ReadLine(this);
		}

		// Token: 0x0400184A RID: 6218
		private SmtpReplyReaderFactory reader;
	}
}

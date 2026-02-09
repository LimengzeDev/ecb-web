using System;
using System.IO;
using System.Threading;

namespace System.Net
{
	// Token: 0x02000226 RID: 550
	internal class ClosableStream : DelegatedStream
	{
		// Token: 0x06001434 RID: 5172 RVA: 0x0006B36B File Offset: 0x0006956B
		internal ClosableStream(Stream stream, EventHandler onClose) : base(stream)
		{
			this.onClose = onClose;
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x0006B37B File Offset: 0x0006957B
		public override void Close()
		{
			if (Interlocked.Increment(ref this.closed) == 1 && this.onClose != null)
			{
				this.onClose(this, new EventArgs());
			}
		}

		// Token: 0x0400160C RID: 5644
		private EventHandler onClose;

		// Token: 0x0400160D RID: 5645
		private int closed;
	}
}

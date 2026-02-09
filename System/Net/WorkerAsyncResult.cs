using System;

namespace System.Net
{
	// Token: 0x0200021A RID: 538
	internal class WorkerAsyncResult : LazyAsyncResult
	{
		// Token: 0x060013C7 RID: 5063 RVA: 0x00068DE1 File Offset: 0x00066FE1
		public WorkerAsyncResult(object asyncObject, object asyncState, AsyncCallback savedAsyncCallback, byte[] buffer, int offset, int end) : base(asyncObject, asyncState, savedAsyncCallback)
		{
			this.Buffer = buffer;
			this.Offset = offset;
			this.End = end;
		}

		// Token: 0x040015BF RID: 5567
		public byte[] Buffer;

		// Token: 0x040015C0 RID: 5568
		public int Offset;

		// Token: 0x040015C1 RID: 5569
		public int End;

		// Token: 0x040015C2 RID: 5570
		public bool IsWrite;

		// Token: 0x040015C3 RID: 5571
		public WorkerAsyncResult ParentResult;

		// Token: 0x040015C4 RID: 5572
		public bool HeaderDone;

		// Token: 0x040015C5 RID: 5573
		public bool HandshakeDone;
	}
}

using System;

namespace System.Net
{
	// Token: 0x020001CA RID: 458
	internal class NestedSingleAsyncResult : LazyAsyncResult
	{
		// Token: 0x0600121E RID: 4638 RVA: 0x00060B0E File Offset: 0x0005ED0E
		internal NestedSingleAsyncResult(object asyncObject, object asyncState, AsyncCallback asyncCallback, object result) : base(asyncObject, asyncState, asyncCallback, result)
		{
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x00060B1B File Offset: 0x0005ED1B
		internal NestedSingleAsyncResult(object asyncObject, object asyncState, AsyncCallback asyncCallback, byte[] buffer, int offset, int size) : base(asyncObject, asyncState, asyncCallback)
		{
			this.Buffer = buffer;
			this.Offset = offset;
			this.Size = size;
		}

		// Token: 0x0400146D RID: 5229
		internal byte[] Buffer;

		// Token: 0x0400146E RID: 5230
		internal int Offset;

		// Token: 0x0400146F RID: 5231
		internal int Size;
	}
}

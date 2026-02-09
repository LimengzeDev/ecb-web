using System;

namespace System.Web.Hosting
{
	// Token: 0x020007A9 RID: 1961
	internal class FlushAsyncResult : AsyncResultBase
	{
		// Token: 0x06005D1F RID: 23839 RVA: 0x00142D72 File Offset: 0x00140F72
		internal FlushAsyncResult(AsyncCallback cb, object state) : base(cb, state)
		{
		}

		// Token: 0x06005D20 RID: 23840 RVA: 0x00142D7C File Offset: 0x00140F7C
		internal override void Complete(int bytesSent, int hresult, IntPtr pAsyncCompletionContext, bool synchronous)
		{
			base.Complete(hresult, synchronous);
		}
	}
}

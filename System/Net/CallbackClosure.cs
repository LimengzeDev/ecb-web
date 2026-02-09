using System;
using System.Threading;

namespace System.Net
{
	// Token: 0x020001A8 RID: 424
	internal class CallbackClosure
	{
		// Token: 0x060010A8 RID: 4264 RVA: 0x0005987D File Offset: 0x00057A7D
		internal CallbackClosure(ExecutionContext context, AsyncCallback callback)
		{
			if (callback != null)
			{
				this.savedCallback = callback;
				this.savedContext = context;
			}
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x00059896 File Offset: 0x00057A96
		internal bool IsCompatible(AsyncCallback callback)
		{
			return callback != null && this.savedCallback != null && object.Equals(this.savedCallback, callback);
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x060010AA RID: 4266 RVA: 0x000598B6 File Offset: 0x00057AB6
		internal AsyncCallback AsyncCallback
		{
			get
			{
				return this.savedCallback;
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x060010AB RID: 4267 RVA: 0x000598BE File Offset: 0x00057ABE
		internal ExecutionContext Context
		{
			get
			{
				return this.savedContext;
			}
		}

		// Token: 0x0400138E RID: 5006
		private AsyncCallback savedCallback;

		// Token: 0x0400138F RID: 5007
		private ExecutionContext savedContext;
	}
}

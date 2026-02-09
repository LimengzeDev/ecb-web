using System;
using System.Threading;

namespace System.Web.Util
{
	// Token: 0x020001E0 RID: 480
	internal sealed class DisposableAction : IDisposable
	{
		// Token: 0x060017AF RID: 6063 RVA: 0x0004A342 File Offset: 0x00048542
		public DisposableAction(Action disposeAction)
		{
			this._disposeAction = disposeAction;
		}

		// Token: 0x060017B0 RID: 6064 RVA: 0x0004A354 File Offset: 0x00048554
		public void Dispose()
		{
			Action action = Interlocked.Exchange<Action>(ref this._disposeAction, null);
			if (action != null)
			{
				action();
			}
		}

		// Token: 0x04001724 RID: 5924
		public static readonly DisposableAction Empty = new DisposableAction(null);

		// Token: 0x04001725 RID: 5925
		private Action _disposeAction;
	}
}

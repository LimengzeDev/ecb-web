using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.UI
{
	// Token: 0x02000237 RID: 567
	internal sealed class PageAsyncTaskTap : IPageAsyncTask
	{
		// Token: 0x06001AB8 RID: 6840 RVA: 0x00053D14 File Offset: 0x00051F14
		public PageAsyncTaskTap(Func<CancellationToken, Task> handler)
		{
			this._handler = handler;
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x00053D23 File Offset: 0x00051F23
		public Task ExecuteAsync(object sender, EventArgs e, CancellationToken cancellationToken)
		{
			return this._handler(cancellationToken);
		}

		// Token: 0x04001850 RID: 6224
		private readonly Func<CancellationToken, Task> _handler;
	}
}

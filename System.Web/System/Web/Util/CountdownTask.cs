using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Util
{
	// Token: 0x020001D0 RID: 464
	internal sealed class CountdownTask
	{
		// Token: 0x06001776 RID: 6006 RVA: 0x000498D5 File Offset: 0x00047AD5
		public CountdownTask(int initialCount)
		{
			this.AddCount(initialCount);
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06001777 RID: 6007 RVA: 0x000498EF File Offset: 0x00047AEF
		public int CurrentCount
		{
			get
			{
				return this._pendingCount;
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06001778 RID: 6008 RVA: 0x000498F7 File Offset: 0x00047AF7
		public Task Task
		{
			get
			{
				return this._tcs.Task;
			}
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x00049904 File Offset: 0x00047B04
		private void AddCount(int delta)
		{
			if (Interlocked.Add(ref this._pendingCount, delta) == 0)
			{
				bool flag = this._tcs.TrySetResult(null);
			}
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x0004992E File Offset: 0x00047B2E
		public void MarkOperationCompleted()
		{
			this.AddCount(-1);
		}

		// Token: 0x0600177B RID: 6011 RVA: 0x00049937 File Offset: 0x00047B37
		public void MarkOperationPending()
		{
			this.AddCount(1);
		}

		// Token: 0x04001712 RID: 5906
		private int _pendingCount;

		// Token: 0x04001713 RID: 5907
		private readonly TaskCompletionSource<object> _tcs = new TaskCompletionSource<object>();
	}
}

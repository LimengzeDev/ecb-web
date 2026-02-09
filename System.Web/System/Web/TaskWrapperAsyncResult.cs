using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web
{
	// Token: 0x0200004E RID: 78
	internal sealed class TaskWrapperAsyncResult : IAsyncResult
	{
		// Token: 0x06000599 RID: 1433 RVA: 0x000079FD File Offset: 0x00005BFD
		internal TaskWrapperAsyncResult(Task task, object asyncState)
		{
			this.Task = task;
			this.AsyncState = asyncState;
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x00007A13 File Offset: 0x00005C13
		// (set) Token: 0x0600059B RID: 1435 RVA: 0x00007A1B File Offset: 0x00005C1B
		public object AsyncState { get; private set; }

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x00007A24 File Offset: 0x00005C24
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				return ((IAsyncResult)this.Task).AsyncWaitHandle;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x00007A31 File Offset: 0x00005C31
		public bool CompletedSynchronously
		{
			get
			{
				return this._forceCompletedSynchronously || ((IAsyncResult)this.Task).CompletedSynchronously;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x00007A48 File Offset: 0x00005C48
		public bool IsCompleted
		{
			get
			{
				return ((IAsyncResult)this.Task).IsCompleted;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x00007A55 File Offset: 0x00005C55
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x00007A5D File Offset: 0x00005C5D
		internal Task Task { get; private set; }

		// Token: 0x060005A1 RID: 1441 RVA: 0x00007A66 File Offset: 0x00005C66
		internal void ForceCompletedSynchronously()
		{
			this._forceCompletedSynchronously = true;
		}

		// Token: 0x04000150 RID: 336
		private bool _forceCompletedSynchronously;
	}
}

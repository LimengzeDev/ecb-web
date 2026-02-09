using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.WebHost
{
	// Token: 0x02000025 RID: 37
	internal sealed class TaskWrapperAsyncResult : IAsyncResult
	{
		// Token: 0x06000101 RID: 257 RVA: 0x00005E49 File Offset: 0x00004049
		public TaskWrapperAsyncResult(Task task, object asyncState)
		{
			if (task == null)
			{
				throw Error.ArgumentNull("task");
			}
			this.Task = task;
			this.AsyncState = asyncState;
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00005E6D File Offset: 0x0000406D
		// (set) Token: 0x06000103 RID: 259 RVA: 0x00005E75 File Offset: 0x00004075
		public object AsyncState { get; private set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00005E7E File Offset: 0x0000407E
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				return ((IAsyncResult)this.Task).AsyncWaitHandle;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00005E8C File Offset: 0x0000408C
		// (set) Token: 0x06000106 RID: 262 RVA: 0x00005EBC File Offset: 0x000040BC
		public bool CompletedSynchronously
		{
			get
			{
				bool? completedSynchronously = this._completedSynchronously;
				if (completedSynchronously == null)
				{
					return ((IAsyncResult)this.Task).CompletedSynchronously;
				}
				return completedSynchronously.GetValueOrDefault();
			}
			internal set
			{
				this._completedSynchronously = new bool?(value);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00005ECA File Offset: 0x000040CA
		public bool IsCompleted
		{
			get
			{
				return ((IAsyncResult)this.Task).IsCompleted;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00005ED7 File Offset: 0x000040D7
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00005EDF File Offset: 0x000040DF
		public Task Task { get; private set; }

		// Token: 0x04000035 RID: 53
		private bool? _completedSynchronously;
	}
}

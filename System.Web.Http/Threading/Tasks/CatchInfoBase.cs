using System;

namespace System.Threading.Tasks
{
	// Token: 0x0200000D RID: 13
	internal abstract class CatchInfoBase<TTask> where TTask : Task
	{
		// Token: 0x0600005F RID: 95 RVA: 0x00003FAA File Offset: 0x000021AA
		protected CatchInfoBase(TTask task)
		{
			this._task = task;
			this._exception = this._task.Exception.GetBaseException();
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00003FD5 File Offset: 0x000021D5
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003FE0 File Offset: 0x000021E0
		public CatchInfoBase<TTask>.CatchResult Throw()
		{
			return new CatchInfoBase<TTask>.CatchResult
			{
				Task = this._task
			};
		}

		// Token: 0x0400000B RID: 11
		private Exception _exception;

		// Token: 0x0400000C RID: 12
		private TTask _task;

		// Token: 0x0200000E RID: 14
		internal struct CatchResult
		{
			// Token: 0x17000002 RID: 2
			// (get) Token: 0x06000062 RID: 98 RVA: 0x00004003 File Offset: 0x00002203
			// (set) Token: 0x06000063 RID: 99 RVA: 0x0000400B File Offset: 0x0000220B
			internal TTask Task { get; set; }
		}
	}
}

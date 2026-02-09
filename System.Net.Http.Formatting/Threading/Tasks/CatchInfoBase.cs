using System;

namespace System.Threading.Tasks
{
	// Token: 0x02000009 RID: 9
	internal abstract class CatchInfoBase<TTask> where TTask : Task
	{
		// Token: 0x06000051 RID: 81 RVA: 0x00003BAE File Offset: 0x00001DAE
		protected CatchInfoBase(TTask task)
		{
			this._task = task;
			this._exception = this._task.Exception.GetBaseException();
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00003BD9 File Offset: 0x00001DD9
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003BE4 File Offset: 0x00001DE4
		public CatchInfoBase<TTask>.CatchResult Throw()
		{
			return new CatchInfoBase<TTask>.CatchResult
			{
				Task = this._task
			};
		}

		// Token: 0x04000006 RID: 6
		private Exception _exception;

		// Token: 0x04000007 RID: 7
		private TTask _task;

		// Token: 0x0200000A RID: 10
		internal struct CatchResult
		{
			// Token: 0x17000002 RID: 2
			// (get) Token: 0x06000054 RID: 84 RVA: 0x00003C07 File Offset: 0x00001E07
			// (set) Token: 0x06000055 RID: 85 RVA: 0x00003C0F File Offset: 0x00001E0F
			internal TTask Task { get; set; }
		}
	}
}

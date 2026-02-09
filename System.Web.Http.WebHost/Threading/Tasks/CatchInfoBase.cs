using System;

namespace System.Threading.Tasks
{
	// Token: 0x0200000A RID: 10
	internal abstract class CatchInfoBase<TTask> where TTask : Task
	{
		// Token: 0x06000052 RID: 82 RVA: 0x00003C56 File Offset: 0x00001E56
		protected CatchInfoBase(TTask task)
		{
			this._task = task;
			this._exception = this._task.Exception.GetBaseException();
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00003C81 File Offset: 0x00001E81
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003C8C File Offset: 0x00001E8C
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

		// Token: 0x0200000B RID: 11
		internal struct CatchResult
		{
			// Token: 0x17000002 RID: 2
			// (get) Token: 0x06000055 RID: 85 RVA: 0x00003CAF File Offset: 0x00001EAF
			// (set) Token: 0x06000056 RID: 86 RVA: 0x00003CB7 File Offset: 0x00001EB7
			internal TTask Task { get; set; }
		}
	}
}

using System;

namespace System.Threading.Tasks
{
	// Token: 0x02000010 RID: 16
	internal class CatchInfo<T> : CatchInfoBase<Task<T>>
	{
		// Token: 0x06000069 RID: 105 RVA: 0x0000408F File Offset: 0x0000228F
		public CatchInfo(Task<T> task) : base(task)
		{
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00004098 File Offset: 0x00002298
		public CatchInfoBase<Task<T>>.CatchResult Handled(T returnValue)
		{
			return new CatchInfoBase<Task<T>>.CatchResult
			{
				Task = TaskHelpers.FromResult<T>(returnValue)
			};
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000040BC File Offset: 0x000022BC
		public CatchInfoBase<Task<T>>.CatchResult Task(Task<T> task)
		{
			return new CatchInfoBase<Task<T>>.CatchResult
			{
				Task = task
			};
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000040DC File Offset: 0x000022DC
		public CatchInfoBase<Task<T>>.CatchResult Throw(Exception ex)
		{
			return new CatchInfoBase<Task<T>>.CatchResult
			{
				Task = TaskHelpers.FromError<T>(ex)
			};
		}
	}
}

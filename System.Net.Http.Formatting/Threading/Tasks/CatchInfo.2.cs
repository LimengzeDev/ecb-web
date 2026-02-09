using System;

namespace System.Threading.Tasks
{
	// Token: 0x0200000C RID: 12
	internal class CatchInfo<T> : CatchInfoBase<Task<T>>
	{
		// Token: 0x0600005B RID: 91 RVA: 0x00003C93 File Offset: 0x00001E93
		public CatchInfo(Task<T> task) : base(task)
		{
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003C9C File Offset: 0x00001E9C
		public CatchInfoBase<Task<T>>.CatchResult Handled(T returnValue)
		{
			return new CatchInfoBase<Task<T>>.CatchResult
			{
				Task = TaskHelpers.FromResult<T>(returnValue)
			};
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003CC0 File Offset: 0x00001EC0
		public CatchInfoBase<Task<T>>.CatchResult Task(Task<T> task)
		{
			return new CatchInfoBase<Task<T>>.CatchResult
			{
				Task = task
			};
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003CE0 File Offset: 0x00001EE0
		public CatchInfoBase<Task<T>>.CatchResult Throw(Exception ex)
		{
			return new CatchInfoBase<Task<T>>.CatchResult
			{
				Task = TaskHelpers.FromError<T>(ex)
			};
		}
	}
}

using System;

namespace System.Threading.Tasks
{
	// Token: 0x0200000C RID: 12
	internal class CatchInfo : CatchInfoBase<Task>
	{
		// Token: 0x06000057 RID: 87 RVA: 0x00003CC0 File Offset: 0x00001EC0
		public CatchInfo(Task task) : base(task)
		{
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003CC9 File Offset: 0x00001EC9
		public CatchInfoBase<Task>.CatchResult Handled()
		{
			return CatchInfo._completed;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003CD0 File Offset: 0x00001ED0
		public CatchInfoBase<Task>.CatchResult Task(Task task)
		{
			return new CatchInfoBase<Task>.CatchResult
			{
				Task = task
			};
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003CF0 File Offset: 0x00001EF0
		public CatchInfoBase<Task>.CatchResult Throw(Exception ex)
		{
			return new CatchInfoBase<Task>.CatchResult
			{
				Task = TaskHelpers.FromError<object>(ex)
			};
		}

		// Token: 0x04000009 RID: 9
		private static CatchInfoBase<Task>.CatchResult _completed = new CatchInfoBase<Task>.CatchResult
		{
			Task = TaskHelpers.Completed()
		};
	}
}

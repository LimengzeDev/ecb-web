using System;

namespace System.Threading.Tasks
{
	// Token: 0x0200000F RID: 15
	internal class CatchInfo : CatchInfoBase<Task>
	{
		// Token: 0x06000064 RID: 100 RVA: 0x00004014 File Offset: 0x00002214
		public CatchInfo(Task task) : base(task)
		{
		}

		// Token: 0x06000065 RID: 101 RVA: 0x0000401D File Offset: 0x0000221D
		public CatchInfoBase<Task>.CatchResult Handled()
		{
			return CatchInfo._completed;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00004024 File Offset: 0x00002224
		public CatchInfoBase<Task>.CatchResult Task(Task task)
		{
			return new CatchInfoBase<Task>.CatchResult
			{
				Task = task
			};
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00004044 File Offset: 0x00002244
		public CatchInfoBase<Task>.CatchResult Throw(Exception ex)
		{
			return new CatchInfoBase<Task>.CatchResult
			{
				Task = TaskHelpers.FromError<object>(ex)
			};
		}

		// Token: 0x0400000E RID: 14
		private static CatchInfoBase<Task>.CatchResult _completed = new CatchInfoBase<Task>.CatchResult
		{
			Task = TaskHelpers.Completed()
		};
	}
}

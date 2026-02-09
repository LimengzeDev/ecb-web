using System;

namespace System.Threading.Tasks
{
	// Token: 0x0200000B RID: 11
	internal class CatchInfo : CatchInfoBase<Task>
	{
		// Token: 0x06000056 RID: 86 RVA: 0x00003C18 File Offset: 0x00001E18
		public CatchInfo(Task task) : base(task)
		{
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003C21 File Offset: 0x00001E21
		public CatchInfoBase<Task>.CatchResult Handled()
		{
			return CatchInfo._completed;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003C28 File Offset: 0x00001E28
		public CatchInfoBase<Task>.CatchResult Task(Task task)
		{
			return new CatchInfoBase<Task>.CatchResult
			{
				Task = task
			};
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003C48 File Offset: 0x00001E48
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

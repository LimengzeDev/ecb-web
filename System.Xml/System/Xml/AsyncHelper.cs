using System;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x02000061 RID: 97
	internal static class AsyncHelper
	{
		// Token: 0x06000367 RID: 871 RVA: 0x0000D932 File Offset: 0x0000BB32
		public static bool IsSuccess(this Task task)
		{
			return task.IsCompleted && task.Exception == null;
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0000D947 File Offset: 0x0000BB47
		public static Task CallVoidFuncWhenFinish(this Task task, Action func)
		{
			if (task.IsSuccess())
			{
				func();
				return AsyncHelper.DoneTask;
			}
			return task._CallVoidFuncWhenFinish(func);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0000D964 File Offset: 0x0000BB64
		private static async Task _CallVoidFuncWhenFinish(this Task task, Action func)
		{
			await task.ConfigureAwait(false);
			func();
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0000D9B1 File Offset: 0x0000BBB1
		public static Task<bool> ReturnTaskBoolWhenFinish(this Task task, bool ret)
		{
			if (!task.IsSuccess())
			{
				return task._ReturnTaskBoolWhenFinish(ret);
			}
			if (ret)
			{
				return AsyncHelper.DoneTaskTrue;
			}
			return AsyncHelper.DoneTaskFalse;
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0000D9D4 File Offset: 0x0000BBD4
		public static async Task<bool> _ReturnTaskBoolWhenFinish(this Task task, bool ret)
		{
			await task.ConfigureAwait(false);
			return ret;
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0000DA21 File Offset: 0x0000BC21
		public static Task CallTaskFuncWhenFinish(this Task task, Func<Task> func)
		{
			if (task.IsSuccess())
			{
				return func();
			}
			return AsyncHelper._CallTaskFuncWhenFinish(task, func);
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0000DA3C File Offset: 0x0000BC3C
		private static async Task _CallTaskFuncWhenFinish(Task task, Func<Task> func)
		{
			await task.ConfigureAwait(false);
			await func().ConfigureAwait(false);
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0000DA89 File Offset: 0x0000BC89
		public static Task<bool> CallBoolTaskFuncWhenFinish(this Task task, Func<Task<bool>> func)
		{
			if (task.IsSuccess())
			{
				return func();
			}
			return task._CallBoolTaskFuncWhenFinish(func);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0000DAA4 File Offset: 0x0000BCA4
		private static async Task<bool> _CallBoolTaskFuncWhenFinish(this Task task, Func<Task<bool>> func)
		{
			await task.ConfigureAwait(false);
			return await func().ConfigureAwait(false);
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0000DAF1 File Offset: 0x0000BCF1
		public static Task<bool> ContinueBoolTaskFuncWhenFalse(this Task<bool> task, Func<Task<bool>> func)
		{
			if (!task.IsSuccess())
			{
				return AsyncHelper._ContinueBoolTaskFuncWhenFalse(task, func);
			}
			if (task.Result)
			{
				return AsyncHelper.DoneTaskTrue;
			}
			return func();
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0000DB18 File Offset: 0x0000BD18
		private static async Task<bool> _ContinueBoolTaskFuncWhenFalse(Task<bool> task, Func<Task<bool>> func)
		{
			bool flag = await task.ConfigureAwait(false);
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				result = await func().ConfigureAwait(false);
			}
			return result;
		}

		// Token: 0x0400018C RID: 396
		public static readonly Task DoneTask = Task.FromResult<bool>(true);

		// Token: 0x0400018D RID: 397
		public static readonly Task<bool> DoneTaskTrue = Task.FromResult<bool>(true);

		// Token: 0x0400018E RID: 398
		public static readonly Task<bool> DoneTaskFalse = Task.FromResult<bool>(false);

		// Token: 0x0400018F RID: 399
		public static readonly Task<int> DoneTaskZero = Task.FromResult<int>(0);
	}
}

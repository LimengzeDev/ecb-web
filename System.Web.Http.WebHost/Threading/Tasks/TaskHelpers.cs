using System;
using System.Collections.Generic;

namespace System.Threading.Tasks
{
	// Token: 0x02000005 RID: 5
	internal static class TaskHelpers
	{
		// Token: 0x0600001A RID: 26 RVA: 0x0000267D File Offset: 0x0000087D
		internal static Task Canceled()
		{
			return TaskHelpers.CancelCache<TaskHelpers.AsyncVoid>.Canceled;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002684 File Offset: 0x00000884
		internal static Task<TResult> Canceled<TResult>()
		{
			return TaskHelpers.CancelCache<TResult>.Canceled;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000268B File Offset: 0x0000088B
		internal static Task Completed()
		{
			return TaskHelpers._defaultCompleted;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002692 File Offset: 0x00000892
		internal static Task FromError(Exception exception)
		{
			return TaskHelpers.FromError<TaskHelpers.AsyncVoid>(exception);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x0000269C File Offset: 0x0000089C
		internal static Task<TResult> FromError<TResult>(Exception exception)
		{
			TaskCompletionSource<TResult> taskCompletionSource = new TaskCompletionSource<TResult>();
			taskCompletionSource.SetException(exception);
			return taskCompletionSource.Task;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000026BC File Offset: 0x000008BC
		internal static Task FromErrors(IEnumerable<Exception> exceptions)
		{
			return TaskHelpers.FromErrors<TaskHelpers.AsyncVoid>(exceptions);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000026C4 File Offset: 0x000008C4
		internal static Task<TResult> FromErrors<TResult>(IEnumerable<Exception> exceptions)
		{
			TaskCompletionSource<TResult> taskCompletionSource = new TaskCompletionSource<TResult>();
			taskCompletionSource.SetException(exceptions);
			return taskCompletionSource.Task;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000026E4 File Offset: 0x000008E4
		internal static Task<TResult> FromResult<TResult>(TResult result)
		{
			TaskCompletionSource<TResult> taskCompletionSource = new TaskCompletionSource<TResult>();
			taskCompletionSource.SetResult(result);
			return taskCompletionSource.Task;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002704 File Offset: 0x00000904
		internal static Task<object> NullResult()
		{
			return TaskHelpers._completedTaskReturningNull;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x0000270C File Offset: 0x0000090C
		internal static Task Iterate(IEnumerable<Task> asyncIterator, CancellationToken cancellationToken = default(CancellationToken), bool disposeEnumerator = true)
		{
			Task result;
			try
			{
				IEnumerator<Task> enumerator = asyncIterator.GetEnumerator();
				Task task = TaskHelpers.IterateImpl(enumerator, cancellationToken);
				Task task2;
				if (!disposeEnumerator || enumerator == null)
				{
					task2 = task;
				}
				else
				{
					bool runSynchronously = true;
					task2 = task.Finally(new Action(enumerator.Dispose), runSynchronously);
				}
				result = task2;
			}
			catch (Exception exception)
			{
				result = TaskHelpers.FromError(exception);
			}
			return result;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000276C File Offset: 0x0000096C
		internal static Task IterateImpl(IEnumerator<Task> enumerator, CancellationToken cancellationToken)
		{
			Task result;
			try
			{
				while (!cancellationToken.IsCancellationRequested)
				{
					if (!enumerator.MoveNext())
					{
						return TaskHelpers.Completed();
					}
					Task task = enumerator.Current;
					if (task.Status != TaskStatus.RanToCompletion)
					{
						if (task.IsCanceled || task.IsFaulted)
						{
							return task;
						}
						return TaskHelpers.IterateImplIncompleteTask(enumerator, task, cancellationToken);
					}
				}
				result = TaskHelpers.Canceled();
			}
			catch (Exception exception)
			{
				result = TaskHelpers.FromError(exception);
			}
			return result;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002800 File Offset: 0x00000A00
		internal static Task IterateImplIncompleteTask(IEnumerator<Task> enumerator, Task currentTask, CancellationToken cancellationToken)
		{
			return currentTask.Then(() => TaskHelpers.IterateImpl(enumerator, cancellationToken), default(CancellationToken), false);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002840 File Offset: 0x00000A40
		public static Task RunSynchronously(Action action, CancellationToken token = default(CancellationToken))
		{
			if (token.IsCancellationRequested)
			{
				return TaskHelpers.Canceled();
			}
			Task result;
			try
			{
				action();
				result = TaskHelpers.Completed();
			}
			catch (Exception exception)
			{
				result = TaskHelpers.FromError(exception);
			}
			return result;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002888 File Offset: 0x00000A88
		internal static Task<TResult> RunSynchronously<TResult>(Func<TResult> func, CancellationToken cancellationToken = default(CancellationToken))
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return TaskHelpers.Canceled<TResult>();
			}
			Task<TResult> result;
			try
			{
				result = TaskHelpers.FromResult<TResult>(func());
			}
			catch (Exception exception)
			{
				result = TaskHelpers.FromError<TResult>(exception);
			}
			return result;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000028D0 File Offset: 0x00000AD0
		internal static Task<TResult> RunSynchronously<TResult>(Func<Task<TResult>> func, CancellationToken cancellationToken = default(CancellationToken))
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return TaskHelpers.Canceled<TResult>();
			}
			Task<TResult> result;
			try
			{
				result = func();
			}
			catch (Exception exception)
			{
				result = TaskHelpers.FromError<TResult>(exception);
			}
			return result;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002910 File Offset: 0x00000B10
		internal static bool SetIfTaskFailed<TResult>(this TaskCompletionSource<TResult> tcs, Task source)
		{
			switch (source.Status)
			{
			case TaskStatus.Canceled:
			case TaskStatus.Faulted:
				return tcs.TrySetFromTask(source);
			default:
				return false;
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002940 File Offset: 0x00000B40
		internal static bool TrySetFromTask<TResult>(this TaskCompletionSource<TResult> tcs, Task source)
		{
			if (source.Status == TaskStatus.Canceled)
			{
				return tcs.TrySetCanceled();
			}
			if (source.Status == TaskStatus.Faulted)
			{
				return tcs.TrySetException(source.Exception.InnerExceptions);
			}
			if (source.Status == TaskStatus.RanToCompletion)
			{
				Task<TResult> task = source as Task<TResult>;
				return tcs.TrySetResult((task == null) ? default(TResult) : task.Result);
			}
			return false;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000029A4 File Offset: 0x00000BA4
		internal static bool TrySetFromTask<TResult>(this TaskCompletionSource<Task<TResult>> tcs, Task source)
		{
			if (source.Status == TaskStatus.Canceled)
			{
				return tcs.TrySetCanceled();
			}
			if (source.Status == TaskStatus.Faulted)
			{
				return tcs.TrySetException(source.Exception.InnerExceptions);
			}
			if (source.Status != TaskStatus.RanToCompletion)
			{
				return false;
			}
			Task<Task<TResult>> task = source as Task<Task<TResult>>;
			if (task != null)
			{
				return tcs.TrySetResult(task.Result);
			}
			Task<TResult> task2 = source as Task<TResult>;
			if (task2 != null)
			{
				return tcs.TrySetResult(task2);
			}
			return tcs.TrySetResult(TaskHelpers.FromResult<TResult>(default(TResult)));
		}

		// Token: 0x04000001 RID: 1
		private static readonly Task _defaultCompleted = TaskHelpers.FromResult<TaskHelpers.AsyncVoid>(default(TaskHelpers.AsyncVoid));

		// Token: 0x04000002 RID: 2
		private static readonly Task<object> _completedTaskReturningNull = TaskHelpers.FromResult<object>(null);

		// Token: 0x02000006 RID: 6
		private struct AsyncVoid
		{
		}

		// Token: 0x02000007 RID: 7
		private static class CancelCache<TResult>
		{
			// Token: 0x0600002D RID: 45 RVA: 0x00002A50 File Offset: 0x00000C50
			private static Task<TResult> GetCancelledTask()
			{
				TaskCompletionSource<TResult> taskCompletionSource = new TaskCompletionSource<TResult>();
				taskCompletionSource.SetCanceled();
				return taskCompletionSource.Task;
			}

			// Token: 0x04000003 RID: 3
			public static readonly Task<TResult> Canceled = TaskHelpers.CancelCache<TResult>.GetCancelledTask();
		}
	}
}

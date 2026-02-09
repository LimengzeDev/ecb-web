using System;
using System.Collections.Generic;

namespace System.Threading.Tasks
{
	// Token: 0x02000008 RID: 8
	internal static class TaskHelpers
	{
		// Token: 0x06000027 RID: 39 RVA: 0x000029D0 File Offset: 0x00000BD0
		internal static Task Canceled()
		{
			return TaskHelpers.CancelCache<TaskHelpers.AsyncVoid>.Canceled;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000029D7 File Offset: 0x00000BD7
		internal static Task<TResult> Canceled<TResult>()
		{
			return TaskHelpers.CancelCache<TResult>.Canceled;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000029DE File Offset: 0x00000BDE
		internal static Task Completed()
		{
			return TaskHelpers._defaultCompleted;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000029E5 File Offset: 0x00000BE5
		internal static Task FromError(Exception exception)
		{
			return TaskHelpers.FromError<TaskHelpers.AsyncVoid>(exception);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000029F0 File Offset: 0x00000BF0
		internal static Task<TResult> FromError<TResult>(Exception exception)
		{
			TaskCompletionSource<TResult> taskCompletionSource = new TaskCompletionSource<TResult>();
			taskCompletionSource.SetException(exception);
			return taskCompletionSource.Task;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002A10 File Offset: 0x00000C10
		internal static Task FromErrors(IEnumerable<Exception> exceptions)
		{
			return TaskHelpers.FromErrors<TaskHelpers.AsyncVoid>(exceptions);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002A18 File Offset: 0x00000C18
		internal static Task<TResult> FromErrors<TResult>(IEnumerable<Exception> exceptions)
		{
			TaskCompletionSource<TResult> taskCompletionSource = new TaskCompletionSource<TResult>();
			taskCompletionSource.SetException(exceptions);
			return taskCompletionSource.Task;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002A38 File Offset: 0x00000C38
		internal static Task<TResult> FromResult<TResult>(TResult result)
		{
			TaskCompletionSource<TResult> taskCompletionSource = new TaskCompletionSource<TResult>();
			taskCompletionSource.SetResult(result);
			return taskCompletionSource.Task;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002A58 File Offset: 0x00000C58
		internal static Task<object> NullResult()
		{
			return TaskHelpers._completedTaskReturningNull;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002A60 File Offset: 0x00000C60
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

		// Token: 0x06000031 RID: 49 RVA: 0x00002AC0 File Offset: 0x00000CC0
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

		// Token: 0x06000032 RID: 50 RVA: 0x00002B54 File Offset: 0x00000D54
		internal static Task IterateImplIncompleteTask(IEnumerator<Task> enumerator, Task currentTask, CancellationToken cancellationToken)
		{
			return currentTask.Then(() => TaskHelpers.IterateImpl(enumerator, cancellationToken), default(CancellationToken), false);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002B94 File Offset: 0x00000D94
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

		// Token: 0x06000034 RID: 52 RVA: 0x00002BDC File Offset: 0x00000DDC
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

		// Token: 0x06000035 RID: 53 RVA: 0x00002C24 File Offset: 0x00000E24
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

		// Token: 0x06000036 RID: 54 RVA: 0x00002C64 File Offset: 0x00000E64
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

		// Token: 0x06000037 RID: 55 RVA: 0x00002C94 File Offset: 0x00000E94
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

		// Token: 0x06000038 RID: 56 RVA: 0x00002CF8 File Offset: 0x00000EF8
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

		// Token: 0x04000006 RID: 6
		private static readonly Task _defaultCompleted = TaskHelpers.FromResult<TaskHelpers.AsyncVoid>(default(TaskHelpers.AsyncVoid));

		// Token: 0x04000007 RID: 7
		private static readonly Task<object> _completedTaskReturningNull = TaskHelpers.FromResult<object>(null);

		// Token: 0x02000009 RID: 9
		private struct AsyncVoid
		{
		}

		// Token: 0x0200000A RID: 10
		private static class CancelCache<TResult>
		{
			// Token: 0x0600003A RID: 58 RVA: 0x00002DA4 File Offset: 0x00000FA4
			private static Task<TResult> GetCancelledTask()
			{
				TaskCompletionSource<TResult> taskCompletionSource = new TaskCompletionSource<TResult>();
				taskCompletionSource.SetCanceled();
				return taskCompletionSource.Task;
			}

			// Token: 0x04000008 RID: 8
			public static readonly Task<TResult> Canceled = TaskHelpers.CancelCache<TResult>.GetCancelledTask();
		}
	}
}

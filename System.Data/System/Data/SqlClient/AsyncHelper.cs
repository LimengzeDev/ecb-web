using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.SqlClient
{
	// Token: 0x02000200 RID: 512
	internal static class AsyncHelper
	{
		// Token: 0x06001FB0 RID: 8112 RVA: 0x000DBDC8 File Offset: 0x000DB1C8
		internal static Task CreateContinuationTask(Task task, Action onSuccess, SqlInternalConnectionTds connectionToDoom = null, Action<Exception> onFailure = null)
		{
			AsyncHelper.<>c__DisplayClass0_0 CS$<>8__locals1 = new AsyncHelper.<>c__DisplayClass0_0();
			CS$<>8__locals1.onSuccess = onSuccess;
			if (task == null)
			{
				CS$<>8__locals1.onSuccess();
				return null;
			}
			TaskCompletionSource<object> completion = new TaskCompletionSource<object>();
			AsyncHelper.ContinueTask(task, completion, delegate
			{
				CS$<>8__locals1.onSuccess();
				completion.SetResult(null);
			}, connectionToDoom, onFailure, null, null, null);
			return completion.Task;
		}

		// Token: 0x06001FB1 RID: 8113 RVA: 0x000DBE34 File Offset: 0x000DB234
		internal static Task CreateContinuationTask<T1, T2>(Task task, Action<T1, T2> onSuccess, T1 arg1, T2 arg2, SqlInternalConnectionTds connectionToDoom = null, Action<Exception> onFailure = null)
		{
			return AsyncHelper.CreateContinuationTask(task, delegate()
			{
				onSuccess(arg1, arg2);
			}, connectionToDoom, onFailure);
		}

		// Token: 0x06001FB2 RID: 8114 RVA: 0x000DBE74 File Offset: 0x000DB274
		internal static void ContinueTask(Task task, TaskCompletionSource<object> completion, Action onSuccess, SqlInternalConnectionTds connectionToDoom = null, Action<Exception> onFailure = null, Action onCancellation = null, Func<Exception, Exception> exceptionConverter = null, SqlConnection connectionToAbort = null)
		{
			task.ContinueWith(delegate(Task tsk)
			{
				if (tsk.Exception != null)
				{
					Exception ex = tsk.Exception.InnerException;
					if (exceptionConverter != null)
					{
						ex = exceptionConverter(ex);
					}
					try
					{
						if (onFailure != null)
						{
							onFailure(ex);
						}
						return;
					}
					finally
					{
						completion.TrySetException(ex);
					}
				}
				if (tsk.IsCanceled)
				{
					try
					{
						if (onCancellation != null)
						{
							onCancellation();
						}
						return;
					}
					finally
					{
						completion.TrySetCanceled();
					}
				}
				if (connectionToDoom != null || connectionToAbort != null)
				{
					RuntimeHelpers.PrepareConstrainedRegions();
					try
					{
						onSuccess();
						return;
					}
					catch (OutOfMemoryException ex2)
					{
						if (connectionToDoom != null)
						{
							connectionToDoom.DoomThisConnection();
						}
						else
						{
							connectionToAbort.Abort(ex2);
						}
						completion.SetException(ex2);
						throw;
					}
					catch (StackOverflowException ex3)
					{
						if (connectionToDoom != null)
						{
							connectionToDoom.DoomThisConnection();
						}
						else
						{
							connectionToAbort.Abort(ex3);
						}
						completion.SetException(ex3);
						throw;
					}
					catch (ThreadAbortException ex4)
					{
						if (connectionToDoom != null)
						{
							connectionToDoom.DoomThisConnection();
						}
						else
						{
							connectionToAbort.Abort(ex4);
						}
						completion.SetException(ex4);
						throw;
					}
					catch (Exception exception)
					{
						completion.SetException(exception);
						return;
					}
				}
				try
				{
					onSuccess();
				}
				catch (Exception exception2)
				{
					completion.SetException(exception2);
				}
			}, TaskScheduler.Default);
		}

		// Token: 0x06001FB3 RID: 8115 RVA: 0x000DBED4 File Offset: 0x000DB2D4
		internal static void WaitForCompletion(Task task, int timeout, Action onTimeout = null, bool rethrowExceptions = true)
		{
			try
			{
				task.Wait((timeout > 0) ? (1000 * timeout) : -1);
			}
			catch (AggregateException ex)
			{
				if (rethrowExceptions)
				{
					ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
				}
			}
			if (!task.IsCompleted && onTimeout != null)
			{
				onTimeout();
			}
		}

		// Token: 0x06001FB4 RID: 8116 RVA: 0x000DBF3C File Offset: 0x000DB33C
		internal static void SetTimeoutException(TaskCompletionSource<object> completion, int timeout, Func<Exception> exc, CancellationToken ctoken)
		{
			if (timeout > 0)
			{
				Task.Delay(timeout * 1000, ctoken).ContinueWith(delegate(Task tsk)
				{
					if (!tsk.IsCanceled && !completion.Task.IsCompleted)
					{
						completion.TrySetException(exc());
					}
				});
			}
		}
	}
}

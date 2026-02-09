using System;
using System.Linq.Expressions;
using System.Reflection;

namespace System.Threading.Tasks
{
	// Token: 0x0200000B RID: 11
	internal static class TaskHelpersExtensions
	{
		// Token: 0x0600003C RID: 60 RVA: 0x00002E1C File Offset: 0x0000101C
		internal static Task Catch(this Task task, Func<CatchInfo, CatchInfoBase<Task>.CatchResult> continuation, CancellationToken cancellationToken = default(CancellationToken))
		{
			if (task.Status == TaskStatus.RanToCompletion)
			{
				return task;
			}
			return task.CatchImpl(() => continuation(new CatchInfo(task)).Task.ToTask(default(CancellationToken), default(TaskHelpersExtensions.AsyncVoid)), cancellationToken);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002EA0 File Offset: 0x000010A0
		internal static Task<TResult> Catch<TResult>(this Task<TResult> task, Func<CatchInfo<TResult>, CatchInfoBase<Task<TResult>>.CatchResult> continuation, CancellationToken cancellationToken = default(CancellationToken))
		{
			if (task.Status == TaskStatus.RanToCompletion)
			{
				return task;
			}
			return task.CatchImpl(() => continuation(new CatchInfo<TResult>(task)).Task, cancellationToken);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002EF0 File Offset: 0x000010F0
		private static Task<TResult> CatchImpl<TResult>(this Task task, Func<Task<TResult>> continuation, CancellationToken cancellationToken)
		{
			if (task.IsCompleted)
			{
				if (task.IsFaulted)
				{
					try
					{
						Task<TResult> task2 = continuation();
						if (task2 == null)
						{
							throw new InvalidOperationException("You must set the Task property of the CatchInfo returned from the TaskHelpersExtensions.Catch continuation.");
						}
						return task2;
					}
					catch (Exception exception)
					{
						return TaskHelpers.FromError<TResult>(exception);
					}
				}
				if (task.IsCanceled || cancellationToken.IsCancellationRequested)
				{
					return TaskHelpers.Canceled<TResult>();
				}
				if (task.Status == TaskStatus.RanToCompletion)
				{
					TaskCompletionSource<TResult> taskCompletionSource = new TaskCompletionSource<TResult>();
					taskCompletionSource.TrySetFromTask(task);
					return taskCompletionSource.Task;
				}
			}
			return TaskHelpersExtensions.CatchImplContinuation<TResult>(task, continuation);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003070 File Offset: 0x00001270
		private static Task<TResult> CatchImplContinuation<TResult>(Task task, Func<Task<TResult>> continuation)
		{
			SynchronizationContext syncContext = SynchronizationContext.Current;
			TaskCompletionSource<Task<TResult>> tcs = new TaskCompletionSource<Task<TResult>>();
			task.ContinueWith<bool>((Task innerTask) => tcs.TrySetFromTask(innerTask), TaskContinuationOptions.NotOnFaulted | TaskContinuationOptions.ExecuteSynchronously);
			task.ContinueWith(delegate(Task innerTask)
			{
				SynchronizationContext syncContext;
				if (syncContext != null)
				{
					syncContext = syncContext;
					object state2 = null;
					syncContext.Post(delegate(object state)
					{
						try
						{
							Task<TResult> task3 = continuation();
							if (task3 == null)
							{
								throw new InvalidOperationException("You cannot return null from the TaskHelpersExtensions.Catch continuation. You must return a valid task or throw an exception.");
							}
							tcs.TrySetResult(task3);
						}
						catch (Exception exception2)
						{
							tcs.TrySetException(exception2);
						}
					}, state2);
					return;
				}
				try
				{
					Task<TResult> task2 = continuation();
					if (task2 == null)
					{
						throw new InvalidOperationException("You cannot return null from the TaskHelpersExtensions.Catch continuation. You must return a valid task or throw an exception.");
					}
					tcs.TrySetResult(task2);
				}
				catch (Exception exception)
				{
					tcs.TrySetException(exception);
				}
			}, TaskContinuationOptions.OnlyOnFaulted);
			return tcs.Task.FastUnwrap<TResult>();
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000030F0 File Offset: 0x000012F0
		internal static Task CopyResultToCompletionSource<TResult>(this Task task, TaskCompletionSource<TResult> tcs, TResult completionResult)
		{
			return task.CopyResultToCompletionSourceImpl(tcs, (Task innerTask) => completionResult);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003125 File Offset: 0x00001325
		internal static Task CopyResultToCompletionSource<TResult>(this Task<TResult> task, TaskCompletionSource<TResult> tcs)
		{
			return task.CopyResultToCompletionSourceImpl(tcs, (Task<TResult> innerTask) => innerTask.Result);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x0000313C File Offset: 0x0000133C
		private static Task CopyResultToCompletionSourceImpl<TTask, TResult>(this TTask task, TaskCompletionSource<TResult> tcs, Func<TTask, TResult> resultThunk) where TTask : Task
		{
			if (task.IsCompleted)
			{
				switch (task.Status)
				{
				case TaskStatus.RanToCompletion:
					tcs.TrySetResult(resultThunk(task));
					break;
				case TaskStatus.Canceled:
				case TaskStatus.Faulted:
					tcs.TrySetFromTask(task);
					break;
				}
				return TaskHelpers.Completed();
			}
			return TaskHelpersExtensions.CopyResultToCompletionSourceImplContinuation<TTask, TResult>(task, tcs, resultThunk);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003204 File Offset: 0x00001404
		private static Task CopyResultToCompletionSourceImplContinuation<TTask, TResult>(TTask task, TaskCompletionSource<TResult> tcs, Func<TTask, TResult> resultThunk) where TTask : Task
		{
			return task.ContinueWith(delegate(Task innerTask)
			{
				switch (innerTask.Status)
				{
				case TaskStatus.RanToCompletion:
					tcs.TrySetResult(resultThunk(task));
					return;
				case TaskStatus.Canceled:
				case TaskStatus.Faulted:
					tcs.TrySetFromTask(innerTask);
					return;
				default:
					return;
				}
			}, TaskContinuationOptions.ExecuteSynchronously);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000032A4 File Offset: 0x000014A4
		internal static Task<object> CastToObject(this Task task)
		{
			if (task.IsCompleted)
			{
				if (task.IsFaulted)
				{
					return TaskHelpers.FromErrors<object>(task.Exception.InnerExceptions);
				}
				if (task.IsCanceled)
				{
					return TaskHelpers.Canceled<object>();
				}
				if (task.Status == TaskStatus.RanToCompletion)
				{
					return TaskHelpers.FromResult<object>(null);
				}
			}
			TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
			task.ContinueWith(delegate(Task innerTask)
			{
				if (innerTask.IsFaulted)
				{
					tcs.SetException(innerTask.Exception.InnerExceptions);
					return;
				}
				if (innerTask.IsCanceled)
				{
					tcs.SetCanceled();
					return;
				}
				tcs.SetResult(null);
			}, TaskContinuationOptions.ExecuteSynchronously);
			return tcs.Task;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003384 File Offset: 0x00001584
		internal static Task<object> CastToObject<T>(this Task<T> task)
		{
			if (task.IsCompleted)
			{
				if (task.IsFaulted)
				{
					return TaskHelpers.FromErrors<object>(task.Exception.InnerExceptions);
				}
				if (task.IsCanceled)
				{
					return TaskHelpers.Canceled<object>();
				}
				if (task.Status == TaskStatus.RanToCompletion)
				{
					return TaskHelpers.FromResult<object>(task.Result);
				}
			}
			TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
			task.ContinueWith(delegate(Task<T> innerTask)
			{
				if (innerTask.IsFaulted)
				{
					tcs.SetException(innerTask.Exception.InnerExceptions);
					return;
				}
				if (innerTask.IsCanceled)
				{
					tcs.SetCanceled();
					return;
				}
				tcs.SetResult(innerTask.Result);
			}, TaskContinuationOptions.ExecuteSynchronously);
			return tcs.Task;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003490 File Offset: 0x00001690
		internal static Task<TOuterResult> CastFromObject<TOuterResult>(this Task<object> task)
		{
			if (task.IsCompleted)
			{
				if (task.IsFaulted)
				{
					return TaskHelpers.FromErrors<TOuterResult>(task.Exception.InnerExceptions);
				}
				if (task.IsCanceled)
				{
					return TaskHelpers.Canceled<TOuterResult>();
				}
				if (task.Status == TaskStatus.RanToCompletion)
				{
					try
					{
						return TaskHelpers.FromResult<TOuterResult>((TOuterResult)((object)task.Result));
					}
					catch (Exception exception)
					{
						return TaskHelpers.FromError<TOuterResult>(exception);
					}
				}
			}
			TaskCompletionSource<TOuterResult> tcs = new TaskCompletionSource<TOuterResult>();
			task.ContinueWith(delegate(Task<object> innerTask)
			{
				if (innerTask.IsFaulted)
				{
					tcs.SetException(innerTask.Exception.InnerExceptions);
					return;
				}
				if (innerTask.IsCanceled)
				{
					tcs.SetCanceled();
					return;
				}
				try
				{
					tcs.SetResult((TOuterResult)((object)innerTask.Result));
				}
				catch (Exception exception2)
				{
					tcs.SetException(exception2);
				}
			}, TaskContinuationOptions.ExecuteSynchronously);
			return tcs.Task;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003538 File Offset: 0x00001738
		internal static Task FastUnwrap(this Task<Task> task)
		{
			Task task2 = (task.Status == TaskStatus.RanToCompletion) ? task.Result : null;
			return task2 ?? task.Unwrap();
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003564 File Offset: 0x00001764
		internal static Task<TResult> FastUnwrap<TResult>(this Task<Task<TResult>> task)
		{
			Task<TResult> task2 = (task.Status == TaskStatus.RanToCompletion) ? task.Result : null;
			return task2 ?? task.Unwrap<TResult>();
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003590 File Offset: 0x00001790
		internal static Task Finally(this Task task, Action continuation, bool runSynchronously = false)
		{
			if (task.IsCompleted)
			{
				try
				{
					continuation();
					return task;
				}
				catch (Exception exception)
				{
					task.MarkExceptionsObserved();
					return TaskHelpers.FromError(exception);
				}
			}
			return TaskHelpersExtensions.FinallyImplContinuation<TaskHelpersExtensions.AsyncVoid>(task, continuation, runSynchronously);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000035DC File Offset: 0x000017DC
		internal static Task<TResult> Finally<TResult>(this Task<TResult> task, Action continuation, bool runSynchronously = false)
		{
			if (task.IsCompleted)
			{
				try
				{
					continuation();
					return task;
				}
				catch (Exception exception)
				{
					task.MarkExceptionsObserved();
					return TaskHelpers.FromError<TResult>(exception);
				}
			}
			return TaskHelpersExtensions.FinallyImplContinuation<TResult>(task, continuation, runSynchronously);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003738 File Offset: 0x00001938
		private static Task<TResult> FinallyImplContinuation<TResult>(Task task, Action continuation, bool runSynchronously = false)
		{
			SynchronizationContext syncContext = SynchronizationContext.Current;
			TaskCompletionSource<TResult> tcs = new TaskCompletionSource<TResult>();
			task.ContinueWith(delegate(Task innerTask)
			{
				try
				{
					SynchronizationContext syncContext;
					if (syncContext != null)
					{
						syncContext = syncContext;
						object state2 = null;
						syncContext.Post(delegate(object state)
						{
							try
							{
								continuation();
								tcs.TrySetFromTask(innerTask);
							}
							catch (Exception exception2)
							{
								innerTask.MarkExceptionsObserved();
								tcs.SetException(exception2);
							}
						}, state2);
					}
					else
					{
						continuation();
						tcs.TrySetFromTask(innerTask);
					}
				}
				catch (Exception exception)
				{
					innerTask.MarkExceptionsObserved();
					tcs.TrySetException(exception);
				}
			}, runSynchronously ? TaskContinuationOptions.ExecuteSynchronously : TaskContinuationOptions.None);
			return tcs.Task;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000037E0 File Offset: 0x000019E0
		private static Action<Task> GetRethrowWithNoStackLossDelegate()
		{
			MethodInfo method = typeof(Task).GetMethod("GetAwaiter", Type.EmptyTypes);
			if (method != null)
			{
				ParameterExpression parameterExpression = Expression.Parameter(typeof(Task));
				MethodCallExpression instance = Expression.Call(parameterExpression, method);
				MethodCallExpression body = Expression.Call(instance, "GetResult", Type.EmptyTypes, new Expression[0]);
				Expression<Action<Task>> expression = Expression.Lambda<Action<Task>>(body, new ParameterExpression[]
				{
					parameterExpression
				});
				return expression.Compile();
			}
			Func<Exception, Exception> prepForRemoting = null;
			try
			{
				if (AppDomain.CurrentDomain.IsFullyTrusted)
				{
					ParameterExpression parameterExpression2 = Expression.Parameter(typeof(Exception));
					MethodCallExpression body2 = Expression.Call(parameterExpression2, "PrepForRemoting", Type.EmptyTypes, new Expression[0]);
					Expression<Func<Exception, Exception>> expression2 = Expression.Lambda<Func<Exception, Exception>>(body2, new ParameterExpression[]
					{
						parameterExpression2
					});
					Func<Exception, Exception> func = expression2.Compile();
					func(new Exception());
					prepForRemoting = func;
				}
			}
			catch
			{
			}
			return delegate(Task task)
			{
				try
				{
					task.Wait();
				}
				catch (AggregateException ex)
				{
					Exception ex2 = ex.GetBaseException();
					if (prepForRemoting != null)
					{
						ex2 = prepForRemoting(ex2);
					}
					throw ex2;
				}
			};
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003900 File Offset: 0x00001B00
		private static void MarkExceptionsObserved(this Task task)
		{
			AggregateException exception = task.Exception;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003920 File Offset: 0x00001B20
		internal static Task Then(this Task task, Action continuation, CancellationToken cancellationToken = default(CancellationToken), bool runSynchronously = false)
		{
			return task.ThenImpl((Task t) => TaskHelpersExtensions.ToAsyncVoidTask(continuation), cancellationToken, runSynchronously);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003968 File Offset: 0x00001B68
		internal static Task<TOuterResult> Then<TOuterResult>(this Task task, Func<TOuterResult> continuation, CancellationToken cancellationToken = default(CancellationToken), bool runSynchronously = false)
		{
			return task.ThenImpl((Task t) => TaskHelpers.FromResult<TOuterResult>(continuation()), cancellationToken, runSynchronously);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000039FC File Offset: 0x00001BFC
		internal static Task Then(this Task task, Func<Task> continuation, CancellationToken cancellationToken = default(CancellationToken), bool runSynchronously = false)
		{
			return task.Then(() => continuation().Then(() => default(TaskHelpersExtensions.AsyncVoid), default(CancellationToken), false), cancellationToken, runSynchronously);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003A40 File Offset: 0x00001C40
		internal static Task<TOuterResult> Then<TOuterResult>(this Task task, Func<Task<TOuterResult>> continuation, CancellationToken cancellationToken = default(CancellationToken), bool runSynchronously = false)
		{
			return task.ThenImpl((Task t) => continuation(), cancellationToken, runSynchronously);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003AD0 File Offset: 0x00001CD0
		internal static Task Then<TInnerResult>(this Task<TInnerResult> task, Action<TInnerResult> continuation, CancellationToken cancellationToken = default(CancellationToken), bool runSynchronously = false)
		{
			return task.ThenImpl((Task<TInnerResult> t) => TaskHelpersExtensions.ToAsyncVoidTask(delegate
			{
				continuation(t.Result);
			}), cancellationToken, runSynchronously);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003B20 File Offset: 0x00001D20
		internal static Task<TOuterResult> Then<TInnerResult, TOuterResult>(this Task<TInnerResult> task, Func<TInnerResult, TOuterResult> continuation, CancellationToken cancellationToken = default(CancellationToken), bool runSynchronously = false)
		{
			return task.ThenImpl((Task<TInnerResult> t) => TaskHelpers.FromResult<TOuterResult>(continuation(t.Result)), cancellationToken, runSynchronously);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003B90 File Offset: 0x00001D90
		internal static Task Then<TInnerResult>(this Task<TInnerResult> task, Func<TInnerResult, Task> continuation, CancellationToken token = default(CancellationToken), bool runSynchronously = false)
		{
			return task.ThenImpl((Task<TInnerResult> t) => continuation(t.Result).ToTask(default(CancellationToken), default(TaskHelpersExtensions.AsyncVoid)), token, runSynchronously);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003BDC File Offset: 0x00001DDC
		internal static Task<TOuterResult> Then<TInnerResult, TOuterResult>(this Task<TInnerResult> task, Func<TInnerResult, Task<TOuterResult>> continuation, CancellationToken cancellationToken = default(CancellationToken), bool runSynchronously = false)
		{
			return task.ThenImpl((Task<TInnerResult> t) => continuation(t.Result), cancellationToken, runSynchronously);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003C0C File Offset: 0x00001E0C
		private static Task<TOuterResult> ThenImpl<TTask, TOuterResult>(this TTask task, Func<TTask, Task<TOuterResult>> continuation, CancellationToken cancellationToken, bool runSynchronously) where TTask : Task
		{
			if (task.IsCompleted)
			{
				if (task.IsFaulted)
				{
					return TaskHelpers.FromErrors<TOuterResult>(task.Exception.InnerExceptions);
				}
				if (task.IsCanceled || cancellationToken.IsCancellationRequested)
				{
					return TaskHelpers.Canceled<TOuterResult>();
				}
				if (task.Status == TaskStatus.RanToCompletion)
				{
					try
					{
						return continuation(task);
					}
					catch (Exception exception)
					{
						return TaskHelpers.FromError<TOuterResult>(exception);
					}
				}
			}
			return TaskHelpersExtensions.ThenImplContinuation<TOuterResult, TTask>(task, continuation, cancellationToken, runSynchronously);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003D98 File Offset: 0x00001F98
		private static Task<TOuterResult> ThenImplContinuation<TOuterResult, TTask>(TTask task, Func<TTask, Task<TOuterResult>> continuation, CancellationToken cancellationToken, bool runSynchronously = false) where TTask : Task
		{
			SynchronizationContext syncContext = SynchronizationContext.Current;
			TaskCompletionSource<Task<TOuterResult>> tcs = new TaskCompletionSource<Task<TOuterResult>>();
			task.ContinueWith(delegate(Task innerTask)
			{
				if (innerTask.IsFaulted)
				{
					tcs.TrySetException(innerTask.Exception.InnerExceptions);
					return;
				}
				if (innerTask.IsCanceled || cancellationToken.IsCancellationRequested)
				{
					tcs.TrySetCanceled();
					return;
				}
				SynchronizationContext syncContext;
				if (syncContext != null)
				{
					syncContext = syncContext;
					object state2 = null;
					syncContext.Post(delegate(object state)
					{
						try
						{
							tcs.TrySetResult(continuation(task));
						}
						catch (Exception exception)
						{
							tcs.TrySetException(exception);
						}
					}, state2);
					return;
				}
				tcs.TrySetResult(continuation(task));
			}, runSynchronously ? TaskContinuationOptions.ExecuteSynchronously : TaskContinuationOptions.None);
			return tcs.Task.FastUnwrap<TOuterResult>();
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003E0F File Offset: 0x0000200F
		internal static void ThrowIfFaulted(this Task task)
		{
			TaskHelpersExtensions._rethrowWithNoStackLossDelegate(task);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003E38 File Offset: 0x00002038
		private static Task<TaskHelpersExtensions.AsyncVoid> ToAsyncVoidTask(Action action)
		{
			return TaskHelpers.RunSynchronously<TaskHelpersExtensions.AsyncVoid>(delegate()
			{
				action();
				return TaskHelpersExtensions._defaultCompleted;
			}, default(CancellationToken));
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003E6C File Offset: 0x0000206C
		internal static Task<TResult> ToTask<TResult>(this Task task, CancellationToken cancellationToken = default(CancellationToken), TResult result = default(TResult))
		{
			if (task == null)
			{
				return null;
			}
			if (task.IsCompleted)
			{
				if (task.IsFaulted)
				{
					return TaskHelpers.FromErrors<TResult>(task.Exception.InnerExceptions);
				}
				if (task.IsCanceled || cancellationToken.IsCancellationRequested)
				{
					return TaskHelpers.Canceled<TResult>();
				}
				if (task.Status == TaskStatus.RanToCompletion)
				{
					return TaskHelpers.FromResult<TResult>(result);
				}
			}
			return TaskHelpersExtensions.ToTaskContinuation<TResult>(task, result);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003F08 File Offset: 0x00002108
		private static Task<TResult> ToTaskContinuation<TResult>(Task task, TResult result)
		{
			TaskCompletionSource<TResult> tcs = new TaskCompletionSource<TResult>();
			task.ContinueWith(delegate(Task innerTask)
			{
				if (task.Status == TaskStatus.RanToCompletion)
				{
					tcs.TrySetResult(result);
					return;
				}
				tcs.TrySetFromTask(innerTask);
			}, TaskContinuationOptions.ExecuteSynchronously);
			return tcs.Task;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003F5C File Offset: 0x0000215C
		internal static bool TryGetResult<TResult>(this Task<TResult> task, out TResult result)
		{
			if (task.Status == TaskStatus.RanToCompletion)
			{
				result = task.Result;
				return true;
			}
			result = default(TResult);
			return false;
		}

		// Token: 0x04000009 RID: 9
		private static Task<TaskHelpersExtensions.AsyncVoid> _defaultCompleted = TaskHelpers.FromResult<TaskHelpersExtensions.AsyncVoid>(default(TaskHelpersExtensions.AsyncVoid));

		// Token: 0x0400000A RID: 10
		private static readonly Action<Task> _rethrowWithNoStackLossDelegate = TaskHelpersExtensions.GetRethrowWithNoStackLossDelegate();

		// Token: 0x0200000C RID: 12
		private struct AsyncVoid
		{
		}
	}
}

using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http
{
	// Token: 0x02000046 RID: 70
	internal static class HttpUtilities
	{
		// Token: 0x060003ED RID: 1005 RVA: 0x0000F960 File Offset: 0x0000DB60
		internal static bool IsHttpUri(Uri uri)
		{
			string scheme = uri.Scheme;
			return string.Compare("http", scheme, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare("https", scheme, StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0000F993 File Offset: 0x0000DB93
		internal static bool HandleFaultsAndCancelation<T>(Task task, TaskCompletionSource<T> tcs)
		{
			if (task.IsFaulted)
			{
				tcs.TrySetException(task.Exception.GetBaseException());
				return true;
			}
			if (task.IsCanceled)
			{
				tcs.TrySetCanceled();
				return true;
			}
			return false;
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0000F9C3 File Offset: 0x0000DBC3
		internal static Task ContinueWithStandard(this Task task, Action<Task> continuation)
		{
			return task.ContinueWith(continuation, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000F9DB File Offset: 0x0000DBDB
		internal static Task ContinueWithStandard<T>(this Task<T> task, Action<Task<T>> continuation)
		{
			return task.ContinueWith(continuation, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
		}

		// Token: 0x04000130 RID: 304
		internal static readonly Version DefaultVersion = HttpVersion.Version11;

		// Token: 0x04000131 RID: 305
		internal static readonly byte[] EmptyByteArray = new byte[0];
	}
}

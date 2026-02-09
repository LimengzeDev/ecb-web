using System;
using System.Threading.Tasks;

namespace System.Web.Util
{
	// Token: 0x020001CF RID: 463
	internal static class TaskExtensions
	{
		// Token: 0x06001774 RID: 6004 RVA: 0x000498AC File Offset: 0x00047AAC
		public static void ThrowIfFaulted(this Task task)
		{
			task.GetAwaiter().GetResult();
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x000498C7 File Offset: 0x00047AC7
		public static WithinCancellableCallbackTaskAwaitable WithinCancellableCallback(this Task task, HttpContext context)
		{
			return new WithinCancellableCallbackTaskAwaitable(context, task.GetAwaiter());
		}
	}
}

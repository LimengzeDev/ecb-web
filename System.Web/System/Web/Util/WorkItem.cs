using System;
using System.Security.Permissions;
using System.Threading;

namespace System.Web.Util
{
	// Token: 0x02000230 RID: 560
	public class WorkItem
	{
		// Token: 0x06001A8D RID: 6797 RVA: 0x000536CF File Offset: 0x000518CF
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public static void Post(WorkItemCallback callback)
		{
			if (Environment.OSVersion.Platform != PlatformID.Win32NT)
			{
				throw new PlatformNotSupportedException(SR.GetString("RequiresNT"));
			}
			WorkItem.PostInternal(callback);
		}

		// Token: 0x06001A8E RID: 6798 RVA: 0x000536F4 File Offset: 0x000518F4
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private static void CallCallbackWithAssert(WorkItemCallback callback)
		{
			callback();
		}

		// Token: 0x06001A8F RID: 6799 RVA: 0x000536FC File Offset: 0x000518FC
		private static void OnQueueUserWorkItemCompletion(object state)
		{
			WorkItemCallback workItemCallback = state as WorkItemCallback;
			if (workItemCallback != null)
			{
				WorkItem.CallCallbackWithAssert(workItemCallback);
			}
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x0005371C File Offset: 0x0005191C
		internal static void PostInternal(WorkItemCallback callback)
		{
			if (WorkItem._useQueueUserWorkItem)
			{
				ThreadPool.QueueUserWorkItem(WorkItem._onQueueUserWorkItemCompletion, callback);
				return;
			}
			WrappedWorkItemCallback wrappedWorkItemCallback = new WrappedWorkItemCallback(callback);
			wrappedWorkItemCallback.Post();
		}

		// Token: 0x04001842 RID: 6210
		private static bool _useQueueUserWorkItem = true;

		// Token: 0x04001843 RID: 6211
		private static WaitCallback _onQueueUserWorkItemCompletion = new WaitCallback(WorkItem.OnQueueUserWorkItemCompletion);
	}
}

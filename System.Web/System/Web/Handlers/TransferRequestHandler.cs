using System;
using System.Threading.Tasks;
using System.Web.Hosting;

namespace System.Web.Handlers
{
	// Token: 0x020001A7 RID: 423
	internal class TransferRequestHandler : IHttpAsyncHandler, IHttpHandler
	{
		// Token: 0x06001640 RID: 5696 RVA: 0x00046580 File Offset: 0x00044780
		public IAsyncResult BeginProcessRequest(HttpContext context, AsyncCallback cb, object extraData)
		{
			return TaskAsyncHelper.BeginTask(() => this.ProcessRequestAsync(context), cb, extraData);
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x00007898 File Offset: 0x00005A98
		public void EndProcessRequest(IAsyncResult result)
		{
			TaskAsyncHelper.EndTask(result);
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x000465B4 File Offset: 0x000447B4
		private Task ProcessRequestAsync(HttpContext context)
		{
			IIS7WorkerRequest iis7WorkerRequest = context.WorkerRequest as IIS7WorkerRequest;
			if (iis7WorkerRequest == null)
			{
				throw new PlatformNotSupportedException(SR.GetString("Requires_Iis_Integrated_Mode"));
			}
			iis7WorkerRequest.ScheduleExecuteUrl(null, null, null, true, context.Request.EntityBody, null, false);
			Task task = context.ApplicationInstance.EnsureReleaseStateAsync();
			if (task.IsCompleted)
			{
				context.ApplicationInstance.CompleteRequest();
				return TaskAsyncHelper.CompletedTask;
			}
			return task.ContinueWith(delegate(Task _)
			{
				context.ApplicationInstance.CompleteRequest();
			});
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x00046650 File Offset: 0x00044850
		public void ProcessRequest(HttpContext context)
		{
			string @string = SR.GetString("HttpTaskAsyncHandler_CannotExecuteSynchronously", new object[]
			{
				base.GetType()
			});
			throw new NotSupportedException(@string);
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06001644 RID: 5700 RVA: 0x000098C3 File Offset: 0x00007AC3
		public bool IsReusable
		{
			get
			{
				return true;
			}
		}
	}
}

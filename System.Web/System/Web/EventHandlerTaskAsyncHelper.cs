using System;

namespace System.Web
{
	// Token: 0x0200004D RID: 77
	public sealed class EventHandlerTaskAsyncHelper
	{
		// Token: 0x06000594 RID: 1428 RVA: 0x00007984 File Offset: 0x00005B84
		public EventHandlerTaskAsyncHelper(TaskEventHandler handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			this.BeginEventHandler = ((object sender, EventArgs e, AsyncCallback cb, object extraData) => TaskAsyncHelper.BeginTask(() => handler(sender, e), cb, extraData));
			this.EndEventHandler = new EndEventHandler(TaskAsyncHelper.EndTask);
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x000079DB File Offset: 0x00005BDB
		// (set) Token: 0x06000596 RID: 1430 RVA: 0x000079E3 File Offset: 0x00005BE3
		public BeginEventHandler BeginEventHandler { get; private set; }

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x000079EC File Offset: 0x00005BEC
		// (set) Token: 0x06000598 RID: 1432 RVA: 0x000079F4 File Offset: 0x00005BF4
		public EndEventHandler EndEventHandler { get; private set; }
	}
}

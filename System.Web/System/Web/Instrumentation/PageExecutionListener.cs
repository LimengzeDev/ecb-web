using System;

namespace System.Web.Instrumentation
{
	// Token: 0x020001B3 RID: 435
	public abstract class PageExecutionListener
	{
		// Token: 0x0600167D RID: 5757
		public abstract void BeginContext(PageExecutionContext context);

		// Token: 0x0600167E RID: 5758
		public abstract void EndContext(PageExecutionContext context);
	}
}

using System;
using System.Collections.Generic;

namespace System.Web.Instrumentation
{
	// Token: 0x020001B1 RID: 433
	public sealed class PageInstrumentationService
	{
		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x0600166E RID: 5742 RVA: 0x00047539 File Offset: 0x00045739
		// (set) Token: 0x0600166F RID: 5743 RVA: 0x00047540 File Offset: 0x00045740
		public static bool IsEnabled { get; set; }

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06001670 RID: 5744 RVA: 0x00047548 File Offset: 0x00045748
		public IList<PageExecutionListener> ExecutionListeners
		{
			get
			{
				return this._executionListeners;
			}
		}

		// Token: 0x040016A2 RID: 5794
		private IList<PageExecutionListener> _executionListeners = new List<PageExecutionListener>();
	}
}

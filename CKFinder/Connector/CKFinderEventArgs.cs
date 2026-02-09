using System;

namespace CKFinder.Connector
{
	// Token: 0x02000006 RID: 6
	public class CKFinderEventArgs : EventArgs
	{
		// Token: 0x06000014 RID: 20 RVA: 0x000027F3 File Offset: 0x000017F3
		public CKFinderEventArgs(params object[] paramlist)
		{
			this.data = paramlist;
			this.cancelled = false;
		}

		// Token: 0x0400002D RID: 45
		public object[] data;

		// Token: 0x0400002E RID: 46
		public bool cancelled;
	}
}

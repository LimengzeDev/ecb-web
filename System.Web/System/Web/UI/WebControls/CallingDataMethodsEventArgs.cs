using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200047C RID: 1148
	public class CallingDataMethodsEventArgs : EventArgs
	{
		// Token: 0x170010A3 RID: 4259
		// (get) Token: 0x0600390D RID: 14605 RVA: 0x000B9B8A File Offset: 0x000B7D8A
		// (set) Token: 0x0600390E RID: 14606 RVA: 0x000B9B92 File Offset: 0x000B7D92
		public Type DataMethodsType { get; set; }

		// Token: 0x170010A4 RID: 4260
		// (get) Token: 0x0600390F RID: 14607 RVA: 0x000B9B9B File Offset: 0x000B7D9B
		// (set) Token: 0x06003910 RID: 14608 RVA: 0x000B9BA3 File Offset: 0x000B7DA3
		public object DataMethodsObject { get; set; }
	}
}

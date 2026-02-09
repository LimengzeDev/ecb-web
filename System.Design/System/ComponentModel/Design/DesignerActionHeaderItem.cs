using System;

namespace System.ComponentModel.Design
{
	// Token: 0x0200019B RID: 411
	public sealed class DesignerActionHeaderItem : DesignerActionTextItem
	{
		// Token: 0x06000F26 RID: 3878 RVA: 0x00057608 File Offset: 0x00055808
		public DesignerActionHeaderItem(string displayName) : base(displayName, displayName)
		{
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x00057612 File Offset: 0x00055812
		public DesignerActionHeaderItem(string displayName, string category) : base(displayName, category)
		{
		}
	}
}

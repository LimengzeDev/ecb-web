using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Windows.Forms
{
	// Token: 0x02000221 RID: 545
	[Editor("System.Windows.Forms.Design.DockEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public enum DockStyle
	{
		// Token: 0x04000E4B RID: 3659
		None,
		// Token: 0x04000E4C RID: 3660
		Top,
		// Token: 0x04000E4D RID: 3661
		Bottom,
		// Token: 0x04000E4E RID: 3662
		Left,
		// Token: 0x04000E4F RID: 3663
		Right,
		// Token: 0x04000E50 RID: 3664
		Fill
	}
}

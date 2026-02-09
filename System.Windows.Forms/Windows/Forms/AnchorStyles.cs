using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Windows.Forms
{
	// Token: 0x0200010F RID: 271
	[Editor("System.Windows.Forms.Design.AnchorEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	[Flags]
	public enum AnchorStyles
	{
		// Token: 0x04000517 RID: 1303
		Top = 1,
		// Token: 0x04000518 RID: 1304
		Bottom = 2,
		// Token: 0x04000519 RID: 1305
		Left = 4,
		// Token: 0x0400051A RID: 1306
		Right = 8,
		// Token: 0x0400051B RID: 1307
		None = 0
	}
}

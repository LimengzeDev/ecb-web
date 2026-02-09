using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x020003F6 RID: 1014
	[ComVisible(true)]
	[Editor("System.Windows.Forms.Design.BorderSidesEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	[Flags]
	public enum ToolStripStatusLabelBorderSides
	{
		// Token: 0x040025D7 RID: 9687
		All = 15,
		// Token: 0x040025D8 RID: 9688
		Bottom = 8,
		// Token: 0x040025D9 RID: 9689
		Left = 1,
		// Token: 0x040025DA RID: 9690
		Right = 4,
		// Token: 0x040025DB RID: 9691
		Top = 2,
		// Token: 0x040025DC RID: 9692
		None = 0
	}
}

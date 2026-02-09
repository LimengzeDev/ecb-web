using System;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000005 RID: 5
	[Guid("BE39F3DB-1B13-11D0-887F-00A0C90F2744")]
	public enum vbext_WindowType
	{
		// Token: 0x04000010 RID: 16
		vbext_wt_CodeWindow,
		// Token: 0x04000011 RID: 17
		vbext_wt_Designer,
		// Token: 0x04000012 RID: 18
		vbext_wt_Browser,
		// Token: 0x04000013 RID: 19
		vbext_wt_Watch,
		// Token: 0x04000014 RID: 20
		vbext_wt_Locals,
		// Token: 0x04000015 RID: 21
		vbext_wt_Immediate,
		// Token: 0x04000016 RID: 22
		vbext_wt_ProjectWindow,
		// Token: 0x04000017 RID: 23
		vbext_wt_PropertyWindow,
		// Token: 0x04000018 RID: 24
		vbext_wt_Find,
		// Token: 0x04000019 RID: 25
		vbext_wt_FindReplace,
		// Token: 0x0400001A RID: 26
		vbext_wt_Toolbox,
		// Token: 0x0400001B RID: 27
		vbext_wt_LinkedWindowFrame,
		// Token: 0x0400001C RID: 28
		vbext_wt_MainWindow,
		// Token: 0x0400001D RID: 29
		vbext_wt_ToolWindow = 15
	}
}

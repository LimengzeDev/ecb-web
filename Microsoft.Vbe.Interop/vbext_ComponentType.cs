using System;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000030 RID: 48
	[Guid("BE39F3D5-1B13-11D0-887F-00A0C90F2744")]
	public enum vbext_ComponentType
	{
		// Token: 0x0400002D RID: 45
		vbext_ct_StdModule = 1,
		// Token: 0x0400002E RID: 46
		vbext_ct_ClassModule,
		// Token: 0x0400002F RID: 47
		vbext_ct_MSForm,
		// Token: 0x04000030 RID: 48
		vbext_ct_ActiveXDesigner = 11,
		// Token: 0x04000031 RID: 49
		vbext_ct_Document = 100
	}
}

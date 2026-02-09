using System;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000037 RID: 55
	[Guid("EEE0091C-E393-11D1-BB03-00C04FB6C4A6")]
	[CoClass(typeof(VBComponentsClass))]
	[ComImport]
	public interface VBComponents : _VBComponents
	{
	}
}

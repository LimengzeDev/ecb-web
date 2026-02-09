using System;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200002A RID: 42
	[CoClass(typeof(VBProjectClass))]
	[Guid("EEE00915-E393-11D1-BB03-00C04FB6C4A6")]
	[ComImport]
	public interface VBProject : _VBProject
	{
	}
}

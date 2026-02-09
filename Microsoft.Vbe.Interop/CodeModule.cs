using System;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200004A RID: 74
	[CoClass(typeof(CodeModuleClass))]
	[Guid("0002E16E-0000-0000-C000-000000000046")]
	[ComImport]
	public interface CodeModule : _CodeModule
	{
	}
}

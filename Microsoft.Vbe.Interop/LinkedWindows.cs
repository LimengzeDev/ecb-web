using System;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200000E RID: 14
	[CoClass(typeof(LinkedWindowsClass))]
	[Guid("0002E16C-0000-0000-C000-000000000046")]
	[ComImport]
	public interface LinkedWindows : _LinkedWindows
	{
	}
}

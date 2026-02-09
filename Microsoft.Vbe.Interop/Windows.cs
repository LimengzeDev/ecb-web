using System;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200000B RID: 11
	[Guid("F57B7ED0-D8AB-11D1-85DF-00C04F98F42C")]
	[CoClass(typeof(WindowsClass))]
	[ComImport]
	public interface Windows : _Windows
	{
	}
}

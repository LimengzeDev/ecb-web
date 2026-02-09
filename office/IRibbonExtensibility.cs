using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200016E RID: 366
	[Guid("000C0396-0000-0000-C000-000000000046")]
	[TypeLibType(4160)]
	[ComImport]
	public interface IRibbonExtensibility
	{
		// Token: 0x06000BD1 RID: 3025
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetCustomUI([MarshalAs(UnmanagedType.BStr)] [In] string RibbonID);
	}
}

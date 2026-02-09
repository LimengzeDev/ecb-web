using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200016A RID: 362
	[Guid("000C033D-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ICTPFactory
	{
		// Token: 0x06000BC6 RID: 3014
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CustomTaskPane CreateCTP([MarshalAs(UnmanagedType.BStr)] [In] string CTPAxID, [MarshalAs(UnmanagedType.BStr)] [In] string CTPTitle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CTPParentWindow);
	}
}

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200016C RID: 364
	[TypeLibType(4160)]
	[Guid("000C03A7-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IRibbonUI
	{
		// Token: 0x06000BC8 RID: 3016
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Invalidate();

		// Token: 0x06000BC9 RID: 3017
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InvalidateControl([MarshalAs(UnmanagedType.BStr)] [In] string ControlID);

		// Token: 0x06000BCA RID: 3018
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InvalidateControlMso([MarshalAs(UnmanagedType.BStr)] [In] string ControlID);

		// Token: 0x06000BCB RID: 3019
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ActivateTab([MarshalAs(UnmanagedType.BStr)] [In] string ControlID);

		// Token: 0x06000BCC RID: 3020
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ActivateTabMso([MarshalAs(UnmanagedType.BStr)] [In] string ControlID);

		// Token: 0x06000BCD RID: 3021
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ActivateTabQ([MarshalAs(UnmanagedType.BStr)] [In] string ControlID, [MarshalAs(UnmanagedType.BStr)] [In] string Namespace);
	}
}

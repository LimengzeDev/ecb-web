using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x0200026F RID: 623
	[InterfaceType(2)]
	[Guid("0002443F-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface FreeformBuilder
	{
		// Token: 0x17001ABF RID: 6847
		// (get) Token: 0x060035DD RID: 13789
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001AC0 RID: 6848
		// (get) Token: 0x060035DE RID: 13790
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001AC1 RID: 6849
		// (get) Token: 0x060035DF RID: 13791
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060035E0 RID: 13792
		[DispId(1762)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AddNodes([In] MsoSegmentType SegmentType, [In] MsoEditingType EditingType, [In] float X1, [In] float Y1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object X2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Y2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object X3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Y3);

		// Token: 0x060035E1 RID: 13793
		[DispId(1766)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape ConvertToShape();
	}
}

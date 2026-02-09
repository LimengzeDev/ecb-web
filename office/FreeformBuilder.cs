using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200005B RID: 91
	[Guid("000C0315-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface FreeformBuilder : _IMsoDispObj
	{
		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060002B3 RID: 691
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060002B4 RID: 692
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060002B5 RID: 693
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060002B6 RID: 694
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddNodes([In] MsoSegmentType SegmentType, [In] MsoEditingType EditingType, [In] float X1, [In] float Y1, [In] float X2 = 0f, [In] float Y2 = 0f, [In] float X3 = 0f, [In] float Y3 = 0f);

		// Token: 0x060002B7 RID: 695
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape ConvertToShape();
	}
}

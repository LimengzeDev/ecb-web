using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000186 RID: 390
	[TypeLibType(4112)]
	[Guid("0002443F-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IFreeformBuilder
	{
		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x06001BCA RID: 7114
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06001BCB RID: 7115
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x06001BCC RID: 7116
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001BCD RID: 7117
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddNodes([In] MsoSegmentType SegmentType, [In] MsoEditingType EditingType, [In] float X1, [In] float Y1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object X2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Y2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object X3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Y3);

		// Token: 0x06001BCE RID: 7118
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape ConvertToShape();
	}
}

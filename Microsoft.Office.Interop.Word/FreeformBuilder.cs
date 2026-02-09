using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000174 RID: 372
	[Guid("000209C9-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface FreeformBuilder
	{
		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x060012CF RID: 4815
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x060012D0 RID: 4816
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x060012D1 RID: 4817
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060012D2 RID: 4818
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddNodes([In] MsoSegmentType SegmentType, [In] MsoEditingType EditingType, [In] float X1, [In] float Y1, [In] float X2 = 0f, [In] float Y2 = 0f, [In] float X3 = 0f, [In] float Y3 = 0f);

		// Token: 0x060012D3 RID: 4819
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape ConvertToShape([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);
	}
}

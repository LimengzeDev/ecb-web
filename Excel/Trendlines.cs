using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000256 RID: 598
	[InterfaceType(2)]
	[Guid("000208BD-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface Trendlines
	{
		// Token: 0x1700199D RID: 6557
		// (get) Token: 0x060033EE RID: 13294
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700199E RID: 6558
		// (get) Token: 0x060033EF RID: 13295
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700199F RID: 6559
		// (get) Token: 0x060033F0 RID: 13296
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060033F1 RID: 13297
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Trendline Add([In] XlTrendlineType Type = XlTrendlineType.xlLinear, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Order, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Period, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Forward, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Backward, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Intercept, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayEquation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayRSquared, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name);

		// Token: 0x170019A0 RID: 6560
		// (get) Token: 0x060033F2 RID: 13298
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x060033F3 RID: 13299
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Trendline Item([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060033F4 RID: 13300
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}

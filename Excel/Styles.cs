using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001D4 RID: 468
	[InterfaceType(2)]
	[Guid("00020853-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface Styles
	{
		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x06002192 RID: 8594
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x06002193 RID: 8595
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700108F RID: 4239
		// (get) Token: 0x06002194 RID: 8596
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06002195 RID: 8597
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Style Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BasedOn);

		// Token: 0x17001090 RID: 4240
		// (get) Token: 0x06002196 RID: 8598
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001091 RID: 4241
		// (get) Token: 0x06002197 RID: 8599
		[DispId(170)]
		Style Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002198 RID: 8600
		[DispId(564)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Merge([MarshalAs(UnmanagedType.Struct)] [In] object Workbook);

		// Token: 0x06002199 RID: 8601
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17001092 RID: 4242
		[DispId(0)]
		[IndexerName("_Default")]
		Style this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}

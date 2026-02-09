using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000E8 RID: 232
	[Guid("00020853-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IStyles : IEnumerable
	{
		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x0600066C RID: 1644
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x0600066D RID: 1645
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x0600066E RID: 1646
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600066F RID: 1647
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Style Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BasedOn);

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000670 RID: 1648
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000671 RID: 1649
		[DispId(170)]
		Style Item { [LCIDConversion(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000672 RID: 1650
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Merge([MarshalAs(UnmanagedType.Struct)] [In] object Workbook);

		// Token: 0x06000673 RID: 1651
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170002CE RID: 718
		[DispId(0)]
		[IndexerName("_Default")]
		Style this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[LCIDConversion(1)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000148 RID: 328
	[Guid("00024424-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IFormatConditions : IEnumerable
	{
		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x0600166A RID: 5738
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x0600166B RID: 5739
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x0600166C RID: 5740
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x0600166D RID: 5741
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600166E RID: 5742
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FormatCondition Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x0600166F RID: 5743
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FormatCondition Add([In] XlFormatConditionType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Operator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula2);

		// Token: 0x17000A6C RID: 2668
		[DispId(0)]
		[IndexerName("_Default")]
		FormatCondition this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001671 RID: 5745
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06001672 RID: 5746
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}

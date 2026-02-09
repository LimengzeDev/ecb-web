using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000152 RID: 338
	[Guid("0002442D-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IODBCErrors : IEnumerable
	{
		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x06001730 RID: 5936
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x06001731 RID: 5937
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x06001732 RID: 5938
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06001733 RID: 5939
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001734 RID: 5940
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ODBCError Item([In] int Index);

		// Token: 0x17000ADE RID: 2782
		[DispId(0)]
		[IndexerName("_Default")]
		ODBCError this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001736 RID: 5942
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000254 RID: 596
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("000208BB-0000-0000-C000-000000000046")]
	[ComImport]
	public interface LegendEntries
	{
		// Token: 0x17001984 RID: 6532
		// (get) Token: 0x060033C5 RID: 13253
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001985 RID: 6533
		// (get) Token: 0x060033C6 RID: 13254
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001986 RID: 6534
		// (get) Token: 0x060033C7 RID: 13255
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001987 RID: 6535
		// (get) Token: 0x060033C8 RID: 13256
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x060033C9 RID: 13257
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		LegendEntry Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060033CA RID: 13258
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}

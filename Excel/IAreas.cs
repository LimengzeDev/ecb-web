using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000F1 RID: 241
	[Guid("00020860-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IAreas : IEnumerable
	{
		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000714 RID: 1812
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000715 RID: 1813
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000716 RID: 1814
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000717 RID: 1815
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000718 RID: 1816
		[DispId(170)]
		Range Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000719 RID: 1817
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700033E RID: 830
		[DispId(0)]
		[IndexerName("_Default")]
		Range this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}

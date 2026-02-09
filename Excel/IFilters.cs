using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000157 RID: 343
	[Guid("00024433-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IFilters : IEnumerable
	{
		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x06001778 RID: 6008
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x06001779 RID: 6009
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x0600177A RID: 6010
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x0600177B RID: 6011
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B0C RID: 2828
		[DispId(0)]
		[IndexerName("_Default")]
		Filter this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x0600177D RID: 6013
		[DispId(170)]
		Filter Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600177E RID: 6014
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}

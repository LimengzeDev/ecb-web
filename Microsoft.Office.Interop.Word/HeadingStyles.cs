using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000140 RID: 320
	[TypeLibType(4288)]
	[Guid("0002098A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface HeadingStyles : IEnumerable
	{
		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06000D9A RID: 3482
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06000D9B RID: 3483
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06000D9C RID: 3484
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000D9D RID: 3485
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06000D9E RID: 3486
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000753 RID: 1875
		[DispId(0)]
		HeadingStyle this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000DA0 RID: 3488
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HeadingStyle Add([MarshalAs(UnmanagedType.Struct)] [In] ref object Style, [In] short Level);
	}
}

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000234 RID: 564
	[Guid("E6AAEC05-E543-4085-BA92-9BF7D2474F5C")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TaskPanes : IEnumerable
	{
		// Token: 0x06001AA5 RID: 6821
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x06001AA6 RID: 6822
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x06001AA7 RID: 6823
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06001AA8 RID: 6824
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x06001AA9 RID: 6825
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D8C RID: 3468
		[DispId(0)]
		TaskPane this[[In] WdTaskPanes Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}

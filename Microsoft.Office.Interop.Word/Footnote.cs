using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000F8 RID: 248
	[Guid("0002093F-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Footnote
	{
		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x0600083E RID: 2110
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x0600083F RID: 2111
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06000840 RID: 2112
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000841 RID: 2113
		[DispId(4)]
		Range Range { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000842 RID: 2114
		[DispId(5)]
		Range Reference { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000843 RID: 2115
		[DispId(6)]
		int Index { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000844 RID: 2116
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}

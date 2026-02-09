using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000228 RID: 552
	[TypeLibType(4288)]
	[Guid("000209EF-0000-0000-C000-000000000046")]
	[ComImport]
	public interface StyleSheet
	{
		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x06001A18 RID: 6680
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x06001A19 RID: 6681
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x06001A1A RID: 6682
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x06001A1B RID: 6683
		[DispId(1)]
		string FullName { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x06001A1C RID: 6684
		[DispId(2)]
		int Index { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x06001A1D RID: 6685
		[DispId(3)]
		string Name { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06001A1E RID: 6686
		[DispId(4)]
		string Path { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06001A1F RID: 6687
		// (set) Token: 0x06001A20 RID: 6688
		[DispId(5)]
		WdStyleSheetLinkType Type { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06001A21 RID: 6689
		// (set) Token: 0x06001A22 RID: 6690
		[DispId(6)]
		string Title { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001A23 RID: 6691
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Move([In] WdStyleSheetPrecedence Precedence);

		// Token: 0x06001A24 RID: 6692
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}

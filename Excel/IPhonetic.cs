using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200017F RID: 383
	[Guid("00024438-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IPhonetic
	{
		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x06001ACF RID: 6863
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x06001AD0 RID: 6864
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x06001AD1 RID: 6865
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x06001AD2 RID: 6866
		// (set) Token: 0x06001AD3 RID: 6867
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x06001AD4 RID: 6868
		// (set) Token: 0x06001AD5 RID: 6869
		[DispId(1674)]
		int CharacterType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D06 RID: 3334
		// (get) Token: 0x06001AD6 RID: 6870
		// (set) Token: 0x06001AD7 RID: 6871
		[DispId(453)]
		int Alignment { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x06001AD8 RID: 6872
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x06001AD9 RID: 6873
		// (set) Token: 0x06001ADA RID: 6874
		[DispId(138)]
		string Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}

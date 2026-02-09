using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000109 RID: 265
	[Guid("00020878-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ICharacters
	{
		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06000A71 RID: 2673
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06000A72 RID: 2674
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06000A73 RID: 2675
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000A74 RID: 2676
		// (set) Token: 0x06000A75 RID: 2677
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000A76 RID: 2678
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000A77 RID: 2679
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000A78 RID: 2680
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000A79 RID: 2681
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Insert([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000A7A RID: 2682
		// (set) Token: 0x06000A7B RID: 2683
		[DispId(138)]
		string Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000A7C RID: 2684
		// (set) Token: 0x06000A7D RID: 2685
		[DispId(1522)]
		string PhoneticCharacters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}

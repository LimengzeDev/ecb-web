using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200017D RID: 381
	[TypeLibType(4112)]
	[Guid("000208CE-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IErrorBars
	{
		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x06001AB4 RID: 6836
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x06001AB5 RID: 6837
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x06001AB6 RID: 6838
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x06001AB7 RID: 6839
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001AB8 RID: 6840
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x06001AB9 RID: 6841
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001ABA RID: 6842
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06001ABB RID: 6843
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x06001ABC RID: 6844
		// (set) Token: 0x06001ABD RID: 6845
		[DispId(1124)]
		XlEndStyleCap EndStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}

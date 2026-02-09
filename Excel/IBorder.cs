using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200015A RID: 346
	[Guid("00020854-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IBorder
	{
		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x0600179B RID: 6043
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x0600179C RID: 6044
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x0600179D RID: 6045
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x0600179E RID: 6046
		// (set) Token: 0x0600179F RID: 6047
		[DispId(99)]
		object Color { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x060017A0 RID: 6048
		// (set) Token: 0x060017A1 RID: 6049
		[DispId(97)]
		object ColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x060017A2 RID: 6050
		// (set) Token: 0x060017A3 RID: 6051
		[DispId(119)]
		object LineStyle { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x060017A4 RID: 6052
		// (set) Token: 0x060017A5 RID: 6053
		[DispId(120)]
		object Weight { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}

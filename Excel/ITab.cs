using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001AF RID: 431
	[Guid("00024469-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ITab
	{
		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x06001E05 RID: 7685
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x06001E06 RID: 7686
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x06001E07 RID: 7687
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x06001E08 RID: 7688
		// (set) Token: 0x06001E09 RID: 7689
		[DispId(99)]
		object Color { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x06001E0A RID: 7690
		// (set) Token: 0x06001E0B RID: 7691
		[DispId(97)]
		XlColorIndex ColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}

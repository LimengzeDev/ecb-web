using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000172 RID: 370
	[Guid("000208C3-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IGridlines
	{
		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x06001A14 RID: 6676
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06001A15 RID: 6677
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x06001A16 RID: 6678
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x06001A17 RID: 6679
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001A18 RID: 6680
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x06001A19 RID: 6681
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001A1A RID: 6682
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();
	}
}

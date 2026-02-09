using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000189 RID: 393
	[TypeLibType(4112)]
	[Guid("00024442-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ILinkFormat
	{
		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06001BFB RID: 7163
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06001BFC RID: 7164
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x06001BFD RID: 7165
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x06001BFE RID: 7166
		// (set) Token: 0x06001BFF RID: 7167
		[DispId(1048)]
		bool AutoUpdate { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x06001C00 RID: 7168
		// (set) Token: 0x06001C01 RID: 7169
		[DispId(269)]
		bool Locked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001C02 RID: 7170
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();
	}
}

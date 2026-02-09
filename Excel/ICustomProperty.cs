using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000199 RID: 409
	[TypeLibType(4112)]
	[Guid("00024453-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[ComImport]
	public interface ICustomProperty
	{
		// Token: 0x17000E59 RID: 3673
		// (get) Token: 0x06001D16 RID: 7446
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E5A RID: 3674
		// (get) Token: 0x06001D17 RID: 7447
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E5B RID: 3675
		// (get) Token: 0x06001D18 RID: 7448
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E5C RID: 3676
		// (get) Token: 0x06001D19 RID: 7449
		// (set) Token: 0x06001D1A RID: 7450
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E5D RID: 3677
		// (get) Token: 0x06001D1B RID: 7451
		// (set) Token: 0x06001D1C RID: 7452
		[DispId(6)]
		object Value { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000E5E RID: 3678
		// (get) Token: 0x06001D1D RID: 7453
		[DispId(0)]
		[IndexerName("_Default")]
		object _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06001D1E RID: 7454
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}

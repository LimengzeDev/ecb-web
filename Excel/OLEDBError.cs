using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000274 RID: 628
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024445-0000-0000-C000-000000000046")]
	[ComImport]
	public interface OLEDBError
	{
		// Token: 0x17001AE5 RID: 6885
		// (get) Token: 0x06003620 RID: 13856
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001AE6 RID: 6886
		// (get) Token: 0x06003621 RID: 13857
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001AE7 RID: 6887
		// (get) Token: 0x06003622 RID: 13858
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001AE8 RID: 6888
		// (get) Token: 0x06003623 RID: 13859
		[DispId(1603)]
		string SqlState { [DispId(1603)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001AE9 RID: 6889
		// (get) Token: 0x06003624 RID: 13860
		[DispId(1490)]
		string ErrorString { [DispId(1490)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001AEA RID: 6890
		// (get) Token: 0x06003625 RID: 13861
		[DispId(1897)]
		int Native { [DispId(1897)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001AEB RID: 6891
		// (get) Token: 0x06003626 RID: 13862
		[DispId(451)]
		int Number { [DispId(451)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001AEC RID: 6892
		// (get) Token: 0x06003627 RID: 13863
		[DispId(1898)]
		int Stage { [DispId(1898)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }
	}
}

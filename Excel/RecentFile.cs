using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001D0 RID: 464
	[InterfaceType(2)]
	[Guid("00024407-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface RecentFile
	{
		// Token: 0x17001062 RID: 4194
		// (get) Token: 0x06002145 RID: 8517
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001063 RID: 4195
		// (get) Token: 0x06002146 RID: 8518
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001064 RID: 4196
		// (get) Token: 0x06002147 RID: 8519
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001065 RID: 4197
		// (get) Token: 0x06002148 RID: 8520
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001066 RID: 4198
		// (get) Token: 0x06002149 RID: 8521
		[DispId(291)]
		string Path { [DispId(291)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001067 RID: 4199
		// (get) Token: 0x0600214A RID: 8522
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600214B RID: 8523
		[DispId(1923)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Workbook Open();

		// Token: 0x0600214C RID: 8524
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();
	}
}

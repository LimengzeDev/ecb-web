using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200029E RID: 670
	[InterfaceType(2)]
	[Guid("00024475-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface ListRow
	{
		// Token: 0x17001C34 RID: 7220
		// (get) Token: 0x06003805 RID: 14341
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C35 RID: 7221
		// (get) Token: 0x06003806 RID: 14342
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C36 RID: 7222
		// (get) Token: 0x06003807 RID: 14343
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003808 RID: 14344
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001C37 RID: 7223
		// (get) Token: 0x06003809 RID: 14345
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C38 RID: 7224
		// (get) Token: 0x0600380A RID: 14346
		[DispId(2324)]
		bool InvalidData { [DispId(2324)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C39 RID: 7225
		// (get) Token: 0x0600380B RID: 14347
		[DispId(197)]
		Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}

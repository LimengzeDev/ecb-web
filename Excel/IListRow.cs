using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001BB RID: 443
	[Guid("00024475-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IListRow
	{
		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x06001E78 RID: 7800
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x06001E79 RID: 7801
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x06001E7A RID: 7802
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001E7B RID: 7803
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x06001E7C RID: 7804
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x06001E7D RID: 7805
		[DispId(2324)]
		bool InvalidData { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x06001E7E RID: 7806
		[DispId(197)]
		Range Range { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}

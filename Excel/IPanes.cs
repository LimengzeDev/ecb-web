using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000122 RID: 290
	[Guid("00020894-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IPanes
	{
		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06000F7A RID: 3962
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06000F7B RID: 3963
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06000F7C RID: 3964
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06000F7D RID: 3965
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06000F7E RID: 3966
		[DispId(170)]
		Pane Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000749 RID: 1865
		[DispId(0)]
		[IndexerName("_Default")]
		Pane this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}

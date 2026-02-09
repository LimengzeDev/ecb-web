using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001A2 RID: 418
	[TypeLibType(4112)]
	[Guid("0002445C-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IErrors
	{
		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x06001D86 RID: 7558
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x06001D87 RID: 7559
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x06001D88 RID: 7560
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x06001D89 RID: 7561
		[DispId(170)]
		Error Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EAB RID: 3755
		[DispId(0)]
		[IndexerName("_Default")]
		Error this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}

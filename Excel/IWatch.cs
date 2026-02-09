using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200019D RID: 413
	[Guid("00024457-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IWatch
	{
		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x06001D3B RID: 7483
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x06001D3C RID: 7484
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x06001D3D RID: 7485
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001D3E RID: 7486
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x06001D3F RID: 7487
		[DispId(222)]
		object Source { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}

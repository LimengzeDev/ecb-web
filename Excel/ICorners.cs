using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200016F RID: 367
	[TypeLibType(4112)]
	[Guid("000208C0-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ICorners
	{
		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x06001A01 RID: 6657
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x06001A02 RID: 6658
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x06001A03 RID: 6659
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x06001A04 RID: 6660
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001A05 RID: 6661
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();
	}
}

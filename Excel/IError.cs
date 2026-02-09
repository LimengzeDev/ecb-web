using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001A3 RID: 419
	[TypeLibType(4112)]
	[Guid("0002445D-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IError
	{
		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x06001D8B RID: 7563
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x06001D8C RID: 7564
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x06001D8D RID: 7565
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x06001D8E RID: 7566
		[DispId(6)]
		bool Value { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x06001D8F RID: 7567
		// (set) Token: 0x06001D90 RID: 7568
		[DispId(2210)]
		bool Ignore { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}

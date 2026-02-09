using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200016A RID: 362
	[TypeLibType(4112)]
	[Guid("000208BA-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ILegendEntry
	{
		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x060019A4 RID: 6564
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x060019A5 RID: 6565
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x060019A6 RID: 6566
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060019A7 RID: 6567
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x060019A8 RID: 6568
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x060019A9 RID: 6569
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x060019AA RID: 6570
		[DispId(174)]
		LegendKey LegendKey { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060019AB RID: 6571
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x060019AC RID: 6572
		// (set) Token: 0x060019AD RID: 6573
		[DispId(1525)]
		object AutoScaleFont { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x060019AE RID: 6574
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x060019AF RID: 6575
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x060019B0 RID: 6576
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x060019B1 RID: 6577
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}

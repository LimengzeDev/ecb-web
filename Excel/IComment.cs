using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200014B RID: 331
	[Guid("00024427-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IComment
	{
		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x06001686 RID: 5766
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06001687 RID: 5767
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x06001688 RID: 5768
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x06001689 RID: 5769
		[DispId(574)]
		string Author { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x0600168A RID: 5770
		[DispId(1582)]
		Shape Shape { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x0600168B RID: 5771
		// (set) Token: 0x0600168C RID: 5772
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600168D RID: 5773
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Text([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Start, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite);

		// Token: 0x0600168E RID: 5774
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600168F RID: 5775
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Comment Next();

		// Token: 0x06001690 RID: 5776
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Comment Previous();
	}
}

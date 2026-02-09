using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000230 RID: 560
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024423-0000-0000-C000-000000000046")]
	[ComImport]
	public interface CustomView
	{
		// Token: 0x17001798 RID: 6040
		// (get) Token: 0x06003075 RID: 12405
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001799 RID: 6041
		// (get) Token: 0x06003076 RID: 12406
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700179A RID: 6042
		// (get) Token: 0x06003077 RID: 12407
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700179B RID: 6043
		// (get) Token: 0x06003078 RID: 12408
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700179C RID: 6044
		// (get) Token: 0x06003079 RID: 12409
		[DispId(1577)]
		bool PrintSettings { [DispId(1577)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700179D RID: 6045
		// (get) Token: 0x0600307A RID: 12410
		[DispId(1578)]
		bool RowColSettings { [DispId(1578)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600307B RID: 12411
		[DispId(496)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Show();

		// Token: 0x0600307C RID: 12412
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();
	}
}

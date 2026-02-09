using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000147 RID: 327
	[TypeLibType(4112)]
	[Guid("00024423-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ICustomView
	{
		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x06001662 RID: 5730
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06001663 RID: 5731
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x06001664 RID: 5732
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x06001665 RID: 5733
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06001666 RID: 5734
		[DispId(1577)]
		bool PrintSettings { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06001667 RID: 5735
		[DispId(1578)]
		bool RowColSettings { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001668 RID: 5736
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Show();

		// Token: 0x06001669 RID: 5737
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}

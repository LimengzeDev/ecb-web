using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000156 RID: 342
	[Guid("00024432-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IAutoFilter
	{
		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x06001773 RID: 6003
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x06001774 RID: 6004
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x06001775 RID: 6005
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06001776 RID: 6006
		[DispId(197)]
		Range Range { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06001777 RID: 6007
		[DispId(1617)]
		Filters Filters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000176 RID: 374
	[TypeLibType(4112)]
	[Guid("000208C6-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IDownBars
	{
		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x06001A31 RID: 6705
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x06001A32 RID: 6706
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x06001A33 RID: 6707
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x06001A34 RID: 6708
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001A35 RID: 6709
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x06001A36 RID: 6710
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001A37 RID: 6711
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x06001A38 RID: 6712
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x06001A39 RID: 6713
		[DispId(1663)]
		ChartFillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}

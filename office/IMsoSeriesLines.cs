using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001A2 RID: 418
	[TypeLibType(4304)]
	[Guid("000C1729-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IMsoSeriesLines
	{
		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06000CE8 RID: 3304
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000CE9 RID: 3305
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06000CEA RID: 3306
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06000CEB RID: 3307
		[DispId(128)]
		IMsoBorder Border { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000CEC RID: 3308
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06000CED RID: 3309
		[DispId(1610743813)]
		IMsoChartFormat Format { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06000CEE RID: 3310
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06000CEF RID: 3311
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}

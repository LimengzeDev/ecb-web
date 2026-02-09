using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001A5 RID: 421
	[Guid("000C172A-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface IMsoUpBars
	{
		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06000CFF RID: 3327
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000D00 RID: 3328
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06000D01 RID: 3329
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06000D02 RID: 3330
		[DispId(128)]
		IMsoBorder Border { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000D03 RID: 3331
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06000D04 RID: 3332
		[DispId(129)]
		IMsoInterior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06000D05 RID: 3333
		[DispId(1663)]
		ChartFillFormat Fill { [DispId(1663)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06000D06 RID: 3334
		[DispId(1610743815)]
		IMsoChartFormat Format { [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06000D07 RID: 3335
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06000D08 RID: 3336
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}

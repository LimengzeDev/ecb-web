using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200019C RID: 412
	[TypeLibType(4304)]
	[Guid("000C1710-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IMsoLegend
	{
		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06000C68 RID: 3176
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06000C69 RID: 3177
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000C6A RID: 3178
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06000C6B RID: 3179
		[DispId(128)]
		IMsoBorder Border { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000C6C RID: 3180
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06000C6D RID: 3181
		[DispId(146)]
		ChartFont Font { [DispId(146)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000C6E RID: 3182
		[DispId(173)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object LegendEntries([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06000C6F RID: 3183
		// (set) Token: 0x06000C70 RID: 3184
		[DispId(133)]
		XlLegendPosition Position { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06000C71 RID: 3185
		// (set) Token: 0x06000C72 RID: 3186
		[DispId(103)]
		bool Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000C73 RID: 3187
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Clear();

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06000C74 RID: 3188
		// (set) Token: 0x06000C75 RID: 3189
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06000C76 RID: 3190
		[DispId(129)]
		IMsoInterior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06000C77 RID: 3191
		[DispId(1663)]
		ChartFillFormat Fill { [DispId(1663)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06000C78 RID: 3192
		// (set) Token: 0x06000C79 RID: 3193
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06000C7A RID: 3194
		// (set) Token: 0x06000C7B RID: 3195
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06000C7C RID: 3196
		// (set) Token: 0x06000C7D RID: 3197
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06000C7E RID: 3198
		// (set) Token: 0x06000C7F RID: 3199
		[DispId(1525)]
		object AutoScaleFont { [DispId(1525)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1525)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06000C80 RID: 3200
		// (set) Token: 0x06000C81 RID: 3201
		[DispId(2418)]
		bool IncludeInLayout { [DispId(2418)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2418)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06000C82 RID: 3202
		[DispId(1610743834)]
		IMsoChartFormat Format { [DispId(1610743834)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06000C83 RID: 3203
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06000C84 RID: 3204
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}

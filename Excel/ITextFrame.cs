using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000184 RID: 388
	[TypeLibType(4112)]
	[Guid("0002443D-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ITextFrame
	{
		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x06001BA3 RID: 7075
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D73 RID: 3443
		// (get) Token: 0x06001BA4 RID: 7076
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x06001BA5 RID: 7077
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x06001BA6 RID: 7078
		// (set) Token: 0x06001BA7 RID: 7079
		[DispId(1745)]
		float MarginBottom { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x06001BA8 RID: 7080
		// (set) Token: 0x06001BA9 RID: 7081
		[DispId(1746)]
		float MarginLeft { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x06001BAA RID: 7082
		// (set) Token: 0x06001BAB RID: 7083
		[DispId(1747)]
		float MarginRight { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x06001BAC RID: 7084
		// (set) Token: 0x06001BAD RID: 7085
		[DispId(1748)]
		float MarginTop { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x06001BAE RID: 7086
		// (set) Token: 0x06001BAF RID: 7087
		[DispId(134)]
		MsoTextOrientation Orientation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001BB0 RID: 7088
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Characters Characters([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Start, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x06001BB1 RID: 7089
		// (set) Token: 0x06001BB2 RID: 7090
		[DispId(136)]
		XlHAlign HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x06001BB3 RID: 7091
		// (set) Token: 0x06001BB4 RID: 7092
		[DispId(137)]
		XlVAlign VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x06001BB5 RID: 7093
		// (set) Token: 0x06001BB6 RID: 7094
		[DispId(614)]
		bool AutoSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x06001BB7 RID: 7095
		// (set) Token: 0x06001BB8 RID: 7096
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06001BB9 RID: 7097
		// (set) Token: 0x06001BBA RID: 7098
		[DispId(1749)]
		bool AutoMargins { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}

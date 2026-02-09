using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000115 RID: 277
	[Guid("00020885-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface IScrollBar
	{
		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06000C96 RID: 3222
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06000C97 RID: 3223
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06000C98 RID: 3224
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06000C99 RID: 3225
		[DispId(615)]
		Range BottomRightCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000C9A RID: 3226
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BringToFront();

		// Token: 0x06000C9B RID: 3227
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x06000C9C RID: 3228
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x06000C9D RID: 3229
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut();

		// Token: 0x06000C9E RID: 3230
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06000C9F RID: 3231
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Duplicate();

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06000CA0 RID: 3232
		// (set) Token: 0x06000CA1 RID: 3233
		[DispId(600)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06000CA2 RID: 3234
		// (set) Token: 0x06000CA3 RID: 3235
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06000CA4 RID: 3236
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06000CA5 RID: 3237
		// (set) Token: 0x06000CA6 RID: 3238
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06000CA7 RID: 3239
		// (set) Token: 0x06000CA8 RID: 3240
		[DispId(269)]
		bool Locked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06000CA9 RID: 3241
		// (set) Token: 0x06000CAA RID: 3242
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06000CAB RID: 3243
		// (set) Token: 0x06000CAC RID: 3244
		[DispId(596)]
		string OnAction { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06000CAD RID: 3245
		// (set) Token: 0x06000CAE RID: 3246
		[DispId(617)]
		object Placement { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06000CAF RID: 3247
		// (set) Token: 0x06000CB0 RID: 3248
		[DispId(618)]
		bool PrintObject { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000CB1 RID: 3249
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06000CB2 RID: 3250
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SendToBack();

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06000CB3 RID: 3251
		// (set) Token: 0x06000CB4 RID: 3252
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06000CB5 RID: 3253
		[DispId(620)]
		Range TopLeftCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06000CB6 RID: 3254
		// (set) Token: 0x06000CB7 RID: 3255
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06000CB8 RID: 3256
		// (set) Token: 0x06000CB9 RID: 3257
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06000CBA RID: 3258
		[DispId(622)]
		int ZOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06000CBB RID: 3259
		[DispId(1528)]
		ShapeRange ShapeRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06000CBC RID: 3260
		// (set) Token: 0x06000CBD RID: 3261
		[DispId(0)]
		[IndexerName("_Default")]
		int _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06000CBE RID: 3262
		// (set) Token: 0x06000CBF RID: 3263
		[DispId(1122)]
		bool Display3DShading { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06000CC0 RID: 3264
		// (set) Token: 0x06000CC1 RID: 3265
		[DispId(1058)]
		string LinkedCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06000CC2 RID: 3266
		// (set) Token: 0x06000CC3 RID: 3267
		[DispId(842)]
		int Max { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06000CC4 RID: 3268
		// (set) Token: 0x06000CC5 RID: 3269
		[DispId(843)]
		int Min { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06000CC6 RID: 3270
		// (set) Token: 0x06000CC7 RID: 3271
		[DispId(844)]
		int SmallChange { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06000CC8 RID: 3272
		// (set) Token: 0x06000CC9 RID: 3273
		[DispId(6)]
		int Value { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06000CCA RID: 3274
		// (set) Token: 0x06000CCB RID: 3275
		[DispId(845)]
		int LargeChange { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}

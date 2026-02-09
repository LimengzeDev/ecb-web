using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000263 RID: 611
	[InterfaceType(2)]
	[Guid("000208CB-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface PlotArea
	{
		// Token: 0x170019FB RID: 6651
		// (get) Token: 0x0600347F RID: 13439
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170019FC RID: 6652
		// (get) Token: 0x06003480 RID: 13440
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170019FD RID: 6653
		// (get) Token: 0x06003481 RID: 13441
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170019FE RID: 6654
		// (get) Token: 0x06003482 RID: 13442
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003483 RID: 13443
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170019FF RID: 6655
		// (get) Token: 0x06003484 RID: 13444
		[DispId(128)]
		Border Border { [DispId(128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003485 RID: 13445
		[DispId(112)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x17001A00 RID: 6656
		// (get) Token: 0x06003486 RID: 13446
		// (set) Token: 0x06003487 RID: 13447
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A01 RID: 6657
		// (get) Token: 0x06003488 RID: 13448
		[DispId(129)]
		Interior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A02 RID: 6658
		// (get) Token: 0x06003489 RID: 13449
		[DispId(1663)]
		ChartFillFormat Fill { [DispId(1663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A03 RID: 6659
		// (get) Token: 0x0600348A RID: 13450
		// (set) Token: 0x0600348B RID: 13451
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A04 RID: 6660
		// (get) Token: 0x0600348C RID: 13452
		// (set) Token: 0x0600348D RID: 13453
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A05 RID: 6661
		// (get) Token: 0x0600348E RID: 13454
		// (set) Token: 0x0600348F RID: 13455
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A06 RID: 6662
		// (get) Token: 0x06003490 RID: 13456
		[DispId(1667)]
		double InsideLeft { [DispId(1667)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A07 RID: 6663
		// (get) Token: 0x06003491 RID: 13457
		[DispId(1668)]
		double InsideTop { [DispId(1668)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A08 RID: 6664
		// (get) Token: 0x06003492 RID: 13458
		[DispId(1669)]
		double InsideWidth { [DispId(1669)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A09 RID: 6665
		// (get) Token: 0x06003493 RID: 13459
		[DispId(1670)]
		double InsideHeight { [DispId(1670)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }
	}
}

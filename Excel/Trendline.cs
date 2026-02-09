using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000257 RID: 599
	[InterfaceType(2)]
	[Guid("000208BE-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface Trendline
	{
		// Token: 0x170019A1 RID: 6561
		// (get) Token: 0x060033F5 RID: 13301
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170019A2 RID: 6562
		// (get) Token: 0x060033F6 RID: 13302
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170019A3 RID: 6563
		// (get) Token: 0x060033F7 RID: 13303
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170019A4 RID: 6564
		// (get) Token: 0x060033F8 RID: 13304
		// (set) Token: 0x060033F9 RID: 13305
		[DispId(185)]
		int Backward { [DispId(185)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(185)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170019A5 RID: 6565
		// (get) Token: 0x060033FA RID: 13306
		[DispId(128)]
		Border Border { [DispId(128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060033FB RID: 13307
		[DispId(112)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x170019A6 RID: 6566
		// (get) Token: 0x060033FC RID: 13308
		[DispId(158)]
		DataLabel DataLabel { [DispId(158)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060033FD RID: 13309
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x170019A7 RID: 6567
		// (get) Token: 0x060033FE RID: 13310
		// (set) Token: 0x060033FF RID: 13311
		[DispId(190)]
		bool DisplayEquation { [DispId(190)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(190)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170019A8 RID: 6568
		// (get) Token: 0x06003400 RID: 13312
		// (set) Token: 0x06003401 RID: 13313
		[DispId(189)]
		bool DisplayRSquared { [DispId(189)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(189)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170019A9 RID: 6569
		// (get) Token: 0x06003402 RID: 13314
		// (set) Token: 0x06003403 RID: 13315
		[DispId(191)]
		int Forward { [DispId(191)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(191)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170019AA RID: 6570
		// (get) Token: 0x06003404 RID: 13316
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170019AB RID: 6571
		// (get) Token: 0x06003405 RID: 13317
		// (set) Token: 0x06003406 RID: 13318
		[DispId(186)]
		double Intercept { [DispId(186)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(186)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170019AC RID: 6572
		// (get) Token: 0x06003407 RID: 13319
		// (set) Token: 0x06003408 RID: 13320
		[DispId(187)]
		bool InterceptIsAuto { [DispId(187)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(187)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170019AD RID: 6573
		// (get) Token: 0x06003409 RID: 13321
		// (set) Token: 0x0600340A RID: 13322
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170019AE RID: 6574
		// (get) Token: 0x0600340B RID: 13323
		// (set) Token: 0x0600340C RID: 13324
		[DispId(188)]
		bool NameIsAuto { [DispId(188)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(188)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170019AF RID: 6575
		// (get) Token: 0x0600340D RID: 13325
		// (set) Token: 0x0600340E RID: 13326
		[DispId(192)]
		int Order { [DispId(192)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(192)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170019B0 RID: 6576
		// (get) Token: 0x0600340F RID: 13327
		// (set) Token: 0x06003410 RID: 13328
		[DispId(184)]
		int Period { [DispId(184)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(184)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003411 RID: 13329
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170019B1 RID: 6577
		// (get) Token: 0x06003412 RID: 13330
		// (set) Token: 0x06003413 RID: 13331
		[DispId(108)]
		XlTrendlineType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200005A RID: 90
	[TypeLibType(4304)]
	[Guid("000C0314-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FillFormat : _IMsoDispObj
	{
		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000283 RID: 643
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000284 RID: 644
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000285 RID: 645
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000286 RID: 646
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Background();

		// Token: 0x06000287 RID: 647
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OneColorGradient([In] MsoGradientStyle Style, [In] int Variant, [In] float Degree);

		// Token: 0x06000288 RID: 648
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Patterned([In] MsoPatternType Pattern);

		// Token: 0x06000289 RID: 649
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetGradient([In] MsoGradientStyle Style, [In] int Variant, [In] MsoPresetGradientType PresetGradientType);

		// Token: 0x0600028A RID: 650
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetTextured([In] MsoPresetTexture PresetTexture);

		// Token: 0x0600028B RID: 651
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Solid();

		// Token: 0x0600028C RID: 652
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TwoColorGradient([In] MsoGradientStyle Style, [In] int Variant);

		// Token: 0x0600028D RID: 653
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UserPicture([MarshalAs(UnmanagedType.BStr)] [In] string PictureFile);

		// Token: 0x0600028E RID: 654
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UserTextured([MarshalAs(UnmanagedType.BStr)] [In] string TextureFile);

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600028F RID: 655
		// (set) Token: 0x06000290 RID: 656
		[DispId(100)]
		ColorFormat BackColor { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000291 RID: 657
		// (set) Token: 0x06000292 RID: 658
		[DispId(101)]
		ColorFormat ForeColor { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000293 RID: 659
		[DispId(102)]
		MsoGradientColorType GradientColorType { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000294 RID: 660
		[DispId(103)]
		float GradientDegree { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000295 RID: 661
		[DispId(104)]
		MsoGradientStyle GradientStyle { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000296 RID: 662
		[DispId(105)]
		int GradientVariant { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000297 RID: 663
		[DispId(106)]
		MsoPatternType Pattern { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000298 RID: 664
		[DispId(107)]
		MsoPresetGradientType PresetGradientType { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000299 RID: 665
		[DispId(108)]
		MsoPresetTexture PresetTexture { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600029A RID: 666
		[DispId(109)]
		string TextureName { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x0600029B RID: 667
		[DispId(110)]
		MsoTextureType TextureType { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600029C RID: 668
		// (set) Token: 0x0600029D RID: 669
		[DispId(111)]
		float Transparency { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600029E RID: 670
		[DispId(112)]
		MsoFillType Type { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600029F RID: 671
		// (set) Token: 0x060002A0 RID: 672
		[DispId(113)]
		MsoTriState Visible { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060002A1 RID: 673
		[DispId(114)]
		GradientStops GradientStops { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060002A2 RID: 674
		// (set) Token: 0x060002A3 RID: 675
		[DispId(115)]
		float TextureOffsetX { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060002A4 RID: 676
		// (set) Token: 0x060002A5 RID: 677
		[DispId(116)]
		float TextureOffsetY { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060002A6 RID: 678
		// (set) Token: 0x060002A7 RID: 679
		[DispId(117)]
		MsoTextureAlignment TextureAlignment { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060002A8 RID: 680
		// (set) Token: 0x060002A9 RID: 681
		[DispId(118)]
		float TextureHorizontalScale { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060002AA RID: 682
		// (set) Token: 0x060002AB RID: 683
		[DispId(119)]
		float TextureVerticalScale { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060002AC RID: 684
		// (set) Token: 0x060002AD RID: 685
		[DispId(120)]
		MsoTriState TextureTile { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060002AE RID: 686
		// (set) Token: 0x060002AF RID: 687
		[DispId(121)]
		MsoTriState RotateWithObject { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060002B0 RID: 688
		[DispId(122)]
		PictureEffects PictureEffects { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060002B1 RID: 689
		// (set) Token: 0x060002B2 RID: 690
		[DispId(123)]
		float GradientAngle { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}

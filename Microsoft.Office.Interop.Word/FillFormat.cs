using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000173 RID: 371
	[TypeLibType(4288)]
	[Guid("000209C8-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FillFormat
	{
		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x060012B3 RID: 4787
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x060012B4 RID: 4788
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x060012B5 RID: 4789
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x060012B6 RID: 4790
		[DispId(100)]
		ColorFormat BackColor { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x060012B7 RID: 4791
		[DispId(101)]
		ColorFormat ForeColor { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x060012B8 RID: 4792
		[DispId(102)]
		MsoGradientColorType GradientColorType { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x060012B9 RID: 4793
		[DispId(103)]
		float GradientDegree { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x060012BA RID: 4794
		[DispId(104)]
		MsoGradientStyle GradientStyle { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x060012BB RID: 4795
		[DispId(105)]
		int GradientVariant { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x060012BC RID: 4796
		[DispId(106)]
		MsoPatternType Pattern { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x060012BD RID: 4797
		[DispId(107)]
		MsoPresetGradientType PresetGradientType { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x060012BE RID: 4798
		[DispId(108)]
		MsoPresetTexture PresetTexture { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x060012BF RID: 4799
		[DispId(109)]
		string TextureName { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x060012C0 RID: 4800
		[DispId(110)]
		MsoTextureType TextureType { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x060012C1 RID: 4801
		// (set) Token: 0x060012C2 RID: 4802
		[DispId(111)]
		float Transparency { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x060012C3 RID: 4803
		[DispId(112)]
		MsoFillType Type { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x060012C4 RID: 4804
		// (set) Token: 0x060012C5 RID: 4805
		[DispId(113)]
		MsoTriState Visible { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060012C6 RID: 4806
		[TypeLibFunc(64)]
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Background();

		// Token: 0x060012C7 RID: 4807
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OneColorGradient([In] MsoGradientStyle Style, [In] int Variant, [In] float Degree);

		// Token: 0x060012C8 RID: 4808
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Patterned([In] MsoPatternType Pattern);

		// Token: 0x060012C9 RID: 4809
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetGradient([In] MsoGradientStyle Style, [In] int Variant, [In] MsoPresetGradientType PresetGradientType);

		// Token: 0x060012CA RID: 4810
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetTextured([In] MsoPresetTexture PresetTexture);

		// Token: 0x060012CB RID: 4811
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Solid();

		// Token: 0x060012CC RID: 4812
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TwoColorGradient([In] MsoGradientStyle Style, [In] int Variant);

		// Token: 0x060012CD RID: 4813
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UserPicture([MarshalAs(UnmanagedType.BStr)] [In] string PictureFile);

		// Token: 0x060012CE RID: 4814
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UserTextured([MarshalAs(UnmanagedType.BStr)] [In] string TextureFile);
	}
}

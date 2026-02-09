using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x0200015C RID: 348
	[Guid("00024435-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IChartFillFormat
	{
		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x060017B5 RID: 6069
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x060017B6 RID: 6070
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x060017B7 RID: 6071
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060017B8 RID: 6072
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OneColorGradient([In] MsoGradientStyle Style, [In] int Variant, [In] float Degree);

		// Token: 0x060017B9 RID: 6073
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TwoColorGradient([In] MsoGradientStyle Style, [In] int Variant);

		// Token: 0x060017BA RID: 6074
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetTextured([In] MsoPresetTexture PresetTexture);

		// Token: 0x060017BB RID: 6075
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Solid();

		// Token: 0x060017BC RID: 6076
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Patterned([In] MsoPatternType Pattern);

		// Token: 0x060017BD RID: 6077
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UserPicture([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PictureFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PictureFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PictureStackUnit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PicturePlacement);

		// Token: 0x060017BE RID: 6078
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UserTextured([MarshalAs(UnmanagedType.BStr)] [In] string TextureFile);

		// Token: 0x060017BF RID: 6079
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetGradient([In] MsoGradientStyle Style, [In] int Variant, [In] MsoPresetGradientType PresetGradientType);

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x060017C0 RID: 6080
		[DispId(1638)]
		ChartColorFormat BackColor { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x060017C1 RID: 6081
		[DispId(1639)]
		ChartColorFormat ForeColor { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x060017C2 RID: 6082
		[DispId(1640)]
		MsoGradientColorType GradientColorType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x060017C3 RID: 6083
		[DispId(1641)]
		float GradientDegree { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x060017C4 RID: 6084
		[DispId(1642)]
		MsoGradientStyle GradientStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x060017C5 RID: 6085
		[DispId(1643)]
		int GradientVariant { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x060017C6 RID: 6086
		[DispId(95)]
		MsoPatternType Pattern { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x060017C7 RID: 6087
		[DispId(1637)]
		MsoPresetGradientType PresetGradientType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x060017C8 RID: 6088
		[DispId(1626)]
		MsoPresetTexture PresetTexture { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x060017C9 RID: 6089
		[DispId(1644)]
		string TextureName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x060017CA RID: 6090
		[DispId(1645)]
		MsoTextureType TextureType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x060017CB RID: 6091
		[DispId(108)]
		MsoFillType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x060017CC RID: 6092
		// (set) Token: 0x060017CD RID: 6093
		[DispId(558)]
		MsoTriState Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}

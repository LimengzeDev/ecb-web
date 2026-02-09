using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000245 RID: 581
	[Guid("00024435-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface ChartFillFormat
	{
		// Token: 0x17001866 RID: 6246
		// (get) Token: 0x060031C8 RID: 12744
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001867 RID: 6247
		// (get) Token: 0x060031C9 RID: 12745
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001868 RID: 6248
		// (get) Token: 0x060031CA RID: 12746
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060031CB RID: 12747
		[DispId(1621)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void OneColorGradient([In] MsoGradientStyle Style, [In] int Variant, [In] float Degree);

		// Token: 0x060031CC RID: 12748
		[DispId(1624)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void TwoColorGradient([In] MsoGradientStyle Style, [In] int Variant);

		// Token: 0x060031CD RID: 12749
		[DispId(1625)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PresetTextured([In] MsoPresetTexture PresetTexture);

		// Token: 0x060031CE RID: 12750
		[DispId(1627)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Solid();

		// Token: 0x060031CF RID: 12751
		[DispId(1628)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Patterned([In] MsoPatternType Pattern);

		// Token: 0x060031D0 RID: 12752
		[DispId(1629)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void UserPicture([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PictureFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PictureFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PictureStackUnit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PicturePlacement);

		// Token: 0x060031D1 RID: 12753
		[DispId(1634)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void UserTextured([MarshalAs(UnmanagedType.BStr)] [In] string TextureFile);

		// Token: 0x060031D2 RID: 12754
		[DispId(1636)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PresetGradient([In] MsoGradientStyle Style, [In] int Variant, [In] MsoPresetGradientType PresetGradientType);

		// Token: 0x17001869 RID: 6249
		// (get) Token: 0x060031D3 RID: 12755
		[DispId(1638)]
		ChartColorFormat BackColor { [DispId(1638)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700186A RID: 6250
		// (get) Token: 0x060031D4 RID: 12756
		[DispId(1639)]
		ChartColorFormat ForeColor { [DispId(1639)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700186B RID: 6251
		// (get) Token: 0x060031D5 RID: 12757
		[DispId(1640)]
		MsoGradientColorType GradientColorType { [DispId(1640)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700186C RID: 6252
		// (get) Token: 0x060031D6 RID: 12758
		[DispId(1641)]
		float GradientDegree { [DispId(1641)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700186D RID: 6253
		// (get) Token: 0x060031D7 RID: 12759
		[DispId(1642)]
		MsoGradientStyle GradientStyle { [DispId(1642)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700186E RID: 6254
		// (get) Token: 0x060031D8 RID: 12760
		[DispId(1643)]
		int GradientVariant { [DispId(1643)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700186F RID: 6255
		// (get) Token: 0x060031D9 RID: 12761
		[DispId(95)]
		MsoPatternType Pattern { [DispId(95)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001870 RID: 6256
		// (get) Token: 0x060031DA RID: 12762
		[DispId(1637)]
		MsoPresetGradientType PresetGradientType { [DispId(1637)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001871 RID: 6257
		// (get) Token: 0x060031DB RID: 12763
		[DispId(1626)]
		MsoPresetTexture PresetTexture { [DispId(1626)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001872 RID: 6258
		// (get) Token: 0x060031DC RID: 12764
		[DispId(1644)]
		string TextureName { [DispId(1644)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001873 RID: 6259
		// (get) Token: 0x060031DD RID: 12765
		[DispId(1645)]
		MsoTextureType TextureType { [DispId(1645)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001874 RID: 6260
		// (get) Token: 0x060031DE RID: 12766
		[DispId(108)]
		MsoFillType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001875 RID: 6261
		// (get) Token: 0x060031DF RID: 12767
		// (set) Token: 0x060031E0 RID: 12768
		[DispId(558)]
		MsoTriState Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}

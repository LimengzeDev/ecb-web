using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001D4 RID: 468
	[ClassInterface(0)]
	[Guid("000209F5-0000-0000-C000-000000000046")]
	[TypeLibType(2)]
	[ComImport]
	public class FontClass : _Font, Font
	{
		// Token: 0x060017A1 RID: 6049
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern FontClass();

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x060017A2 RID: 6050
		[DispId(1000)]
		public virtual extern Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x060017A3 RID: 6051
		[DispId(1001)]
		public virtual extern int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x060017A4 RID: 6052
		[DispId(1002)]
		public virtual extern object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x060017A5 RID: 6053
		[DispId(10)]
		public virtual extern Font Duplicate { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x060017A6 RID: 6054
		// (set) Token: 0x060017A7 RID: 6055
		[DispId(130)]
		public virtual extern int Bold { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x060017A8 RID: 6056
		// (set) Token: 0x060017A9 RID: 6057
		[DispId(131)]
		public virtual extern int Italic { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x060017AA RID: 6058
		// (set) Token: 0x060017AB RID: 6059
		[DispId(132)]
		public virtual extern int Hidden { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x060017AC RID: 6060
		// (set) Token: 0x060017AD RID: 6061
		[DispId(133)]
		public virtual extern int SmallCaps { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x060017AE RID: 6062
		// (set) Token: 0x060017AF RID: 6063
		[DispId(134)]
		public virtual extern int AllCaps { [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x060017B0 RID: 6064
		// (set) Token: 0x060017B1 RID: 6065
		[DispId(135)]
		public virtual extern int StrikeThrough { [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x060017B2 RID: 6066
		// (set) Token: 0x060017B3 RID: 6067
		[DispId(136)]
		public virtual extern int DoubleStrikeThrough { [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x060017B4 RID: 6068
		// (set) Token: 0x060017B5 RID: 6069
		[DispId(137)]
		public virtual extern WdColorIndex ColorIndex { [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x060017B6 RID: 6070
		// (set) Token: 0x060017B7 RID: 6071
		[DispId(138)]
		public virtual extern int Subscript { [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x060017B8 RID: 6072
		// (set) Token: 0x060017B9 RID: 6073
		[DispId(139)]
		public virtual extern int Superscript { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x060017BA RID: 6074
		// (set) Token: 0x060017BB RID: 6075
		[DispId(140)]
		public virtual extern WdUnderline Underline { [DispId(140)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(140)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x060017BC RID: 6076
		// (set) Token: 0x060017BD RID: 6077
		[DispId(141)]
		public virtual extern float Size { [DispId(141)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(141)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x060017BE RID: 6078
		// (set) Token: 0x060017BF RID: 6079
		[DispId(142)]
		public virtual extern string Name { [DispId(142)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(142)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x060017C0 RID: 6080
		// (set) Token: 0x060017C1 RID: 6081
		[DispId(143)]
		public virtual extern int Position { [DispId(143)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(143)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x060017C2 RID: 6082
		// (set) Token: 0x060017C3 RID: 6083
		[DispId(144)]
		public virtual extern float Spacing { [DispId(144)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(144)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x060017C4 RID: 6084
		// (set) Token: 0x060017C5 RID: 6085
		[DispId(145)]
		public virtual extern int Scaling { [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x060017C6 RID: 6086
		// (set) Token: 0x060017C7 RID: 6087
		[DispId(146)]
		public virtual extern int Shadow { [DispId(146)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(146)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x060017C8 RID: 6088
		// (set) Token: 0x060017C9 RID: 6089
		[DispId(147)]
		public virtual extern int Outline { [DispId(147)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(147)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x060017CA RID: 6090
		// (set) Token: 0x060017CB RID: 6091
		[DispId(148)]
		public virtual extern int Emboss { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x060017CC RID: 6092
		// (set) Token: 0x060017CD RID: 6093
		[DispId(149)]
		public virtual extern float Kerning { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x060017CE RID: 6094
		// (set) Token: 0x060017CF RID: 6095
		[DispId(150)]
		public virtual extern int Engrave { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x060017D0 RID: 6096
		// (set) Token: 0x060017D1 RID: 6097
		[DispId(151)]
		public virtual extern WdAnimation Animation { [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x060017D2 RID: 6098
		// (set) Token: 0x060017D3 RID: 6099
		[DispId(1100)]
		public virtual extern Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x060017D4 RID: 6100
		[DispId(153)]
		public virtual extern Shading Shading { [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C03 RID: 3075
		// (get) Token: 0x060017D5 RID: 6101
		// (set) Token: 0x060017D6 RID: 6102
		[DispId(154)]
		public virtual extern WdEmphasisMark EmphasisMark { [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C04 RID: 3076
		// (get) Token: 0x060017D7 RID: 6103
		// (set) Token: 0x060017D8 RID: 6104
		[DispId(155)]
		public virtual extern bool DisableCharacterSpaceGrid { [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x060017D9 RID: 6105
		// (set) Token: 0x060017DA RID: 6106
		[DispId(156)]
		public virtual extern string NameFarEast { [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x060017DB RID: 6107
		// (set) Token: 0x060017DC RID: 6108
		[DispId(157)]
		public virtual extern string NameAscii { [DispId(157)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(157)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x060017DD RID: 6109
		// (set) Token: 0x060017DE RID: 6110
		[DispId(158)]
		public virtual extern string NameOther { [DispId(158)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(158)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060017DF RID: 6111
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Grow();

		// Token: 0x060017E0 RID: 6112
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Shrink();

		// Token: 0x060017E1 RID: 6113
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reset();

		// Token: 0x060017E2 RID: 6114
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetAsTemplateDefault();

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x060017E3 RID: 6115
		// (set) Token: 0x060017E4 RID: 6116
		[DispId(159)]
		public virtual extern WdColor Color { [DispId(159)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(159)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x060017E5 RID: 6117
		// (set) Token: 0x060017E6 RID: 6118
		[DispId(160)]
		public virtual extern int BoldBi { [DispId(160)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(160)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x060017E7 RID: 6119
		// (set) Token: 0x060017E8 RID: 6120
		[DispId(161)]
		public virtual extern int ItalicBi { [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x060017E9 RID: 6121
		// (set) Token: 0x060017EA RID: 6122
		[DispId(162)]
		public virtual extern float SizeBi { [DispId(162)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(162)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x060017EB RID: 6123
		// (set) Token: 0x060017EC RID: 6124
		[DispId(163)]
		public virtual extern string NameBi { [DispId(163)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(163)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x060017ED RID: 6125
		// (set) Token: 0x060017EE RID: 6126
		[DispId(164)]
		public virtual extern WdColorIndex ColorIndexBi { [DispId(164)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(164)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x060017EF RID: 6127
		// (set) Token: 0x060017F0 RID: 6128
		[DispId(165)]
		public virtual extern WdColor DiacriticColor { [DispId(165)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(165)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x060017F1 RID: 6129
		// (set) Token: 0x060017F2 RID: 6130
		[DispId(166)]
		public virtual extern WdColor UnderlineColor { [DispId(166)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(166)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}

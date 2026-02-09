using System;
using System.Drawing;
using System.Windows.Forms.VisualStyles;
using Microsoft.Win32;

namespace System.Windows.Forms
{
	// Token: 0x02000315 RID: 789
	public sealed class ProfessionalColors
	{
		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06002FB4 RID: 12212 RVA: 0x000DB5C2 File Offset: 0x000D97C2
		internal static ProfessionalColorTable ColorTable
		{
			get
			{
				if (ProfessionalColors.professionalColorTable == null)
				{
					ProfessionalColors.professionalColorTable = new ProfessionalColorTable();
				}
				return ProfessionalColors.professionalColorTable;
			}
		}

		// Token: 0x06002FB5 RID: 12213 RVA: 0x000DB5DA File Offset: 0x000D97DA
		static ProfessionalColors()
		{
			SystemEvents.UserPreferenceChanged += ProfessionalColors.OnUserPreferenceChanged;
			ProfessionalColors.SetScheme();
		}

		// Token: 0x06002FB6 RID: 12214 RVA: 0x000027DB File Offset: 0x000009DB
		private ProfessionalColors()
		{
		}

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06002FB7 RID: 12215 RVA: 0x000DB5F2 File Offset: 0x000D97F2
		internal static string ColorScheme
		{
			get
			{
				return ProfessionalColors.colorScheme;
			}
		}

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06002FB8 RID: 12216 RVA: 0x000DB5F9 File Offset: 0x000D97F9
		internal static object ColorFreshnessKey
		{
			get
			{
				return ProfessionalColors.colorFreshnessKey;
			}
		}

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06002FB9 RID: 12217 RVA: 0x000DB600 File Offset: 0x000D9800
		[SRDescription("ProfessionalColorsButtonSelectedHighlightDescr")]
		public static Color ButtonSelectedHighlight
		{
			get
			{
				return ProfessionalColors.ColorTable.ButtonSelectedHighlight;
			}
		}

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06002FBA RID: 12218 RVA: 0x000DB60C File Offset: 0x000D980C
		[SRDescription("ProfessionalColorsButtonSelectedHighlightBorderDescr")]
		public static Color ButtonSelectedHighlightBorder
		{
			get
			{
				return ProfessionalColors.ColorTable.ButtonSelectedHighlightBorder;
			}
		}

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x06002FBB RID: 12219 RVA: 0x000DB618 File Offset: 0x000D9818
		[SRDescription("ProfessionalColorsButtonPressedHighlightDescr")]
		public static Color ButtonPressedHighlight
		{
			get
			{
				return ProfessionalColors.ColorTable.ButtonPressedHighlight;
			}
		}

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x06002FBC RID: 12220 RVA: 0x000DB624 File Offset: 0x000D9824
		[SRDescription("ProfessionalColorsButtonPressedHighlightBorderDescr")]
		public static Color ButtonPressedHighlightBorder
		{
			get
			{
				return ProfessionalColors.ColorTable.ButtonPressedHighlightBorder;
			}
		}

		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x06002FBD RID: 12221 RVA: 0x000DB630 File Offset: 0x000D9830
		[SRDescription("ProfessionalColorsButtonCheckedHighlightDescr")]
		public static Color ButtonCheckedHighlight
		{
			get
			{
				return ProfessionalColors.ColorTable.ButtonCheckedHighlight;
			}
		}

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x06002FBE RID: 12222 RVA: 0x000DB63C File Offset: 0x000D983C
		[SRDescription("ProfessionalColorsButtonCheckedHighlightBorderDescr")]
		public static Color ButtonCheckedHighlightBorder
		{
			get
			{
				return ProfessionalColors.ColorTable.ButtonCheckedHighlightBorder;
			}
		}

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x06002FBF RID: 12223 RVA: 0x000DB648 File Offset: 0x000D9848
		[SRDescription("ProfessionalColorsButtonPressedBorderDescr")]
		public static Color ButtonPressedBorder
		{
			get
			{
				return ProfessionalColors.ColorTable.ButtonPressedBorder;
			}
		}

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x06002FC0 RID: 12224 RVA: 0x000DB654 File Offset: 0x000D9854
		[SRDescription("ProfessionalColorsButtonSelectedBorderDescr")]
		public static Color ButtonSelectedBorder
		{
			get
			{
				return ProfessionalColors.ColorTable.ButtonSelectedBorder;
			}
		}

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x06002FC1 RID: 12225 RVA: 0x000DB660 File Offset: 0x000D9860
		[SRDescription("ProfessionalColorsButtonCheckedGradientBeginDescr")]
		public static Color ButtonCheckedGradientBegin
		{
			get
			{
				return ProfessionalColors.ColorTable.ButtonCheckedGradientBegin;
			}
		}

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x06002FC2 RID: 12226 RVA: 0x000DB66C File Offset: 0x000D986C
		[SRDescription("ProfessionalColorsButtonCheckedGradientMiddleDescr")]
		public static Color ButtonCheckedGradientMiddle
		{
			get
			{
				return ProfessionalColors.ColorTable.ButtonCheckedGradientMiddle;
			}
		}

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x06002FC3 RID: 12227 RVA: 0x000DB678 File Offset: 0x000D9878
		[SRDescription("ProfessionalColorsButtonCheckedGradientEndDescr")]
		public static Color ButtonCheckedGradientEnd
		{
			get
			{
				return ProfessionalColors.ColorTable.ButtonCheckedGradientEnd;
			}
		}

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x06002FC4 RID: 12228 RVA: 0x000DB684 File Offset: 0x000D9884
		[SRDescription("ProfessionalColorsButtonSelectedGradientBeginDescr")]
		public static Color ButtonSelectedGradientBegin
		{
			get
			{
				return ProfessionalColors.ColorTable.ButtonSelectedGradientBegin;
			}
		}

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x06002FC5 RID: 12229 RVA: 0x000DB690 File Offset: 0x000D9890
		[SRDescription("ProfessionalColorsButtonSelectedGradientMiddleDescr")]
		public static Color ButtonSelectedGradientMiddle
		{
			get
			{
				return ProfessionalColors.ColorTable.ButtonSelectedGradientMiddle;
			}
		}

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x06002FC6 RID: 12230 RVA: 0x000DB69C File Offset: 0x000D989C
		[SRDescription("ProfessionalColorsButtonSelectedGradientEndDescr")]
		public static Color ButtonSelectedGradientEnd
		{
			get
			{
				return ProfessionalColors.ColorTable.ButtonSelectedGradientEnd;
			}
		}

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x06002FC7 RID: 12231 RVA: 0x000DB6A8 File Offset: 0x000D98A8
		[SRDescription("ProfessionalColorsButtonPressedGradientBeginDescr")]
		public static Color ButtonPressedGradientBegin
		{
			get
			{
				return ProfessionalColors.ColorTable.ButtonPressedGradientBegin;
			}
		}

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x06002FC8 RID: 12232 RVA: 0x000DB6B4 File Offset: 0x000D98B4
		[SRDescription("ProfessionalColorsButtonPressedGradientMiddleDescr")]
		public static Color ButtonPressedGradientMiddle
		{
			get
			{
				return ProfessionalColors.ColorTable.ButtonPressedGradientMiddle;
			}
		}

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x06002FC9 RID: 12233 RVA: 0x000DB6C0 File Offset: 0x000D98C0
		[SRDescription("ProfessionalColorsButtonPressedGradientEndDescr")]
		public static Color ButtonPressedGradientEnd
		{
			get
			{
				return ProfessionalColors.ColorTable.ButtonPressedGradientEnd;
			}
		}

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x06002FCA RID: 12234 RVA: 0x000DB6CC File Offset: 0x000D98CC
		[SRDescription("ProfessionalColorsCheckBackgroundDescr")]
		public static Color CheckBackground
		{
			get
			{
				return ProfessionalColors.ColorTable.CheckBackground;
			}
		}

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x06002FCB RID: 12235 RVA: 0x000DB6D8 File Offset: 0x000D98D8
		[SRDescription("ProfessionalColorsCheckSelectedBackgroundDescr")]
		public static Color CheckSelectedBackground
		{
			get
			{
				return ProfessionalColors.ColorTable.CheckSelectedBackground;
			}
		}

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x06002FCC RID: 12236 RVA: 0x000DB6E4 File Offset: 0x000D98E4
		[SRDescription("ProfessionalColorsCheckPressedBackgroundDescr")]
		public static Color CheckPressedBackground
		{
			get
			{
				return ProfessionalColors.ColorTable.CheckPressedBackground;
			}
		}

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x06002FCD RID: 12237 RVA: 0x000DB6F0 File Offset: 0x000D98F0
		[SRDescription("ProfessionalColorsGripDarkDescr")]
		public static Color GripDark
		{
			get
			{
				return ProfessionalColors.ColorTable.GripDark;
			}
		}

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x06002FCE RID: 12238 RVA: 0x000DB6FC File Offset: 0x000D98FC
		[SRDescription("ProfessionalColorsGripLightDescr")]
		public static Color GripLight
		{
			get
			{
				return ProfessionalColors.ColorTable.GripLight;
			}
		}

		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x06002FCF RID: 12239 RVA: 0x000DB708 File Offset: 0x000D9908
		[SRDescription("ProfessionalColorsImageMarginGradientBeginDescr")]
		public static Color ImageMarginGradientBegin
		{
			get
			{
				return ProfessionalColors.ColorTable.ImageMarginGradientBegin;
			}
		}

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x06002FD0 RID: 12240 RVA: 0x000DB714 File Offset: 0x000D9914
		[SRDescription("ProfessionalColorsImageMarginGradientMiddleDescr")]
		public static Color ImageMarginGradientMiddle
		{
			get
			{
				return ProfessionalColors.ColorTable.ImageMarginGradientMiddle;
			}
		}

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x06002FD1 RID: 12241 RVA: 0x000DB720 File Offset: 0x000D9920
		[SRDescription("ProfessionalColorsImageMarginGradientEndDescr")]
		public static Color ImageMarginGradientEnd
		{
			get
			{
				return ProfessionalColors.ColorTable.ImageMarginGradientEnd;
			}
		}

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x06002FD2 RID: 12242 RVA: 0x000DB72C File Offset: 0x000D992C
		[SRDescription("ProfessionalColorsImageMarginRevealedGradientBeginDescr")]
		public static Color ImageMarginRevealedGradientBegin
		{
			get
			{
				return ProfessionalColors.ColorTable.ImageMarginRevealedGradientBegin;
			}
		}

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x06002FD3 RID: 12243 RVA: 0x000DB738 File Offset: 0x000D9938
		[SRDescription("ProfessionalColorsImageMarginRevealedGradientMiddleDescr")]
		public static Color ImageMarginRevealedGradientMiddle
		{
			get
			{
				return ProfessionalColors.ColorTable.ImageMarginRevealedGradientMiddle;
			}
		}

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x06002FD4 RID: 12244 RVA: 0x000DB744 File Offset: 0x000D9944
		[SRDescription("ProfessionalColorsImageMarginRevealedGradientEndDescr")]
		public static Color ImageMarginRevealedGradientEnd
		{
			get
			{
				return ProfessionalColors.ColorTable.ImageMarginRevealedGradientEnd;
			}
		}

		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x06002FD5 RID: 12245 RVA: 0x000DB750 File Offset: 0x000D9950
		[SRDescription("ProfessionalColorsMenuStripGradientBeginDescr")]
		public static Color MenuStripGradientBegin
		{
			get
			{
				return ProfessionalColors.ColorTable.MenuStripGradientBegin;
			}
		}

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x06002FD6 RID: 12246 RVA: 0x000DB75C File Offset: 0x000D995C
		[SRDescription("ProfessionalColorsMenuStripGradientEndDescr")]
		public static Color MenuStripGradientEnd
		{
			get
			{
				return ProfessionalColors.ColorTable.MenuStripGradientEnd;
			}
		}

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x06002FD7 RID: 12247 RVA: 0x000DB768 File Offset: 0x000D9968
		[SRDescription("ProfessionalColorsMenuBorderDescr")]
		public static Color MenuBorder
		{
			get
			{
				return ProfessionalColors.ColorTable.MenuBorder;
			}
		}

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x06002FD8 RID: 12248 RVA: 0x000DB774 File Offset: 0x000D9974
		[SRDescription("ProfessionalColorsMenuItemSelectedDescr")]
		public static Color MenuItemSelected
		{
			get
			{
				return ProfessionalColors.ColorTable.MenuItemSelected;
			}
		}

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x06002FD9 RID: 12249 RVA: 0x000DB780 File Offset: 0x000D9980
		[SRDescription("ProfessionalColorsMenuItemBorderDescr")]
		public static Color MenuItemBorder
		{
			get
			{
				return ProfessionalColors.ColorTable.MenuItemBorder;
			}
		}

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x06002FDA RID: 12250 RVA: 0x000DB78C File Offset: 0x000D998C
		[SRDescription("ProfessionalColorsMenuItemSelectedGradientBeginDescr")]
		public static Color MenuItemSelectedGradientBegin
		{
			get
			{
				return ProfessionalColors.ColorTable.MenuItemSelectedGradientBegin;
			}
		}

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x06002FDB RID: 12251 RVA: 0x000DB798 File Offset: 0x000D9998
		[SRDescription("ProfessionalColorsMenuItemSelectedGradientEndDescr")]
		public static Color MenuItemSelectedGradientEnd
		{
			get
			{
				return ProfessionalColors.ColorTable.MenuItemSelectedGradientEnd;
			}
		}

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x06002FDC RID: 12252 RVA: 0x000DB7A4 File Offset: 0x000D99A4
		[SRDescription("ProfessionalColorsMenuItemPressedGradientBeginDescr")]
		public static Color MenuItemPressedGradientBegin
		{
			get
			{
				return ProfessionalColors.ColorTable.MenuItemPressedGradientBegin;
			}
		}

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x06002FDD RID: 12253 RVA: 0x000DB7B0 File Offset: 0x000D99B0
		[SRDescription("ProfessionalColorsMenuItemPressedGradientMiddleDescr")]
		public static Color MenuItemPressedGradientMiddle
		{
			get
			{
				return ProfessionalColors.ColorTable.MenuItemPressedGradientMiddle;
			}
		}

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x06002FDE RID: 12254 RVA: 0x000DB7BC File Offset: 0x000D99BC
		[SRDescription("ProfessionalColorsMenuItemPressedGradientEndDescr")]
		public static Color MenuItemPressedGradientEnd
		{
			get
			{
				return ProfessionalColors.ColorTable.MenuItemPressedGradientEnd;
			}
		}

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x06002FDF RID: 12255 RVA: 0x000DB7C8 File Offset: 0x000D99C8
		[SRDescription("ProfessionalColorsRaftingContainerGradientBeginDescr")]
		public static Color RaftingContainerGradientBegin
		{
			get
			{
				return ProfessionalColors.ColorTable.RaftingContainerGradientBegin;
			}
		}

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x06002FE0 RID: 12256 RVA: 0x000DB7D4 File Offset: 0x000D99D4
		[SRDescription("ProfessionalColorsRaftingContainerGradientEndDescr")]
		public static Color RaftingContainerGradientEnd
		{
			get
			{
				return ProfessionalColors.ColorTable.RaftingContainerGradientEnd;
			}
		}

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x06002FE1 RID: 12257 RVA: 0x000DB7E0 File Offset: 0x000D99E0
		[SRDescription("ProfessionalColorsSeparatorDarkDescr")]
		public static Color SeparatorDark
		{
			get
			{
				return ProfessionalColors.ColorTable.SeparatorDark;
			}
		}

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x06002FE2 RID: 12258 RVA: 0x000DB7EC File Offset: 0x000D99EC
		[SRDescription("ProfessionalColorsSeparatorLightDescr")]
		public static Color SeparatorLight
		{
			get
			{
				return ProfessionalColors.ColorTable.SeparatorLight;
			}
		}

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x06002FE3 RID: 12259 RVA: 0x000DB7F8 File Offset: 0x000D99F8
		[SRDescription("ProfessionalColorsStatusStripGradientBeginDescr")]
		public static Color StatusStripGradientBegin
		{
			get
			{
				return ProfessionalColors.ColorTable.StatusStripGradientBegin;
			}
		}

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x06002FE4 RID: 12260 RVA: 0x000DB804 File Offset: 0x000D9A04
		[SRDescription("ProfessionalColorsStatusStripGradientEndDescr")]
		public static Color StatusStripGradientEnd
		{
			get
			{
				return ProfessionalColors.ColorTable.StatusStripGradientEnd;
			}
		}

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x06002FE5 RID: 12261 RVA: 0x000DB810 File Offset: 0x000D9A10
		[SRDescription("ProfessionalColorsToolStripBorderDescr")]
		public static Color ToolStripBorder
		{
			get
			{
				return ProfessionalColors.ColorTable.ToolStripBorder;
			}
		}

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06002FE6 RID: 12262 RVA: 0x000DB81C File Offset: 0x000D9A1C
		[SRDescription("ProfessionalColorsToolStripDropDownBackgroundDescr")]
		public static Color ToolStripDropDownBackground
		{
			get
			{
				return ProfessionalColors.ColorTable.ToolStripDropDownBackground;
			}
		}

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x06002FE7 RID: 12263 RVA: 0x000DB828 File Offset: 0x000D9A28
		[SRDescription("ProfessionalColorsToolStripGradientBeginDescr")]
		public static Color ToolStripGradientBegin
		{
			get
			{
				return ProfessionalColors.ColorTable.ToolStripGradientBegin;
			}
		}

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06002FE8 RID: 12264 RVA: 0x000DB834 File Offset: 0x000D9A34
		[SRDescription("ProfessionalColorsToolStripGradientMiddleDescr")]
		public static Color ToolStripGradientMiddle
		{
			get
			{
				return ProfessionalColors.ColorTable.ToolStripGradientMiddle;
			}
		}

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06002FE9 RID: 12265 RVA: 0x000DB840 File Offset: 0x000D9A40
		[SRDescription("ProfessionalColorsToolStripGradientEndDescr")]
		public static Color ToolStripGradientEnd
		{
			get
			{
				return ProfessionalColors.ColorTable.ToolStripGradientEnd;
			}
		}

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06002FEA RID: 12266 RVA: 0x000DB84C File Offset: 0x000D9A4C
		[SRDescription("ProfessionalColorsToolStripContentPanelGradientBeginDescr")]
		public static Color ToolStripContentPanelGradientBegin
		{
			get
			{
				return ProfessionalColors.ColorTable.ToolStripContentPanelGradientBegin;
			}
		}

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06002FEB RID: 12267 RVA: 0x000DB858 File Offset: 0x000D9A58
		[SRDescription("ProfessionalColorsToolStripContentPanelGradientEndDescr")]
		public static Color ToolStripContentPanelGradientEnd
		{
			get
			{
				return ProfessionalColors.ColorTable.ToolStripContentPanelGradientEnd;
			}
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x06002FEC RID: 12268 RVA: 0x000DB864 File Offset: 0x000D9A64
		[SRDescription("ProfessionalColorsToolStripPanelGradientBeginDescr")]
		public static Color ToolStripPanelGradientBegin
		{
			get
			{
				return ProfessionalColors.ColorTable.ToolStripPanelGradientBegin;
			}
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x06002FED RID: 12269 RVA: 0x000DB870 File Offset: 0x000D9A70
		[SRDescription("ProfessionalColorsToolStripPanelGradientEndDescr")]
		public static Color ToolStripPanelGradientEnd
		{
			get
			{
				return ProfessionalColors.ColorTable.ToolStripPanelGradientEnd;
			}
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x06002FEE RID: 12270 RVA: 0x000DB87C File Offset: 0x000D9A7C
		[SRDescription("ProfessionalColorsOverflowButtonGradientBeginDescr")]
		public static Color OverflowButtonGradientBegin
		{
			get
			{
				return ProfessionalColors.ColorTable.OverflowButtonGradientBegin;
			}
		}

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x06002FEF RID: 12271 RVA: 0x000DB888 File Offset: 0x000D9A88
		[SRDescription("ProfessionalColorsOverflowButtonGradientMiddleDescr")]
		public static Color OverflowButtonGradientMiddle
		{
			get
			{
				return ProfessionalColors.ColorTable.OverflowButtonGradientMiddle;
			}
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x06002FF0 RID: 12272 RVA: 0x000DB894 File Offset: 0x000D9A94
		[SRDescription("ProfessionalColorsOverflowButtonGradientEndDescr")]
		public static Color OverflowButtonGradientEnd
		{
			get
			{
				return ProfessionalColors.ColorTable.OverflowButtonGradientEnd;
			}
		}

		// Token: 0x06002FF1 RID: 12273 RVA: 0x000DB8A0 File Offset: 0x000D9AA0
		private static void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
		{
			ProfessionalColors.SetScheme();
			if (e.Category == UserPreferenceCategory.Color)
			{
				ProfessionalColors.colorFreshnessKey = new object();
			}
		}

		// Token: 0x06002FF2 RID: 12274 RVA: 0x000DB8BA File Offset: 0x000D9ABA
		private static void SetScheme()
		{
			if (VisualStyleRenderer.IsSupported)
			{
				ProfessionalColors.colorScheme = VisualStyleInformation.ColorScheme;
				return;
			}
			ProfessionalColors.colorScheme = null;
		}

		// Token: 0x04001D9F RID: 7583
		[ThreadStatic]
		private static ProfessionalColorTable professionalColorTable;

		// Token: 0x04001DA0 RID: 7584
		[ThreadStatic]
		private static string colorScheme;

		// Token: 0x04001DA1 RID: 7585
		[ThreadStatic]
		private static object colorFreshnessKey;
	}
}

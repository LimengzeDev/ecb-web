using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001D6 RID: 470
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("000209F4-0000-0000-C000-000000000046")]
	[ComImport]
	public class ParagraphFormatClass : _ParagraphFormat, ParagraphFormat
	{
		// Token: 0x060017F3 RID: 6131
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ParagraphFormatClass();

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x060017F4 RID: 6132
		[DispId(1000)]
		public virtual extern Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x060017F5 RID: 6133
		[DispId(1001)]
		public virtual extern int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x060017F6 RID: 6134
		[DispId(1002)]
		public virtual extern object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x060017F7 RID: 6135
		[DispId(10)]
		public virtual extern ParagraphFormat Duplicate { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x060017F8 RID: 6136
		// (set) Token: 0x060017F9 RID: 6137
		[DispId(100)]
		public virtual extern object Style { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x060017FA RID: 6138
		// (set) Token: 0x060017FB RID: 6139
		[DispId(101)]
		public virtual extern WdParagraphAlignment Alignment { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x060017FC RID: 6140
		// (set) Token: 0x060017FD RID: 6141
		[DispId(102)]
		public virtual extern int KeepTogether { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C17 RID: 3095
		// (get) Token: 0x060017FE RID: 6142
		// (set) Token: 0x060017FF RID: 6143
		[DispId(103)]
		public virtual extern int KeepWithNext { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x06001800 RID: 6144
		// (set) Token: 0x06001801 RID: 6145
		[DispId(104)]
		public virtual extern int PageBreakBefore { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x06001802 RID: 6146
		// (set) Token: 0x06001803 RID: 6147
		[DispId(105)]
		public virtual extern int NoLineNumber { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x06001804 RID: 6148
		// (set) Token: 0x06001805 RID: 6149
		[DispId(106)]
		public virtual extern float RightIndent { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x06001806 RID: 6150
		// (set) Token: 0x06001807 RID: 6151
		[DispId(107)]
		public virtual extern float LeftIndent { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x06001808 RID: 6152
		// (set) Token: 0x06001809 RID: 6153
		[DispId(108)]
		public virtual extern float FirstLineIndent { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x0600180A RID: 6154
		// (set) Token: 0x0600180B RID: 6155
		[DispId(109)]
		public virtual extern float LineSpacing { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x0600180C RID: 6156
		// (set) Token: 0x0600180D RID: 6157
		[DispId(110)]
		public virtual extern WdLineSpacing LineSpacingRule { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x0600180E RID: 6158
		// (set) Token: 0x0600180F RID: 6159
		[DispId(111)]
		public virtual extern float SpaceBefore { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x06001810 RID: 6160
		// (set) Token: 0x06001811 RID: 6161
		[DispId(112)]
		public virtual extern float SpaceAfter { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x06001812 RID: 6162
		// (set) Token: 0x06001813 RID: 6163
		[DispId(113)]
		public virtual extern int Hyphenation { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x06001814 RID: 6164
		// (set) Token: 0x06001815 RID: 6165
		[DispId(114)]
		public virtual extern int WidowControl { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x06001816 RID: 6166
		// (set) Token: 0x06001817 RID: 6167
		[DispId(117)]
		public virtual extern int FarEastLineBreakControl { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x06001818 RID: 6168
		// (set) Token: 0x06001819 RID: 6169
		[DispId(118)]
		public virtual extern int WordWrap { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x0600181A RID: 6170
		// (set) Token: 0x0600181B RID: 6171
		[DispId(119)]
		public virtual extern int HangingPunctuation { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x0600181C RID: 6172
		// (set) Token: 0x0600181D RID: 6173
		[DispId(120)]
		public virtual extern int HalfWidthPunctuationOnTopOfLine { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x0600181E RID: 6174
		// (set) Token: 0x0600181F RID: 6175
		[DispId(121)]
		public virtual extern int AddSpaceBetweenFarEastAndAlpha { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x06001820 RID: 6176
		// (set) Token: 0x06001821 RID: 6177
		[DispId(122)]
		public virtual extern int AddSpaceBetweenFarEastAndDigit { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x06001822 RID: 6178
		// (set) Token: 0x06001823 RID: 6179
		[DispId(123)]
		public virtual extern WdBaselineAlignment BaseLineAlignment { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x06001824 RID: 6180
		// (set) Token: 0x06001825 RID: 6181
		[DispId(124)]
		public virtual extern int AutoAdjustRightIndent { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x06001826 RID: 6182
		// (set) Token: 0x06001827 RID: 6183
		[DispId(125)]
		public virtual extern int DisableLineHeightGrid { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x06001828 RID: 6184
		// (set) Token: 0x06001829 RID: 6185
		[DispId(1103)]
		public virtual extern TabStops TabStops { [DispId(1103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x0600182A RID: 6186
		// (set) Token: 0x0600182B RID: 6187
		[DispId(1100)]
		public virtual extern Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x0600182C RID: 6188
		[DispId(1101)]
		public virtual extern Shading Shading { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x0600182D RID: 6189
		// (set) Token: 0x0600182E RID: 6190
		[DispId(202)]
		public virtual extern WdOutlineLevel OutlineLevel { [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600182F RID: 6191
		[DispId(301)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CloseUp();

		// Token: 0x06001830 RID: 6192
		[DispId(302)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OpenUp();

		// Token: 0x06001831 RID: 6193
		[DispId(303)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OpenOrCloseUp();

		// Token: 0x06001832 RID: 6194
		[DispId(304)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void TabHangingIndent([In] short Count);

		// Token: 0x06001833 RID: 6195
		[DispId(306)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void TabIndent([In] short Count);

		// Token: 0x06001834 RID: 6196
		[DispId(312)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reset();

		// Token: 0x06001835 RID: 6197
		[DispId(313)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Space1();

		// Token: 0x06001836 RID: 6198
		[DispId(314)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Space15();

		// Token: 0x06001837 RID: 6199
		[DispId(315)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Space2();

		// Token: 0x06001838 RID: 6200
		[DispId(320)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void IndentCharWidth([In] short Count);

		// Token: 0x06001839 RID: 6201
		[DispId(322)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void IndentFirstLineCharWidth([In] short Count);

		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x0600183A RID: 6202
		// (set) Token: 0x0600183B RID: 6203
		[DispId(126)]
		public virtual extern float CharacterUnitRightIndent { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x0600183C RID: 6204
		// (set) Token: 0x0600183D RID: 6205
		[DispId(127)]
		public virtual extern float CharacterUnitLeftIndent { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x0600183E RID: 6206
		// (set) Token: 0x0600183F RID: 6207
		[DispId(128)]
		public virtual extern float CharacterUnitFirstLineIndent { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x06001840 RID: 6208
		// (set) Token: 0x06001841 RID: 6209
		[DispId(129)]
		public virtual extern float LineUnitBefore { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x06001842 RID: 6210
		// (set) Token: 0x06001843 RID: 6211
		[DispId(130)]
		public virtual extern float LineUnitAfter { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x06001844 RID: 6212
		// (set) Token: 0x06001845 RID: 6213
		[DispId(131)]
		public virtual extern WdReadingOrder ReadingOrder { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x06001846 RID: 6214
		// (set) Token: 0x06001847 RID: 6215
		[DispId(132)]
		public virtual extern int SpaceBeforeAuto { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x06001848 RID: 6216
		// (set) Token: 0x06001849 RID: 6217
		[DispId(133)]
		public virtual extern int SpaceAfterAuto { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}

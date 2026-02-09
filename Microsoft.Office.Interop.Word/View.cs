using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200015A RID: 346
	[DefaultMember("Type")]
	[Guid("000209A5-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface View
	{
		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06000F9B RID: 3995
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06000F9C RID: 3996
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06000F9D RID: 3997
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06000F9E RID: 3998
		// (set) Token: 0x06000F9F RID: 3999
		[DispId(0)]
		[IndexerName("Type")]
		WdViewType Type { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06000FA0 RID: 4000
		// (set) Token: 0x06000FA1 RID: 4001
		[DispId(1)]
		bool FullScreen { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06000FA2 RID: 4002
		// (set) Token: 0x06000FA3 RID: 4003
		[DispId(2)]
		bool Draft { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06000FA4 RID: 4004
		// (set) Token: 0x06000FA5 RID: 4005
		[DispId(3)]
		bool ShowAll { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06000FA6 RID: 4006
		// (set) Token: 0x06000FA7 RID: 4007
		[DispId(4)]
		bool ShowFieldCodes { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x06000FA8 RID: 4008
		// (set) Token: 0x06000FA9 RID: 4009
		[DispId(5)]
		bool MailMergeDataView { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06000FAA RID: 4010
		// (set) Token: 0x06000FAB RID: 4011
		[DispId(7)]
		bool Magnifier { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06000FAC RID: 4012
		// (set) Token: 0x06000FAD RID: 4013
		[DispId(8)]
		bool ShowFirstLineOnly { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06000FAE RID: 4014
		// (set) Token: 0x06000FAF RID: 4015
		[DispId(9)]
		bool ShowFormat { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06000FB0 RID: 4016
		[DispId(10)]
		Zoom Zoom { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06000FB1 RID: 4017
		// (set) Token: 0x06000FB2 RID: 4018
		[DispId(11)]
		bool ShowObjectAnchors { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06000FB3 RID: 4019
		// (set) Token: 0x06000FB4 RID: 4020
		[DispId(12)]
		bool ShowTextBoundaries { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06000FB5 RID: 4021
		// (set) Token: 0x06000FB6 RID: 4022
		[DispId(13)]
		bool ShowHighlight { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06000FB7 RID: 4023
		// (set) Token: 0x06000FB8 RID: 4024
		[DispId(14)]
		bool ShowDrawings { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06000FB9 RID: 4025
		// (set) Token: 0x06000FBA RID: 4026
		[DispId(15)]
		bool ShowTabs { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06000FBB RID: 4027
		// (set) Token: 0x06000FBC RID: 4028
		[DispId(16)]
		bool ShowSpaces { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06000FBD RID: 4029
		// (set) Token: 0x06000FBE RID: 4030
		[DispId(17)]
		bool ShowParagraphs { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06000FBF RID: 4031
		// (set) Token: 0x06000FC0 RID: 4032
		[DispId(18)]
		bool ShowHyphens { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06000FC1 RID: 4033
		// (set) Token: 0x06000FC2 RID: 4034
		[DispId(19)]
		bool ShowHiddenText { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06000FC3 RID: 4035
		// (set) Token: 0x06000FC4 RID: 4036
		[DispId(20)]
		bool WrapToWindow { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x06000FC5 RID: 4037
		// (set) Token: 0x06000FC6 RID: 4038
		[DispId(21)]
		bool ShowPicturePlaceHolders { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x06000FC7 RID: 4039
		// (set) Token: 0x06000FC8 RID: 4040
		[DispId(22)]
		bool ShowBookmarks { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06000FC9 RID: 4041
		// (set) Token: 0x06000FCA RID: 4042
		[DispId(23)]
		WdFieldShading FieldShading { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06000FCB RID: 4043
		// (set) Token: 0x06000FCC RID: 4044
		[DispId(24)]
		bool ShowAnimation { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06000FCD RID: 4045
		// (set) Token: 0x06000FCE RID: 4046
		[DispId(25)]
		bool TableGridlines { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06000FCF RID: 4047
		// (set) Token: 0x06000FD0 RID: 4048
		[DispId(26)]
		int EnlargeFontsLessThan { [DispId(26)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06000FD1 RID: 4049
		// (set) Token: 0x06000FD2 RID: 4050
		[DispId(27)]
		bool ShowMainTextLayer { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06000FD3 RID: 4051
		// (set) Token: 0x06000FD4 RID: 4052
		[DispId(28)]
		WdSeekView SeekView { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06000FD5 RID: 4053
		// (set) Token: 0x06000FD6 RID: 4054
		[DispId(29)]
		WdSpecialPane SplitSpecial { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06000FD7 RID: 4055
		// (set) Token: 0x06000FD8 RID: 4056
		[DispId(30)]
		int BrowseToWindow { [DispId(30)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x06000FD9 RID: 4057
		// (set) Token: 0x06000FDA RID: 4058
		[DispId(31)]
		bool ShowOptionalBreaks { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000FDB RID: 4059
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CollapseOutline([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x06000FDC RID: 4060
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExpandOutline([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x06000FDD RID: 4061
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowAllHeadings();

		// Token: 0x06000FDE RID: 4062
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowHeading([In] int Level);

		// Token: 0x06000FDF RID: 4063
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PreviousHeaderFooter();

		// Token: 0x06000FE0 RID: 4064
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NextHeaderFooter();

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06000FE1 RID: 4065
		// (set) Token: 0x06000FE2 RID: 4066
		[DispId(32)]
		bool DisplayPageBoundaries { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06000FE3 RID: 4067
		// (set) Token: 0x06000FE4 RID: 4068
		[DispId(33)]
		bool DisplaySmartTags { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06000FE5 RID: 4069
		// (set) Token: 0x06000FE6 RID: 4070
		[DispId(34)]
		bool ShowRevisionsAndComments { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06000FE7 RID: 4071
		// (set) Token: 0x06000FE8 RID: 4072
		[DispId(35)]
		bool ShowComments { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06000FE9 RID: 4073
		// (set) Token: 0x06000FEA RID: 4074
		[DispId(36)]
		bool ShowInsertionsAndDeletions { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06000FEB RID: 4075
		// (set) Token: 0x06000FEC RID: 4076
		[DispId(37)]
		bool ShowFormatChanges { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06000FED RID: 4077
		// (set) Token: 0x06000FEE RID: 4078
		[DispId(38)]
		WdRevisionsView RevisionsView { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06000FEF RID: 4079
		// (set) Token: 0x06000FF0 RID: 4080
		[DispId(39)]
		WdRevisionsMode RevisionsMode { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06000FF1 RID: 4081
		// (set) Token: 0x06000FF2 RID: 4082
		[DispId(40)]
		float RevisionsBalloonWidth { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06000FF3 RID: 4083
		// (set) Token: 0x06000FF4 RID: 4084
		[DispId(41)]
		WdRevisionsBalloonWidthType RevisionsBalloonWidthType { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06000FF5 RID: 4085
		// (set) Token: 0x06000FF6 RID: 4086
		[DispId(42)]
		WdRevisionsBalloonMargin RevisionsBalloonSide { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06000FF7 RID: 4087
		[DispId(43)]
		Reviewers Reviewers { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06000FF8 RID: 4088
		// (set) Token: 0x06000FF9 RID: 4089
		[DispId(44)]
		bool RevisionsBalloonShowConnectingLines { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06000FFA RID: 4090
		// (set) Token: 0x06000FFB RID: 4091
		[DispId(45)]
		bool ReadingLayout { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06000FFC RID: 4092
		// (set) Token: 0x06000FFD RID: 4093
		[DispId(46)]
		int ShowXMLMarkup { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06000FFE RID: 4094
		// (set) Token: 0x06000FFF RID: 4095
		[DispId(47)]
		int ShadeEditableRanges { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06001000 RID: 4096
		// (set) Token: 0x06001001 RID: 4097
		[DispId(48)]
		bool ShowInkAnnotations { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06001002 RID: 4098
		// (set) Token: 0x06001003 RID: 4099
		[DispId(49)]
		bool DisplayBackgrounds { [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06001004 RID: 4100
		// (set) Token: 0x06001005 RID: 4101
		[DispId(50)]
		bool ReadingLayoutActualView { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06001006 RID: 4102
		// (set) Token: 0x06001007 RID: 4103
		[DispId(51)]
		bool ReadingLayoutAllowMultiplePages { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}

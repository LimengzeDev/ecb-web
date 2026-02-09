using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200015D RID: 349
	[Guid("000209A8-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface InlineShape
	{
		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06001017 RID: 4119
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06001018 RID: 4120
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06001019 RID: 4121
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x0600101A RID: 4122
		// (set) Token: 0x0600101B RID: 4123
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x0600101C RID: 4124
		[DispId(2)]
		Range Range { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x0600101D RID: 4125
		[DispId(3)]
		LinkFormat LinkFormat { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x0600101E RID: 4126
		[DispId(4)]
		Field Field { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x0600101F RID: 4127
		[DispId(5)]
		OLEFormat OLEFormat { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06001020 RID: 4128
		[DispId(6)]
		WdInlineShapeType Type { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06001021 RID: 4129
		[DispId(7)]
		Hyperlink Hyperlink { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06001022 RID: 4130
		// (set) Token: 0x06001023 RID: 4131
		[DispId(8)]
		float Height { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06001024 RID: 4132
		// (set) Token: 0x06001025 RID: 4133
		[DispId(9)]
		float Width { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06001026 RID: 4134
		// (set) Token: 0x06001027 RID: 4135
		[DispId(10)]
		float ScaleHeight { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06001028 RID: 4136
		// (set) Token: 0x06001029 RID: 4137
		[DispId(11)]
		float ScaleWidth { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x0600102A RID: 4138
		// (set) Token: 0x0600102B RID: 4139
		[DispId(12)]
		MsoTriState LockAspectRatio { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x0600102C RID: 4140
		[DispId(112)]
		LineFormat Line { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x0600102D RID: 4141
		[DispId(107)]
		FillFormat Fill { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x0600102E RID: 4142
		// (set) Token: 0x0600102F RID: 4143
		[DispId(118)]
		PictureFormat PictureFormat { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x06001030 RID: 4144
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x06001031 RID: 4145
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x06001032 RID: 4146
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001033 RID: 4147
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06001034 RID: 4148
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape ConvertToShape();

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06001035 RID: 4149
		[DispId(119)]
		HorizontalLineFormat HorizontalLineFormat { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06001036 RID: 4150
		[DispId(122)]
		Script Script { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06001037 RID: 4151
		[DispId(130)]
		int OWSAnchor { [DispId(130)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06001038 RID: 4152
		// (set) Token: 0x06001039 RID: 4153
		[DispId(120)]
		TextEffectFormat TextEffect { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x0600103A RID: 4154
		// (set) Token: 0x0600103B RID: 4155
		[DispId(131)]
		string AlternativeText { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x0600103C RID: 4156
		[DispId(132)]
		bool IsPictureBullet { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}

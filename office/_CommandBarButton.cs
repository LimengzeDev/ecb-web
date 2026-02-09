using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using stdole;

namespace Microsoft.Office.Core
{
	// Token: 0x02000052 RID: 82
	[Guid("000C030E-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface _CommandBarButton : CommandBarControl
	{
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060000E7 RID: 231
		[DispId(-5000)]
		object accParent { [DispId(-5000)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060000E8 RID: 232
		[DispId(-5001)]
		int accChildCount { [TypeLibFunc(1088)] [DispId(-5001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060000E9 RID: 233
		[DispId(-5002)]
		object accChild { [TypeLibFunc(1088)] [DispId(-5002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060000EA RID: 234
		// (set) Token: 0x060000FA RID: 250
		[DispId(-5003)]
		string accName { [DispId(-5003)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1088)] [DispId(-5003)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060000EB RID: 235
		// (set) Token: 0x060000FB RID: 251
		[DispId(-5004)]
		string accValue { [TypeLibFunc(1088)] [DispId(-5004)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-5004)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060000EC RID: 236
		[DispId(-5005)]
		string accDescription { [TypeLibFunc(1088)] [DispId(-5005)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060000ED RID: 237
		[DispId(-5006)]
		object accRole { [DispId(-5006)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060000EE RID: 238
		[DispId(-5007)]
		object accState { [TypeLibFunc(1088)] [DispId(-5007)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060000EF RID: 239
		[DispId(-5008)]
		string accHelp { [TypeLibFunc(1088)] [DispId(-5008)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060000F0 RID: 240
		[DispId(-5009)]
		int accHelpTopic { [DispId(-5009)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060000F1 RID: 241
		[DispId(-5010)]
		string accKeyboardShortcut { [TypeLibFunc(1088)] [DispId(-5010)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060000F2 RID: 242
		[DispId(-5011)]
		object accFocus { [TypeLibFunc(1088)] [DispId(-5011)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060000F3 RID: 243
		[DispId(-5012)]
		object accSelection { [DispId(-5012)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060000F4 RID: 244
		[DispId(-5013)]
		string accDefaultAction { [DispId(-5013)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060000F5 RID: 245
		[TypeLibFunc(1088)]
		[DispId(-5014)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accSelect([In] int flagsSelect, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x060000F6 RID: 246
		[TypeLibFunc(1088)]
		[DispId(-5015)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accLocation(out int pxLeft, out int pyTop, out int pcxWidth, out int pcyHeight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x060000F7 RID: 247
		[DispId(-5016)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object accNavigate([In] int navDir, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varStart);

		// Token: 0x060000F8 RID: 248
		[DispId(-5017)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object accHitTest([In] int xLeft, [In] int yTop);

		// Token: 0x060000F9 RID: 249
		[TypeLibFunc(1088)]
		[DispId(-5018)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accDoDefaultAction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060000FC RID: 252
		[DispId(1610809344)]
		object Application { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060000FD RID: 253
		[DispId(1610809345)]
		int Creator { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060000FE RID: 254
		// (set) Token: 0x060000FF RID: 255
		[DispId(1610874880)]
		bool BeginGroup { [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000100 RID: 256
		[DispId(1610874882)]
		bool BuiltIn { [DispId(1610874882)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000101 RID: 257
		// (set) Token: 0x06000102 RID: 258
		[DispId(1610874883)]
		string Caption { [DispId(1610874883)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874883)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000103 RID: 259
		[DispId(1610874885)]
		object Control { [DispId(1610874885)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000104 RID: 260
		[DispId(1610874886)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CommandBarControl Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before);

		// Token: 0x06000105 RID: 261
		[DispId(1610874887)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Temporary);

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000106 RID: 262
		// (set) Token: 0x06000107 RID: 263
		[DispId(1610874888)]
		string DescriptionText { [DispId(1610874888)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874888)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000108 RID: 264
		// (set) Token: 0x06000109 RID: 265
		[DispId(1610874890)]
		bool Enabled { [DispId(1610874890)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874890)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600010A RID: 266
		[DispId(1610874892)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600010B RID: 267
		// (set) Token: 0x0600010C RID: 268
		[DispId(1610874893)]
		int Height { [DispId(1610874893)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874893)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600010D RID: 269
		// (set) Token: 0x0600010E RID: 270
		[DispId(1610874895)]
		int HelpContextId { [DispId(1610874895)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874895)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600010F RID: 271
		// (set) Token: 0x06000110 RID: 272
		[DispId(1610874897)]
		string HelpFile { [DispId(1610874897)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874897)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000111 RID: 273
		[DispId(1610874899)]
		int Id { [DispId(1610874899)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000112 RID: 274
		[DispId(1610874900)]
		int Index { [DispId(1610874900)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000113 RID: 275
		[DispId(1610874901)]
		int InstanceId { [DispId(1610874901)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000114 RID: 276
		[DispId(1610874902)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CommandBarControl Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before);

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000115 RID: 277
		[DispId(1610874903)]
		int Left { [DispId(1610874903)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000116 RID: 278
		// (set) Token: 0x06000117 RID: 279
		[DispId(1610874904)]
		MsoControlOLEUsage OLEUsage { [DispId(1610874904)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874904)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000118 RID: 280
		// (set) Token: 0x06000119 RID: 281
		[DispId(1610874906)]
		string OnAction { [DispId(1610874906)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874906)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600011A RID: 282
		[DispId(1610874908)]
		CommandBar Parent { [DispId(1610874908)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600011B RID: 283
		// (set) Token: 0x0600011C RID: 284
		[DispId(1610874909)]
		string Parameter { [DispId(1610874909)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874909)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600011D RID: 285
		// (set) Token: 0x0600011E RID: 286
		[DispId(1610874911)]
		int Priority { [DispId(1610874911)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874911)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600011F RID: 287
		[DispId(1610874913)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x06000120 RID: 288
		[DispId(1610874914)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetFocus();

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000121 RID: 289
		// (set) Token: 0x06000122 RID: 290
		[DispId(1610874915)]
		string Tag { [DispId(1610874915)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874915)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000123 RID: 291
		// (set) Token: 0x06000124 RID: 292
		[DispId(1610874917)]
		string TooltipText { [DispId(1610874917)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874917)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000125 RID: 293
		[DispId(1610874919)]
		int Top { [DispId(1610874919)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000126 RID: 294
		[DispId(1610874920)]
		MsoControlType Type { [DispId(1610874920)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000127 RID: 295
		// (set) Token: 0x06000128 RID: 296
		[DispId(1610874921)]
		bool Visible { [DispId(1610874921)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874921)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000129 RID: 297
		// (set) Token: 0x0600012A RID: 298
		[DispId(1610874923)]
		int Width { [DispId(1610874923)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874923)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600012B RID: 299
		[DispId(1610874925)]
		bool IsPriorityDropped { [DispId(1610874925)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600012C RID: 300
		[TypeLibFunc(64)]
		[DispId(1610874926)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved1();

		// Token: 0x0600012D RID: 301
		[TypeLibFunc(64)]
		[DispId(1610874927)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved2();

		// Token: 0x0600012E RID: 302
		[TypeLibFunc(64)]
		[DispId(1610874928)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved3();

		// Token: 0x0600012F RID: 303
		[TypeLibFunc(64)]
		[DispId(1610874929)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved4();

		// Token: 0x06000130 RID: 304
		[DispId(1610874930)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved5();

		// Token: 0x06000131 RID: 305
		[DispId(1610874931)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved6();

		// Token: 0x06000132 RID: 306
		[DispId(1610874932)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved7();

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000133 RID: 307
		// (set) Token: 0x06000134 RID: 308
		[DispId(1610940416)]
		bool BuiltInFace { [DispId(1610940416)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940416)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000135 RID: 309
		[DispId(1610940418)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyFace();

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000136 RID: 310
		// (set) Token: 0x06000137 RID: 311
		[DispId(1610940419)]
		int FaceId { [DispId(1610940419)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940419)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000138 RID: 312
		[DispId(1610940421)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteFace();

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000139 RID: 313
		// (set) Token: 0x0600013A RID: 314
		[DispId(1610940422)]
		string ShortcutText { [DispId(1610940422)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610940422)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600013B RID: 315
		// (set) Token: 0x0600013C RID: 316
		[DispId(1610940424)]
		MsoButtonState State { [DispId(1610940424)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940424)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600013D RID: 317
		// (set) Token: 0x0600013E RID: 318
		[DispId(1610940426)]
		MsoButtonStyle Style { [DispId(1610940426)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940426)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600013F RID: 319
		// (set) Token: 0x06000140 RID: 320
		[DispId(1610940428)]
		MsoCommandBarButtonHyperlinkType HyperlinkType { [DispId(1610940428)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940428)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000141 RID: 321
		// (set) Token: 0x06000142 RID: 322
		[ComAliasName("stdole.IPictureDisp")]
		[DispId(1610940430)]
		IPictureDisp Picture { [DispId(1610940430)] [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("stdole.IPictureDisp")] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1610940430)] [MethodImpl(MethodImplOptions.InternalCall)] [param: ComAliasName("stdole.IPictureDisp")] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000143 RID: 323
		// (set) Token: 0x06000144 RID: 324
		[DispId(1610940432)]
		[ComAliasName("stdole.IPictureDisp")]
		IPictureDisp Mask { [DispId(1610940432)] [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("stdole.IPictureDisp")] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1610940432)] [MethodImpl(MethodImplOptions.InternalCall)] [param: ComAliasName("stdole.IPictureDisp")] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000145 RID: 325
		[DispId(1610940434)]
		object InstanceIdPtr { [DispId(1610940434)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}

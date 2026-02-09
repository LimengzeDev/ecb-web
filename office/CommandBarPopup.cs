using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000053 RID: 83
	[TypeLibType(4288)]
	[Guid("000C030A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface CommandBarPopup : CommandBarControl
	{
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000146 RID: 326
		[DispId(-5000)]
		object accParent { [DispId(-5000)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000147 RID: 327
		[DispId(-5001)]
		int accChildCount { [DispId(-5001)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000148 RID: 328
		[DispId(-5002)]
		object accChild { [TypeLibFunc(1088)] [DispId(-5002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000149 RID: 329
		// (set) Token: 0x06000159 RID: 345
		[DispId(-5003)]
		string accName { [DispId(-5003)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1088)] [DispId(-5003)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600014A RID: 330
		// (set) Token: 0x0600015A RID: 346
		[DispId(-5004)]
		string accValue { [TypeLibFunc(1088)] [DispId(-5004)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1088)] [DispId(-5004)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600014B RID: 331
		[DispId(-5005)]
		string accDescription { [DispId(-5005)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600014C RID: 332
		[DispId(-5006)]
		object accRole { [TypeLibFunc(1088)] [DispId(-5006)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600014D RID: 333
		[DispId(-5007)]
		object accState { [TypeLibFunc(1088)] [DispId(-5007)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600014E RID: 334
		[DispId(-5008)]
		string accHelp { [DispId(-5008)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600014F RID: 335
		[DispId(-5009)]
		int accHelpTopic { [DispId(-5009)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000150 RID: 336
		[DispId(-5010)]
		string accKeyboardShortcut { [TypeLibFunc(1088)] [DispId(-5010)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000151 RID: 337
		[DispId(-5011)]
		object accFocus { [TypeLibFunc(1088)] [DispId(-5011)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000152 RID: 338
		[DispId(-5012)]
		object accSelection { [DispId(-5012)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000153 RID: 339
		[DispId(-5013)]
		string accDefaultAction { [DispId(-5013)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000154 RID: 340
		[TypeLibFunc(1088)]
		[DispId(-5014)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accSelect([In] int flagsSelect, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x06000155 RID: 341
		[TypeLibFunc(1088)]
		[DispId(-5015)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accLocation(out int pxLeft, out int pyTop, out int pcxWidth, out int pcyHeight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x06000156 RID: 342
		[TypeLibFunc(1088)]
		[DispId(-5016)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object accNavigate([In] int navDir, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varStart);

		// Token: 0x06000157 RID: 343
		[DispId(-5017)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object accHitTest([In] int xLeft, [In] int yTop);

		// Token: 0x06000158 RID: 344
		[TypeLibFunc(1088)]
		[DispId(-5018)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accDoDefaultAction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600015B RID: 347
		[DispId(1610809344)]
		object Application { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600015C RID: 348
		[DispId(1610809345)]
		int Creator { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600015D RID: 349
		// (set) Token: 0x0600015E RID: 350
		[DispId(1610874880)]
		bool BeginGroup { [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600015F RID: 351
		[DispId(1610874882)]
		bool BuiltIn { [DispId(1610874882)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000160 RID: 352
		// (set) Token: 0x06000161 RID: 353
		[DispId(1610874883)]
		string Caption { [DispId(1610874883)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874883)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000162 RID: 354
		[DispId(1610874885)]
		object Control { [DispId(1610874885)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000163 RID: 355
		[DispId(1610874886)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CommandBarControl Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before);

		// Token: 0x06000164 RID: 356
		[DispId(1610874887)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Temporary);

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000165 RID: 357
		// (set) Token: 0x06000166 RID: 358
		[DispId(1610874888)]
		string DescriptionText { [DispId(1610874888)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874888)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000167 RID: 359
		// (set) Token: 0x06000168 RID: 360
		[DispId(1610874890)]
		bool Enabled { [DispId(1610874890)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874890)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000169 RID: 361
		[DispId(1610874892)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600016A RID: 362
		// (set) Token: 0x0600016B RID: 363
		[DispId(1610874893)]
		int Height { [DispId(1610874893)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874893)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600016C RID: 364
		// (set) Token: 0x0600016D RID: 365
		[DispId(1610874895)]
		int HelpContextId { [DispId(1610874895)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874895)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600016E RID: 366
		// (set) Token: 0x0600016F RID: 367
		[DispId(1610874897)]
		string HelpFile { [DispId(1610874897)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874897)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000170 RID: 368
		[DispId(1610874899)]
		int Id { [DispId(1610874899)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000171 RID: 369
		[DispId(1610874900)]
		int Index { [DispId(1610874900)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000172 RID: 370
		[DispId(1610874901)]
		int InstanceId { [TypeLibFunc(64)] [DispId(1610874901)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000173 RID: 371
		[DispId(1610874902)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CommandBarControl Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before);

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000174 RID: 372
		[DispId(1610874903)]
		int Left { [DispId(1610874903)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000175 RID: 373
		// (set) Token: 0x06000176 RID: 374
		[DispId(1610874904)]
		MsoControlOLEUsage OLEUsage { [DispId(1610874904)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874904)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000177 RID: 375
		// (set) Token: 0x06000178 RID: 376
		[DispId(1610874906)]
		string OnAction { [DispId(1610874906)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874906)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000179 RID: 377
		[DispId(1610874908)]
		CommandBar Parent { [DispId(1610874908)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600017A RID: 378
		// (set) Token: 0x0600017B RID: 379
		[DispId(1610874909)]
		string Parameter { [DispId(1610874909)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874909)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600017C RID: 380
		// (set) Token: 0x0600017D RID: 381
		[DispId(1610874911)]
		int Priority { [DispId(1610874911)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874911)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600017E RID: 382
		[DispId(1610874913)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x0600017F RID: 383
		[DispId(1610874914)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetFocus();

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000180 RID: 384
		// (set) Token: 0x06000181 RID: 385
		[DispId(1610874915)]
		string Tag { [DispId(1610874915)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874915)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000182 RID: 386
		// (set) Token: 0x06000183 RID: 387
		[DispId(1610874917)]
		string TooltipText { [DispId(1610874917)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874917)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000184 RID: 388
		[DispId(1610874919)]
		int Top { [DispId(1610874919)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000185 RID: 389
		[DispId(1610874920)]
		MsoControlType Type { [DispId(1610874920)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000186 RID: 390
		// (set) Token: 0x06000187 RID: 391
		[DispId(1610874921)]
		bool Visible { [DispId(1610874921)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874921)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000188 RID: 392
		// (set) Token: 0x06000189 RID: 393
		[DispId(1610874923)]
		int Width { [DispId(1610874923)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874923)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600018A RID: 394
		[DispId(1610874925)]
		bool IsPriorityDropped { [DispId(1610874925)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600018B RID: 395
		[TypeLibFunc(64)]
		[DispId(1610874926)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved1();

		// Token: 0x0600018C RID: 396
		[DispId(1610874927)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved2();

		// Token: 0x0600018D RID: 397
		[DispId(1610874928)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved3();

		// Token: 0x0600018E RID: 398
		[DispId(1610874929)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved4();

		// Token: 0x0600018F RID: 399
		[TypeLibFunc(64)]
		[DispId(1610874930)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved5();

		// Token: 0x06000190 RID: 400
		[TypeLibFunc(64)]
		[DispId(1610874931)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved6();

		// Token: 0x06000191 RID: 401
		[TypeLibFunc(64)]
		[DispId(1610874932)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved7();

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000192 RID: 402
		[DispId(1610940416)]
		CommandBar CommandBar { [DispId(1610940416)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000193 RID: 403
		[DispId(1610940417)]
		CommandBarControls Controls { [DispId(1610940417)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000194 RID: 404
		// (set) Token: 0x06000195 RID: 405
		[DispId(1610940418)]
		MsoOLEMenuGroup OLEMenuGroup { [DispId(1610940418)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940418)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000196 RID: 406
		[DispId(1610940420)]
		object InstanceIdPtr { [DispId(1610940420)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}

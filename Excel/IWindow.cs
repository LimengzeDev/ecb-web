using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000D6 RID: 214
	[Guid("00020893-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IWindow
	{
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000126 RID: 294
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000127 RID: 295
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000128 RID: 296
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000129 RID: 297
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Activate();

		// Token: 0x0600012A RID: 298
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ActivateNext();

		// Token: 0x0600012B RID: 299
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ActivatePrevious();

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600012C RID: 300
		[DispId(305)]
		Range ActiveCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600012D RID: 301
		[DispId(183)]
		Chart ActiveChart { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600012E RID: 302
		[DispId(642)]
		Pane ActivePane { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600012F RID: 303
		[DispId(307)]
		object ActiveSheet { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000130 RID: 304
		// (set) Token: 0x06000131 RID: 305
		[DispId(139)]
		object Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000132 RID: 306
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Close([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RouteWorkbook);

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000133 RID: 307
		// (set) Token: 0x06000134 RID: 308
		[DispId(644)]
		bool DisplayFormulas { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000135 RID: 309
		// (set) Token: 0x06000136 RID: 310
		[DispId(645)]
		bool DisplayGridlines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000137 RID: 311
		// (set) Token: 0x06000138 RID: 312
		[DispId(646)]
		bool DisplayHeadings { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000139 RID: 313
		// (set) Token: 0x0600013A RID: 314
		[DispId(921)]
		bool DisplayHorizontalScrollBar { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600013B RID: 315
		// (set) Token: 0x0600013C RID: 316
		[DispId(647)]
		bool DisplayOutline { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600013D RID: 317
		// (set) Token: 0x0600013E RID: 318
		[DispId(648)]
		bool _DisplayRightToLeft { [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600013F RID: 319
		// (set) Token: 0x06000140 RID: 320
		[DispId(922)]
		bool DisplayVerticalScrollBar { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000141 RID: 321
		// (set) Token: 0x06000142 RID: 322
		[DispId(923)]
		bool DisplayWorkbookTabs { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000143 RID: 323
		// (set) Token: 0x06000144 RID: 324
		[DispId(649)]
		bool DisplayZeros { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000145 RID: 325
		// (set) Token: 0x06000146 RID: 326
		[DispId(1192)]
		bool EnableResize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000147 RID: 327
		// (set) Token: 0x06000148 RID: 328
		[DispId(650)]
		bool FreezePanes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000149 RID: 329
		// (set) Token: 0x0600014A RID: 330
		[DispId(651)]
		int GridlineColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600014B RID: 331
		// (set) Token: 0x0600014C RID: 332
		[DispId(652)]
		XlColorIndex GridlineColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600014D RID: 333
		// (set) Token: 0x0600014E RID: 334
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600014F RID: 335
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000150 RID: 336
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object LargeScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Up, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToRight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToLeft);

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000151 RID: 337
		// (set) Token: 0x06000152 RID: 338
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000153 RID: 339
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Window NewWindow();

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000154 RID: 340
		// (set) Token: 0x06000155 RID: 341
		[DispId(623)]
		string OnWindow { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000156 RID: 342
		[DispId(653)]
		Panes Panes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000157 RID: 343
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x06000158 RID: 344
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000159 RID: 345
		[DispId(1189)]
		Range RangeSelection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600015A RID: 346
		// (set) Token: 0x0600015B RID: 347
		[DispId(654)]
		int ScrollColumn { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600015C RID: 348
		// (set) Token: 0x0600015D RID: 349
		[DispId(655)]
		int ScrollRow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600015E RID: 350
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ScrollWorkbookTabs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Sheets, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Position);

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600015F RID: 351
		[DispId(656)]
		Sheets SelectedSheets { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000160 RID: 352
		[DispId(147)]
		object Selection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000161 RID: 353
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SmallScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Up, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToRight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToLeft);

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000162 RID: 354
		// (set) Token: 0x06000163 RID: 355
		[DispId(657)]
		bool Split { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000164 RID: 356
		// (set) Token: 0x06000165 RID: 357
		[DispId(658)]
		int SplitColumn { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000166 RID: 358
		// (set) Token: 0x06000167 RID: 359
		[DispId(659)]
		double SplitHorizontal { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000168 RID: 360
		// (set) Token: 0x06000169 RID: 361
		[DispId(660)]
		int SplitRow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600016A RID: 362
		// (set) Token: 0x0600016B RID: 363
		[DispId(661)]
		double SplitVertical { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600016C RID: 364
		// (set) Token: 0x0600016D RID: 365
		[DispId(673)]
		double TabRatio { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600016E RID: 366
		// (set) Token: 0x0600016F RID: 367
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000170 RID: 368
		[DispId(108)]
		XlWindowType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000171 RID: 369
		[DispId(389)]
		double UsableHeight { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000172 RID: 370
		[DispId(390)]
		double UsableWidth { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000173 RID: 371
		// (set) Token: 0x06000174 RID: 372
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000175 RID: 373
		[DispId(1118)]
		Range VisibleRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000176 RID: 374
		// (set) Token: 0x06000177 RID: 375
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000178 RID: 376
		[DispId(1119)]
		int WindowNumber { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000179 RID: 377
		// (set) Token: 0x0600017A RID: 378
		[DispId(396)]
		XlWindowState WindowState { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600017B RID: 379
		// (set) Token: 0x0600017C RID: 380
		[DispId(663)]
		object Zoom { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600017D RID: 381
		// (set) Token: 0x0600017E RID: 382
		[DispId(1194)]
		XlWindowView View { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600017F RID: 383
		// (set) Token: 0x06000180 RID: 384
		[DispId(1774)]
		bool DisplayRightToLeft { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000181 RID: 385
		[MethodImpl(MethodImplOptions.InternalCall)]
		int PointsToScreenPixelsX([In] int Points);

		// Token: 0x06000182 RID: 386
		[MethodImpl(MethodImplOptions.InternalCall)]
		int PointsToScreenPixelsY([In] int Points);

		// Token: 0x06000183 RID: 387
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object RangeFromPoint([In] int x, [In] int y);

		// Token: 0x06000184 RID: 388
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScrollIntoView([In] int Left, [In] int Top, [In] int Width, [In] int Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Start);
	}
}

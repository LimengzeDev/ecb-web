using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200034A RID: 842
	public interface ICellStyle
	{
		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x0600203F RID: 8255
		// (set) Token: 0x06002040 RID: 8256
		bool ShrinkToFit { get; set; }

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06002041 RID: 8257
		short Index { get; }

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06002042 RID: 8258
		// (set) Token: 0x06002043 RID: 8259
		short DataFormat { get; set; }

		// Token: 0x06002044 RID: 8260
		string GetDataFormatString();

		// Token: 0x06002045 RID: 8261
		void SetFont(IFont font);

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06002046 RID: 8262
		short FontIndex { get; }

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x06002047 RID: 8263
		// (set) Token: 0x06002048 RID: 8264
		bool IsHidden { get; set; }

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x06002049 RID: 8265
		// (set) Token: 0x0600204A RID: 8266
		bool IsLocked { get; set; }

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x0600204B RID: 8267
		// (set) Token: 0x0600204C RID: 8268
		HorizontalAlignment Alignment { get; set; }

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x0600204D RID: 8269
		// (set) Token: 0x0600204E RID: 8270
		bool WrapText { get; set; }

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x0600204F RID: 8271
		// (set) Token: 0x06002050 RID: 8272
		VerticalAlignment VerticalAlignment { get; set; }

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x06002051 RID: 8273
		// (set) Token: 0x06002052 RID: 8274
		short Rotation { get; set; }

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x06002053 RID: 8275
		// (set) Token: 0x06002054 RID: 8276
		short Indention { get; set; }

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x06002055 RID: 8277
		// (set) Token: 0x06002056 RID: 8278
		BorderStyle BorderLeft { get; set; }

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x06002057 RID: 8279
		// (set) Token: 0x06002058 RID: 8280
		BorderStyle BorderRight { get; set; }

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06002059 RID: 8281
		// (set) Token: 0x0600205A RID: 8282
		BorderStyle BorderTop { get; set; }

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x0600205B RID: 8283
		// (set) Token: 0x0600205C RID: 8284
		BorderStyle BorderBottom { get; set; }

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x0600205D RID: 8285
		// (set) Token: 0x0600205E RID: 8286
		short LeftBorderColor { get; set; }

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x0600205F RID: 8287
		// (set) Token: 0x06002060 RID: 8288
		short RightBorderColor { get; set; }

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06002061 RID: 8289
		// (set) Token: 0x06002062 RID: 8290
		short TopBorderColor { get; set; }

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06002063 RID: 8291
		// (set) Token: 0x06002064 RID: 8292
		short BottomBorderColor { get; set; }

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x06002065 RID: 8293
		// (set) Token: 0x06002066 RID: 8294
		FillPattern FillPattern { get; set; }

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x06002067 RID: 8295
		// (set) Token: 0x06002068 RID: 8296
		short FillBackgroundColor { get; set; }

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x06002069 RID: 8297
		// (set) Token: 0x0600206A RID: 8298
		short FillForegroundColor { get; set; }

		// Token: 0x0600206B RID: 8299
		void CloneStyleFrom(ICellStyle source);

		// Token: 0x0600206C RID: 8300
		IFont GetFont(IWorkbook parentWorkbook);

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x0600206D RID: 8301
		// (set) Token: 0x0600206E RID: 8302
		short BorderDiagonalColor { get; set; }

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x0600206F RID: 8303
		// (set) Token: 0x06002070 RID: 8304
		BorderStyle BorderDiagonalLineStyle { get; set; }

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x06002071 RID: 8305
		// (set) Token: 0x06002072 RID: 8306
		BorderDiagonal BorderDiagonal { get; set; }

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x06002073 RID: 8307
		IColor FillBackgroundColorColor { get; }

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06002074 RID: 8308
		IColor FillForegroundColorColor { get; }
	}
}

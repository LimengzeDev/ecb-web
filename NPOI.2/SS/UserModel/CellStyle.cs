using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x020000B6 RID: 182
	public interface CellStyle
	{
		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060005BA RID: 1466
		// (set) Token: 0x060005BB RID: 1467
		bool ShrinkToFit { get; set; }

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060005BC RID: 1468
		short Index { get; }

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060005BD RID: 1469
		// (set) Token: 0x060005BE RID: 1470
		short DataFormat { get; set; }

		// Token: 0x060005BF RID: 1471
		string GetDataFormatString();

		// Token: 0x060005C0 RID: 1472
		void SetFont(Font font);

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060005C1 RID: 1473
		short FontIndex { get; }

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060005C2 RID: 1474
		// (set) Token: 0x060005C3 RID: 1475
		bool IsHidden { get; set; }

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060005C4 RID: 1476
		// (set) Token: 0x060005C5 RID: 1477
		bool IsLocked { get; set; }

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060005C6 RID: 1478
		// (set) Token: 0x060005C7 RID: 1479
		HorizontalAlignment Alignment { get; set; }

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060005C8 RID: 1480
		// (set) Token: 0x060005C9 RID: 1481
		bool WrapText { get; set; }

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060005CA RID: 1482
		// (set) Token: 0x060005CB RID: 1483
		VerticalAlignment VerticalAlignment { get; set; }

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060005CC RID: 1484
		// (set) Token: 0x060005CD RID: 1485
		short Rotation { get; set; }

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060005CE RID: 1486
		// (set) Token: 0x060005CF RID: 1487
		short Indention { get; set; }

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060005D0 RID: 1488
		// (set) Token: 0x060005D1 RID: 1489
		CellBorderType BorderLeft { get; set; }

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060005D2 RID: 1490
		// (set) Token: 0x060005D3 RID: 1491
		CellBorderType BorderRight { get; set; }

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060005D4 RID: 1492
		// (set) Token: 0x060005D5 RID: 1493
		CellBorderType BorderTop { get; set; }

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060005D6 RID: 1494
		// (set) Token: 0x060005D7 RID: 1495
		CellBorderType BorderBottom { get; set; }

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060005D8 RID: 1496
		// (set) Token: 0x060005D9 RID: 1497
		short LeftBorderColor { get; set; }

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060005DA RID: 1498
		// (set) Token: 0x060005DB RID: 1499
		short RightBorderColor { get; set; }

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060005DC RID: 1500
		// (set) Token: 0x060005DD RID: 1501
		short TopBorderColor { get; set; }

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060005DE RID: 1502
		// (set) Token: 0x060005DF RID: 1503
		short BottomBorderColor { get; set; }

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060005E0 RID: 1504
		// (set) Token: 0x060005E1 RID: 1505
		FillPatternType FillPattern { get; set; }

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060005E2 RID: 1506
		// (set) Token: 0x060005E3 RID: 1507
		short FillBackgroundColor { get; set; }

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060005E4 RID: 1508
		// (set) Token: 0x060005E5 RID: 1509
		short FillForegroundColor { get; set; }

		// Token: 0x060005E6 RID: 1510
		void CloneStyleFrom(CellStyle source);

		// Token: 0x060005E7 RID: 1511
		Font GetFont(Workbook parentWorkbook);
	}
}

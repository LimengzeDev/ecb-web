using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200024D RID: 589
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	public enum ST_PivotFilterType
	{
		// Token: 0x04000D09 RID: 3337
		unknown,
		// Token: 0x04000D0A RID: 3338
		count,
		// Token: 0x04000D0B RID: 3339
		percent,
		// Token: 0x04000D0C RID: 3340
		sum,
		// Token: 0x04000D0D RID: 3341
		captionEqual,
		// Token: 0x04000D0E RID: 3342
		captionNotEqual,
		// Token: 0x04000D0F RID: 3343
		captionBeginsWith,
		// Token: 0x04000D10 RID: 3344
		captionNotBeginsWith,
		// Token: 0x04000D11 RID: 3345
		captionEndsWith,
		// Token: 0x04000D12 RID: 3346
		captionNotEndsWith,
		// Token: 0x04000D13 RID: 3347
		captionContains,
		// Token: 0x04000D14 RID: 3348
		captionNotContains,
		// Token: 0x04000D15 RID: 3349
		captionGreaterThan,
		// Token: 0x04000D16 RID: 3350
		captionGreaterThanOrEqual,
		// Token: 0x04000D17 RID: 3351
		captionLessThan,
		// Token: 0x04000D18 RID: 3352
		captionLessThanOrEqual,
		// Token: 0x04000D19 RID: 3353
		captionBetween,
		// Token: 0x04000D1A RID: 3354
		captionNotBetween,
		// Token: 0x04000D1B RID: 3355
		valueEqual,
		// Token: 0x04000D1C RID: 3356
		valueNotEqual,
		// Token: 0x04000D1D RID: 3357
		valueGreaterThan,
		// Token: 0x04000D1E RID: 3358
		valueGreaterThanOrEqual,
		// Token: 0x04000D1F RID: 3359
		valueLessThan,
		// Token: 0x04000D20 RID: 3360
		valueLessThanOrEqual,
		// Token: 0x04000D21 RID: 3361
		valueBetween,
		// Token: 0x04000D22 RID: 3362
		valueNotBetween,
		// Token: 0x04000D23 RID: 3363
		dateEqual,
		// Token: 0x04000D24 RID: 3364
		dateNotEqual,
		// Token: 0x04000D25 RID: 3365
		dateOlderThan,
		// Token: 0x04000D26 RID: 3366
		dateOlderThanOrEqual,
		// Token: 0x04000D27 RID: 3367
		dateNewerThan,
		// Token: 0x04000D28 RID: 3368
		dateNewerThanOrEqual,
		// Token: 0x04000D29 RID: 3369
		dateBetween,
		// Token: 0x04000D2A RID: 3370
		dateNotBetween,
		// Token: 0x04000D2B RID: 3371
		tomorrow,
		// Token: 0x04000D2C RID: 3372
		today,
		// Token: 0x04000D2D RID: 3373
		yesterday,
		// Token: 0x04000D2E RID: 3374
		nextWeek,
		// Token: 0x04000D2F RID: 3375
		thisWeek,
		// Token: 0x04000D30 RID: 3376
		lastWeek,
		// Token: 0x04000D31 RID: 3377
		nextMonth,
		// Token: 0x04000D32 RID: 3378
		thisMonth,
		// Token: 0x04000D33 RID: 3379
		lastMonth,
		// Token: 0x04000D34 RID: 3380
		nextQuarter,
		// Token: 0x04000D35 RID: 3381
		thisQuarter,
		// Token: 0x04000D36 RID: 3382
		lastQuarter,
		// Token: 0x04000D37 RID: 3383
		nextYear,
		// Token: 0x04000D38 RID: 3384
		thisYear,
		// Token: 0x04000D39 RID: 3385
		lastYear,
		// Token: 0x04000D3A RID: 3386
		yearToDate,
		// Token: 0x04000D3B RID: 3387
		Q1,
		// Token: 0x04000D3C RID: 3388
		Q2,
		// Token: 0x04000D3D RID: 3389
		Q3,
		// Token: 0x04000D3E RID: 3390
		Q4,
		// Token: 0x04000D3F RID: 3391
		M1,
		// Token: 0x04000D40 RID: 3392
		M2,
		// Token: 0x04000D41 RID: 3393
		M3,
		// Token: 0x04000D42 RID: 3394
		M4,
		// Token: 0x04000D43 RID: 3395
		M5,
		// Token: 0x04000D44 RID: 3396
		M6,
		// Token: 0x04000D45 RID: 3397
		M7,
		// Token: 0x04000D46 RID: 3398
		M8,
		// Token: 0x04000D47 RID: 3399
		M9,
		// Token: 0x04000D48 RID: 3400
		M10,
		// Token: 0x04000D49 RID: 3401
		M11,
		// Token: 0x04000D4A RID: 3402
		M12
	}
}

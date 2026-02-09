using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200038D RID: 909
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum RunItemsChoiceType
	{
		// Token: 0x0400153A RID: 5434
		annotationRef,
		// Token: 0x0400153B RID: 5435
		br,
		// Token: 0x0400153C RID: 5436
		commentReference,
		// Token: 0x0400153D RID: 5437
		continuationSeparator,
		// Token: 0x0400153E RID: 5438
		cr,
		// Token: 0x0400153F RID: 5439
		dayLong,
		// Token: 0x04001540 RID: 5440
		dayShort,
		// Token: 0x04001541 RID: 5441
		delInstrText,
		// Token: 0x04001542 RID: 5442
		delText,
		// Token: 0x04001543 RID: 5443
		drawing,
		// Token: 0x04001544 RID: 5444
		endnoteRef,
		// Token: 0x04001545 RID: 5445
		endnoteReference,
		// Token: 0x04001546 RID: 5446
		fldChar,
		// Token: 0x04001547 RID: 5447
		footnoteRef,
		// Token: 0x04001548 RID: 5448
		footnoteReference,
		// Token: 0x04001549 RID: 5449
		instrText,
		// Token: 0x0400154A RID: 5450
		lastRenderedPageBreak,
		// Token: 0x0400154B RID: 5451
		monthLong,
		// Token: 0x0400154C RID: 5452
		monthShort,
		// Token: 0x0400154D RID: 5453
		noBreakHyphen,
		// Token: 0x0400154E RID: 5454
		@object,
		// Token: 0x0400154F RID: 5455
		pgNum,
		// Token: 0x04001550 RID: 5456
		pict,
		// Token: 0x04001551 RID: 5457
		ptab,
		// Token: 0x04001552 RID: 5458
		ruby,
		// Token: 0x04001553 RID: 5459
		separator,
		// Token: 0x04001554 RID: 5460
		softHyphen,
		// Token: 0x04001555 RID: 5461
		sym,
		// Token: 0x04001556 RID: 5462
		t,
		// Token: 0x04001557 RID: 5463
		tab,
		// Token: 0x04001558 RID: 5464
		yearLong,
		// Token: 0x04001559 RID: 5465
		yearShort
	}
}

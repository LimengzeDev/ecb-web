using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200037D RID: 893
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType7
	{
		// Token: 0x040014EF RID: 5359
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x040014F0 RID: 5360
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x040014F1 RID: 5361
		altChunk,
		// Token: 0x040014F2 RID: 5362
		bookmarkEnd,
		// Token: 0x040014F3 RID: 5363
		bookmarkStart,
		// Token: 0x040014F4 RID: 5364
		commentRangeEnd,
		// Token: 0x040014F5 RID: 5365
		commentRangeStart,
		// Token: 0x040014F6 RID: 5366
		customXml,
		// Token: 0x040014F7 RID: 5367
		customXmlDelRangeEnd,
		// Token: 0x040014F8 RID: 5368
		customXmlDelRangeStart,
		// Token: 0x040014F9 RID: 5369
		customXmlInsRangeEnd,
		// Token: 0x040014FA RID: 5370
		customXmlInsRangeStart,
		// Token: 0x040014FB RID: 5371
		customXmlMoveFromRangeEnd,
		// Token: 0x040014FC RID: 5372
		customXmlMoveFromRangeStart,
		// Token: 0x040014FD RID: 5373
		customXmlMoveToRangeEnd,
		// Token: 0x040014FE RID: 5374
		customXmlMoveToRangeStart,
		// Token: 0x040014FF RID: 5375
		del,
		// Token: 0x04001500 RID: 5376
		ins,
		// Token: 0x04001501 RID: 5377
		moveFrom,
		// Token: 0x04001502 RID: 5378
		moveFromRangeEnd,
		// Token: 0x04001503 RID: 5379
		moveFromRangeStart,
		// Token: 0x04001504 RID: 5380
		moveTo,
		// Token: 0x04001505 RID: 5381
		moveToRangeEnd,
		// Token: 0x04001506 RID: 5382
		moveToRangeStart,
		// Token: 0x04001507 RID: 5383
		p,
		// Token: 0x04001508 RID: 5384
		permEnd,
		// Token: 0x04001509 RID: 5385
		permStart,
		// Token: 0x0400150A RID: 5386
		proofErr,
		// Token: 0x0400150B RID: 5387
		sdt,
		// Token: 0x0400150C RID: 5388
		tbl
	}
}

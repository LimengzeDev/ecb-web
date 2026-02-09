using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000392 RID: 914
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType16
	{
		// Token: 0x0400156B RID: 5483
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x0400156C RID: 5484
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x0400156D RID: 5485
		bookmarkEnd,
		// Token: 0x0400156E RID: 5486
		bookmarkStart,
		// Token: 0x0400156F RID: 5487
		commentRangeEnd,
		// Token: 0x04001570 RID: 5488
		commentRangeStart,
		// Token: 0x04001571 RID: 5489
		customXmlDelRangeEnd,
		// Token: 0x04001572 RID: 5490
		customXmlDelRangeStart,
		// Token: 0x04001573 RID: 5491
		customXmlInsRangeEnd,
		// Token: 0x04001574 RID: 5492
		customXmlInsRangeStart,
		// Token: 0x04001575 RID: 5493
		customXmlMoveFromRangeEnd,
		// Token: 0x04001576 RID: 5494
		customXmlMoveFromRangeStart,
		// Token: 0x04001577 RID: 5495
		customXmlMoveToRangeEnd,
		// Token: 0x04001578 RID: 5496
		customXmlMoveToRangeStart,
		// Token: 0x04001579 RID: 5497
		del,
		// Token: 0x0400157A RID: 5498
		ins,
		// Token: 0x0400157B RID: 5499
		moveFrom,
		// Token: 0x0400157C RID: 5500
		moveFromRangeEnd,
		// Token: 0x0400157D RID: 5501
		moveFromRangeStart,
		// Token: 0x0400157E RID: 5502
		moveTo,
		// Token: 0x0400157F RID: 5503
		moveToRangeEnd,
		// Token: 0x04001580 RID: 5504
		moveToRangeStart,
		// Token: 0x04001581 RID: 5505
		permEnd,
		// Token: 0x04001582 RID: 5506
		permStart,
		// Token: 0x04001583 RID: 5507
		proofErr,
		// Token: 0x04001584 RID: 5508
		r
	}
}

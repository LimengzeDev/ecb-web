using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003A0 RID: 928
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType6
	{
		// Token: 0x040015DA RID: 5594
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:acc")]
		acc,
		// Token: 0x040015DB RID: 5595
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:bar")]
		bar,
		// Token: 0x040015DC RID: 5596
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:borderBox")]
		borderBox,
		// Token: 0x040015DD RID: 5597
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:box")]
		box,
		// Token: 0x040015DE RID: 5598
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:d")]
		d,
		// Token: 0x040015DF RID: 5599
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:eqArr")]
		eqArr,
		// Token: 0x040015E0 RID: 5600
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:f")]
		f,
		// Token: 0x040015E1 RID: 5601
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:func")]
		func,
		// Token: 0x040015E2 RID: 5602
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:groupChr")]
		groupChr,
		// Token: 0x040015E3 RID: 5603
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:limLow")]
		limLow,
		// Token: 0x040015E4 RID: 5604
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:limUpp")]
		limUpp,
		// Token: 0x040015E5 RID: 5605
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:m")]
		m,
		// Token: 0x040015E6 RID: 5606
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:nary")]
		nary,
		// Token: 0x040015E7 RID: 5607
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x040015E8 RID: 5608
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x040015E9 RID: 5609
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:phant")]
		phant,
		// Token: 0x040015EA RID: 5610
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:r")]
		r,
		// Token: 0x040015EB RID: 5611
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:rad")]
		rad,
		// Token: 0x040015EC RID: 5612
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:sPre")]
		sPre,
		// Token: 0x040015ED RID: 5613
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:sSub")]
		sSub,
		// Token: 0x040015EE RID: 5614
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:sSubSup")]
		sSubSup,
		// Token: 0x040015EF RID: 5615
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:sSup")]
		sSup,
		// Token: 0x040015F0 RID: 5616
		bookmarkEnd,
		// Token: 0x040015F1 RID: 5617
		bookmarkStart,
		// Token: 0x040015F2 RID: 5618
		commentRangeEnd,
		// Token: 0x040015F3 RID: 5619
		commentRangeStart,
		// Token: 0x040015F4 RID: 5620
		customXml,
		// Token: 0x040015F5 RID: 5621
		customXmlDelRangeEnd,
		// Token: 0x040015F6 RID: 5622
		customXmlDelRangeStart,
		// Token: 0x040015F7 RID: 5623
		customXmlInsRangeEnd,
		// Token: 0x040015F8 RID: 5624
		customXmlInsRangeStart,
		// Token: 0x040015F9 RID: 5625
		customXmlMoveFromRangeEnd,
		// Token: 0x040015FA RID: 5626
		customXmlMoveFromRangeStart,
		// Token: 0x040015FB RID: 5627
		customXmlMoveToRangeEnd,
		// Token: 0x040015FC RID: 5628
		customXmlMoveToRangeStart,
		// Token: 0x040015FD RID: 5629
		del,
		// Token: 0x040015FE RID: 5630
		ins,
		// Token: 0x040015FF RID: 5631
		moveFrom,
		// Token: 0x04001600 RID: 5632
		moveFromRangeEnd,
		// Token: 0x04001601 RID: 5633
		moveFromRangeStart,
		// Token: 0x04001602 RID: 5634
		moveTo,
		// Token: 0x04001603 RID: 5635
		moveToRangeEnd,
		// Token: 0x04001604 RID: 5636
		moveToRangeStart,
		// Token: 0x04001605 RID: 5637
		permEnd,
		// Token: 0x04001606 RID: 5638
		permStart,
		// Token: 0x04001607 RID: 5639
		proofErr,
		// Token: 0x04001608 RID: 5640
		[XmlEnum("r")]
		r1,
		// Token: 0x04001609 RID: 5641
		sdt,
		// Token: 0x0400160A RID: 5642
		smartTag
	}
}

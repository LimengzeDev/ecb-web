using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000353 RID: 851
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType
	{
		// Token: 0x040013C7 RID: 5063
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x040013C8 RID: 5064
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x040013C9 RID: 5065
		altChunk,
		// Token: 0x040013CA RID: 5066
		bookmarkEnd,
		// Token: 0x040013CB RID: 5067
		bookmarkStart,
		// Token: 0x040013CC RID: 5068
		commentRangeEnd,
		// Token: 0x040013CD RID: 5069
		commentRangeStart,
		// Token: 0x040013CE RID: 5070
		customXml,
		// Token: 0x040013CF RID: 5071
		customXmlDelRangeEnd,
		// Token: 0x040013D0 RID: 5072
		customXmlDelRangeStart,
		// Token: 0x040013D1 RID: 5073
		customXmlInsRangeEnd,
		// Token: 0x040013D2 RID: 5074
		customXmlInsRangeStart,
		// Token: 0x040013D3 RID: 5075
		customXmlMoveFromRangeEnd,
		// Token: 0x040013D4 RID: 5076
		customXmlMoveFromRangeStart,
		// Token: 0x040013D5 RID: 5077
		customXmlMoveToRangeEnd,
		// Token: 0x040013D6 RID: 5078
		customXmlMoveToRangeStart,
		// Token: 0x040013D7 RID: 5079
		del,
		// Token: 0x040013D8 RID: 5080
		ins,
		// Token: 0x040013D9 RID: 5081
		moveFrom,
		// Token: 0x040013DA RID: 5082
		moveFromRangeEnd,
		// Token: 0x040013DB RID: 5083
		moveFromRangeStart,
		// Token: 0x040013DC RID: 5084
		moveTo,
		// Token: 0x040013DD RID: 5085
		moveToRangeEnd,
		// Token: 0x040013DE RID: 5086
		moveToRangeStart,
		// Token: 0x040013DF RID: 5087
		p,
		// Token: 0x040013E0 RID: 5088
		permEnd,
		// Token: 0x040013E1 RID: 5089
		permStart,
		// Token: 0x040013E2 RID: 5090
		proofErr,
		// Token: 0x040013E3 RID: 5091
		sdt,
		// Token: 0x040013E4 RID: 5092
		tbl
	}
}

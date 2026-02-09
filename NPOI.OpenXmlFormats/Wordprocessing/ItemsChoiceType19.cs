using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000335 RID: 821
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType19
	{
		// Token: 0x04001317 RID: 4887
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x04001318 RID: 4888
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x04001319 RID: 4889
		bookmarkEnd,
		// Token: 0x0400131A RID: 4890
		bookmarkStart,
		// Token: 0x0400131B RID: 4891
		commentRangeEnd,
		// Token: 0x0400131C RID: 4892
		commentRangeStart,
		// Token: 0x0400131D RID: 4893
		customXml,
		// Token: 0x0400131E RID: 4894
		customXmlDelRangeEnd,
		// Token: 0x0400131F RID: 4895
		customXmlDelRangeStart,
		// Token: 0x04001320 RID: 4896
		customXmlInsRangeEnd,
		// Token: 0x04001321 RID: 4897
		customXmlInsRangeStart,
		// Token: 0x04001322 RID: 4898
		customXmlMoveFromRangeEnd,
		// Token: 0x04001323 RID: 4899
		customXmlMoveFromRangeStart,
		// Token: 0x04001324 RID: 4900
		customXmlMoveToRangeEnd,
		// Token: 0x04001325 RID: 4901
		customXmlMoveToRangeStart,
		// Token: 0x04001326 RID: 4902
		del,
		// Token: 0x04001327 RID: 4903
		ins,
		// Token: 0x04001328 RID: 4904
		moveFrom,
		// Token: 0x04001329 RID: 4905
		moveFromRangeEnd,
		// Token: 0x0400132A RID: 4906
		moveFromRangeStart,
		// Token: 0x0400132B RID: 4907
		moveTo,
		// Token: 0x0400132C RID: 4908
		moveToRangeEnd,
		// Token: 0x0400132D RID: 4909
		moveToRangeStart,
		// Token: 0x0400132E RID: 4910
		p,
		// Token: 0x0400132F RID: 4911
		permEnd,
		// Token: 0x04001330 RID: 4912
		permStart,
		// Token: 0x04001331 RID: 4913
		proofErr,
		// Token: 0x04001332 RID: 4914
		sdt,
		// Token: 0x04001333 RID: 4915
		tbl
	}
}

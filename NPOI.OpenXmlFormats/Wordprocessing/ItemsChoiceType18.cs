using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200033B RID: 827
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType18
	{
		// Token: 0x04001352 RID: 4946
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x04001353 RID: 4947
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x04001354 RID: 4948
		bookmarkEnd,
		// Token: 0x04001355 RID: 4949
		bookmarkStart,
		// Token: 0x04001356 RID: 4950
		commentRangeEnd,
		// Token: 0x04001357 RID: 4951
		commentRangeStart,
		// Token: 0x04001358 RID: 4952
		customXml,
		// Token: 0x04001359 RID: 4953
		customXmlDelRangeEnd,
		// Token: 0x0400135A RID: 4954
		customXmlDelRangeStart,
		// Token: 0x0400135B RID: 4955
		customXmlInsRangeEnd,
		// Token: 0x0400135C RID: 4956
		customXmlInsRangeStart,
		// Token: 0x0400135D RID: 4957
		customXmlMoveFromRangeEnd,
		// Token: 0x0400135E RID: 4958
		customXmlMoveFromRangeStart,
		// Token: 0x0400135F RID: 4959
		customXmlMoveToRangeEnd,
		// Token: 0x04001360 RID: 4960
		customXmlMoveToRangeStart,
		// Token: 0x04001361 RID: 4961
		del,
		// Token: 0x04001362 RID: 4962
		fldSimple,
		// Token: 0x04001363 RID: 4963
		hyperlink,
		// Token: 0x04001364 RID: 4964
		ins,
		// Token: 0x04001365 RID: 4965
		moveFrom,
		// Token: 0x04001366 RID: 4966
		moveFromRangeEnd,
		// Token: 0x04001367 RID: 4967
		moveFromRangeStart,
		// Token: 0x04001368 RID: 4968
		moveTo,
		// Token: 0x04001369 RID: 4969
		moveToRangeEnd,
		// Token: 0x0400136A RID: 4970
		moveToRangeStart,
		// Token: 0x0400136B RID: 4971
		permEnd,
		// Token: 0x0400136C RID: 4972
		permStart,
		// Token: 0x0400136D RID: 4973
		proofErr,
		// Token: 0x0400136E RID: 4974
		r,
		// Token: 0x0400136F RID: 4975
		sdt,
		// Token: 0x04001370 RID: 4976
		smartTag,
		// Token: 0x04001371 RID: 4977
		subDoc
	}
}

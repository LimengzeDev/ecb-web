using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002BF RID: 703
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType21
	{
		// Token: 0x04000FDA RID: 4058
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x04000FDB RID: 4059
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x04000FDC RID: 4060
		bookmarkEnd,
		// Token: 0x04000FDD RID: 4061
		bookmarkStart,
		// Token: 0x04000FDE RID: 4062
		commentRangeEnd,
		// Token: 0x04000FDF RID: 4063
		commentRangeStart,
		// Token: 0x04000FE0 RID: 4064
		customXml,
		// Token: 0x04000FE1 RID: 4065
		customXmlDelRangeEnd,
		// Token: 0x04000FE2 RID: 4066
		customXmlDelRangeStart,
		// Token: 0x04000FE3 RID: 4067
		customXmlInsRangeEnd,
		// Token: 0x04000FE4 RID: 4068
		customXmlInsRangeStart,
		// Token: 0x04000FE5 RID: 4069
		customXmlMoveFromRangeEnd,
		// Token: 0x04000FE6 RID: 4070
		customXmlMoveFromRangeStart,
		// Token: 0x04000FE7 RID: 4071
		customXmlMoveToRangeEnd,
		// Token: 0x04000FE8 RID: 4072
		customXmlMoveToRangeStart,
		// Token: 0x04000FE9 RID: 4073
		del,
		// Token: 0x04000FEA RID: 4074
		ins,
		// Token: 0x04000FEB RID: 4075
		moveFrom,
		// Token: 0x04000FEC RID: 4076
		moveFromRangeEnd,
		// Token: 0x04000FED RID: 4077
		moveFromRangeStart,
		// Token: 0x04000FEE RID: 4078
		moveTo,
		// Token: 0x04000FEF RID: 4079
		moveToRangeEnd,
		// Token: 0x04000FF0 RID: 4080
		moveToRangeStart,
		// Token: 0x04000FF1 RID: 4081
		permEnd,
		// Token: 0x04000FF2 RID: 4082
		permStart,
		// Token: 0x04000FF3 RID: 4083
		proofErr,
		// Token: 0x04000FF4 RID: 4084
		sdt,
		// Token: 0x04000FF5 RID: 4085
		tr
	}
}

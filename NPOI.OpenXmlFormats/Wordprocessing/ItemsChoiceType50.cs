using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002BB RID: 699
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType50
	{
		// Token: 0x04000FB1 RID: 4017
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x04000FB2 RID: 4018
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x04000FB3 RID: 4019
		altChunk,
		// Token: 0x04000FB4 RID: 4020
		bookmarkEnd,
		// Token: 0x04000FB5 RID: 4021
		bookmarkStart,
		// Token: 0x04000FB6 RID: 4022
		commentRangeEnd,
		// Token: 0x04000FB7 RID: 4023
		commentRangeStart,
		// Token: 0x04000FB8 RID: 4024
		customXml,
		// Token: 0x04000FB9 RID: 4025
		customXmlDelRangeEnd,
		// Token: 0x04000FBA RID: 4026
		customXmlDelRangeStart,
		// Token: 0x04000FBB RID: 4027
		customXmlInsRangeEnd,
		// Token: 0x04000FBC RID: 4028
		customXmlInsRangeStart,
		// Token: 0x04000FBD RID: 4029
		customXmlMoveFromRangeEnd,
		// Token: 0x04000FBE RID: 4030
		customXmlMoveFromRangeStart,
		// Token: 0x04000FBF RID: 4031
		customXmlMoveToRangeEnd,
		// Token: 0x04000FC0 RID: 4032
		customXmlMoveToRangeStart,
		// Token: 0x04000FC1 RID: 4033
		del,
		// Token: 0x04000FC2 RID: 4034
		ins,
		// Token: 0x04000FC3 RID: 4035
		moveFrom,
		// Token: 0x04000FC4 RID: 4036
		moveFromRangeEnd,
		// Token: 0x04000FC5 RID: 4037
		moveFromRangeStart,
		// Token: 0x04000FC6 RID: 4038
		moveTo,
		// Token: 0x04000FC7 RID: 4039
		moveToRangeEnd,
		// Token: 0x04000FC8 RID: 4040
		moveToRangeStart,
		// Token: 0x04000FC9 RID: 4041
		p,
		// Token: 0x04000FCA RID: 4042
		permEnd,
		// Token: 0x04000FCB RID: 4043
		permStart,
		// Token: 0x04000FCC RID: 4044
		proofErr,
		// Token: 0x04000FCD RID: 4045
		sdt,
		// Token: 0x04000FCE RID: 4046
		tbl
	}
}

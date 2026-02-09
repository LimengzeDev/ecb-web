using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002C0 RID: 704
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType22
	{
		// Token: 0x04000FF7 RID: 4087
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x04000FF8 RID: 4088
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x04000FF9 RID: 4089
		bookmarkEnd,
		// Token: 0x04000FFA RID: 4090
		bookmarkStart,
		// Token: 0x04000FFB RID: 4091
		commentRangeEnd,
		// Token: 0x04000FFC RID: 4092
		commentRangeStart,
		// Token: 0x04000FFD RID: 4093
		customXml,
		// Token: 0x04000FFE RID: 4094
		customXmlDelRangeEnd,
		// Token: 0x04000FFF RID: 4095
		customXmlDelRangeStart,
		// Token: 0x04001000 RID: 4096
		customXmlInsRangeEnd,
		// Token: 0x04001001 RID: 4097
		customXmlInsRangeStart,
		// Token: 0x04001002 RID: 4098
		customXmlMoveFromRangeEnd,
		// Token: 0x04001003 RID: 4099
		customXmlMoveFromRangeStart,
		// Token: 0x04001004 RID: 4100
		customXmlMoveToRangeEnd,
		// Token: 0x04001005 RID: 4101
		customXmlMoveToRangeStart,
		// Token: 0x04001006 RID: 4102
		del,
		// Token: 0x04001007 RID: 4103
		ins,
		// Token: 0x04001008 RID: 4104
		moveFrom,
		// Token: 0x04001009 RID: 4105
		moveFromRangeEnd,
		// Token: 0x0400100A RID: 4106
		moveFromRangeStart,
		// Token: 0x0400100B RID: 4107
		moveTo,
		// Token: 0x0400100C RID: 4108
		moveToRangeEnd,
		// Token: 0x0400100D RID: 4109
		moveToRangeStart,
		// Token: 0x0400100E RID: 4110
		permEnd,
		// Token: 0x0400100F RID: 4111
		permStart,
		// Token: 0x04001010 RID: 4112
		proofErr,
		// Token: 0x04001011 RID: 4113
		sdt,
		// Token: 0x04001012 RID: 4114
		tr
	}
}

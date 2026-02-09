using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002C8 RID: 712
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType27
	{
		// Token: 0x04001088 RID: 4232
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x04001089 RID: 4233
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x0400108A RID: 4234
		bookmarkEnd,
		// Token: 0x0400108B RID: 4235
		bookmarkStart,
		// Token: 0x0400108C RID: 4236
		commentRangeEnd,
		// Token: 0x0400108D RID: 4237
		commentRangeStart,
		// Token: 0x0400108E RID: 4238
		customXml,
		// Token: 0x0400108F RID: 4239
		customXmlDelRangeEnd,
		// Token: 0x04001090 RID: 4240
		customXmlDelRangeStart,
		// Token: 0x04001091 RID: 4241
		customXmlInsRangeEnd,
		// Token: 0x04001092 RID: 4242
		customXmlInsRangeStart,
		// Token: 0x04001093 RID: 4243
		customXmlMoveFromRangeEnd,
		// Token: 0x04001094 RID: 4244
		customXmlMoveFromRangeStart,
		// Token: 0x04001095 RID: 4245
		customXmlMoveToRangeEnd,
		// Token: 0x04001096 RID: 4246
		customXmlMoveToRangeStart,
		// Token: 0x04001097 RID: 4247
		del,
		// Token: 0x04001098 RID: 4248
		ins,
		// Token: 0x04001099 RID: 4249
		moveFrom,
		// Token: 0x0400109A RID: 4250
		moveFromRangeEnd,
		// Token: 0x0400109B RID: 4251
		moveFromRangeStart,
		// Token: 0x0400109C RID: 4252
		moveTo,
		// Token: 0x0400109D RID: 4253
		moveToRangeEnd,
		// Token: 0x0400109E RID: 4254
		moveToRangeStart,
		// Token: 0x0400109F RID: 4255
		permEnd,
		// Token: 0x040010A0 RID: 4256
		permStart,
		// Token: 0x040010A1 RID: 4257
		proofErr,
		// Token: 0x040010A2 RID: 4258
		sdt,
		// Token: 0x040010A3 RID: 4259
		tc
	}
}

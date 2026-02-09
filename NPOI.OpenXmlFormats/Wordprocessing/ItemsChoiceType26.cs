using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002C6 RID: 710
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType26
	{
		// Token: 0x04001065 RID: 4197
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x04001066 RID: 4198
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x04001067 RID: 4199
		bookmarkEnd,
		// Token: 0x04001068 RID: 4200
		bookmarkStart,
		// Token: 0x04001069 RID: 4201
		commentRangeEnd,
		// Token: 0x0400106A RID: 4202
		commentRangeStart,
		// Token: 0x0400106B RID: 4203
		customXml,
		// Token: 0x0400106C RID: 4204
		customXmlDelRangeEnd,
		// Token: 0x0400106D RID: 4205
		customXmlDelRangeStart,
		// Token: 0x0400106E RID: 4206
		customXmlInsRangeEnd,
		// Token: 0x0400106F RID: 4207
		customXmlInsRangeStart,
		// Token: 0x04001070 RID: 4208
		customXmlMoveFromRangeEnd,
		// Token: 0x04001071 RID: 4209
		customXmlMoveFromRangeStart,
		// Token: 0x04001072 RID: 4210
		customXmlMoveToRangeEnd,
		// Token: 0x04001073 RID: 4211
		customXmlMoveToRangeStart,
		// Token: 0x04001074 RID: 4212
		del,
		// Token: 0x04001075 RID: 4213
		ins,
		// Token: 0x04001076 RID: 4214
		moveFrom,
		// Token: 0x04001077 RID: 4215
		moveFromRangeEnd,
		// Token: 0x04001078 RID: 4216
		moveFromRangeStart,
		// Token: 0x04001079 RID: 4217
		moveTo,
		// Token: 0x0400107A RID: 4218
		moveToRangeEnd,
		// Token: 0x0400107B RID: 4219
		moveToRangeStart,
		// Token: 0x0400107C RID: 4220
		p,
		// Token: 0x0400107D RID: 4221
		permEnd,
		// Token: 0x0400107E RID: 4222
		permStart,
		// Token: 0x0400107F RID: 4223
		proofErr,
		// Token: 0x04001080 RID: 4224
		sdt,
		// Token: 0x04001081 RID: 4225
		tbl
	}
}

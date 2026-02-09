using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002C4 RID: 708
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType25
	{
		// Token: 0x0400103F RID: 4159
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x04001040 RID: 4160
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x04001041 RID: 4161
		bookmarkEnd,
		// Token: 0x04001042 RID: 4162
		bookmarkStart,
		// Token: 0x04001043 RID: 4163
		commentRangeEnd,
		// Token: 0x04001044 RID: 4164
		commentRangeStart,
		// Token: 0x04001045 RID: 4165
		customXml,
		// Token: 0x04001046 RID: 4166
		customXmlDelRangeEnd,
		// Token: 0x04001047 RID: 4167
		customXmlDelRangeStart,
		// Token: 0x04001048 RID: 4168
		customXmlInsRangeEnd,
		// Token: 0x04001049 RID: 4169
		customXmlInsRangeStart,
		// Token: 0x0400104A RID: 4170
		customXmlMoveFromRangeEnd,
		// Token: 0x0400104B RID: 4171
		customXmlMoveFromRangeStart,
		// Token: 0x0400104C RID: 4172
		customXmlMoveToRangeEnd,
		// Token: 0x0400104D RID: 4173
		customXmlMoveToRangeStart,
		// Token: 0x0400104E RID: 4174
		del,
		// Token: 0x0400104F RID: 4175
		fldSimple,
		// Token: 0x04001050 RID: 4176
		hyperlink,
		// Token: 0x04001051 RID: 4177
		ins,
		// Token: 0x04001052 RID: 4178
		moveFrom,
		// Token: 0x04001053 RID: 4179
		moveFromRangeEnd,
		// Token: 0x04001054 RID: 4180
		moveFromRangeStart,
		// Token: 0x04001055 RID: 4181
		moveTo,
		// Token: 0x04001056 RID: 4182
		moveToRangeEnd,
		// Token: 0x04001057 RID: 4183
		moveToRangeStart,
		// Token: 0x04001058 RID: 4184
		permEnd,
		// Token: 0x04001059 RID: 4185
		permStart,
		// Token: 0x0400105A RID: 4186
		proofErr,
		// Token: 0x0400105B RID: 4187
		r,
		// Token: 0x0400105C RID: 4188
		sdt,
		// Token: 0x0400105D RID: 4189
		smartTag,
		// Token: 0x0400105E RID: 4190
		subDoc
	}
}

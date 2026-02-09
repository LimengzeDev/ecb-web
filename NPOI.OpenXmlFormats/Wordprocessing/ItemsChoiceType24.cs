using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002C2 RID: 706
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType24
	{
		// Token: 0x04001019 RID: 4121
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x0400101A RID: 4122
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x0400101B RID: 4123
		bookmarkEnd,
		// Token: 0x0400101C RID: 4124
		bookmarkStart,
		// Token: 0x0400101D RID: 4125
		commentRangeEnd,
		// Token: 0x0400101E RID: 4126
		commentRangeStart,
		// Token: 0x0400101F RID: 4127
		customXml,
		// Token: 0x04001020 RID: 4128
		customXmlDelRangeEnd,
		// Token: 0x04001021 RID: 4129
		customXmlDelRangeStart,
		// Token: 0x04001022 RID: 4130
		customXmlInsRangeEnd,
		// Token: 0x04001023 RID: 4131
		customXmlInsRangeStart,
		// Token: 0x04001024 RID: 4132
		customXmlMoveFromRangeEnd,
		// Token: 0x04001025 RID: 4133
		customXmlMoveFromRangeStart,
		// Token: 0x04001026 RID: 4134
		customXmlMoveToRangeEnd,
		// Token: 0x04001027 RID: 4135
		customXmlMoveToRangeStart,
		// Token: 0x04001028 RID: 4136
		del,
		// Token: 0x04001029 RID: 4137
		fldSimple,
		// Token: 0x0400102A RID: 4138
		hyperlink,
		// Token: 0x0400102B RID: 4139
		ins,
		// Token: 0x0400102C RID: 4140
		moveFrom,
		// Token: 0x0400102D RID: 4141
		moveFromRangeEnd,
		// Token: 0x0400102E RID: 4142
		moveFromRangeStart,
		// Token: 0x0400102F RID: 4143
		moveTo,
		// Token: 0x04001030 RID: 4144
		moveToRangeEnd,
		// Token: 0x04001031 RID: 4145
		moveToRangeStart,
		// Token: 0x04001032 RID: 4146
		permEnd,
		// Token: 0x04001033 RID: 4147
		permStart,
		// Token: 0x04001034 RID: 4148
		proofErr,
		// Token: 0x04001035 RID: 4149
		r,
		// Token: 0x04001036 RID: 4150
		sdt,
		// Token: 0x04001037 RID: 4151
		smartTag,
		// Token: 0x04001038 RID: 4152
		subDoc
	}
}

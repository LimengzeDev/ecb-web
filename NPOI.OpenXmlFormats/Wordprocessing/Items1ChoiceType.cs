using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002CA RID: 714
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum Items1ChoiceType
	{
		// Token: 0x040010A6 RID: 4262
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x040010A7 RID: 4263
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x040010A8 RID: 4264
		bookmarkEnd,
		// Token: 0x040010A9 RID: 4265
		bookmarkStart,
		// Token: 0x040010AA RID: 4266
		commentRangeEnd,
		// Token: 0x040010AB RID: 4267
		commentRangeStart,
		// Token: 0x040010AC RID: 4268
		customXml,
		// Token: 0x040010AD RID: 4269
		customXmlDelRangeEnd,
		// Token: 0x040010AE RID: 4270
		customXmlDelRangeStart,
		// Token: 0x040010AF RID: 4271
		customXmlInsRangeEnd,
		// Token: 0x040010B0 RID: 4272
		customXmlInsRangeStart,
		// Token: 0x040010B1 RID: 4273
		customXmlMoveFromRangeEnd,
		// Token: 0x040010B2 RID: 4274
		customXmlMoveFromRangeStart,
		// Token: 0x040010B3 RID: 4275
		customXmlMoveToRangeEnd,
		// Token: 0x040010B4 RID: 4276
		customXmlMoveToRangeStart,
		// Token: 0x040010B5 RID: 4277
		del,
		// Token: 0x040010B6 RID: 4278
		ins,
		// Token: 0x040010B7 RID: 4279
		moveFrom,
		// Token: 0x040010B8 RID: 4280
		moveFromRangeEnd,
		// Token: 0x040010B9 RID: 4281
		moveFromRangeStart,
		// Token: 0x040010BA RID: 4282
		moveTo,
		// Token: 0x040010BB RID: 4283
		moveToRangeEnd,
		// Token: 0x040010BC RID: 4284
		moveToRangeStart,
		// Token: 0x040010BD RID: 4285
		permEnd,
		// Token: 0x040010BE RID: 4286
		permStart,
		// Token: 0x040010BF RID: 4287
		proofErr,
		// Token: 0x040010C0 RID: 4288
		sdt,
		// Token: 0x040010C1 RID: 4289
		tr
	}
}

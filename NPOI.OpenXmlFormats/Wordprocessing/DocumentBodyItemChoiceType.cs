using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002CF RID: 719
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum DocumentBodyItemChoiceType
	{
		// Token: 0x040010C9 RID: 4297
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x040010CA RID: 4298
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x040010CB RID: 4299
		altChunk,
		// Token: 0x040010CC RID: 4300
		bookmarkEnd,
		// Token: 0x040010CD RID: 4301
		bookmarkStart,
		// Token: 0x040010CE RID: 4302
		commentRangeEnd,
		// Token: 0x040010CF RID: 4303
		commentRangeStart,
		// Token: 0x040010D0 RID: 4304
		customXml,
		// Token: 0x040010D1 RID: 4305
		customXmlDelRangeEnd,
		// Token: 0x040010D2 RID: 4306
		customXmlDelRangeStart,
		// Token: 0x040010D3 RID: 4307
		customXmlInsRangeEnd,
		// Token: 0x040010D4 RID: 4308
		customXmlInsRangeStart,
		// Token: 0x040010D5 RID: 4309
		customXmlMoveFromRangeEnd,
		// Token: 0x040010D6 RID: 4310
		customXmlMoveFromRangeStart,
		// Token: 0x040010D7 RID: 4311
		customXmlMoveToRangeEnd,
		// Token: 0x040010D8 RID: 4312
		customXmlMoveToRangeStart,
		// Token: 0x040010D9 RID: 4313
		del,
		// Token: 0x040010DA RID: 4314
		ins,
		// Token: 0x040010DB RID: 4315
		moveFrom,
		// Token: 0x040010DC RID: 4316
		moveFromRangeEnd,
		// Token: 0x040010DD RID: 4317
		moveFromRangeStart,
		// Token: 0x040010DE RID: 4318
		moveTo,
		// Token: 0x040010DF RID: 4319
		moveToRangeEnd,
		// Token: 0x040010E0 RID: 4320
		moveToRangeStart,
		// Token: 0x040010E1 RID: 4321
		p,
		// Token: 0x040010E2 RID: 4322
		permEnd,
		// Token: 0x040010E3 RID: 4323
		permStart,
		// Token: 0x040010E4 RID: 4324
		proofErr,
		// Token: 0x040010E5 RID: 4325
		sdt,
		// Token: 0x040010E6 RID: 4326
		tbl
	}
}

using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000375 RID: 885
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType8
	{
		// Token: 0x040014BB RID: 5307
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x040014BC RID: 5308
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x040014BD RID: 5309
		altChunk,
		// Token: 0x040014BE RID: 5310
		bookmarkEnd,
		// Token: 0x040014BF RID: 5311
		bookmarkStart,
		// Token: 0x040014C0 RID: 5312
		commentRangeEnd,
		// Token: 0x040014C1 RID: 5313
		commentRangeStart,
		// Token: 0x040014C2 RID: 5314
		customXml,
		// Token: 0x040014C3 RID: 5315
		customXmlDelRangeEnd,
		// Token: 0x040014C4 RID: 5316
		customXmlDelRangeStart,
		// Token: 0x040014C5 RID: 5317
		customXmlInsRangeEnd,
		// Token: 0x040014C6 RID: 5318
		customXmlInsRangeStart,
		// Token: 0x040014C7 RID: 5319
		customXmlMoveFromRangeEnd,
		// Token: 0x040014C8 RID: 5320
		customXmlMoveFromRangeStart,
		// Token: 0x040014C9 RID: 5321
		customXmlMoveToRangeEnd,
		// Token: 0x040014CA RID: 5322
		customXmlMoveToRangeStart,
		// Token: 0x040014CB RID: 5323
		del,
		// Token: 0x040014CC RID: 5324
		ins,
		// Token: 0x040014CD RID: 5325
		moveFrom,
		// Token: 0x040014CE RID: 5326
		moveFromRangeEnd,
		// Token: 0x040014CF RID: 5327
		moveFromRangeStart,
		// Token: 0x040014D0 RID: 5328
		moveTo,
		// Token: 0x040014D1 RID: 5329
		moveToRangeEnd,
		// Token: 0x040014D2 RID: 5330
		moveToRangeStart,
		// Token: 0x040014D3 RID: 5331
		p,
		// Token: 0x040014D4 RID: 5332
		permEnd,
		// Token: 0x040014D5 RID: 5333
		permStart,
		// Token: 0x040014D6 RID: 5334
		proofErr,
		// Token: 0x040014D7 RID: 5335
		sdt,
		// Token: 0x040014D8 RID: 5336
		tbl
	}
}

using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200036D RID: 877
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType12
	{
		// Token: 0x04001472 RID: 5234
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x04001473 RID: 5235
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x04001474 RID: 5236
		bookmarkEnd,
		// Token: 0x04001475 RID: 5237
		bookmarkStart,
		// Token: 0x04001476 RID: 5238
		commentRangeEnd,
		// Token: 0x04001477 RID: 5239
		commentRangeStart,
		// Token: 0x04001478 RID: 5240
		customXml,
		// Token: 0x04001479 RID: 5241
		customXmlDelRangeEnd,
		// Token: 0x0400147A RID: 5242
		customXmlDelRangeStart,
		// Token: 0x0400147B RID: 5243
		customXmlInsRangeEnd,
		// Token: 0x0400147C RID: 5244
		customXmlInsRangeStart,
		// Token: 0x0400147D RID: 5245
		customXmlMoveFromRangeEnd,
		// Token: 0x0400147E RID: 5246
		customXmlMoveFromRangeStart,
		// Token: 0x0400147F RID: 5247
		customXmlMoveToRangeEnd,
		// Token: 0x04001480 RID: 5248
		customXmlMoveToRangeStart,
		// Token: 0x04001481 RID: 5249
		del,
		// Token: 0x04001482 RID: 5250
		fldSimple,
		// Token: 0x04001483 RID: 5251
		hyperlink,
		// Token: 0x04001484 RID: 5252
		ins,
		// Token: 0x04001485 RID: 5253
		moveFrom,
		// Token: 0x04001486 RID: 5254
		moveFromRangeEnd,
		// Token: 0x04001487 RID: 5255
		moveFromRangeStart,
		// Token: 0x04001488 RID: 5256
		moveTo,
		// Token: 0x04001489 RID: 5257
		moveToRangeEnd,
		// Token: 0x0400148A RID: 5258
		moveToRangeStart,
		// Token: 0x0400148B RID: 5259
		permEnd,
		// Token: 0x0400148C RID: 5260
		permStart,
		// Token: 0x0400148D RID: 5261
		proofErr,
		// Token: 0x0400148E RID: 5262
		r,
		// Token: 0x0400148F RID: 5263
		sdt,
		// Token: 0x04001490 RID: 5264
		smartTag,
		// Token: 0x04001491 RID: 5265
		subDoc
	}
}

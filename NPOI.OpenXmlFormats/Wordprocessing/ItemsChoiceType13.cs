using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200036E RID: 878
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType13
	{
		// Token: 0x04001493 RID: 5267
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x04001494 RID: 5268
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x04001495 RID: 5269
		bookmarkEnd,
		// Token: 0x04001496 RID: 5270
		bookmarkStart,
		// Token: 0x04001497 RID: 5271
		commentRangeEnd,
		// Token: 0x04001498 RID: 5272
		commentRangeStart,
		// Token: 0x04001499 RID: 5273
		customXml,
		// Token: 0x0400149A RID: 5274
		customXmlDelRangeEnd,
		// Token: 0x0400149B RID: 5275
		customXmlDelRangeStart,
		// Token: 0x0400149C RID: 5276
		customXmlInsRangeEnd,
		// Token: 0x0400149D RID: 5277
		customXmlInsRangeStart,
		// Token: 0x0400149E RID: 5278
		customXmlMoveFromRangeEnd,
		// Token: 0x0400149F RID: 5279
		customXmlMoveFromRangeStart,
		// Token: 0x040014A0 RID: 5280
		customXmlMoveToRangeEnd,
		// Token: 0x040014A1 RID: 5281
		customXmlMoveToRangeStart,
		// Token: 0x040014A2 RID: 5282
		del,
		// Token: 0x040014A3 RID: 5283
		fldSimple,
		// Token: 0x040014A4 RID: 5284
		hyperlink,
		// Token: 0x040014A5 RID: 5285
		ins,
		// Token: 0x040014A6 RID: 5286
		moveFrom,
		// Token: 0x040014A7 RID: 5287
		moveFromRangeEnd,
		// Token: 0x040014A8 RID: 5288
		moveFromRangeStart,
		// Token: 0x040014A9 RID: 5289
		moveTo,
		// Token: 0x040014AA RID: 5290
		moveToRangeEnd,
		// Token: 0x040014AB RID: 5291
		moveToRangeStart,
		// Token: 0x040014AC RID: 5292
		permEnd,
		// Token: 0x040014AD RID: 5293
		permStart,
		// Token: 0x040014AE RID: 5294
		proofErr,
		// Token: 0x040014AF RID: 5295
		r,
		// Token: 0x040014B0 RID: 5296
		sdt,
		// Token: 0x040014B1 RID: 5297
		smartTag,
		// Token: 0x040014B2 RID: 5298
		subDoc
	}
}

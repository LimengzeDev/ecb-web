using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001BE RID: 446
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType7
	{
		// Token: 0x04000948 RID: 2376
		acc,
		// Token: 0x04000949 RID: 2377
		bar,
		// Token: 0x0400094A RID: 2378
		borderBox,
		// Token: 0x0400094B RID: 2379
		box,
		// Token: 0x0400094C RID: 2380
		d,
		// Token: 0x0400094D RID: 2381
		eqArr,
		// Token: 0x0400094E RID: 2382
		f,
		// Token: 0x0400094F RID: 2383
		func,
		// Token: 0x04000950 RID: 2384
		groupChr,
		// Token: 0x04000951 RID: 2385
		limLow,
		// Token: 0x04000952 RID: 2386
		limUpp,
		// Token: 0x04000953 RID: 2387
		m,
		// Token: 0x04000954 RID: 2388
		nary,
		// Token: 0x04000955 RID: 2389
		oMath,
		// Token: 0x04000956 RID: 2390
		oMathPara,
		// Token: 0x04000957 RID: 2391
		phant,
		// Token: 0x04000958 RID: 2392
		r,
		// Token: 0x04000959 RID: 2393
		rad,
		// Token: 0x0400095A RID: 2394
		sPre,
		// Token: 0x0400095B RID: 2395
		sSub,
		// Token: 0x0400095C RID: 2396
		sSubSup,
		// Token: 0x0400095D RID: 2397
		sSup,
		// Token: 0x0400095E RID: 2398
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:bookmarkEnd")]
		bookmarkEnd,
		// Token: 0x0400095F RID: 2399
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:bookmarkStart")]
		bookmarkStart,
		// Token: 0x04000960 RID: 2400
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:commentRangeEnd")]
		commentRangeEnd,
		// Token: 0x04000961 RID: 2401
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:commentRangeStart")]
		commentRangeStart,
		// Token: 0x04000962 RID: 2402
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:customXmlDelRangeEnd")]
		customXmlDelRangeEnd,
		// Token: 0x04000963 RID: 2403
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:customXmlDelRangeStart")]
		customXmlDelRangeStart,
		// Token: 0x04000964 RID: 2404
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:customXmlInsRangeEnd")]
		customXmlInsRangeEnd,
		// Token: 0x04000965 RID: 2405
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:customXmlInsRangeStart")]
		customXmlInsRangeStart,
		// Token: 0x04000966 RID: 2406
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:customXmlMoveFromRangeEnd")]
		customXmlMoveFromRangeEnd,
		// Token: 0x04000967 RID: 2407
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:customXmlMoveFromRangeStart")]
		customXmlMoveFromRangeStart,
		// Token: 0x04000968 RID: 2408
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:customXmlMoveToRangeEnd")]
		customXmlMoveToRangeEnd,
		// Token: 0x04000969 RID: 2409
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:customXmlMoveToRangeStart")]
		customXmlMoveToRangeStart,
		// Token: 0x0400096A RID: 2410
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:del")]
		del,
		// Token: 0x0400096B RID: 2411
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:ins")]
		ins,
		// Token: 0x0400096C RID: 2412
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:moveFrom")]
		moveFrom,
		// Token: 0x0400096D RID: 2413
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:moveFromRangeEnd")]
		moveFromRangeEnd,
		// Token: 0x0400096E RID: 2414
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:moveFromRangeStart")]
		moveFromRangeStart,
		// Token: 0x0400096F RID: 2415
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:moveTo")]
		moveTo,
		// Token: 0x04000970 RID: 2416
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:moveToRangeEnd")]
		moveToRangeEnd,
		// Token: 0x04000971 RID: 2417
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:moveToRangeStart")]
		moveToRangeStart,
		// Token: 0x04000972 RID: 2418
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:permEnd")]
		permEnd,
		// Token: 0x04000973 RID: 2419
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:permStart")]
		permStart,
		// Token: 0x04000974 RID: 2420
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:proofErr")]
		proofErr
	}
}

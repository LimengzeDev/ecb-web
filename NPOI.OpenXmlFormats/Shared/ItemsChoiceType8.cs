using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001EA RID: 490
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType8
	{
		// Token: 0x040009F3 RID: 2547
		acc,
		// Token: 0x040009F4 RID: 2548
		bar,
		// Token: 0x040009F5 RID: 2549
		borderBox,
		// Token: 0x040009F6 RID: 2550
		box,
		// Token: 0x040009F7 RID: 2551
		d,
		// Token: 0x040009F8 RID: 2552
		eqArr,
		// Token: 0x040009F9 RID: 2553
		f,
		// Token: 0x040009FA RID: 2554
		func,
		// Token: 0x040009FB RID: 2555
		groupChr,
		// Token: 0x040009FC RID: 2556
		limLow,
		// Token: 0x040009FD RID: 2557
		limUpp,
		// Token: 0x040009FE RID: 2558
		m,
		// Token: 0x040009FF RID: 2559
		nary,
		// Token: 0x04000A00 RID: 2560
		oMath,
		// Token: 0x04000A01 RID: 2561
		oMathPara,
		// Token: 0x04000A02 RID: 2562
		phant,
		// Token: 0x04000A03 RID: 2563
		r,
		// Token: 0x04000A04 RID: 2564
		rad,
		// Token: 0x04000A05 RID: 2565
		sPre,
		// Token: 0x04000A06 RID: 2566
		sSub,
		// Token: 0x04000A07 RID: 2567
		sSubSup,
		// Token: 0x04000A08 RID: 2568
		sSup,
		// Token: 0x04000A09 RID: 2569
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:bookmarkEnd")]
		bookmarkEnd,
		// Token: 0x04000A0A RID: 2570
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:bookmarkStart")]
		bookmarkStart,
		// Token: 0x04000A0B RID: 2571
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:commentRangeEnd")]
		commentRangeEnd,
		// Token: 0x04000A0C RID: 2572
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:commentRangeStart")]
		commentRangeStart,
		// Token: 0x04000A0D RID: 2573
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:customXmlDelRangeEnd")]
		customXmlDelRangeEnd,
		// Token: 0x04000A0E RID: 2574
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:customXmlDelRangeStart")]
		customXmlDelRangeStart,
		// Token: 0x04000A0F RID: 2575
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:customXmlInsRangeEnd")]
		customXmlInsRangeEnd,
		// Token: 0x04000A10 RID: 2576
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:customXmlInsRangeStart")]
		customXmlInsRangeStart,
		// Token: 0x04000A11 RID: 2577
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:customXmlMoveFromRangeEnd")]
		customXmlMoveFromRangeEnd,
		// Token: 0x04000A12 RID: 2578
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:customXmlMoveFromRangeStart")]
		customXmlMoveFromRangeStart,
		// Token: 0x04000A13 RID: 2579
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:customXmlMoveToRangeEnd")]
		customXmlMoveToRangeEnd,
		// Token: 0x04000A14 RID: 2580
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:customXmlMoveToRangeStart")]
		customXmlMoveToRangeStart,
		// Token: 0x04000A15 RID: 2581
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:del")]
		del,
		// Token: 0x04000A16 RID: 2582
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:ins")]
		ins,
		// Token: 0x04000A17 RID: 2583
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:moveFrom")]
		moveFrom,
		// Token: 0x04000A18 RID: 2584
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:moveFromRangeEnd")]
		moveFromRangeEnd,
		// Token: 0x04000A19 RID: 2585
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:moveFromRangeStart")]
		moveFromRangeStart,
		// Token: 0x04000A1A RID: 2586
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:moveTo")]
		moveTo,
		// Token: 0x04000A1B RID: 2587
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:moveToRangeEnd")]
		moveToRangeEnd,
		// Token: 0x04000A1C RID: 2588
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:moveToRangeStart")]
		moveToRangeStart,
		// Token: 0x04000A1D RID: 2589
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:permEnd")]
		permEnd,
		// Token: 0x04000A1E RID: 2590
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:permStart")]
		permStart,
		// Token: 0x04000A1F RID: 2591
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:proofErr")]
		proofErr
	}
}

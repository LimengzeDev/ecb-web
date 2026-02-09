using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001B8 RID: 440
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType6
	{
		// Token: 0x0400091A RID: 2330
		t,
		// Token: 0x0400091B RID: 2331
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:annotationRef")]
		annotationRef,
		// Token: 0x0400091C RID: 2332
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:br")]
		br,
		// Token: 0x0400091D RID: 2333
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:commentReference")]
		commentReference,
		// Token: 0x0400091E RID: 2334
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:continuationSeparator")]
		continuationSeparator,
		// Token: 0x0400091F RID: 2335
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:cr")]
		cr,
		// Token: 0x04000920 RID: 2336
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:dayLong")]
		dayLong,
		// Token: 0x04000921 RID: 2337
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:dayShort")]
		dayShort,
		// Token: 0x04000922 RID: 2338
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:delInstrText")]
		delInstrText,
		// Token: 0x04000923 RID: 2339
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:delText")]
		delText,
		// Token: 0x04000924 RID: 2340
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:drawing")]
		drawing,
		// Token: 0x04000925 RID: 2341
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:endnoteRef")]
		endnoteRef,
		// Token: 0x04000926 RID: 2342
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:endnoteReference")]
		endnoteReference,
		// Token: 0x04000927 RID: 2343
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:fldChar")]
		fldChar,
		// Token: 0x04000928 RID: 2344
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:footnoteRef")]
		footnoteRef,
		// Token: 0x04000929 RID: 2345
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:footnoteReference")]
		footnoteReference,
		// Token: 0x0400092A RID: 2346
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:instrText")]
		instrText,
		// Token: 0x0400092B RID: 2347
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:lastRenderedPageBreak")]
		lastRenderedPageBreak,
		// Token: 0x0400092C RID: 2348
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:monthLong")]
		monthLong,
		// Token: 0x0400092D RID: 2349
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:monthShort")]
		monthShort,
		// Token: 0x0400092E RID: 2350
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:noBreakHyphen")]
		noBreakHyphen,
		// Token: 0x0400092F RID: 2351
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:object")]
		@object,
		// Token: 0x04000930 RID: 2352
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:pgNum")]
		pgNum,
		// Token: 0x04000931 RID: 2353
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:pict")]
		pict,
		// Token: 0x04000932 RID: 2354
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:ptab")]
		ptab,
		// Token: 0x04000933 RID: 2355
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:ruby")]
		ruby,
		// Token: 0x04000934 RID: 2356
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:separator")]
		separator,
		// Token: 0x04000935 RID: 2357
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:softHyphen")]
		softHyphen,
		// Token: 0x04000936 RID: 2358
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:sym")]
		sym,
		// Token: 0x04000937 RID: 2359
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:t")]
		t1,
		// Token: 0x04000938 RID: 2360
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:tab")]
		tab,
		// Token: 0x04000939 RID: 2361
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:yearLong")]
		yearLong,
		// Token: 0x0400093A RID: 2362
		[XmlEnum("http://schemas.openxmlformats.org/wordprocessingml/2006/main:yearShort")]
		yearShort
	}
}

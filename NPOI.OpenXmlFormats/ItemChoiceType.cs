using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x020003E2 RID: 994
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes", IncludeInSchema = false)]
	[Serializable]
	public enum ItemChoiceType
	{
		// Token: 0x040018D8 RID: 6360
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:array")]
		array,
		// Token: 0x040018D9 RID: 6361
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:blob")]
		blob,
		// Token: 0x040018DA RID: 6362
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:bool")]
		@bool,
		// Token: 0x040018DB RID: 6363
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:bstr")]
		bstr,
		// Token: 0x040018DC RID: 6364
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:cf")]
		cf,
		// Token: 0x040018DD RID: 6365
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:clsid")]
		clsid,
		// Token: 0x040018DE RID: 6366
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:cy")]
		cy,
		// Token: 0x040018DF RID: 6367
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:date")]
		date,
		// Token: 0x040018E0 RID: 6368
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:decimal")]
		@decimal,
		// Token: 0x040018E1 RID: 6369
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:empty")]
		empty,
		// Token: 0x040018E2 RID: 6370
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:error")]
		error,
		// Token: 0x040018E3 RID: 6371
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:filetime")]
		filetime,
		// Token: 0x040018E4 RID: 6372
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:i1")]
		i1,
		// Token: 0x040018E5 RID: 6373
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:i2")]
		i2,
		// Token: 0x040018E6 RID: 6374
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:i4")]
		i4,
		// Token: 0x040018E7 RID: 6375
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:i8")]
		i8,
		// Token: 0x040018E8 RID: 6376
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:int")]
		@int,
		// Token: 0x040018E9 RID: 6377
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:lpstr")]
		lpstr,
		// Token: 0x040018EA RID: 6378
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:lpwstr")]
		lpwstr,
		// Token: 0x040018EB RID: 6379
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:null")]
		@null,
		// Token: 0x040018EC RID: 6380
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:oblob")]
		oblob,
		// Token: 0x040018ED RID: 6381
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:ostorage")]
		ostorage,
		// Token: 0x040018EE RID: 6382
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:ostream")]
		ostream,
		// Token: 0x040018EF RID: 6383
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:r4")]
		r4,
		// Token: 0x040018F0 RID: 6384
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:r8")]
		r8,
		// Token: 0x040018F1 RID: 6385
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:storage")]
		storage,
		// Token: 0x040018F2 RID: 6386
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:stream")]
		stream,
		// Token: 0x040018F3 RID: 6387
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:ui1")]
		ui1,
		// Token: 0x040018F4 RID: 6388
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:ui2")]
		ui2,
		// Token: 0x040018F5 RID: 6389
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:ui4")]
		ui4,
		// Token: 0x040018F6 RID: 6390
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:ui8")]
		ui8,
		// Token: 0x040018F7 RID: 6391
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:uint")]
		@uint,
		// Token: 0x040018F8 RID: 6392
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:vector")]
		vector,
		// Token: 0x040018F9 RID: 6393
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes:vstream")]
		vstream
	}
}

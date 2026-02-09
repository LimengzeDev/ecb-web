using System;
using NPOI.OpenXmlFormats.Dml;
using NPOI.OpenXmlFormats.Dml.Spreadsheet;

namespace NPOI.XSSF.Model
{
	// Token: 0x0200001C RID: 28
	public abstract class ParagraphPropertyFetcher
	{
		// Token: 0x0600013C RID: 316
		public abstract bool Fetch(CT_TextParagraphProperties props);

		// Token: 0x0600013D RID: 317
		public abstract bool Fetch(CT_Shape props);
	}
}

using System;
using System.Collections.Generic;
using System.Xml;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000A9 RID: 169
	public interface IBody
	{
		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600092C RID: 2348
		POIXMLDocumentPart Part { get; }

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600092D RID: 2349
		BodyType PartType { get; }

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x0600092E RID: 2350
		IList<IBodyElement> BodyElements { get; }

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600092F RID: 2351
		IList<XWPFParagraph> Paragraphs { get; }

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000930 RID: 2352
		IList<XWPFTable> Tables { get; }

		// Token: 0x06000931 RID: 2353
		XWPFParagraph GetParagraph(CT_P p);

		// Token: 0x06000932 RID: 2354
		XWPFTable GetTable(CT_Tbl ctTable);

		// Token: 0x06000933 RID: 2355
		XWPFParagraph GetParagraphArray(int pos);

		// Token: 0x06000934 RID: 2356
		XWPFTable GetTableArray(int pos);

		// Token: 0x06000935 RID: 2357
		XWPFParagraph InsertNewParagraph(XmlDocument cursor);

		// Token: 0x06000936 RID: 2358
		XWPFTable InsertNewTbl(XmlDocument cursor);

		// Token: 0x06000937 RID: 2359
		void InsertTable(int pos, XWPFTable table);

		// Token: 0x06000938 RID: 2360
		XWPFTableCell GetTableCell(CT_Tc cell);

		// Token: 0x06000939 RID: 2361
		XWPFDocument GetXWPFDocument();
	}
}

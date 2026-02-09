using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000C2 RID: 194
	public class XWPFFootnotes : POIXMLDocumentPart
	{
		// Token: 0x06000A17 RID: 2583 RVA: 0x00026F1D File Offset: 0x0002511D
		public XWPFFootnotes(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x00026F32 File Offset: 0x00025132
		public XWPFFootnotes()
		{
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x00026F48 File Offset: 0x00025148
		internal override void OnDocumentRead()
		{
			try
			{
				XmlDocument doc = POIXMLDocumentPart.ConvertStreamToXml(base.GetPackagePart().GetInputStream());
				FootnotesDocument footnotesDocument = FootnotesDocument.Parse(doc, POIXMLDocumentPart.NamespaceManager);
				this.ctFootnotes = footnotesDocument.Footnotes;
			}
			catch (XmlException)
			{
				throw new POIXMLException();
			}
			if (this.ctFootnotes.footnote != null)
			{
				foreach (CT_FtnEdn note in this.ctFootnotes.footnote)
				{
					this.listFootnote.Add(new XWPFFootnote(note, this));
				}
			}
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x00026FF8 File Offset: 0x000251F8
		protected internal override void Commit()
		{
			PackagePart packagePart = base.GetPackagePart();
			using (Stream outputStream = packagePart.GetOutputStream())
			{
				FootnotesDocument footnotesDocument = new FootnotesDocument(this.ctFootnotes);
				footnotesDocument.Save(outputStream);
			}
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x00027044 File Offset: 0x00025244
		public List<XWPFFootnote> GetFootnotesList()
		{
			return this.listFootnote;
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x0002704C File Offset: 0x0002524C
		public XWPFFootnote GetFootnoteById(int id)
		{
			foreach (XWPFFootnote xwpffootnote in this.listFootnote)
			{
				if (xwpffootnote.GetCTFtnEdn().id == id.ToString())
				{
					return xwpffootnote;
				}
			}
			return null;
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x000270B8 File Offset: 0x000252B8
		public void SetFootnotes(CT_Footnotes footnotes)
		{
			this.ctFootnotes = footnotes;
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x000270C1 File Offset: 0x000252C1
		public void AddFootnote(XWPFFootnote footnote)
		{
			this.listFootnote.Add(footnote);
			this.ctFootnotes.AddNewFootnote().Set(footnote.GetCTFtnEdn());
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x000270E8 File Offset: 0x000252E8
		public XWPFFootnote AddFootnote(CT_FtnEdn note)
		{
			CT_FtnEdn ct_FtnEdn = this.ctFootnotes.AddNewFootnote();
			ct_FtnEdn.Set(note);
			XWPFFootnote xwpffootnote = new XWPFFootnote(ct_FtnEdn, this);
			this.listFootnote.Add(xwpffootnote);
			return xwpffootnote;
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x0002711D File Offset: 0x0002531D
		public void SetXWPFDocument(XWPFDocument doc)
		{
			this.document = doc;
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x00027126 File Offset: 0x00025326
		public XWPFDocument GetXWPFDocument()
		{
			if (this.document != null)
			{
				return this.document;
			}
			return (XWPFDocument)base.GetParent();
		}

		// Token: 0x04000398 RID: 920
		private List<XWPFFootnote> listFootnote = new List<XWPFFootnote>();

		// Token: 0x04000399 RID: 921
		private CT_Footnotes ctFootnotes;

		// Token: 0x0400039A RID: 922
		protected XWPFDocument document;
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Wordprocessing;
using NPOI.XWPF.Model;
using NPOI.XWPF.UserModel;

namespace NPOI.XWPF.Extractor
{
	// Token: 0x0200009A RID: 154
	public class XWPFWordExtractor : POIXMLTextExtractor
	{
		// Token: 0x060008F0 RID: 2288 RVA: 0x00022F77 File Offset: 0x00021177
		public XWPFWordExtractor(OPCPackage Container) : this(new XWPFDocument(Container))
		{
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x00022F85 File Offset: 0x00021185
		public XWPFWordExtractor(XWPFDocument document) : base(document)
		{
			this.document = document;
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x00022F95 File Offset: 0x00021195
		public void SetFetchHyperlinks(bool fetch)
		{
			this.fetchHyperlinks = fetch;
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060008F3 RID: 2291 RVA: 0x00022FA0 File Offset: 0x000211A0
		public override string Text
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				XWPFHeaderFooterPolicy headerFooterPolicy = this.document.GetHeaderFooterPolicy();
				this.extractHeaders(stringBuilder, headerFooterPolicy);
				foreach (IBodyElement e in this.document.BodyElements)
				{
					this.AppendBodyElementText(stringBuilder, e);
					stringBuilder.Append('\n');
				}
				this.extractFooters(stringBuilder, headerFooterPolicy);
				return stringBuilder.ToString();
			}
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x00023024 File Offset: 0x00021224
		public void AppendBodyElementText(StringBuilder text, IBodyElement e)
		{
			if (e is XWPFParagraph)
			{
				this.AppendParagraphText(text, (XWPFParagraph)e);
				return;
			}
			if (e is XWPFTable)
			{
				this.appendTableText(text, (XWPFTable)e);
				return;
			}
			if (e is XWPFSDT)
			{
				text.Append(((XWPFSDT)e).Content.Text);
			}
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x0002307C File Offset: 0x0002127C
		public void AppendParagraphText(StringBuilder text, XWPFParagraph paragraph)
		{
			try
			{
				CT_SectPr ct_SectPr = null;
				if (paragraph.GetCTP().pPr != null)
				{
					ct_SectPr = paragraph.GetCTP().pPr.sectPr;
				}
				XWPFHeaderFooterPolicy hfPolicy = null;
				if (ct_SectPr != null)
				{
					hfPolicy = new XWPFHeaderFooterPolicy(this.document, ct_SectPr);
					this.extractHeaders(text, hfPolicy);
				}
				foreach (IRunElement runElement in paragraph.Runs)
				{
					text.Append(runElement.ToString());
					if (runElement is XWPFHyperlinkRun && this.fetchHyperlinks)
					{
						XWPFHyperlink hyperlink = ((XWPFHyperlinkRun)runElement).GetHyperlink(this.document);
						if (hyperlink != null)
						{
							text.Append(" <" + hyperlink.URL + ">");
						}
					}
				}
				XWPFCommentsDecorator xwpfcommentsDecorator = new XWPFCommentsDecorator(paragraph, null);
				string commentText = xwpfcommentsDecorator.GetCommentText();
				if (commentText.Length > 0)
				{
					text.Append(commentText).Append('\n');
				}
				string footnoteText = paragraph.FootnoteText;
				if (footnoteText != null && footnoteText.Length > 0)
				{
					text.Append(footnoteText + '\n');
				}
				if (ct_SectPr != null)
				{
					this.extractFooters(text, hfPolicy);
				}
			}
			catch (IOException ex)
			{
				throw new POIXMLException(ex);
			}
			catch (XmlException ex2)
			{
				throw new POIXMLException(ex2);
			}
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x00023204 File Offset: 0x00021404
		private void appendTableText(StringBuilder text, XWPFTable table)
		{
			foreach (XWPFTableRow xwpftableRow in table.Rows)
			{
				List<ICell> tableICells = xwpftableRow.GetTableICells();
				for (int i = 0; i < tableICells.Count; i++)
				{
					ICell cell = tableICells[i];
					if (cell is XWPFTableCell)
					{
						text.Append(((XWPFTableCell)cell).GetTextRecursively());
					}
					else if (cell is XWPFSDTCell)
					{
						text.Append(((XWPFSDTCell)cell).Content.Text);
					}
					if (i < tableICells.Count - 1)
					{
						text.Append("\t");
					}
				}
				text.Append('\n');
			}
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x000232D4 File Offset: 0x000214D4
		private void extractFooters(StringBuilder text, XWPFHeaderFooterPolicy hfPolicy)
		{
			if (hfPolicy == null)
			{
				return;
			}
			if (hfPolicy.GetFirstPageFooter() != null)
			{
				text.Append(hfPolicy.GetFirstPageFooter().Text);
			}
			if (hfPolicy.GetEvenPageFooter() != null)
			{
				text.Append(hfPolicy.GetEvenPageFooter().Text);
			}
			if (hfPolicy.GetDefaultFooter() != null)
			{
				text.Append(hfPolicy.GetDefaultFooter().Text);
			}
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x00023334 File Offset: 0x00021534
		private void extractHeaders(StringBuilder text, XWPFHeaderFooterPolicy hfPolicy)
		{
			if (hfPolicy == null)
			{
				return;
			}
			if (hfPolicy.GetFirstPageHeader() != null)
			{
				text.Append(hfPolicy.GetFirstPageHeader().Text);
			}
			if (hfPolicy.GetEvenPageHeader() != null)
			{
				text.Append(hfPolicy.GetEvenPageHeader().Text);
			}
			if (hfPolicy.GetDefaultHeader() != null)
			{
				text.Append(hfPolicy.GetDefaultHeader().Text);
			}
		}

		// Token: 0x04000207 RID: 519
		public static XWPFRelation[] SUPPORTED_TYPES = new XWPFRelation[]
		{
			XWPFRelation.DOCUMENT,
			XWPFRelation.TEMPLATE,
			XWPFRelation.MACRO_DOCUMENT,
			XWPFRelation.MACRO_TEMPLATE_DOCUMENT
		};

		// Token: 0x04000208 RID: 520
		private new XWPFDocument document;

		// Token: 0x04000209 RID: 521
		private bool fetchHyperlinks;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000C1 RID: 193
	public class XWPFFootnote : IEnumerator<XWPFParagraph>, IDisposable, IEnumerator, IBody
	{
		// Token: 0x060009F9 RID: 2553 RVA: 0x00026AD0 File Offset: 0x00024CD0
		public XWPFFootnote(CT_FtnEdn note, XWPFFootnotes xFootnotes)
		{
			this.footnotes = xFootnotes;
			this.ctFtnEdn = note;
			this.document = xFootnotes.GetXWPFDocument();
			this.Init();
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00026B30 File Offset: 0x00024D30
		public XWPFFootnote(XWPFDocument document, CT_FtnEdn body)
		{
			this.ctFtnEdn = body;
			this.document = document;
			this.Init();
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x00026B84 File Offset: 0x00024D84
		private void Init()
		{
			foreach (object obj in this.ctFtnEdn.Items)
			{
				if (obj is CT_P)
				{
					XWPFParagraph item = new XWPFParagraph((CT_P)obj, this);
					this.bodyElements.Add(item);
					this.paragraphs.Add(item);
				}
				else if (obj is CT_Tbl)
				{
					XWPFTable item2 = new XWPFTable((CT_Tbl)obj, this);
					this.bodyElements.Add(item2);
					this.tables.Add(item2);
				}
				else if (obj is CT_SdtBlock)
				{
					XWPFSDT item3 = new XWPFSDT((CT_SdtBlock)obj, this);
					this.bodyElements.Add(item3);
				}
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060009FC RID: 2556 RVA: 0x00026C64 File Offset: 0x00024E64
		public IList<XWPFParagraph> Paragraphs
		{
			get
			{
				return this.paragraphs;
			}
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00026C6C File Offset: 0x00024E6C
		public IEnumerator<XWPFParagraph> GetEnumerator()
		{
			return this.paragraphs.GetEnumerator();
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060009FE RID: 2558 RVA: 0x00026C7E File Offset: 0x00024E7E
		public IList<XWPFTable> Tables
		{
			get
			{
				return this.tables;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060009FF RID: 2559 RVA: 0x00026C86 File Offset: 0x00024E86
		public IList<XWPFPictureData> Pictures
		{
			get
			{
				return this.pictures;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000A00 RID: 2560 RVA: 0x00026C8E File Offset: 0x00024E8E
		public IList<IBodyElement> BodyElements
		{
			get
			{
				return this.bodyElements;
			}
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x00026C96 File Offset: 0x00024E96
		public CT_FtnEdn GetCTFtnEdn()
		{
			return this.ctFtnEdn;
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x00026C9E File Offset: 0x00024E9E
		public void SetCTFtnEdn(CT_FtnEdn footnote)
		{
			this.ctFtnEdn = footnote;
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x00026CA7 File Offset: 0x00024EA7
		public XWPFTable GetTableArray(int pos)
		{
			if (pos > 0 && pos < this.tables.Count)
			{
				return this.tables[pos];
			}
			return null;
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x00026CCC File Offset: 0x00024ECC
		public void InsertTable(int pos, XWPFTable table)
		{
			this.bodyElements.Insert(pos, table);
			int i;
			for (i = 0; i < this.ctFtnEdn.GetTblList().Count; i++)
			{
				CT_Tbl tblArray = this.ctFtnEdn.GetTblArray(i);
				if (tblArray == table.GetCTTbl())
				{
					break;
				}
			}
			this.tables.Insert(i, table);
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x00026D24 File Offset: 0x00024F24
		public XWPFTable GetTable(CT_Tbl ctTable)
		{
			foreach (XWPFTable xwpftable in this.tables)
			{
				if (xwpftable == null)
				{
					return null;
				}
				if (xwpftable.GetCTTbl().Equals(ctTable))
				{
					return xwpftable;
				}
			}
			return null;
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x00026D8C File Offset: 0x00024F8C
		public XWPFParagraph GetParagraph(CT_P p)
		{
			foreach (XWPFParagraph xwpfparagraph in this.paragraphs)
			{
				if (xwpfparagraph.GetCTP().Equals(p))
				{
					return xwpfparagraph;
				}
			}
			return null;
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x00026DF0 File Offset: 0x00024FF0
		public XWPFParagraph GetParagraphArray(int pos)
		{
			return this.paragraphs[pos];
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x00026E00 File Offset: 0x00025000
		public XWPFTableCell GetTableCell(CT_Tc cell)
		{
			object parent = cell.Parent;
			if (!(parent is CT_Row))
			{
				return null;
			}
			CT_Row ct_Row = (CT_Row)parent;
			if (!(ct_Row.Parent is CT_Tbl))
			{
				return null;
			}
			CT_Tbl ctTable = (CT_Tbl)ct_Row.Parent;
			XWPFTable table = this.GetTable(ctTable);
			if (table == null)
			{
				return null;
			}
			XWPFTableRow row = table.GetRow(ct_Row);
			if (ct_Row == null)
			{
				return null;
			}
			return row.GetTableCell(cell);
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x00026E63 File Offset: 0x00025063
		private bool IsCursorInFtn(XmlDocument cursor)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000A0A RID: 2570 RVA: 0x00026E6A File Offset: 0x0002506A
		public POIXMLDocumentPart Owner
		{
			get
			{
				return this.footnotes;
			}
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x00026E72 File Offset: 0x00025072
		public XWPFTable InsertNewTbl(XmlDocument cursor)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x00026E79 File Offset: 0x00025079
		public XWPFParagraph InsertNewParagraph(XmlDocument cursor)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x00026E80 File Offset: 0x00025080
		public XWPFTable AddNewTbl(CT_Tbl table)
		{
			CT_Tbl ct_Tbl = this.ctFtnEdn.AddNewTbl();
			ct_Tbl.Set(table);
			XWPFTable xwpftable = new XWPFTable(ct_Tbl, this);
			this.tables.Add(xwpftable);
			return xwpftable;
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x00026EB8 File Offset: 0x000250B8
		public XWPFParagraph AddNewParagraph(CT_P paragraph)
		{
			CT_P prgrph = this.ctFtnEdn.AddNewP(paragraph);
			XWPFParagraph xwpfparagraph = new XWPFParagraph(prgrph, this);
			this.paragraphs.Add(xwpfparagraph);
			return xwpfparagraph;
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x00026EE7 File Offset: 0x000250E7
		public XWPFDocument GetXWPFDocument()
		{
			return this.document;
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000A10 RID: 2576 RVA: 0x00026EEF File Offset: 0x000250EF
		public POIXMLDocumentPart Part
		{
			get
			{
				return this.footnotes;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x00026EF7 File Offset: 0x000250F7
		public BodyType PartType
		{
			get
			{
				return BodyType.FOOTNOTE;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000A12 RID: 2578 RVA: 0x00026EFA File Offset: 0x000250FA
		public XWPFParagraph Current
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x00026F01 File Offset: 0x00025101
		public void Dispose()
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000A14 RID: 2580 RVA: 0x00026F08 File Offset: 0x00025108
		object IEnumerator.Current
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x00026F0F File Offset: 0x0002510F
		public bool MoveNext()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x00026F16 File Offset: 0x00025116
		public void Reset()
		{
			throw new NotImplementedException();
		}

		// Token: 0x04000391 RID: 913
		private List<XWPFParagraph> paragraphs = new List<XWPFParagraph>();

		// Token: 0x04000392 RID: 914
		private List<XWPFTable> tables = new List<XWPFTable>();

		// Token: 0x04000393 RID: 915
		private List<XWPFPictureData> pictures = new List<XWPFPictureData>();

		// Token: 0x04000394 RID: 916
		private List<IBodyElement> bodyElements = new List<IBodyElement>();

		// Token: 0x04000395 RID: 917
		private CT_FtnEdn ctFtnEdn;

		// Token: 0x04000396 RID: 918
		private XWPFFootnotes footnotes;

		// Token: 0x04000397 RID: 919
		private XWPFDocument document;
	}
}

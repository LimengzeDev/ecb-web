using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000D8 RID: 216
	public class XWPFTableCell : IBody, ICell
	{
		// Token: 0x06000B79 RID: 2937 RVA: 0x0002D008 File Offset: 0x0002B208
		static XWPFTableCell()
		{
			XWPFTableCell.alignMap.Add(XWPFTableCell.XWPFVertAlign.TOP, ST_VerticalJc.top);
			XWPFTableCell.alignMap.Add(XWPFTableCell.XWPFVertAlign.CENTER, ST_VerticalJc.center);
			XWPFTableCell.alignMap.Add(XWPFTableCell.XWPFVertAlign.BOTH, ST_VerticalJc.both);
			XWPFTableCell.alignMap.Add(XWPFTableCell.XWPFVertAlign.BOTTOM, ST_VerticalJc.bottom);
			XWPFTableCell.stVertAlignTypeMap = new Dictionary<ST_VerticalJc, XWPFTableCell.XWPFVertAlign>();
			XWPFTableCell.stVertAlignTypeMap.Add(ST_VerticalJc.top, XWPFTableCell.XWPFVertAlign.TOP);
			XWPFTableCell.stVertAlignTypeMap.Add(ST_VerticalJc.center, XWPFTableCell.XWPFVertAlign.CENTER);
			XWPFTableCell.stVertAlignTypeMap.Add(ST_VerticalJc.both, XWPFTableCell.XWPFVertAlign.BOTH);
			XWPFTableCell.stVertAlignTypeMap.Add(ST_VerticalJc.bottom, XWPFTableCell.XWPFVertAlign.BOTTOM);
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x0002D08C File Offset: 0x0002B28C
		public XWPFTableCell(CT_Tc cell, XWPFTableRow tableRow, IBody part)
		{
			this.ctTc = cell;
			this.part = part;
			this.tableRow = tableRow;
			if (cell.GetPList().Count < 1)
			{
				cell.AddNewP();
			}
			this.bodyElements = new List<IBodyElement>();
			this.paragraphs = new List<XWPFParagraph>();
			this.tables = new List<XWPFTable>();
			foreach (object obj in this.ctTc.Items)
			{
				if (obj is CT_P)
				{
					XWPFParagraph item = new XWPFParagraph((CT_P)obj, this);
					this.paragraphs.Add(item);
					this.bodyElements.Add(item);
				}
				if (obj is CT_Tbl)
				{
					XWPFTable item2 = new XWPFTable((CT_Tbl)obj, this);
					this.tables.Add(item2);
					this.bodyElements.Add(item2);
				}
				if (obj is CT_SdtBlock)
				{
					XWPFSDT item3 = new XWPFSDT((CT_SdtBlock)obj, this);
					this.bodyElements.Add(item3);
				}
				if (obj is CT_SdtRun)
				{
					XWPFSDT item4 = new XWPFSDT((CT_SdtRun)obj, this);
					this.bodyElements.Add(item4);
				}
			}
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x0002D1DC File Offset: 0x0002B3DC
		public CT_Tc GetCTTc()
		{
			return this.ctTc;
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000B7C RID: 2940 RVA: 0x0002D1E4 File Offset: 0x0002B3E4
		public IList<IBodyElement> BodyElements
		{
			get
			{
				return this.bodyElements.AsReadOnly();
			}
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x0002D1F1 File Offset: 0x0002B3F1
		public void SetParagraph(XWPFParagraph p)
		{
			if (this.ctTc.SizeOfPArray() == 0)
			{
				this.ctTc.AddNewP();
			}
			this.ctTc.SetPArray(0, p.GetCTP());
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000B7E RID: 2942 RVA: 0x0002D21E File Offset: 0x0002B41E
		public IList<XWPFParagraph> Paragraphs
		{
			get
			{
				return this.paragraphs;
			}
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x0002D228 File Offset: 0x0002B428
		public XWPFParagraph AddParagraph()
		{
			XWPFParagraph xwpfparagraph = new XWPFParagraph(this.ctTc.AddNewP(), this);
			this.AddParagraph(xwpfparagraph);
			return xwpfparagraph;
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x0002D24F File Offset: 0x0002B44F
		public void AddParagraph(XWPFParagraph p)
		{
			this.paragraphs.Add(p);
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x0002D25D File Offset: 0x0002B45D
		public void RemoveParagraph(int pos)
		{
			this.paragraphs.RemoveAt(pos);
			this.ctTc.RemoveP(pos);
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x0002D278 File Offset: 0x0002B478
		public XWPFParagraph GetParagraph(CT_P p)
		{
			foreach (XWPFParagraph xwpfparagraph in this.paragraphs)
			{
				if (p.Equals(xwpfparagraph.GetCTP()))
				{
					return xwpfparagraph;
				}
			}
			return null;
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x0002D2DC File Offset: 0x0002B4DC
		public void SetBorderBottom(XWPFTable.XWPFBorderType type, int size, int space, string rgbColor)
		{
			CT_TcPr ct_TcPr = null;
			if (!this.GetCTTc().IsSetTcPr())
			{
				ct_TcPr = this.GetCTTc().AddNewTcPr();
			}
			CT_TcBorders ct_TcBorders = ct_TcPr.AddNewTcBorders();
			ct_TcBorders.bottom = new CT_Border();
			CT_Border bottom = ct_TcBorders.bottom;
			bottom.val = XWPFTable.xwpfBorderTypeMap[type];
			bottom.sz = (ulong)((long)size);
			bottom.space = (ulong)((long)space);
			bottom.color = rgbColor;
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x0002D348 File Offset: 0x0002B548
		public void SetText(string text)
		{
			CT_P prgrph = (this.ctTc.SizeOfPArray() == 0) ? this.ctTc.AddNewP() : this.ctTc.GetPArray(0);
			XWPFParagraph xwpfparagraph = new XWPFParagraph(prgrph, this);
			xwpfparagraph.CreateRun().AppendText(text);
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x0002D390 File Offset: 0x0002B590
		public XWPFTableRow GetTableRow()
		{
			return this.tableRow;
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x0002D398 File Offset: 0x0002B598
		public void SetColor(string rgbStr)
		{
			CT_TcPr ct_TcPr = this.ctTc.IsSetTcPr() ? this.ctTc.tcPr : this.ctTc.AddNewTcPr();
			CT_Shd ct_Shd = ct_TcPr.IsSetShd() ? ct_TcPr.shd : ct_TcPr.AddNewShd();
			ct_Shd.color = "auto";
			ct_Shd.val = ST_Shd.clear;
			ct_Shd.fill = rgbStr;
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x0002D3FC File Offset: 0x0002B5FC
		public string GetColor()
		{
			string result = null;
			CT_TcPr tcPr = this.ctTc.tcPr;
			if (tcPr != null)
			{
				CT_Shd shd = tcPr.shd;
				if (shd != null)
				{
					result = shd.fill;
				}
			}
			return result;
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x0002D42C File Offset: 0x0002B62C
		public void SetVerticalAlignment(XWPFTableCell.XWPFVertAlign vAlign)
		{
			CT_TcPr ct_TcPr = this.ctTc.IsSetTcPr() ? this.ctTc.tcPr : this.ctTc.AddNewTcPr();
			CT_VerticalJc ct_VerticalJc = ct_TcPr.AddNewVAlign();
			ct_VerticalJc.val = XWPFTableCell.alignMap[vAlign];
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x0002D478 File Offset: 0x0002B678
		public XWPFTableCell.XWPFVertAlign GetVerticalAlignment()
		{
			XWPFTableCell.XWPFVertAlign result = XWPFTableCell.XWPFVertAlign.TOP;
			CT_TcPr tcPr = this.ctTc.tcPr;
			if (this.ctTc != null)
			{
				CT_VerticalJc vAlign = tcPr.vAlign;
				result = XWPFTableCell.stVertAlignTypeMap[vAlign.val];
			}
			return result;
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x0002D4B4 File Offset: 0x0002B6B4
		public XWPFParagraph InsertNewParagraph(XmlDocument cursor)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x0002D4BB File Offset: 0x0002B6BB
		public XWPFTable InsertNewTbl(XmlDocument cursor)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x0002D4C2 File Offset: 0x0002B6C2
		private bool IsCursorInTableCell(XmlDocument cursor)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x0002D4C9 File Offset: 0x0002B6C9
		public XWPFParagraph GetParagraphArray(int pos)
		{
			if (pos > 0 && pos < this.paragraphs.Count)
			{
				return this.paragraphs[pos];
			}
			return null;
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000B8E RID: 2958 RVA: 0x0002D4EB File Offset: 0x0002B6EB
		public POIXMLDocumentPart Part
		{
			get
			{
				return this.tableRow.GetTable().Part;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x0002D4FD File Offset: 0x0002B6FD
		public BodyType PartType
		{
			get
			{
				return BodyType.TABLECELL;
			}
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x0002D500 File Offset: 0x0002B700
		public XWPFTable GetTable(CT_Tbl ctTable)
		{
			for (int i = 0; i < this.tables.Count; i++)
			{
				if (this.Tables[i].GetCTTbl() == ctTable)
				{
					return this.Tables[i];
				}
			}
			return null;
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x0002D545 File Offset: 0x0002B745
		public XWPFTable GetTableArray(int pos)
		{
			if (pos >= 0 && pos < this.tables.Count)
			{
				return this.tables[pos];
			}
			return null;
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000B92 RID: 2962 RVA: 0x0002D567 File Offset: 0x0002B767
		public IList<XWPFTable> Tables
		{
			get
			{
				return this.tables.AsReadOnly();
			}
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x0002D574 File Offset: 0x0002B774
		public void InsertTable(int pos, XWPFTable table)
		{
			this.bodyElements.Insert(pos, table);
			int i;
			for (i = 0; i < this.ctTc.GetTblList().Count; i++)
			{
				CT_Tbl tblArray = this.ctTc.GetTblArray(i);
				if (tblArray == table.GetCTTbl())
				{
					break;
				}
			}
			this.tables.Insert(i, table);
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x0002D5CC File Offset: 0x0002B7CC
		public string GetText()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (XWPFParagraph xwpfparagraph in this.paragraphs)
			{
				stringBuilder.Append(xwpfparagraph.Text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x0002D634 File Offset: 0x0002B834
		public string GetTextRecursively()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this.bodyElements.Count; i++)
			{
				bool isLast = i == this.bodyElements.Count - 1;
				this.AppendBodyElementText(stringBuilder, this.bodyElements[i], isLast);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x0002D68C File Offset: 0x0002B88C
		private void AppendBodyElementText(StringBuilder text, IBodyElement e, bool isLast)
		{
			if (e is XWPFParagraph)
			{
				text.Append(((XWPFParagraph)e).Text);
				if (!isLast)
				{
					text.Append('\t');
					return;
				}
			}
			else if (e is XWPFTable)
			{
				XWPFTable xwpftable = (XWPFTable)e;
				foreach (XWPFTableRow xwpftableRow in xwpftable.Rows)
				{
					foreach (XWPFTableCell xwpftableCell in xwpftableRow.GetTableCells())
					{
						IList<IBodyElement> list = xwpftableCell.BodyElements;
						for (int i = 0; i < list.Count; i++)
						{
							bool isLast2 = i == list.Count - 1;
							this.AppendBodyElementText(text, list[i], isLast2);
						}
					}
				}
				if (!isLast)
				{
					text.Append('\n');
					return;
				}
			}
			else if (e is XWPFSDT)
			{
				text.Append(((XWPFSDT)e).Content.Text);
				if (!isLast)
				{
					text.Append('\t');
				}
			}
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x0002D7C8 File Offset: 0x0002B9C8
		public XWPFTableCell GetTableCell(CT_Tc cell)
		{
			if (!(cell.Parent is CT_Row))
			{
				return null;
			}
			CT_Row ct_Row = (CT_Row)cell.Parent;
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
			if (row == null)
			{
				return null;
			}
			return row.GetTableCell(cell);
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x0002D82C File Offset: 0x0002BA2C
		public XWPFDocument GetXWPFDocument()
		{
			return this.part.GetXWPFDocument();
		}

		// Token: 0x040003F9 RID: 1017
		private CT_Tc ctTc;

		// Token: 0x040003FA RID: 1018
		protected List<XWPFParagraph> paragraphs;

		// Token: 0x040003FB RID: 1019
		protected List<XWPFTable> tables;

		// Token: 0x040003FC RID: 1020
		protected List<IBodyElement> bodyElements;

		// Token: 0x040003FD RID: 1021
		protected IBody part;

		// Token: 0x040003FE RID: 1022
		private XWPFTableRow tableRow;

		// Token: 0x040003FF RID: 1023
		private static Dictionary<XWPFTableCell.XWPFVertAlign, ST_VerticalJc> alignMap = new Dictionary<XWPFTableCell.XWPFVertAlign, ST_VerticalJc>();

		// Token: 0x04000400 RID: 1024
		private static Dictionary<ST_VerticalJc, XWPFTableCell.XWPFVertAlign> stVertAlignTypeMap;

		// Token: 0x020000D9 RID: 217
		public enum XWPFVertAlign
		{
			// Token: 0x04000402 RID: 1026
			TOP,
			// Token: 0x04000403 RID: 1027
			CENTER,
			// Token: 0x04000404 RID: 1028
			BOTH,
			// Token: 0x04000405 RID: 1029
			BOTTOM
		}
	}
}

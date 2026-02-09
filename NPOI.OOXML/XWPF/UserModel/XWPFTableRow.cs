using System;
using System.Collections.Generic;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000DA RID: 218
	public class XWPFTableRow
	{
		// Token: 0x06000B99 RID: 2969 RVA: 0x0002D839 File Offset: 0x0002BA39
		public XWPFTableRow(CT_Row row, XWPFTable table)
		{
			this.table = table;
			this.ctRow = row;
			this.GetTableCells();
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x0002D856 File Offset: 0x0002BA56
		public CT_Row GetCTRow()
		{
			return this.ctRow;
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x0002D860 File Offset: 0x0002BA60
		public XWPFTableCell CreateCell()
		{
			XWPFTableCell xwpftableCell = new XWPFTableCell(this.ctRow.AddNewTc(), this, this.table.Body);
			this.tableCells.Add(xwpftableCell);
			return xwpftableCell;
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0002D898 File Offset: 0x0002BA98
		public void MergeCells(int startIndex, int endIndex)
		{
			if (startIndex >= endIndex)
			{
				throw new ArgumentOutOfRangeException("Start index must be smaller than end index");
			}
			if (startIndex < 0 || endIndex >= this.tableCells.Count)
			{
				throw new ArgumentOutOfRangeException("Invalid start index and end index");
			}
			XWPFTableCell cell = this.GetCell(startIndex);
			for (int i = endIndex; i > startIndex; i--)
			{
				this.RemoveCell(i);
			}
			if (!cell.GetCTTc().IsSetTcPr())
			{
				cell.GetCTTc().AddNewTcPr();
			}
			CT_TcPr tcPr = cell.GetCTTc().tcPr;
			if (tcPr.gridSpan == null)
			{
				tcPr.AddNewGridspan();
			}
			CT_DecimalNumber gridSpan = tcPr.gridSpan;
			gridSpan.val = (endIndex - startIndex + 1).ToString();
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x0002D93B File Offset: 0x0002BB3B
		public XWPFTableCell GetCell(int pos)
		{
			if (pos >= 0 && pos < this.ctRow.SizeOfTcArray())
			{
				return this.GetTableCells()[pos];
			}
			return null;
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x0002D95D File Offset: 0x0002BB5D
		public void RemoveCell(int pos)
		{
			if (pos >= 0 && pos < this.ctRow.SizeOfTcArray())
			{
				this.tableCells.RemoveAt(pos);
				this.ctRow.RemoveTc(pos);
			}
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x0002D98C File Offset: 0x0002BB8C
		public XWPFTableCell AddNewTableCell()
		{
			CT_Tc cell = this.ctRow.AddNewTc();
			XWPFTableCell xwpftableCell = new XWPFTableCell(cell, this, this.table.Body);
			this.tableCells.Add(xwpftableCell);
			return xwpftableCell;
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x0002D9C8 File Offset: 0x0002BBC8
		// (set) Token: 0x06000BA1 RID: 2977 RVA: 0x0002D9F4 File Offset: 0x0002BBF4
		public int Height
		{
			get
			{
				CT_TrPr trPr = this.GetTrPr();
				if (trPr.SizeOfTrHeightArray() != 0)
				{
					return (int)trPr.GetTrHeightArray(0).val;
				}
				return 0;
			}
			set
			{
				CT_TrPr trPr = this.GetTrPr();
				CT_Height ct_Height = (trPr.SizeOfTrHeightArray() == 0) ? trPr.AddNewTrHeight() : trPr.GetTrHeightArray(0);
				ct_Height.val = (ulong)((long)value);
			}
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x0002DA28 File Offset: 0x0002BC28
		private CT_TrPr GetTrPr()
		{
			if (!this.ctRow.IsSetTrPr())
			{
				return this.ctRow.AddNewTrPr();
			}
			return this.ctRow.trPr;
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x0002DA4E File Offset: 0x0002BC4E
		public XWPFTable GetTable()
		{
			return this.table;
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x0002DA58 File Offset: 0x0002BC58
		public List<ICell> GetTableICells()
		{
			List<ICell> list = new List<ICell>();
			foreach (object obj in this.ctRow.Items)
			{
				if (obj is CT_Tc)
				{
					list.Add(new XWPFTableCell((CT_Tc)obj, this, this.table.Body));
				}
				else if (obj is CT_SdtCell)
				{
					list.Add(new XWPFSDTCell((CT_SdtCell)obj, this, this.table.Body));
				}
			}
			return list;
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x0002DB00 File Offset: 0x0002BD00
		public List<XWPFTableCell> GetTableCells()
		{
			if (this.tableCells == null)
			{
				List<XWPFTableCell> list = new List<XWPFTableCell>();
				foreach (CT_Tc cell in this.ctRow.GetTcList())
				{
					list.Add(new XWPFTableCell(cell, this, this.table.Body));
				}
				this.tableCells = list;
			}
			return this.tableCells;
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x0002DB80 File Offset: 0x0002BD80
		public XWPFTableCell GetTableCell(CT_Tc cell)
		{
			for (int i = 0; i < this.tableCells.Count; i++)
			{
				if (this.tableCells[i].GetCTTc() == cell)
				{
					return this.tableCells[i];
				}
			}
			return null;
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x0002DBC8 File Offset: 0x0002BDC8
		// (set) Token: 0x06000BA8 RID: 2984 RVA: 0x0002DBFC File Offset: 0x0002BDFC
		public bool IsCantSplitRow
		{
			get
			{
				bool result = false;
				CT_TrPr trPr = this.GetTrPr();
				if (trPr.SizeOfCantSplitArray() > 0)
				{
					CT_OnOff ct_OnOff = trPr.GetCantSplitList()[0];
					result = ct_OnOff.val;
				}
				return result;
			}
			set
			{
				CT_TrPr trPr = this.GetTrPr();
				CT_OnOff ct_OnOff = trPr.AddNewCantSplit();
				ct_OnOff.val = value;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x0002DC20 File Offset: 0x0002BE20
		// (set) Token: 0x06000BAA RID: 2986 RVA: 0x0002DC54 File Offset: 0x0002BE54
		public bool IsRepeatHeader
		{
			get
			{
				bool result = false;
				CT_TrPr trPr = this.GetTrPr();
				if (trPr.SizeOfTblHeaderArray() > 0)
				{
					CT_OnOff ct_OnOff = trPr.GetTblHeaderList()[0];
					result = ct_OnOff.val;
				}
				return result;
			}
			set
			{
				CT_TrPr trPr = this.GetTrPr();
				CT_OnOff ct_OnOff = trPr.AddNewTblHeader();
				ct_OnOff.val = value;
			}
		}

		// Token: 0x04000406 RID: 1030
		private CT_Row ctRow;

		// Token: 0x04000407 RID: 1031
		private XWPFTable table;

		// Token: 0x04000408 RID: 1032
		private List<XWPFTableCell> tableCells;
	}
}

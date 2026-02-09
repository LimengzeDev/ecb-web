using System;
using System.Collections.Generic;
using System.Text;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000D6 RID: 214
	public class XWPFTable : IBodyElement, ISDTContents
	{
		// Token: 0x06000B46 RID: 2886 RVA: 0x0002C164 File Offset: 0x0002A364
		static XWPFTable()
		{
			XWPFTable.xwpfBorderTypeMap.Add(XWPFTable.XWPFBorderType.NIL, ST_Border.nil);
			XWPFTable.xwpfBorderTypeMap.Add(XWPFTable.XWPFBorderType.NONE, ST_Border.none);
			XWPFTable.xwpfBorderTypeMap.Add(XWPFTable.XWPFBorderType.SINGLE, ST_Border.single);
			XWPFTable.xwpfBorderTypeMap.Add(XWPFTable.XWPFBorderType.THICK, ST_Border.thick);
			XWPFTable.xwpfBorderTypeMap.Add(XWPFTable.XWPFBorderType.DOUBLE, ST_Border.@double);
			XWPFTable.xwpfBorderTypeMap.Add(XWPFTable.XWPFBorderType.DOTTED, ST_Border.dotted);
			XWPFTable.xwpfBorderTypeMap.Add(XWPFTable.XWPFBorderType.DASHED, ST_Border.dashed);
			XWPFTable.xwpfBorderTypeMap.Add(XWPFTable.XWPFBorderType.DOT_DASH, ST_Border.dotDash);
			XWPFTable.stBorderTypeMap = new Dictionary<ST_Border, XWPFTable.XWPFBorderType>();
			XWPFTable.stBorderTypeMap.Add(ST_Border.nil, XWPFTable.XWPFBorderType.NIL);
			XWPFTable.stBorderTypeMap.Add(ST_Border.none, XWPFTable.XWPFBorderType.NONE);
			XWPFTable.stBorderTypeMap.Add(ST_Border.single, XWPFTable.XWPFBorderType.SINGLE);
			XWPFTable.stBorderTypeMap.Add(ST_Border.thick, XWPFTable.XWPFBorderType.THICK);
			XWPFTable.stBorderTypeMap.Add(ST_Border.@double, XWPFTable.XWPFBorderType.DOUBLE);
			XWPFTable.stBorderTypeMap.Add(ST_Border.dotted, XWPFTable.XWPFBorderType.DOTTED);
			XWPFTable.stBorderTypeMap.Add(ST_Border.dashed, XWPFTable.XWPFBorderType.DASHED);
			XWPFTable.stBorderTypeMap.Add(ST_Border.dotDash, XWPFTable.XWPFBorderType.DOT_DASH);
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x0002C248 File Offset: 0x0002A448
		public XWPFTable(CT_Tbl table, IBody part, int row, int col) : this(table, part)
		{
			CT_TblGrid ct_TblGrid = table.AddNewTblGrid();
			for (int i = 0; i < col; i++)
			{
				CT_TblGridCol ct_TblGridCol = ct_TblGrid.AddNewGridCol();
				ct_TblGridCol.w = 300UL;
			}
			for (int j = 0; j < row; j++)
			{
				XWPFTableRow xwpftableRow = (this.GetRow(j) == null) ? this.CreateRow() : this.GetRow(j);
				for (int k = 0; k < col; k++)
				{
					if (xwpftableRow.GetCell(k) == null)
					{
						xwpftableRow.CreateCell();
					}
				}
			}
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x0002C2D0 File Offset: 0x0002A4D0
		public void SetColumnWidth(int columnIndex, ulong width)
		{
			if (this.ctTbl.tblGrid == null)
			{
				return;
			}
			if (columnIndex > this.ctTbl.tblGrid.gridCol.Count)
			{
				throw new ArgumentOutOfRangeException(string.Format("Column index {0} doesn't exist.", columnIndex));
			}
			this.ctTbl.tblGrid.gridCol[columnIndex].w = width;
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x0002C338 File Offset: 0x0002A538
		public XWPFTable(CT_Tbl table, IBody part)
		{
			this.part = part;
			this.ctTbl = table;
			this.tableRows = new List<XWPFTableRow>();
			if (table.SizeOfTrArray() == 0)
			{
				this.CreateEmptyTable(table);
			}
			foreach (CT_Row ct_Row in table.GetTrList())
			{
				StringBuilder stringBuilder = new StringBuilder();
				ct_Row.Table = table;
				XWPFTableRow item = new XWPFTableRow(ct_Row, this);
				this.tableRows.Add(item);
				foreach (CT_Tc ct_Tc in ct_Row.GetTcList())
				{
					foreach (CT_P prgrph in ct_Tc.GetPList())
					{
						XWPFParagraph xwpfparagraph = new XWPFParagraph(prgrph, part);
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append('\t');
						}
						stringBuilder.Append(xwpfparagraph.Text);
					}
				}
				if (stringBuilder.Length > 0)
				{
					this.text.Append(stringBuilder);
					this.text.Append('\n');
				}
			}
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x0002C4A8 File Offset: 0x0002A6A8
		private void CreateEmptyTable(CT_Tbl table)
		{
			table.AddNewTr().AddNewTc().AddNewP();
			CT_TblPr ct_TblPr = table.AddNewTblPr();
			if (!ct_TblPr.IsSetTblW())
			{
				ct_TblPr.AddNewTblW().w = "0";
			}
			ct_TblPr.tblW.type = ST_TblWidth.auto;
			ct_TblPr.AddNewTblLayout().type = ST_TblLayoutType.autofit;
			CT_TblBorders ct_TblBorders = ct_TblPr.AddNewTblBorders();
			ct_TblBorders.AddNewBottom().val = ST_Border.single;
			ct_TblBorders.AddNewInsideH().val = ST_Border.single;
			ct_TblBorders.AddNewInsideV().val = ST_Border.single;
			ct_TblBorders.AddNewLeft().val = ST_Border.single;
			ct_TblBorders.AddNewRight().val = ST_Border.single;
			ct_TblBorders.AddNewTop().val = ST_Border.single;
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x0002C54C File Offset: 0x0002A74C
		internal CT_Tbl GetCTTbl()
		{
			return this.ctTbl;
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000B4C RID: 2892 RVA: 0x0002C554 File Offset: 0x0002A754
		public string Text
		{
			get
			{
				return this.text.ToString();
			}
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x0002C561 File Offset: 0x0002A761
		public void AddNewRowBetween(int start, int end)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0002C568 File Offset: 0x0002A768
		public void AddNewCol()
		{
			if (this.ctTbl.SizeOfTrArray() == 0)
			{
				this.CreateRow();
			}
			for (int i = 0; i < this.ctTbl.SizeOfTrArray(); i++)
			{
				XWPFTableRow xwpftableRow = new XWPFTableRow(this.ctTbl.GetTrArray(i), this);
				xwpftableRow.CreateCell();
			}
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x0002C5BC File Offset: 0x0002A7BC
		public XWPFTableRow CreateRow()
		{
			int sizeCol = (this.ctTbl.SizeOfTrArray() > 0) ? this.ctTbl.GetTrArray(0).SizeOfTcArray() : 0;
			XWPFTableRow xwpftableRow = new XWPFTableRow(this.ctTbl.AddNewTr(), this);
			this.AddColumn(xwpftableRow, sizeCol);
			this.tableRows.Add(xwpftableRow);
			return xwpftableRow;
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x0002C613 File Offset: 0x0002A813
		public XWPFTableRow GetRow(int pos)
		{
			if (pos >= 0 && pos < this.ctTbl.SizeOfTrArray())
			{
				return this.Rows[pos];
			}
			return null;
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000B51 RID: 2897 RVA: 0x0002C638 File Offset: 0x0002A838
		// (set) Token: 0x06000B52 RID: 2898 RVA: 0x0002C668 File Offset: 0x0002A868
		public int Width
		{
			get
			{
				CT_TblPr trPr = this.GetTrPr();
				if (!trPr.IsSetTblW())
				{
					return -1;
				}
				return int.Parse(trPr.tblW.w);
			}
			set
			{
				CT_TblPr trPr = this.GetTrPr();
				CT_TblWidth ct_TblWidth = trPr.IsSetTblW() ? trPr.tblW : trPr.AddNewTblW();
				ct_TblWidth.w = value.ToString();
				ct_TblWidth.type = ST_TblWidth.pct;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x0002C6A7 File Offset: 0x0002A8A7
		public int NumberOfRows
		{
			get
			{
				return this.ctTbl.SizeOfTrArray();
			}
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x0002C6B4 File Offset: 0x0002A8B4
		private CT_TblPr GetTrPr()
		{
			if (this.ctTbl.tblPr == null)
			{
				return this.ctTbl.AddNewTblPr();
			}
			return this.ctTbl.tblPr;
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x0002C6DC File Offset: 0x0002A8DC
		private void AddColumn(XWPFTableRow tabRow, int sizeCol)
		{
			if (sizeCol > 0)
			{
				for (int i = 0; i < sizeCol; i++)
				{
					tabRow.CreateCell();
				}
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000B56 RID: 2902 RVA: 0x0002C700 File Offset: 0x0002A900
		// (set) Token: 0x06000B57 RID: 2903 RVA: 0x0002C730 File Offset: 0x0002A930
		public string StyleID
		{
			get
			{
				string result = null;
				CT_TblPr tblPr = this.ctTbl.tblPr;
				if (tblPr != null)
				{
					CT_String tblStyle = tblPr.tblStyle;
					if (tblStyle != null)
					{
						result = tblStyle.val;
					}
				}
				return result;
			}
			set
			{
				CT_TblPr trPr = this.GetTrPr();
				CT_String ct_String = trPr.tblStyle;
				if (ct_String == null)
				{
					ct_String = trPr.AddNewTblStyle();
				}
				ct_String.val = value;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000B58 RID: 2904 RVA: 0x0002C75C File Offset: 0x0002A95C
		public XWPFTable.XWPFBorderType InsideHBorderType
		{
			get
			{
				XWPFTable.XWPFBorderType result = XWPFTable.XWPFBorderType.NONE;
				CT_TblPr trPr = this.GetTrPr();
				if (trPr.IsSetTblBorders())
				{
					CT_TblBorders tblBorders = trPr.tblBorders;
					if (tblBorders.IsSetInsideH())
					{
						CT_Border insideH = tblBorders.insideH;
						result = XWPFTable.stBorderTypeMap[insideH.val];
					}
				}
				return result;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000B59 RID: 2905 RVA: 0x0002C7A4 File Offset: 0x0002A9A4
		public int InsideHBorderSize
		{
			get
			{
				int result = -1;
				CT_TblPr trPr = this.GetTrPr();
				if (trPr.IsSetTblBorders())
				{
					CT_TblBorders tblBorders = trPr.tblBorders;
					if (tblBorders.IsSetInsideH())
					{
						CT_Border insideH = tblBorders.insideH;
						result = (int)insideH.sz;
					}
				}
				return result;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000B5A RID: 2906 RVA: 0x0002C7E4 File Offset: 0x0002A9E4
		public int InsideHBorderSpace
		{
			get
			{
				int result = -1;
				CT_TblPr trPr = this.GetTrPr();
				if (trPr.IsSetTblBorders())
				{
					CT_TblBorders tblBorders = trPr.tblBorders;
					if (tblBorders.IsSetInsideH())
					{
						CT_Border insideH = tblBorders.insideH;
						result = (int)insideH.space;
					}
				}
				return result;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000B5B RID: 2907 RVA: 0x0002C824 File Offset: 0x0002AA24
		public string InsideHBorderColor
		{
			get
			{
				string result = null;
				CT_TblPr trPr = this.GetTrPr();
				if (trPr.IsSetTblBorders())
				{
					CT_TblBorders tblBorders = trPr.tblBorders;
					if (tblBorders.IsSetInsideH())
					{
						CT_Border insideH = tblBorders.insideH;
						result = insideH.color;
					}
				}
				return result;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000B5C RID: 2908 RVA: 0x0002C860 File Offset: 0x0002AA60
		public XWPFTable.XWPFBorderType InsideVBorderType
		{
			get
			{
				XWPFTable.XWPFBorderType result = XWPFTable.XWPFBorderType.NONE;
				CT_TblPr trPr = this.GetTrPr();
				if (trPr.IsSetTblBorders())
				{
					CT_TblBorders tblBorders = trPr.tblBorders;
					if (tblBorders.IsSetInsideV())
					{
						CT_Border insideV = tblBorders.insideV;
						result = XWPFTable.stBorderTypeMap[insideV.val];
					}
				}
				return result;
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000B5D RID: 2909 RVA: 0x0002C8A8 File Offset: 0x0002AAA8
		public int InsideVBorderSize
		{
			get
			{
				int result = -1;
				CT_TblPr trPr = this.GetTrPr();
				if (trPr.IsSetTblBorders())
				{
					CT_TblBorders tblBorders = trPr.tblBorders;
					if (tblBorders.IsSetInsideV())
					{
						CT_Border insideV = tblBorders.insideV;
						result = (int)insideV.sz;
					}
				}
				return result;
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000B5E RID: 2910 RVA: 0x0002C8E8 File Offset: 0x0002AAE8
		public int InsideVBorderSpace
		{
			get
			{
				int result = -1;
				CT_TblPr trPr = this.GetTrPr();
				if (trPr.IsSetTblBorders())
				{
					CT_TblBorders tblBorders = trPr.tblBorders;
					if (tblBorders.IsSetInsideV())
					{
						CT_Border insideV = tblBorders.insideV;
						result = (int)insideV.space;
					}
				}
				return result;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000B5F RID: 2911 RVA: 0x0002C928 File Offset: 0x0002AB28
		public string InsideVBorderColor
		{
			get
			{
				string result = null;
				CT_TblPr trPr = this.GetTrPr();
				if (trPr.IsSetTblBorders())
				{
					CT_TblBorders tblBorders = trPr.tblBorders;
					if (tblBorders.IsSetInsideV())
					{
						CT_Border insideV = tblBorders.insideV;
						result = insideV.color;
					}
				}
				return result;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000B60 RID: 2912 RVA: 0x0002C964 File Offset: 0x0002AB64
		// (set) Token: 0x06000B61 RID: 2913 RVA: 0x0002C998 File Offset: 0x0002AB98
		public int RowBandSize
		{
			get
			{
				int result = 0;
				CT_TblPr trPr = this.GetTrPr();
				if (trPr.IsSetTblStyleRowBandSize())
				{
					CT_DecimalNumber tblStyleRowBandSize = trPr.tblStyleRowBandSize;
					int.TryParse(tblStyleRowBandSize.val, out result);
				}
				return result;
			}
			set
			{
				CT_TblPr trPr = this.GetTrPr();
				CT_DecimalNumber ct_DecimalNumber = trPr.IsSetTblStyleRowBandSize() ? trPr.tblStyleRowBandSize : trPr.AddNewTblStyleRowBandSize();
				ct_DecimalNumber.val = value.ToString();
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000B62 RID: 2914 RVA: 0x0002C9D0 File Offset: 0x0002ABD0
		// (set) Token: 0x06000B63 RID: 2915 RVA: 0x0002CA04 File Offset: 0x0002AC04
		public int ColBandSize
		{
			get
			{
				int result = 0;
				CT_TblPr trPr = this.GetTrPr();
				if (trPr.IsSetTblStyleColBandSize())
				{
					CT_DecimalNumber tblStyleColBandSize = trPr.tblStyleColBandSize;
					int.TryParse(tblStyleColBandSize.val, out result);
				}
				return result;
			}
			set
			{
				CT_TblPr trPr = this.GetTrPr();
				CT_DecimalNumber ct_DecimalNumber = trPr.IsSetTblStyleColBandSize() ? trPr.tblStyleColBandSize : trPr.AddNewTblStyleColBandSize();
				ct_DecimalNumber.val = value.ToString();
			}
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x0002CA3C File Offset: 0x0002AC3C
		public void SetTopBorder(XWPFTable.XWPFBorderType type, int size, int space, string rgbColor)
		{
			CT_TblPr trPr = this.GetTrPr();
			CT_TblBorders ct_TblBorders = trPr.IsSetTblBorders() ? trPr.tblBorders : trPr.AddNewTblBorders();
			CT_Border ct_Border = (ct_TblBorders.top != null) ? ct_TblBorders.top : ct_TblBorders.AddNewTop();
			ct_Border.val = XWPFTable.xwpfBorderTypeMap[type];
			ct_Border.sz = (ulong)((long)size);
			ct_Border.space = (ulong)((long)space);
			ct_Border.color = rgbColor;
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x0002CAA8 File Offset: 0x0002ACA8
		public void SetBottomBorder(XWPFTable.XWPFBorderType type, int size, int space, string rgbColor)
		{
			CT_TblPr trPr = this.GetTrPr();
			CT_TblBorders ct_TblBorders = trPr.IsSetTblBorders() ? trPr.tblBorders : trPr.AddNewTblBorders();
			CT_Border ct_Border = (ct_TblBorders.bottom != null) ? ct_TblBorders.bottom : ct_TblBorders.AddNewBottom();
			ct_Border.val = XWPFTable.xwpfBorderTypeMap[type];
			ct_Border.sz = (ulong)((long)size);
			ct_Border.space = (ulong)((long)space);
			ct_Border.color = rgbColor;
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x0002CB14 File Offset: 0x0002AD14
		public void SetLeftBorder(XWPFTable.XWPFBorderType type, int size, int space, string rgbColor)
		{
			CT_TblPr trPr = this.GetTrPr();
			CT_TblBorders ct_TblBorders = trPr.IsSetTblBorders() ? trPr.tblBorders : trPr.AddNewTblBorders();
			CT_Border ct_Border = (ct_TblBorders.left != null) ? ct_TblBorders.left : ct_TblBorders.AddNewLeft();
			ct_Border.val = XWPFTable.xwpfBorderTypeMap[type];
			ct_Border.sz = (ulong)((long)size);
			ct_Border.space = (ulong)((long)space);
			ct_Border.color = rgbColor;
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x0002CB80 File Offset: 0x0002AD80
		public void SetRightBorder(XWPFTable.XWPFBorderType type, int size, int space, string rgbColor)
		{
			CT_TblPr trPr = this.GetTrPr();
			CT_TblBorders ct_TblBorders = trPr.IsSetTblBorders() ? trPr.tblBorders : trPr.AddNewTblBorders();
			CT_Border ct_Border = (ct_TblBorders.right != null) ? ct_TblBorders.right : ct_TblBorders.AddNewRight();
			ct_Border.val = XWPFTable.xwpfBorderTypeMap[type];
			ct_Border.sz = (ulong)((long)size);
			ct_Border.space = (ulong)((long)space);
			ct_Border.color = rgbColor;
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x0002CBEC File Offset: 0x0002ADEC
		public void SetInsideHBorder(XWPFTable.XWPFBorderType type, int size, int space, string rgbColor)
		{
			CT_TblPr trPr = this.GetTrPr();
			CT_TblBorders ct_TblBorders = trPr.IsSetTblBorders() ? trPr.tblBorders : trPr.AddNewTblBorders();
			CT_Border ct_Border = ct_TblBorders.IsSetInsideH() ? ct_TblBorders.insideH : ct_TblBorders.AddNewInsideH();
			ct_Border.val = XWPFTable.xwpfBorderTypeMap[type];
			ct_Border.sz = (ulong)((long)size);
			ct_Border.space = (ulong)((long)space);
			ct_Border.color = rgbColor;
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0002CC58 File Offset: 0x0002AE58
		public void SetInsideVBorder(XWPFTable.XWPFBorderType type, int size, int space, string rgbColor)
		{
			CT_TblPr trPr = this.GetTrPr();
			CT_TblBorders ct_TblBorders = trPr.IsSetTblBorders() ? trPr.tblBorders : trPr.AddNewTblBorders();
			CT_Border ct_Border = ct_TblBorders.IsSetInsideV() ? ct_TblBorders.insideV : ct_TblBorders.AddNewInsideV();
			ct_Border.val = XWPFTable.xwpfBorderTypeMap[type];
			ct_Border.sz = (ulong)((long)size);
			ct_Border.space = (ulong)((long)space);
			ct_Border.color = rgbColor;
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000B6A RID: 2922 RVA: 0x0002CCC4 File Offset: 0x0002AEC4
		public int CellMarginTop
		{
			get
			{
				int result = 0;
				CT_TblPr trPr = this.GetTrPr();
				CT_TblCellMar tblCellMar = trPr.tblCellMar;
				if (tblCellMar != null)
				{
					CT_TblWidth top = tblCellMar.top;
					if (top != null)
					{
						int.TryParse(top.w, out result);
					}
				}
				return result;
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000B6B RID: 2923 RVA: 0x0002CD00 File Offset: 0x0002AF00
		public int CellMarginLeft
		{
			get
			{
				int result = 0;
				CT_TblPr trPr = this.GetTrPr();
				CT_TblCellMar tblCellMar = trPr.tblCellMar;
				if (tblCellMar != null)
				{
					CT_TblWidth left = tblCellMar.left;
					if (left != null)
					{
						int.TryParse(left.w, out result);
					}
				}
				return result;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000B6C RID: 2924 RVA: 0x0002CD3C File Offset: 0x0002AF3C
		public int CellMarginBottom
		{
			get
			{
				int result = 0;
				CT_TblPr trPr = this.GetTrPr();
				CT_TblCellMar tblCellMar = trPr.tblCellMar;
				if (tblCellMar != null)
				{
					CT_TblWidth bottom = tblCellMar.bottom;
					if (bottom != null)
					{
						int.TryParse(bottom.w, out result);
					}
				}
				return result;
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000B6D RID: 2925 RVA: 0x0002CD78 File Offset: 0x0002AF78
		public int CellMarginRight
		{
			get
			{
				int result = 0;
				CT_TblPr trPr = this.GetTrPr();
				CT_TblCellMar tblCellMar = trPr.tblCellMar;
				if (tblCellMar != null)
				{
					CT_TblWidth right = tblCellMar.right;
					if (right != null)
					{
						int.TryParse(right.w, out result);
					}
				}
				return result;
			}
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x0002CDB4 File Offset: 0x0002AFB4
		public void SetCellMargins(int top, int left, int bottom, int right)
		{
			CT_TblPr trPr = this.GetTrPr();
			CT_TblCellMar ct_TblCellMar = trPr.IsSetTblCellMar() ? trPr.tblCellMar : trPr.AddNewTblCellMar();
			CT_TblWidth ct_TblWidth = ct_TblCellMar.IsSetLeft() ? ct_TblCellMar.left : ct_TblCellMar.AddNewLeft();
			ct_TblWidth.type = ST_TblWidth.dxa;
			ct_TblWidth.w = left.ToString();
			ct_TblWidth = (ct_TblCellMar.IsSetTop() ? ct_TblCellMar.top : ct_TblCellMar.AddNewTop());
			ct_TblWidth.type = ST_TblWidth.dxa;
			ct_TblWidth.w = top.ToString();
			ct_TblWidth = (ct_TblCellMar.IsSetBottom() ? ct_TblCellMar.bottom : ct_TblCellMar.AddNewBottom());
			ct_TblWidth.type = ST_TblWidth.dxa;
			ct_TblWidth.w = bottom.ToString();
			ct_TblWidth = (ct_TblCellMar.IsSetRight() ? ct_TblCellMar.right : ct_TblCellMar.AddNewRight());
			ct_TblWidth.type = ST_TblWidth.dxa;
			ct_TblWidth.w = right.ToString();
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x0002CE8B File Offset: 0x0002B08B
		public void AddRow(XWPFTableRow row)
		{
			this.ctTbl.AddNewTr();
			this.ctTbl.SetTrArray(this.NumberOfRows - 1, row.GetCTRow());
			this.tableRows.Add(row);
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x0002CEC0 File Offset: 0x0002B0C0
		public bool AddRow(XWPFTableRow row, int pos)
		{
			if (pos >= 0 && pos <= this.tableRows.Count)
			{
				this.ctTbl.InsertNewTr(pos);
				this.ctTbl.SetTrArray(pos, row.GetCTRow());
				this.tableRows.Insert(pos, row);
				return true;
			}
			return false;
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x0002CF10 File Offset: 0x0002B110
		public XWPFTableRow InsertNewTableRow(int pos)
		{
			if (pos >= 0 && pos <= this.tableRows.Count)
			{
				CT_Row row = this.ctTbl.InsertNewTr(pos);
				XWPFTableRow xwpftableRow = new XWPFTableRow(row, this);
				this.tableRows.Insert(pos, xwpftableRow);
				return xwpftableRow;
			}
			return null;
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x0002CF54 File Offset: 0x0002B154
		public bool RemoveRow(int pos)
		{
			if (pos >= 0 && pos < this.tableRows.Count)
			{
				if (this.ctTbl.SizeOfTrArray() > 0)
				{
					this.ctTbl.RemoveTr(pos);
				}
				this.tableRows.RemoveAt(pos);
				return true;
			}
			return false;
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000B73 RID: 2931 RVA: 0x0002CF91 File Offset: 0x0002B191
		public List<XWPFTableRow> Rows
		{
			get
			{
				return this.tableRows;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000B74 RID: 2932 RVA: 0x0002CF99 File Offset: 0x0002B199
		public BodyElementType ElementType
		{
			get
			{
				return BodyElementType.TABLE;
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x0002CF9C File Offset: 0x0002B19C
		public IBody Body
		{
			get
			{
				return this.part;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x0002CFA4 File Offset: 0x0002B1A4
		public POIXMLDocumentPart Part
		{
			get
			{
				if (this.part != null)
				{
					return this.part.Part;
				}
				return null;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000B77 RID: 2935 RVA: 0x0002CFBB File Offset: 0x0002B1BB
		public BodyType PartType
		{
			get
			{
				return this.part.PartType;
			}
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x0002CFC8 File Offset: 0x0002B1C8
		public XWPFTableRow GetRow(CT_Row row)
		{
			for (int i = 0; i < this.Rows.Count; i++)
			{
				if (this.Rows[i].GetCTRow() == row)
				{
					return this.GetRow(i);
				}
			}
			return null;
		}

		// Token: 0x040003E9 RID: 1001
		protected StringBuilder text = new StringBuilder();

		// Token: 0x040003EA RID: 1002
		private CT_Tbl ctTbl;

		// Token: 0x040003EB RID: 1003
		protected List<XWPFTableRow> tableRows;

		// Token: 0x040003EC RID: 1004
		protected List<string> styleIDs;

		// Token: 0x040003ED RID: 1005
		internal static Dictionary<XWPFTable.XWPFBorderType, ST_Border> xwpfBorderTypeMap = new Dictionary<XWPFTable.XWPFBorderType, ST_Border>();

		// Token: 0x040003EE RID: 1006
		internal static Dictionary<ST_Border, XWPFTable.XWPFBorderType> stBorderTypeMap;

		// Token: 0x040003EF RID: 1007
		protected IBody part;

		// Token: 0x020000D7 RID: 215
		public enum XWPFBorderType
		{
			// Token: 0x040003F1 RID: 1009
			NIL,
			// Token: 0x040003F2 RID: 1010
			NONE,
			// Token: 0x040003F3 RID: 1011
			SINGLE,
			// Token: 0x040003F4 RID: 1012
			THICK,
			// Token: 0x040003F5 RID: 1013
			DOUBLE,
			// Token: 0x040003F6 RID: 1014
			DOTTED,
			// Token: 0x040003F7 RID: 1015
			DASHED,
			// Token: 0x040003F8 RID: 1016
			DOT_DASH
		}
	}
}

using System;
using NPOI.OpenXmlFormats.Dml.Spreadsheet;
using NPOI.SS.UserModel;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200004C RID: 76
	public class XSSFClientAnchor : XSSFAnchor, IClientAnchor
	{
		// Token: 0x06000484 RID: 1156 RVA: 0x0001480C File Offset: 0x00012A0C
		public XSSFClientAnchor()
		{
			this.cell1 = new CT_Marker();
			this.cell1.col = 0;
			this.cell1.colOff = 0L;
			this.cell1.row = 0;
			this.cell1.rowOff = 0L;
			this.cell2 = new CT_Marker();
			this.cell2.col = 0;
			this.cell2.colOff = 0L;
			this.cell2.row = 0;
			this.cell2.rowOff = 0L;
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0001489C File Offset: 0x00012A9C
		public XSSFClientAnchor(int dx1, int dy1, int dx2, int dy2, int col1, int row1, int col2, int row2) : this()
		{
			this.cell1.col = col1;
			this.cell1.colOff = (long)dx1;
			this.cell1.row = row1;
			this.cell1.rowOff = (long)dy1;
			this.cell2.col = col2;
			this.cell2.colOff = (long)dx2;
			this.cell2.row = row2;
			this.cell2.rowOff = (long)dy2;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00014918 File Offset: 0x00012B18
		internal XSSFClientAnchor(CT_Marker cell1, CT_Marker cell2)
		{
			this.cell1 = cell1;
			this.cell2 = cell2;
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00014930 File Offset: 0x00012B30
		public override bool Equals(object o)
		{
			if (o == null || !(o is XSSFClientAnchor))
			{
				return false;
			}
			XSSFClientAnchor xssfclientAnchor = (XSSFClientAnchor)o;
			return this.Dx1 == xssfclientAnchor.Dx1 && this.Dx2 == xssfclientAnchor.Dx2 && this.Dy1 == xssfclientAnchor.Dy1 && this.Dy2 == xssfclientAnchor.Dy2 && this.Col1 == xssfclientAnchor.Col1 && this.Col2 == xssfclientAnchor.Col2 && this.Row1 == xssfclientAnchor.Row1 && this.Row2 == xssfclientAnchor.Row2;
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x000149C3 File Offset: 0x00012BC3
		public override string ToString()
		{
			return "from : " + this.cell1.ToString() + "; to: " + this.cell2.ToString();
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x000149EA File Offset: 0x00012BEA
		// (set) Token: 0x0600048A RID: 1162 RVA: 0x000149F2 File Offset: 0x00012BF2
		internal CT_Marker From
		{
			get
			{
				return this.cell1;
			}
			set
			{
				this.cell1 = value;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x000149FB File Offset: 0x00012BFB
		// (set) Token: 0x0600048C RID: 1164 RVA: 0x00014A03 File Offset: 0x00012C03
		internal CT_Marker To
		{
			get
			{
				return this.cell2;
			}
			set
			{
				this.cell2 = value;
			}
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00014A0C File Offset: 0x00012C0C
		internal bool IsSet()
		{
			return this.cell1.col != 0 || this.cell2.col != 0 || this.cell1.row != 0 || this.cell2.row != 0;
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00014A48 File Offset: 0x00012C48
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x00014A56 File Offset: 0x00012C56
		public override int Dx1
		{
			get
			{
				return (int)this.cell1.colOff;
			}
			set
			{
				this.cell1.colOff = (long)value;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x00014A65 File Offset: 0x00012C65
		// (set) Token: 0x06000491 RID: 1169 RVA: 0x00014A73 File Offset: 0x00012C73
		public override int Dy1
		{
			get
			{
				return (int)this.cell1.rowOff;
			}
			set
			{
				this.cell1.rowOff = (long)value;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x00014A82 File Offset: 0x00012C82
		// (set) Token: 0x06000493 RID: 1171 RVA: 0x00014A90 File Offset: 0x00012C90
		public override int Dy2
		{
			get
			{
				return (int)this.cell2.rowOff;
			}
			set
			{
				this.cell2.rowOff = (long)value;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00014A9F File Offset: 0x00012C9F
		// (set) Token: 0x06000495 RID: 1173 RVA: 0x00014AAD File Offset: 0x00012CAD
		public override int Dx2
		{
			get
			{
				return (int)this.cell2.colOff;
			}
			set
			{
				this.cell2.colOff = (long)value;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x00014ABC File Offset: 0x00012CBC
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x00014AC4 File Offset: 0x00012CC4
		public AnchorType AnchorType
		{
			get
			{
				return (AnchorType)this.anchorType;
			}
			set
			{
				this.anchorType = (int)value;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x00014ACD File Offset: 0x00012CCD
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x00014ADA File Offset: 0x00012CDA
		public int Col1
		{
			get
			{
				return this.cell1.col;
			}
			set
			{
				this.cell1.col = value;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x00014AE8 File Offset: 0x00012CE8
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x00014AF5 File Offset: 0x00012CF5
		public int Col2
		{
			get
			{
				return this.cell2.col;
			}
			set
			{
				this.cell2.col = value;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x00014B03 File Offset: 0x00012D03
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x00014B10 File Offset: 0x00012D10
		public int Row1
		{
			get
			{
				return this.cell1.row;
			}
			set
			{
				this.cell1.row = value;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x00014B1E File Offset: 0x00012D1E
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x00014B2B File Offset: 0x00012D2B
		public int Row2
		{
			get
			{
				return this.cell2.row;
			}
			set
			{
				this.cell2.row = value;
			}
		}

		// Token: 0x04000128 RID: 296
		private int anchorType;

		// Token: 0x04000129 RID: 297
		private CT_Marker cell1;

		// Token: 0x0400012A RID: 298
		private CT_Marker cell2;
	}
}

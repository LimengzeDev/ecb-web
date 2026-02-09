using System;
using System.Text;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020000D4 RID: 212
	public class Ref3DPxg : RefPtgBase, Pxg3D, Pxg
	{
		// Token: 0x060004D6 RID: 1238 RVA: 0x00012579 File Offset: 0x00010779
		public Ref3DPxg(int externalWorkbookNumber, SheetIdentifier sheetName, string cellref) : this(externalWorkbookNumber, sheetName, new CellReference(cellref))
		{
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x0001258C File Offset: 0x0001078C
		public Ref3DPxg(int externalWorkbookNumber, SheetIdentifier sheetName, CellReference c) : base(c)
		{
			this.externalWorkbookNumber = externalWorkbookNumber;
			this.firstSheetName = sheetName.SheetId.Name;
			if (sheetName is SheetRangeIdentifier)
			{
				this.lastSheetName = ((SheetRangeIdentifier)sheetName).LastSheetIdentifier.Name;
				return;
			}
			this.lastSheetName = null;
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x000125E5 File Offset: 0x000107E5
		public Ref3DPxg(SheetIdentifier sheetName, string cellref) : this(sheetName, new CellReference(cellref))
		{
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x000125F4 File Offset: 0x000107F4
		public Ref3DPxg(SheetIdentifier sheetName, CellReference c) : this(-1, sheetName, c)
		{
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00012600 File Offset: 0x00010800
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name);
			stringBuilder.Append(" [");
			if (this.externalWorkbookNumber >= 0)
			{
				stringBuilder.Append(" [");
				stringBuilder.Append("workbook=").Append(this.ExternalWorkbookNumber);
				stringBuilder.Append("] ");
			}
			stringBuilder.Append("sheet=").Append(this.firstSheetName);
			if (this.lastSheetName != null)
			{
				stringBuilder.Append(" : ");
				stringBuilder.Append("sheet=").Append(this.lastSheetName);
			}
			stringBuilder.Append(" ! ");
			stringBuilder.Append(base.FormatReferenceAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x000126D6 File Offset: 0x000108D6
		public int ExternalWorkbookNumber
		{
			get
			{
				return this.externalWorkbookNumber;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x000126DE File Offset: 0x000108DE
		// (set) Token: 0x060004DD RID: 1245 RVA: 0x000126E6 File Offset: 0x000108E6
		public string SheetName
		{
			get
			{
				return this.firstSheetName;
			}
			set
			{
				this.firstSheetName = value;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x000126EF File Offset: 0x000108EF
		// (set) Token: 0x060004DF RID: 1247 RVA: 0x000126F7 File Offset: 0x000108F7
		public string LastSheetName
		{
			get
			{
				return this.lastSheetName;
			}
			set
			{
				this.lastSheetName = value;
			}
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00012700 File Offset: 0x00010900
		public string Format2DRefAsString()
		{
			return base.FormatReferenceAsString();
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00012708 File Offset: 0x00010908
		public override string ToFormulaString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.externalWorkbookNumber >= 0)
			{
				stringBuilder.Append('[');
				stringBuilder.Append(this.externalWorkbookNumber);
				stringBuilder.Append(']');
			}
			if (this.firstSheetName != null)
			{
				SheetNameFormatter.AppendFormat(stringBuilder, this.firstSheetName);
			}
			if (this.lastSheetName != null)
			{
				stringBuilder.Append(':');
				SheetNameFormatter.AppendFormat(stringBuilder, this.lastSheetName);
			}
			stringBuilder.Append('!');
			stringBuilder.Append(base.FormatReferenceAsString());
			return stringBuilder.ToString();
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x00012790 File Offset: 0x00010990
		public override int Size
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00012793 File Offset: 0x00010993
		public override void Write(ILittleEndianOutput out1)
		{
			throw new InvalidOperationException("XSSF-only Ptg, should not be serialised");
		}

		// Token: 0x04000399 RID: 921
		private int externalWorkbookNumber = -1;

		// Token: 0x0400039A RID: 922
		private string firstSheetName;

		// Token: 0x0400039B RID: 923
		private string lastSheetName;
	}
}

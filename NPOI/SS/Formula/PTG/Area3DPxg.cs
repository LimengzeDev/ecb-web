using System;
using System.Text;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020000D0 RID: 208
	public class Area3DPxg : AreaPtgBase, Pxg3D, Pxg
	{
		// Token: 0x0600049D RID: 1181 RVA: 0x00011E18 File Offset: 0x00010018
		public Area3DPxg(int externalWorkbookNumber, SheetIdentifier sheetName, string arearef) : this(externalWorkbookNumber, sheetName, new AreaReference(arearef))
		{
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00011E28 File Offset: 0x00010028
		public Area3DPxg(int externalWorkbookNumber, SheetIdentifier sheetName, AreaReference arearef) : base(arearef)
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

		// Token: 0x0600049F RID: 1183 RVA: 0x00011E81 File Offset: 0x00010081
		public Area3DPxg(SheetIdentifier sheetName, string arearef) : this(sheetName, new AreaReference(arearef))
		{
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00011E90 File Offset: 0x00010090
		public Area3DPxg(SheetIdentifier sheetName, AreaReference arearef) : this(-1, sheetName, arearef)
		{
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00011E9C File Offset: 0x0001009C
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
			stringBuilder.Append("sheet=").Append(this.SheetName);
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

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x00011F72 File Offset: 0x00010172
		public int ExternalWorkbookNumber
		{
			get
			{
				return this.externalWorkbookNumber;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x00011F7A File Offset: 0x0001017A
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x00011F82 File Offset: 0x00010182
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

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x00011F8B File Offset: 0x0001018B
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x00011F93 File Offset: 0x00010193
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

		// Token: 0x060004A7 RID: 1191 RVA: 0x00011F9C File Offset: 0x0001019C
		public string Format2DRefAsString()
		{
			return base.FormatReferenceAsString();
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00011FA4 File Offset: 0x000101A4
		public override string ToFormulaString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.externalWorkbookNumber >= 0)
			{
				stringBuilder.Append('[');
				stringBuilder.Append(this.externalWorkbookNumber);
				stringBuilder.Append(']');
			}
			SheetNameFormatter.AppendFormat(stringBuilder, this.firstSheetName);
			if (this.lastSheetName != null)
			{
				stringBuilder.Append(':');
				SheetNameFormatter.AppendFormat(stringBuilder, this.lastSheetName);
			}
			stringBuilder.Append('!');
			stringBuilder.Append(base.FormatReferenceAsString());
			return stringBuilder.ToString();
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x00012024 File Offset: 0x00010224
		public override int Size
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00012027 File Offset: 0x00010227
		public override void Write(ILittleEndianOutput out1)
		{
			throw new InvalidOperationException("XSSF-only Ptg, should not be serialised");
		}

		// Token: 0x0400038C RID: 908
		private int externalWorkbookNumber = -1;

		// Token: 0x0400038D RID: 909
		private string firstSheetName;

		// Token: 0x0400038E RID: 910
		private string lastSheetName;
	}
}

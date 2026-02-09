using System;
using System.Text;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020000D1 RID: 209
	public class Deleted3DPxg : OperandPtg, Pxg
	{
		// Token: 0x060004AB RID: 1195 RVA: 0x00012033 File Offset: 0x00010233
		public Deleted3DPxg(int externalWorkbookNumber, string sheetName)
		{
			this.externalWorkbookNumber = externalWorkbookNumber;
			this.sheetName = sheetName;
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00012050 File Offset: 0x00010250
		public Deleted3DPxg(string sheetName) : this(-1, sheetName)
		{
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0001205C File Offset: 0x0001025C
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
			if (this.sheetName != null)
			{
				SheetNameFormatter.AppendFormat(stringBuilder, this.sheetName);
			}
			stringBuilder.Append(" ! ");
			stringBuilder.Append(ErrorConstants.GetText(23));
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x00012105 File Offset: 0x00010305
		public int ExternalWorkbookNumber
		{
			get
			{
				return this.externalWorkbookNumber;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x0001210D File Offset: 0x0001030D
		// (set) Token: 0x060004B0 RID: 1200 RVA: 0x00012115 File Offset: 0x00010315
		public string SheetName
		{
			get
			{
				return this.sheetName;
			}
			set
			{
				this.sheetName = value;
			}
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00012120 File Offset: 0x00010320
		public override string ToFormulaString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.externalWorkbookNumber >= 0)
			{
				stringBuilder.Append('[');
				stringBuilder.Append(this.externalWorkbookNumber);
				stringBuilder.Append(']');
			}
			if (this.sheetName != null)
			{
				stringBuilder.Append(this.sheetName);
			}
			stringBuilder.Append('!');
			stringBuilder.Append(ErrorConstants.GetText(23));
			return stringBuilder.ToString();
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0001218D File Offset: 0x0001038D
		public override byte DefaultOperandClass
		{
			get
			{
				return 32;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x00012191 File Offset: 0x00010391
		public override int Size
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00012194 File Offset: 0x00010394
		public override void Write(ILittleEndianOutput out1)
		{
			throw new InvalidOperationException("XSSF-only Ptg, should not be serialised");
		}

		// Token: 0x0400038F RID: 911
		private int externalWorkbookNumber = -1;

		// Token: 0x04000390 RID: 912
		private string sheetName;
	}
}

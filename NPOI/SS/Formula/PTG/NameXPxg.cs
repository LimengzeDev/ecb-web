using System;
using System.Text;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020000D2 RID: 210
	[Serializable]
	public class NameXPxg : OperandPtg, Pxg
	{
		// Token: 0x060004B5 RID: 1205 RVA: 0x000121A0 File Offset: 0x000103A0
		public NameXPxg(int externalWorkbookNumber, string sheetName, string nameName)
		{
			this.externalWorkbookNumber = externalWorkbookNumber;
			this.sheetName = sheetName;
			this.nameName = nameName;
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x000121C4 File Offset: 0x000103C4
		public NameXPxg(string sheetName, string nameName) : this(-1, sheetName, nameName)
		{
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x000121D0 File Offset: 0x000103D0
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
			if (this.SheetName != null)
			{
				stringBuilder.Append("sheet=").Append(this.SheetName);
			}
			stringBuilder.Append(" ! ");
			stringBuilder.Append("name=");
			stringBuilder.Append(this.nameName);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x0001228F File Offset: 0x0001048F
		public int ExternalWorkbookNumber
		{
			get
			{
				return this.externalWorkbookNumber;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x00012297 File Offset: 0x00010497
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x0001229F File Offset: 0x0001049F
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

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x000122A8 File Offset: 0x000104A8
		public string NameName
		{
			get
			{
				return this.nameName;
			}
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x000122B0 File Offset: 0x000104B0
		public override string ToFormulaString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			if (this.externalWorkbookNumber >= 0)
			{
				stringBuilder.Append('[');
				stringBuilder.Append(this.externalWorkbookNumber);
				stringBuilder.Append(']');
				flag = true;
			}
			if (this.sheetName != null)
			{
				SheetNameFormatter.AppendFormat(stringBuilder, this.sheetName);
				flag = true;
			}
			if (flag)
			{
				stringBuilder.Append('!');
			}
			stringBuilder.Append(this.nameName);
			return stringBuilder.ToString();
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x00012324 File Offset: 0x00010524
		public override byte DefaultOperandClass
		{
			get
			{
				return 32;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x00012328 File Offset: 0x00010528
		public override int Size
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0001232B File Offset: 0x0001052B
		public override void Write(ILittleEndianOutput out1)
		{
			throw new InvalidOperationException("XSSF-only Ptg, should not be serialised");
		}

		// Token: 0x04000391 RID: 913
		private int externalWorkbookNumber = -1;

		// Token: 0x04000392 RID: 914
		private string sheetName;

		// Token: 0x04000393 RID: 915
		private string nameName;
	}
}

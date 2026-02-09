using System;
using System.Text;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004F3 RID: 1267
	public class IntersectionPtg : OperationPtg
	{
		// Token: 0x06002BCB RID: 11211 RVA: 0x0008D599 File Offset: 0x0008B799
		private IntersectionPtg()
		{
		}

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x06002BCC RID: 11212 RVA: 0x0008D5A1 File Offset: 0x0008B7A1
		public override bool IsBaseToken
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x06002BCD RID: 11213 RVA: 0x0008D5A4 File Offset: 0x0008B7A4
		public override int Size
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06002BCE RID: 11214 RVA: 0x0008D5A7 File Offset: 0x0008B7A7
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(15 + base.PtgClass));
		}

		// Token: 0x06002BCF RID: 11215 RVA: 0x0008D5B8 File Offset: 0x0008B7B8
		public override string ToFormulaString()
		{
			return " ";
		}

		// Token: 0x06002BD0 RID: 11216 RVA: 0x0008D5C0 File Offset: 0x0008B7C0
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append(" ");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x06002BD1 RID: 11217 RVA: 0x0008D5F9 File Offset: 0x0008B7F9
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x04001477 RID: 5239
		public const byte sid = 15;

		// Token: 0x04001478 RID: 5240
		public static OperationPtg instance = new IntersectionPtg();
	}
}

using System;
using System.Text;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x02000503 RID: 1283
	public class RangePtg : OperationPtg
	{
		// Token: 0x06002C33 RID: 11315 RVA: 0x0008DC59 File Offset: 0x0008BE59
		private RangePtg()
		{
		}

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x06002C34 RID: 11316 RVA: 0x0008DC61 File Offset: 0x0008BE61
		public override bool IsBaseToken
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x06002C35 RID: 11317 RVA: 0x0008DC64 File Offset: 0x0008BE64
		public override int Size
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06002C36 RID: 11318 RVA: 0x0008DC67 File Offset: 0x0008BE67
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(17 + base.PtgClass));
		}

		// Token: 0x06002C37 RID: 11319 RVA: 0x0008DC78 File Offset: 0x0008BE78
		public override string ToFormulaString()
		{
			return ":";
		}

		// Token: 0x06002C38 RID: 11320 RVA: 0x0008DC80 File Offset: 0x0008BE80
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append(":");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x06002C39 RID: 11321 RVA: 0x0008DCB9 File Offset: 0x0008BEB9
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x040014A8 RID: 5288
		public const int SIZE = 1;

		// Token: 0x040014A9 RID: 5289
		public const byte sid = 17;

		// Token: 0x040014AA RID: 5290
		public static OperationPtg instance = new RangePtg();
	}
}

using System;
using System.Text;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x0200050E RID: 1294
	public class UnionPtg : OperationPtg
	{
		// Token: 0x06002C7E RID: 11390 RVA: 0x0008E42D File Offset: 0x0008C62D
		private UnionPtg()
		{
		}

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x06002C7F RID: 11391 RVA: 0x0008E435 File Offset: 0x0008C635
		public override bool IsBaseToken
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x06002C80 RID: 11392 RVA: 0x0008E438 File Offset: 0x0008C638
		public override int Size
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06002C81 RID: 11393 RVA: 0x0008E43B File Offset: 0x0008C63B
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(16 + base.PtgClass));
		}

		// Token: 0x06002C82 RID: 11394 RVA: 0x0008E44C File Offset: 0x0008C64C
		public override string ToFormulaString()
		{
			return ",";
		}

		// Token: 0x06002C83 RID: 11395 RVA: 0x0008E454 File Offset: 0x0008C654
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append(",");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x06002C84 RID: 11396 RVA: 0x0008E48D File Offset: 0x0008C68D
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x040014C9 RID: 5321
		public const byte sid = 16;

		// Token: 0x040014CA RID: 5322
		public static OperationPtg instance = new UnionPtg();
	}
}

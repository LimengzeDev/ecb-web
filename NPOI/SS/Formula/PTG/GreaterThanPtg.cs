using System;
using System.Text;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004F2 RID: 1266
	public class GreaterThanPtg : ValueOperatorPtg
	{
		// Token: 0x06002BC6 RID: 11206 RVA: 0x0008D545 File Offset: 0x0008B745
		private GreaterThanPtg()
		{
		}

		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x06002BC7 RID: 11207 RVA: 0x0008D54D File Offset: 0x0008B74D
		protected override byte Sid
		{
			get
			{
				return 13;
			}
		}

		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x06002BC8 RID: 11208 RVA: 0x0008D551 File Offset: 0x0008B751
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06002BC9 RID: 11209 RVA: 0x0008D554 File Offset: 0x0008B754
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append(">");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x04001474 RID: 5236
		public const byte sid = 13;

		// Token: 0x04001475 RID: 5237
		private const string GREATERTHAN = ">";

		// Token: 0x04001476 RID: 5238
		public static readonly ValueOperatorPtg instance = new GreaterThanPtg();
	}
}

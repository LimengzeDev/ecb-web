using System;
using System.Text;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004D6 RID: 1238
	public class AddPtg : ValueOperatorPtg
	{
		// Token: 0x06002B0D RID: 11021 RVA: 0x0008B6B2 File Offset: 0x000898B2
		private AddPtg()
		{
		}

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x06002B0E RID: 11022 RVA: 0x0008B6BA File Offset: 0x000898BA
		protected override byte Sid
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x06002B0F RID: 11023 RVA: 0x0008B6BD File Offset: 0x000898BD
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06002B10 RID: 11024 RVA: 0x0008B6C0 File Offset: 0x000898C0
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append(AddPtg.Add);
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x0400140E RID: 5134
		public const byte sid = 3;

		// Token: 0x0400140F RID: 5135
		private static string Add = "+";

		// Token: 0x04001410 RID: 5136
		public static ValueOperatorPtg instance = new AddPtg();
	}
}

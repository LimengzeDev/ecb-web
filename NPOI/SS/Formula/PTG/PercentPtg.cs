using System;
using System.Text;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x02000501 RID: 1281
	public class PercentPtg : ValueOperatorPtg
	{
		// Token: 0x06002C29 RID: 11305 RVA: 0x0008DBB8 File Offset: 0x0008BDB8
		private PercentPtg()
		{
		}

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06002C2A RID: 11306 RVA: 0x0008DBC0 File Offset: 0x0008BDC0
		protected override byte Sid
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06002C2B RID: 11307 RVA: 0x0008DBC4 File Offset: 0x0008BDC4
		public override int NumberOfOperands
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06002C2C RID: 11308 RVA: 0x0008DBC8 File Offset: 0x0008BDC8
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append("%");
			return stringBuilder.ToString();
		}

		// Token: 0x040014A2 RID: 5282
		public const int SIZE = 1;

		// Token: 0x040014A3 RID: 5283
		public const byte sid = 20;

		// Token: 0x040014A4 RID: 5284
		private const string PERCENT = "%";

		// Token: 0x040014A5 RID: 5285
		public static readonly ValueOperatorPtg instance = new PercentPtg();
	}
}

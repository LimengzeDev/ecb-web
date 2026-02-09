using System;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x02000500 RID: 1280
	public class ParenthesisPtg : ControlPtg
	{
		// Token: 0x06002C23 RID: 11299 RVA: 0x0008DB75 File Offset: 0x0008BD75
		private ParenthesisPtg()
		{
		}

		// Token: 0x06002C24 RID: 11300 RVA: 0x0008DB7D File Offset: 0x0008BD7D
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(21 + base.PtgClass));
		}

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x06002C25 RID: 11301 RVA: 0x0008DB8E File Offset: 0x0008BD8E
		public override int Size
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06002C26 RID: 11302 RVA: 0x0008DB91 File Offset: 0x0008BD91
		public override string ToFormulaString()
		{
			return "()";
		}

		// Token: 0x06002C27 RID: 11303 RVA: 0x0008DB98 File Offset: 0x0008BD98
		public string ToFormulaString(string[] operands)
		{
			return "(" + operands[0] + ")";
		}

		// Token: 0x0400149F RID: 5279
		private const int SIZE = 1;

		// Token: 0x040014A0 RID: 5280
		public const byte sid = 21;

		// Token: 0x040014A1 RID: 5281
		public static ControlPtg instance = new ParenthesisPtg();
	}
}

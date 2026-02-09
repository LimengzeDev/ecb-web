using System;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004FA RID: 1274
	public class MissingArgPtg : ScalarConstantPtg
	{
		// Token: 0x06002BFB RID: 11259 RVA: 0x0008D908 File Offset: 0x0008BB08
		private MissingArgPtg()
		{
		}

		// Token: 0x06002BFC RID: 11260 RVA: 0x0008D910 File Offset: 0x0008BB10
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(22 + base.PtgClass));
		}

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x06002BFD RID: 11261 RVA: 0x0008D921 File Offset: 0x0008BB21
		public override int Size
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06002BFE RID: 11262 RVA: 0x0008D924 File Offset: 0x0008BB24
		public override string ToFormulaString()
		{
			return " ";
		}

		// Token: 0x0400148C RID: 5260
		private const int SIZE = 1;

		// Token: 0x0400148D RID: 5261
		public const byte sid = 22;

		// Token: 0x0400148E RID: 5262
		public static Ptg instance = new MissingArgPtg();
	}
}

using System;
using System.Text;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000172 RID: 370
	public class RangePtg : OperationPtg
	{
		// Token: 0x06000DEC RID: 3564 RVA: 0x0002308D File Offset: 0x0002128D
		private RangePtg()
		{
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000DED RID: 3565 RVA: 0x00023095 File Offset: 0x00021295
		public override bool IsBaseToken
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x00023098 File Offset: 0x00021298
		public override int Size
		{
			get
			{
				return RangePtg.SIZE;
			}
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x0002309F File Offset: 0x0002129F
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(17 + base.PtgClass));
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x000230B0 File Offset: 0x000212B0
		public override void WriteBytes(byte[] array, int offset)
		{
			array[offset] = 17;
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x000230B7 File Offset: 0x000212B7
		public override string ToFormulaString()
		{
			return ":";
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x000230C0 File Offset: 0x000212C0
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append(":");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000DF3 RID: 3571 RVA: 0x000230F9 File Offset: 0x000212F9
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x0400054F RID: 1359
		public const byte sid = 17;

		// Token: 0x04000550 RID: 1360
		public static int SIZE = 1;

		// Token: 0x04000551 RID: 1361
		public static OperationPtg instance = new RangePtg();
	}
}

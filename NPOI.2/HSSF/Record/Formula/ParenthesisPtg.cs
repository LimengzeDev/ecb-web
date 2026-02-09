using System;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020002F8 RID: 760
	public class ParenthesisPtg : ControlPtg
	{
		// Token: 0x06001C33 RID: 7219 RVA: 0x00050534 File Offset: 0x0004E734
		private ParenthesisPtg()
		{
		}

		// Token: 0x06001C34 RID: 7220 RVA: 0x0005053C File Offset: 0x0004E73C
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(21 + base.PtgClass));
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x0005054D File Offset: 0x0004E74D
		public override void WriteBytes(byte[] array, int offset)
		{
			array[offset] = 21;
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06001C36 RID: 7222 RVA: 0x00050554 File Offset: 0x0004E754
		public override int Size
		{
			get
			{
				return ParenthesisPtg.SIZE;
			}
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x0005055B File Offset: 0x0004E75B
		public override string ToFormulaString()
		{
			return "()";
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x00050562 File Offset: 0x0004E762
		public string ToFormulaString(string[] operands)
		{
			return "(" + operands[0] + ")";
		}

		// Token: 0x04000D5F RID: 3423
		public const byte sid = 21;

		// Token: 0x04000D60 RID: 3424
		private static int SIZE = 1;

		// Token: 0x04000D61 RID: 3425
		public static ControlPtg instance = new ParenthesisPtg();
	}
}

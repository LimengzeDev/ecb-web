using System;

namespace NPOI.Util
{
	// Token: 0x02000593 RID: 1427
	public static class Operator
	{
		// Token: 0x060030B1 RID: 12465 RVA: 0x0009E268 File Offset: 0x0009C468
		public static int UnsignedRightShift(int operand, int val)
		{
			if (operand > 0)
			{
				return operand >> val;
			}
			return (int)((uint)operand >> val);
		}

		// Token: 0x060030B2 RID: 12466 RVA: 0x0009E27B File Offset: 0x0009C47B
		public static long UnsignedRightShift(long operand, int val)
		{
			if (operand > 0L)
			{
				return operand >> val;
			}
			return (long)((ulong)operand >> val);
		}

		// Token: 0x060030B3 RID: 12467 RVA: 0x0009E28F File Offset: 0x0009C48F
		public static short UnsignedRightShift(short operand, int val)
		{
			if (operand > 0)
			{
				return (short)(operand >> val);
			}
			return (short)((ushort)operand >> val);
		}

		// Token: 0x060030B4 RID: 12468 RVA: 0x0009E2A5 File Offset: 0x0009C4A5
		public static sbyte UnsignedRightShift(sbyte operand, int val)
		{
			if (operand > 0)
			{
				return (sbyte)(operand >> val);
			}
			return (sbyte)((byte)operand >> val);
		}
	}
}

using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020001A8 RID: 424
	public class IntPtg : ScalarConstantPtg
	{
		// Token: 0x06001065 RID: 4197 RVA: 0x0002B868 File Offset: 0x00029A68
		public static bool IsInRange(int i)
		{
			return i >= IntPtg.MIN_VALUE && i <= IntPtg.MAX_VALUE;
		}

		// Token: 0x06001066 RID: 4198 RVA: 0x0002B87F File Offset: 0x00029A7F
		public IntPtg(LittleEndianInput in1) : this(in1.ReadUShort())
		{
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x0002B88D File Offset: 0x00029A8D
		public IntPtg(int value)
		{
			if (!IntPtg.IsInRange(value))
			{
				throw new ArgumentException("value is out of range: " + value);
			}
			this.field_1_value = value;
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06001068 RID: 4200 RVA: 0x0002B8BA File Offset: 0x00029ABA
		public int Value
		{
			get
			{
				return this.field_1_value;
			}
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x0002B8C2 File Offset: 0x00029AC2
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(30 + base.PtgClass));
			out1.WriteShort(this.Value);
		}

		// Token: 0x0600106A RID: 4202 RVA: 0x0002B8DF File Offset: 0x00029ADF
		public override void WriteBytes(byte[] array, int offset)
		{
			array[offset] = 30;
			LittleEndian.PutUShort(array, offset + 1, this.Value);
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x0600106B RID: 4203 RVA: 0x0002B8F5 File Offset: 0x00029AF5
		public override int Size
		{
			get
			{
				return IntPtg.SIZE;
			}
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x0002B8FC File Offset: 0x00029AFC
		public override string ToFormulaString()
		{
			return this.Value.ToString();
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x0002B918 File Offset: 0x00029B18
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.field_1_value);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x04000727 RID: 1831
		public const byte sid = 30;

		// Token: 0x04000728 RID: 1832
		private static int MIN_VALUE = 0;

		// Token: 0x04000729 RID: 1833
		private static int MAX_VALUE = 65535;

		// Token: 0x0400072A RID: 1834
		public static int SIZE = 3;

		// Token: 0x0400072B RID: 1835
		private int field_1_value;
	}
}

using System;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x0200007A RID: 122
	public class NumberPtg : ScalarConstantPtg
	{
		// Token: 0x060003D0 RID: 976 RVA: 0x000096C4 File Offset: 0x000078C4
		public NumberPtg(LittleEndianInput in1)
		{
			this.field_1_value = in1.ReadDouble();
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x000096D8 File Offset: 0x000078D8
		public NumberPtg(string value) : this(double.Parse(value))
		{
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x000096E6 File Offset: 0x000078E6
		public NumberPtg(double value)
		{
			this.field_1_value = value;
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x000096F5 File Offset: 0x000078F5
		public double Value
		{
			get
			{
				return this.field_1_value;
			}
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x000096FD File Offset: 0x000078FD
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(31 + base.PtgClass));
			out1.WriteDouble(this.Value);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0000971A File Offset: 0x0000791A
		public override void WriteBytes(byte[] array, int offset)
		{
			array[offset] = 31;
			LittleEndian.PutDouble(array, offset + 1, this.Value);
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x00009730 File Offset: 0x00007930
		public override int Size
		{
			get
			{
				return NumberPtg.SIZE;
			}
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00009737 File Offset: 0x00007937
		public override string ToFormulaString()
		{
			return string.Concat(this.Value);
		}

		// Token: 0x040001B9 RID: 441
		public const byte sid = 31;

		// Token: 0x040001BA RID: 442
		public static int SIZE = 9;

		// Token: 0x040001BB RID: 443
		private double field_1_value;
	}
}

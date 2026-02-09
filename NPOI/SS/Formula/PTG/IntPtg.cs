using System;
using System.Globalization;
using System.Text;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004F4 RID: 1268
	public class IntPtg : ScalarConstantPtg
	{
		// Token: 0x06002BD3 RID: 11219 RVA: 0x0008D608 File Offset: 0x0008B808
		public static bool IsInRange(int i)
		{
			return i >= 0 && i <= 65535;
		}

		// Token: 0x06002BD4 RID: 11220 RVA: 0x0008D61B File Offset: 0x0008B81B
		public IntPtg(ILittleEndianInput in1) : this(in1.ReadUShort())
		{
		}

		// Token: 0x06002BD5 RID: 11221 RVA: 0x0008D629 File Offset: 0x0008B829
		public IntPtg(int value)
		{
			if (!IntPtg.IsInRange(value))
			{
				throw new ArgumentException("value is out of range: " + value);
			}
			this.field_1_value = value;
		}

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x06002BD6 RID: 11222 RVA: 0x0008D656 File Offset: 0x0008B856
		public int Value
		{
			get
			{
				return this.field_1_value;
			}
		}

		// Token: 0x06002BD7 RID: 11223 RVA: 0x0008D65E File Offset: 0x0008B85E
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(30 + base.PtgClass));
			out1.WriteShort(this.Value);
		}

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x06002BD8 RID: 11224 RVA: 0x0008D67B File Offset: 0x0008B87B
		public override int Size
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x06002BD9 RID: 11225 RVA: 0x0008D680 File Offset: 0x0008B880
		public override string ToFormulaString()
		{
			return this.Value.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06002BDA RID: 11226 RVA: 0x0008D6A0 File Offset: 0x0008B8A0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.field_1_value);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x04001479 RID: 5241
		private const int MIN_VALUE = 0;

		// Token: 0x0400147A RID: 5242
		private const int MAX_VALUE = 65535;

		// Token: 0x0400147B RID: 5243
		public const int SIZE = 3;

		// Token: 0x0400147C RID: 5244
		public const byte sid = 30;

		// Token: 0x0400147D RID: 5245
		private int field_1_value;
	}
}

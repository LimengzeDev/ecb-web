using System;
using System.Globalization;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004FF RID: 1279
	public class NumberPtg : ScalarConstantPtg
	{
		// Token: 0x06002C1C RID: 11292 RVA: 0x0008DB09 File Offset: 0x0008BD09
		public NumberPtg(ILittleEndianInput in1)
		{
			this.field_1_value = in1.ReadDouble();
		}

		// Token: 0x06002C1D RID: 11293 RVA: 0x0008DB1D File Offset: 0x0008BD1D
		public NumberPtg(string value) : this(double.Parse(value, CultureInfo.InvariantCulture))
		{
		}

		// Token: 0x06002C1E RID: 11294 RVA: 0x0008DB30 File Offset: 0x0008BD30
		public NumberPtg(double value)
		{
			this.field_1_value = value;
		}

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x06002C1F RID: 11295 RVA: 0x0008DB3F File Offset: 0x0008BD3F
		public double Value
		{
			get
			{
				return this.field_1_value;
			}
		}

		// Token: 0x06002C20 RID: 11296 RVA: 0x0008DB47 File Offset: 0x0008BD47
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(31 + base.PtgClass));
			out1.WriteDouble(this.Value);
		}

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x06002C21 RID: 11297 RVA: 0x0008DB64 File Offset: 0x0008BD64
		public override int Size
		{
			get
			{
				return 9;
			}
		}

		// Token: 0x06002C22 RID: 11298 RVA: 0x0008DB68 File Offset: 0x0008BD68
		public override string ToFormulaString()
		{
			return NumberToTextConverter.ToText(this.Value);
		}

		// Token: 0x0400149C RID: 5276
		public const int SIZE = 9;

		// Token: 0x0400149D RID: 5277
		public const byte sid = 31;

		// Token: 0x0400149E RID: 5278
		private double field_1_value;
	}
}

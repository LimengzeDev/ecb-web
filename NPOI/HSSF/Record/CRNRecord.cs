using System;
using System.Text;
using NPOI.SS.Formula.Constant;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000240 RID: 576
	public class CRNRecord : StandardRecord
	{
		// Token: 0x060014B3 RID: 5299 RVA: 0x0004BD9A File Offset: 0x00049F9A
		public CRNRecord()
		{
			throw new NotImplementedException("incomplete code");
		}

		// Token: 0x060014B4 RID: 5300 RVA: 0x0004BDAC File Offset: 0x00049FAC
		public CRNRecord(RecordInputStream in1)
		{
			this.field_1_last_column_index = (in1.ReadByte() & 255);
			this.field_2_first_column_index = (in1.ReadByte() & 255);
			this.field_3_row_index = (int)in1.ReadShort();
			int nValues = this.field_1_last_column_index - this.field_2_first_column_index + 1;
			this.field_4_constant_values = ConstantValueParser.Parse(in1, nValues);
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x060014B5 RID: 5301 RVA: 0x0004BE0C File Offset: 0x0004A00C
		public int NumberOfCRNs
		{
			get
			{
				return this.field_1_last_column_index;
			}
		}

		// Token: 0x060014B6 RID: 5302 RVA: 0x0004BE14 File Offset: 0x0004A014
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name).Append(" [CRN");
			stringBuilder.Append(" rowIx=").Append(this.field_3_row_index);
			stringBuilder.Append(" firstColIx=").Append(this.field_2_first_column_index);
			stringBuilder.Append(" lastColIx=").Append(this.field_1_last_column_index);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x060014B7 RID: 5303 RVA: 0x0004BE9A File Offset: 0x0004A09A
		protected override int DataSize
		{
			get
			{
				return 4 + ConstantValueParser.GetEncodedSize(this.field_4_constant_values);
			}
		}

		// Token: 0x060014B8 RID: 5304 RVA: 0x0004BEA9 File Offset: 0x0004A0A9
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteByte(this.field_1_last_column_index);
			out1.WriteByte(this.field_2_first_column_index);
			out1.WriteShort(this.field_3_row_index);
			ConstantValueParser.Encode(out1, this.field_4_constant_values);
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x060014B9 RID: 5305 RVA: 0x0004BEDB File Offset: 0x0004A0DB
		public override short Sid
		{
			get
			{
				return 90;
			}
		}

		// Token: 0x04000B9E RID: 2974
		public const short sid = 90;

		// Token: 0x04000B9F RID: 2975
		private int field_1_last_column_index;

		// Token: 0x04000BA0 RID: 2976
		private int field_2_first_column_index;

		// Token: 0x04000BA1 RID: 2977
		private int field_3_row_index;

		// Token: 0x04000BA2 RID: 2978
		private object[] field_4_constant_values;
	}
}

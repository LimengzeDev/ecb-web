using System;
using System.Text;
using NPOI.HSSF.Record.Constant;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000333 RID: 819
	public class CRNRecord : StandardRecord
	{
		// Token: 0x06001E5F RID: 7775 RVA: 0x00057868 File Offset: 0x00055A68
		public CRNRecord()
		{
			throw new NotImplementedException("incomplete code");
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x0005787C File Offset: 0x00055A7C
		public CRNRecord(RecordInputStream in1)
		{
			this.field_1_last_column_index = (in1.ReadByte() & 255);
			this.field_2_first_column_index = (in1.ReadByte() & 255);
			this.field_3_row_index = (int)in1.ReadShort();
			int nValues = this.field_1_last_column_index - this.field_2_first_column_index + 1;
			this.field_4_constant_values = ConstantValueParser.Parse(in1, nValues);
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06001E61 RID: 7777 RVA: 0x000578DC File Offset: 0x00055ADC
		public int NumberOfCRNs
		{
			get
			{
				return this.field_1_last_column_index;
			}
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x000578E4 File Offset: 0x00055AE4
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

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06001E63 RID: 7779 RVA: 0x0005796A File Offset: 0x00055B6A
		protected override int DataSize
		{
			get
			{
				return 4 + ConstantValueParser.GetEncodedSize(this.field_4_constant_values);
			}
		}

		// Token: 0x06001E64 RID: 7780 RVA: 0x00057979 File Offset: 0x00055B79
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteByte(this.field_1_last_column_index);
			out1.WriteByte(this.field_2_first_column_index);
			out1.WriteShort(this.field_3_row_index);
			ConstantValueParser.Encode(out1, this.field_4_constant_values);
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06001E65 RID: 7781 RVA: 0x000579AB File Offset: 0x00055BAB
		public override short Sid
		{
			get
			{
				return 90;
			}
		}

		// Token: 0x04000EA3 RID: 3747
		public const short sid = 90;

		// Token: 0x04000EA4 RID: 3748
		private int field_1_last_column_index;

		// Token: 0x04000EA5 RID: 3749
		private int field_2_first_column_index;

		// Token: 0x04000EA6 RID: 3750
		private int field_3_row_index;

		// Token: 0x04000EA7 RID: 3751
		private object[] field_4_constant_values;
	}
}

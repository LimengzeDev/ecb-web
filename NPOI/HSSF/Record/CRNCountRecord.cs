using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200023F RID: 575
	public class CRNCountRecord : StandardRecord
	{
		// Token: 0x060014AC RID: 5292 RVA: 0x0004BCB5 File Offset: 0x00049EB5
		public CRNCountRecord()
		{
			throw new RuntimeException("incomplete code");
		}

		// Token: 0x060014AD RID: 5293 RVA: 0x0004BCC7 File Offset: 0x00049EC7
		public CRNCountRecord(RecordInputStream in1)
		{
			this.field_1_number_crn_records = (int)in1.ReadShort();
			if (this.field_1_number_crn_records < 0)
			{
				this.field_1_number_crn_records = (int)((short)(-(short)this.field_1_number_crn_records));
			}
			this.field_2_sheet_table_index = (int)in1.ReadShort();
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x060014AE RID: 5294 RVA: 0x0004BCFE File Offset: 0x00049EFE
		public int NumberOfCRNs
		{
			get
			{
				return this.field_1_number_crn_records;
			}
		}

		// Token: 0x060014AF RID: 5295 RVA: 0x0004BD08 File Offset: 0x00049F08
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name).Append(" [XCT");
			stringBuilder.Append(" nCRNs=").Append(this.field_1_number_crn_records);
			stringBuilder.Append(" sheetIx=").Append(this.field_2_sheet_table_index);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x060014B0 RID: 5296 RVA: 0x0004BD77 File Offset: 0x00049F77
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)((short)this.field_1_number_crn_records));
			out1.WriteShort((int)((short)this.field_2_sheet_table_index));
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x060014B1 RID: 5297 RVA: 0x0004BD93 File Offset: 0x00049F93
		protected override int DataSize
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x060014B2 RID: 5298 RVA: 0x0004BD96 File Offset: 0x00049F96
		public override short Sid
		{
			get
			{
				return 89;
			}
		}

		// Token: 0x04000B9A RID: 2970
		public const short sid = 89;

		// Token: 0x04000B9B RID: 2971
		private const short DATA_SIZE = 4;

		// Token: 0x04000B9C RID: 2972
		private int field_1_number_crn_records;

		// Token: 0x04000B9D RID: 2973
		private int field_2_sheet_table_index;
	}
}

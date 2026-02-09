using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001B2 RID: 434
	public class CRNCountRecord : Record
	{
		// Token: 0x06001094 RID: 4244 RVA: 0x0002C18A File Offset: 0x0002A38A
		public CRNCountRecord()
		{
			throw new Exception("incomplete code");
		}

		// Token: 0x06001095 RID: 4245 RVA: 0x0002C19C File Offset: 0x0002A39C
		public CRNCountRecord(RecordInputStream in1)
		{
			this.field_1_number_crn_records = (int)in1.ReadShort();
			if (this.field_1_number_crn_records < 0)
			{
				this.field_1_number_crn_records = (int)((short)(-(short)this.field_1_number_crn_records));
			}
			this.field_2_sheet_table_index = (int)in1.ReadShort();
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06001096 RID: 4246 RVA: 0x0002C1D3 File Offset: 0x0002A3D3
		public int NumberOfCRNs
		{
			get
			{
				return this.field_1_number_crn_records;
			}
		}

		// Token: 0x06001097 RID: 4247 RVA: 0x0002C1DC File Offset: 0x0002A3DC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name).Append(" [XCT");
			stringBuilder.Append(" nCRNs=").Append(this.field_1_number_crn_records);
			stringBuilder.Append(" sheetIx=").Append(this.field_2_sheet_table_index);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06001098 RID: 4248 RVA: 0x0002C24B File Offset: 0x0002A44B
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 89);
			LittleEndian.PutShort(data, 2 + offset, CRNCountRecord.BASE_RECORD_SIZE);
			LittleEndian.PutShort(data, 4 + offset, (short)this.field_1_number_crn_records);
			LittleEndian.PutShort(data, 6 + offset, (short)this.field_2_sheet_table_index);
			return this.RecordSize;
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06001099 RID: 4249 RVA: 0x0002C28A File Offset: 0x0002A48A
		public override int RecordSize
		{
			get
			{
				return (int)(CRNCountRecord.BASE_RECORD_SIZE + 4);
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x0600109A RID: 4250 RVA: 0x0002C293 File Offset: 0x0002A493
		public override short Sid
		{
			get
			{
				return 89;
			}
		}

		// Token: 0x04000733 RID: 1843
		public const short sid = 89;

		// Token: 0x04000734 RID: 1844
		private static short BASE_RECORD_SIZE = 4;

		// Token: 0x04000735 RID: 1845
		private int field_1_number_crn_records;

		// Token: 0x04000736 RID: 1846
		private int field_2_sheet_table_index;
	}
}

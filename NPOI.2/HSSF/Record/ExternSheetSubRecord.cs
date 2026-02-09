using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000092 RID: 146
	public class ExternSheetSubRecord : Record
	{
		// Token: 0x06000431 RID: 1073 RVA: 0x0000A84B File Offset: 0x00008A4B
		public ExternSheetSubRecord()
		{
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0000A853 File Offset: 0x00008A53
		public ExternSheetSubRecord(RecordInputStream in1)
		{
			this.field_1_index_to_supbook = in1.ReadShort();
			this.field_2_index_to_first_supbook_sheet = in1.ReadShort();
			this.field_3_index_to_last_supbook_sheet = in1.ReadShort();
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0000A87F File Offset: 0x00008A7F
		public void SetIndexToSupBook(short index)
		{
			this.field_1_index_to_supbook = index;
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0000A888 File Offset: 0x00008A88
		public short GetIndexToSupBook()
		{
			return this.field_1_index_to_supbook;
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0000A890 File Offset: 0x00008A90
		public void SetIndexToFirstSupBook(short index)
		{
			this.field_2_index_to_first_supbook_sheet = index;
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0000A899 File Offset: 0x00008A99
		public short GetIndexToFirstSupBook()
		{
			return this.field_2_index_to_first_supbook_sheet;
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0000A8A1 File Offset: 0x00008AA1
		public void SetIndexToLastSupBook(short index)
		{
			this.field_3_index_to_last_supbook_sheet = index;
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0000A8AA File Offset: 0x00008AAA
		public short GetIndexToLastSupBook()
		{
			return this.field_3_index_to_last_supbook_sheet;
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0000A8B4 File Offset: 0x00008AB4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("   supbookindex =").Append(this.GetIndexToSupBook()).Append('\n');
			stringBuilder.Append("   1stsbindex   =").Append(this.GetIndexToFirstSupBook()).Append('\n');
			stringBuilder.Append("   lastsbindex  =").Append(this.GetIndexToLastSupBook()).Append('\n');
			return stringBuilder.ToString();
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0000A927 File Offset: 0x00008B27
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, this.GetIndexToSupBook());
			LittleEndian.PutShort(data, 2 + offset, this.GetIndexToFirstSupBook());
			LittleEndian.PutShort(data, 4 + offset, this.GetIndexToLastSupBook());
			return this.RecordSize;
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x0000A95A File Offset: 0x00008B5A
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x0000A95D File Offset: 0x00008B5D
		public override short Sid
		{
			get
			{
				return 4095;
			}
		}

		// Token: 0x040001EE RID: 494
		public const short sid = 4095;

		// Token: 0x040001EF RID: 495
		private short field_1_index_to_supbook;

		// Token: 0x040001F0 RID: 496
		private short field_2_index_to_first_supbook_sheet;

		// Token: 0x040001F1 RID: 497
		private short field_3_index_to_last_supbook_sheet;
	}
}

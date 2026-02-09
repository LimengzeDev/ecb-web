using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200025D RID: 605
	public class ExternSheetSubRecord : Record
	{
		// Token: 0x0600164B RID: 5707 RVA: 0x000504B2 File Offset: 0x0004E6B2
		public ExternSheetSubRecord()
		{
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x000504BA File Offset: 0x0004E6BA
		public ExternSheetSubRecord(RecordInputStream in1)
		{
			this.field_1_index_to_supbook = in1.ReadShort();
			this.field_2_index_to_first_supbook_sheet = in1.ReadShort();
			this.field_3_index_to_last_supbook_sheet = in1.ReadShort();
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x000504E6 File Offset: 0x0004E6E6
		public void SetIndexToSupBook(short index)
		{
			this.field_1_index_to_supbook = index;
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x000504EF File Offset: 0x0004E6EF
		public short GetIndexToSupBook()
		{
			return this.field_1_index_to_supbook;
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x000504F7 File Offset: 0x0004E6F7
		public void SetIndexToFirstSupBook(short index)
		{
			this.field_2_index_to_first_supbook_sheet = index;
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x00050500 File Offset: 0x0004E700
		public short GetIndexToFirstSupBook()
		{
			return this.field_2_index_to_first_supbook_sheet;
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x00050508 File Offset: 0x0004E708
		public void SetIndexToLastSupBook(short index)
		{
			this.field_3_index_to_last_supbook_sheet = index;
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x00050511 File Offset: 0x0004E711
		public short GetIndexToLastSupBook()
		{
			return this.field_3_index_to_last_supbook_sheet;
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x0005051C File Offset: 0x0004E71C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("   supbookindex =").Append(this.GetIndexToSupBook()).Append('\n');
			stringBuilder.Append("   1stsbindex   =").Append(this.GetIndexToFirstSupBook()).Append('\n');
			stringBuilder.Append("   lastsbindex  =").Append(this.GetIndexToLastSupBook()).Append('\n');
			return stringBuilder.ToString();
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x0005058F File Offset: 0x0004E78F
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, this.GetIndexToSupBook());
			LittleEndian.PutShort(data, 2 + offset, this.GetIndexToFirstSupBook());
			LittleEndian.PutShort(data, 4 + offset, this.GetIndexToLastSupBook());
			return this.RecordSize;
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06001655 RID: 5717 RVA: 0x000505C2 File Offset: 0x0004E7C2
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06001656 RID: 5718 RVA: 0x000505C5 File Offset: 0x0004E7C5
		public override short Sid
		{
			get
			{
				return 4095;
			}
		}

		// Token: 0x04000D3F RID: 3391
		public const short sid = 4095;

		// Token: 0x04000D40 RID: 3392
		private short field_1_index_to_supbook;

		// Token: 0x04000D41 RID: 3393
		private short field_2_index_to_first_supbook_sheet;

		// Token: 0x04000D42 RID: 3394
		private short field_3_index_to_last_supbook_sheet;
	}
}

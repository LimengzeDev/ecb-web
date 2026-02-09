using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000077 RID: 119
	public class OldSheetRecord
	{
		// Token: 0x060002C1 RID: 705 RVA: 0x0000B330 File Offset: 0x00009530
		public OldSheetRecord(RecordInputStream in1)
		{
			this.field_1_position_of_BOF = in1.ReadInt();
			this.field_2_visibility = in1.ReadUByte();
			this.field_3_type = in1.ReadUByte();
			int num = in1.ReadUByte();
			this.field_5_sheetname = new byte[num];
			in1.Read(this.field_5_sheetname, 0, num);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000B389 File Offset: 0x00009589
		public void SetCodePage(CodepageRecord codepage)
		{
			this.codepage = codepage;
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x0000B392 File Offset: 0x00009592
		public short Sid
		{
			get
			{
				return 133;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000B399 File Offset: 0x00009599
		public int PositionOfBof
		{
			get
			{
				return this.field_1_position_of_BOF;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x0000B3A1 File Offset: 0x000095A1
		public string Sheetname
		{
			get
			{
				return OldStringRecord.GetString(this.field_5_sheetname, this.codepage);
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000B3B4 File Offset: 0x000095B4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[BOUNDSHEET]\n");
			stringBuilder.Append("    .bof        = ").Append(HexDump.IntToHex(this.PositionOfBof)).Append("\n");
			stringBuilder.Append("    .visibility = ").Append(HexDump.ShortToHex(this.field_2_visibility)).Append("\n");
			stringBuilder.Append("    .type       = ").Append(HexDump.ByteToHex(this.field_3_type)).Append("\n");
			stringBuilder.Append("    .sheetname  = ").Append(this.Sheetname).Append("\n");
			stringBuilder.Append("[/BOUNDSHEET]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x040001DE RID: 478
		public const short sid = 133;

		// Token: 0x040001DF RID: 479
		private int field_1_position_of_BOF;

		// Token: 0x040001E0 RID: 480
		private int field_2_visibility;

		// Token: 0x040001E1 RID: 481
		private int field_3_type;

		// Token: 0x040001E2 RID: 482
		private byte[] field_5_sheetname;

		// Token: 0x040001E3 RID: 483
		private CodepageRecord codepage;
	}
}

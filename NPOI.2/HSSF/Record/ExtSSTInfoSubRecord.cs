using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000D1 RID: 209
	public class ExtSSTInfoSubRecord : Record
	{
		// Token: 0x060006CA RID: 1738 RVA: 0x0000FB0A File Offset: 0x0000DD0A
		public ExtSSTInfoSubRecord()
		{
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x0000FB12 File Offset: 0x0000DD12
		public ExtSSTInfoSubRecord(RecordInputStream in1)
		{
			this.field_1_stream_pos = in1.ReadInt();
			this.field_2_bucket_sst_offset = in1.ReadShort();
			this.field_3_zero = in1.ReadShort();
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x0000FB47 File Offset: 0x0000DD47
		// (set) Token: 0x060006CC RID: 1740 RVA: 0x0000FB3E File Offset: 0x0000DD3E
		public int StreamPos
		{
			get
			{
				return this.field_1_stream_pos;
			}
			set
			{
				this.field_1_stream_pos = value;
			}
		}

		// Token: 0x1700024B RID: 587
		// (set) Token: 0x060006CE RID: 1742 RVA: 0x0000FB4F File Offset: 0x0000DD4F
		public short BucketRecordOffset
		{
			set
			{
				this.field_2_bucket_sst_offset = value;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x0000FB58 File Offset: 0x0000DD58
		public short BucketSSTOffset
		{
			get
			{
				return this.field_2_bucket_sst_offset;
			}
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0000FB60 File Offset: 0x0000DD60
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[EXTSST]\n");
			stringBuilder.Append("    .streampos      = ").Append(StringUtil.ToHexString(this.StreamPos)).Append("\n");
			stringBuilder.Append("    .bucketsstoffset= ").Append(StringUtil.ToHexString(this.BucketSSTOffset)).Append("\n");
			stringBuilder.Append("    .zero           = ").Append(StringUtil.ToHexString(this.field_3_zero)).Append("\n");
			stringBuilder.Append("[/EXTSST]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0000FC03 File Offset: 0x0000DE03
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutInt(data, offset, this.StreamPos);
			LittleEndian.PutShort(data, 4 + offset, this.BucketSSTOffset);
			LittleEndian.PutShort(data, 6 + offset, 0);
			return this.RecordSize;
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x0000FC31 File Offset: 0x0000DE31
		public override int RecordSize
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x0000FC34 File Offset: 0x0000DE34
		public override short Sid
		{
			get
			{
				return 4095;
			}
		}

		// Token: 0x04000304 RID: 772
		public const short sid = 4095;

		// Token: 0x04000305 RID: 773
		public static int INFO_SIZE = 8;

		// Token: 0x04000306 RID: 774
		private int field_1_stream_pos;

		// Token: 0x04000307 RID: 775
		private short field_2_bucket_sst_offset;

		// Token: 0x04000308 RID: 776
		private short field_3_zero;
	}
}

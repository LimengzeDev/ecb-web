using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200025E RID: 606
	public class InfoSubRecord
	{
		// Token: 0x06001657 RID: 5719 RVA: 0x000505CC File Offset: 0x0004E7CC
		public InfoSubRecord(int streamPos, int bucketSstOffset)
		{
			this.field_1_stream_pos = streamPos;
			this.field_2_bucket_sst_offset = bucketSstOffset;
		}

		// Token: 0x06001658 RID: 5720 RVA: 0x000505E2 File Offset: 0x0004E7E2
		public InfoSubRecord(RecordInputStream in1)
		{
			this.field_1_stream_pos = in1.ReadInt();
			this.field_2_bucket_sst_offset = (int)in1.ReadShort();
			this.field_3_zero = in1.ReadShort();
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x0600165A RID: 5722 RVA: 0x00050617 File Offset: 0x0004E817
		// (set) Token: 0x06001659 RID: 5721 RVA: 0x0005060E File Offset: 0x0004E80E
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

		// Token: 0x1700063A RID: 1594
		// (set) Token: 0x0600165B RID: 5723 RVA: 0x0005061F File Offset: 0x0004E81F
		public short BucketRecordOffset
		{
			set
			{
				this.field_2_bucket_sst_offset = (int)value;
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x0600165C RID: 5724 RVA: 0x00050628 File Offset: 0x0004E828
		public int BucketSSTOffset
		{
			get
			{
				return this.field_2_bucket_sst_offset;
			}
		}

		// Token: 0x0600165D RID: 5725 RVA: 0x00050630 File Offset: 0x0004E830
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

		// Token: 0x0600165E RID: 5726 RVA: 0x000506D3 File Offset: 0x0004E8D3
		public void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteInt(this.field_1_stream_pos);
			out1.WriteShort(this.field_2_bucket_sst_offset);
			out1.WriteShort((int)this.field_3_zero);
		}

		// Token: 0x04000D43 RID: 3395
		public const int ENCODED_SIZE = 8;

		// Token: 0x04000D44 RID: 3396
		public const short sid = 4095;

		// Token: 0x04000D45 RID: 3397
		private int field_1_stream_pos;

		// Token: 0x04000D46 RID: 3398
		private int field_2_bucket_sst_offset;

		// Token: 0x04000D47 RID: 3399
		private short field_3_zero;
	}
}

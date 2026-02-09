using System;
using System.Collections;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020003F8 RID: 1016
	public class ExtSSTRecord : Record
	{
		// Token: 0x0600247B RID: 9339 RVA: 0x0006D734 File Offset: 0x0006B934
		public ExtSSTRecord()
		{
			this.field_2_sst_info = new ArrayList();
		}

		// Token: 0x0600247C RID: 9340 RVA: 0x0006D750 File Offset: 0x0006B950
		public ExtSSTRecord(RecordInputStream in1)
		{
			this.field_2_sst_info = new ArrayList();
			this.field_1_strings_per_bucket = in1.ReadShort();
			while (in1.Remaining > 0)
			{
				ExtSSTInfoSubRecord value = new ExtSSTInfoSubRecord(in1);
				this.field_2_sst_info.Add(value);
			}
		}

		// Token: 0x0600247D RID: 9341 RVA: 0x0006D7A0 File Offset: 0x0006B9A0
		public IEnumerator GetEnumerator()
		{
			return this.field_2_sst_info.GetEnumerator();
		}

		// Token: 0x0600247E RID: 9342 RVA: 0x0006D7AD File Offset: 0x0006B9AD
		public void AddInfoRecord(ExtSSTInfoSubRecord rec)
		{
			this.field_2_sst_info.Add(rec);
		}

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x0600247F RID: 9343 RVA: 0x0006D7BC File Offset: 0x0006B9BC
		// (set) Token: 0x06002480 RID: 9344 RVA: 0x0006D7C4 File Offset: 0x0006B9C4
		public short NumStringsPerBucket
		{
			get
			{
				return this.field_1_strings_per_bucket;
			}
			set
			{
				this.field_1_strings_per_bucket = value;
			}
		}

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x06002481 RID: 9345 RVA: 0x0006D7CD File Offset: 0x0006B9CD
		public int NumInfoRecords
		{
			get
			{
				return this.field_2_sst_info.Count;
			}
		}

		// Token: 0x06002482 RID: 9346 RVA: 0x0006D7DA File Offset: 0x0006B9DA
		public ExtSSTInfoSubRecord GetInfoRecordAt(int elem)
		{
			return (ExtSSTInfoSubRecord)this.field_2_sst_info[elem];
		}

		// Token: 0x06002483 RID: 9347 RVA: 0x0006D7F0 File Offset: 0x0006B9F0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[EXTSST]\n");
			stringBuilder.Append("    .dsst           = ").Append(StringUtil.ToHexString(this.NumStringsPerBucket)).Append("\n");
			stringBuilder.Append("    .numInfoRecords = ").Append(this.NumInfoRecords).Append("\n");
			for (int i = 0; i < this.NumInfoRecords; i++)
			{
				stringBuilder.Append("    .inforecord     = ").Append(i).Append("\n");
				stringBuilder.Append("    .streampos      = ").Append(StringUtil.ToHexString(this.GetInfoRecordAt(i).StreamPos)).Append("\n");
				stringBuilder.Append("    .sstoffset      = ").Append(StringUtil.ToHexString(this.GetInfoRecordAt(i).BucketSSTOffset)).Append("\n");
			}
			stringBuilder.Append("[/EXTSST]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06002484 RID: 9348 RVA: 0x0006D8F0 File Offset: 0x0006BAF0
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 255);
			LittleEndian.PutShort(data, 2 + offset, (short)(this.RecordSize - 4));
			LittleEndian.PutShort(data, 4 + offset, this.field_1_strings_per_bucket);
			int num = 6;
			for (int i = 0; i < this.NumInfoRecords; i++)
			{
				ExtSSTInfoSubRecord infoRecordAt = this.GetInfoRecordAt(i);
				num += infoRecordAt.Serialize(num + offset, data);
			}
			return num;
		}

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x06002485 RID: 9349 RVA: 0x0006D953 File Offset: 0x0006BB53
		public override int RecordSize
		{
			get
			{
				return 6 + 8 * this.NumInfoRecords;
			}
		}

		// Token: 0x06002486 RID: 9350 RVA: 0x0006D960 File Offset: 0x0006BB60
		public static int GetNumberOfInfoRecsForStrings(int numStrings)
		{
			int num = numStrings / 8;
			if (numStrings % 8 != 0)
			{
				num++;
			}
			if (num > 128)
			{
				num = 128;
			}
			return num;
		}

		// Token: 0x06002487 RID: 9351 RVA: 0x0006D989 File Offset: 0x0006BB89
		public static int GetRecordSizeForStrings(int numStrings)
		{
			return 6 + ExtSSTRecord.GetNumberOfInfoRecsForStrings(numStrings) * 8;
		}

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x06002488 RID: 9352 RVA: 0x0006D995 File Offset: 0x0006BB95
		public override short Sid
		{
			get
			{
				return 255;
			}
		}

		// Token: 0x06002489 RID: 9353 RVA: 0x0006D99C File Offset: 0x0006BB9C
		public void SetBucketOffsets(int[] bucketAbsoluteOffsets, int[] bucketRelativeOffsets)
		{
			this.field_2_sst_info = new ArrayList(bucketAbsoluteOffsets.Length);
			for (int i = 0; i < bucketAbsoluteOffsets.Length; i++)
			{
				ExtSSTInfoSubRecord extSSTInfoSubRecord = new ExtSSTInfoSubRecord();
				extSSTInfoSubRecord.BucketRecordOffset = (short)bucketRelativeOffsets[i];
				extSSTInfoSubRecord.StreamPos = bucketAbsoluteOffsets[i];
				this.field_2_sst_info.Add(extSSTInfoSubRecord);
			}
		}

		// Token: 0x0400114F RID: 4431
		public const short DEFAULT_BUCKET_SIZE = 8;

		// Token: 0x04001150 RID: 4432
		public const int MAX_BUCKETS = 128;

		// Token: 0x04001151 RID: 4433
		public const short sid = 255;

		// Token: 0x04001152 RID: 4434
		private short field_1_strings_per_bucket = 8;

		// Token: 0x04001153 RID: 4435
		private ArrayList field_2_sst_info;
	}
}

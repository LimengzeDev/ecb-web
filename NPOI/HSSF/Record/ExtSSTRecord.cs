using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using NPOI.HSSF.Record.Cont;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200025F RID: 607
	public class ExtSSTRecord : ContinuableRecord
	{
		// Token: 0x0600165F RID: 5727 RVA: 0x000506F9 File Offset: 0x0004E8F9
		public ExtSSTRecord()
		{
			this._sstInfos = new InfoSubRecord[0];
		}

		// Token: 0x06001660 RID: 5728 RVA: 0x00050714 File Offset: 0x0004E914
		public ExtSSTRecord(RecordInputStream in1)
		{
			this.field_1_strings_per_bucket = in1.ReadShort();
			int capacity = in1.Remaining / 8;
			List<InfoSubRecord> list = new List<InfoSubRecord>(capacity);
			while (in1.Available() > 0)
			{
				InfoSubRecord item = new InfoSubRecord(in1);
				list.Add(item);
				if (in1.Available() == 0 && in1.HasNextRecord && in1.GetNextSid() == 60)
				{
					in1.NextRecord();
				}
			}
			this._sstInfos = list.ToArray();
		}

		// Token: 0x06001661 RID: 5729 RVA: 0x0005078F File Offset: 0x0004E98F
		public IEnumerator GetEnumerator()
		{
			return this._sstInfos.GetEnumerator();
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001662 RID: 5730 RVA: 0x0005079C File Offset: 0x0004E99C
		// (set) Token: 0x06001663 RID: 5731 RVA: 0x000507A4 File Offset: 0x0004E9A4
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

		// Token: 0x06001664 RID: 5732 RVA: 0x000507B0 File Offset: 0x0004E9B0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[EXTSST]\n");
			stringBuilder.Append("    .dsst           = ").Append(StringUtil.ToHexString(this.NumStringsPerBucket)).Append("\n");
			stringBuilder.Append("    .numInfoRecords = ").Append(this._sstInfos.Length).Append("\n");
			for (int i = 0; i < this._sstInfos.Length; i++)
			{
				stringBuilder.Append("    .inforecord     = ").Append(i).Append("\n");
				stringBuilder.Append("    .streampos      = ").Append(StringUtil.ToHexString(this._sstInfos[i].StreamPos)).Append("\n");
				stringBuilder.Append("    .sstoffset      = ").Append(StringUtil.ToHexString(this._sstInfos[i].BucketSSTOffset)).Append("\n");
			}
			stringBuilder.Append("[/EXTSST]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x000508B8 File Offset: 0x0004EAB8
		protected override void Serialize(ContinuableRecordOutput out1)
		{
			out1.WriteShort((int)this.field_1_strings_per_bucket);
			for (int i = 0; i < this._sstInfos.Length; i++)
			{
				this._sstInfos[i].Serialize(out1);
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06001666 RID: 5734 RVA: 0x000508F2 File Offset: 0x0004EAF2
		internal int DataSize
		{
			get
			{
				return 2 + 8 * this._sstInfos.Length;
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06001667 RID: 5735 RVA: 0x00050900 File Offset: 0x0004EB00
		internal InfoSubRecord[] InfoSubRecords
		{
			get
			{
				return this._sstInfos;
			}
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x00050908 File Offset: 0x0004EB08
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

		// Token: 0x06001669 RID: 5737 RVA: 0x00050931 File Offset: 0x0004EB31
		public static int GetRecordSizeForStrings(int numStrings)
		{
			return 6 + ExtSSTRecord.GetNumberOfInfoRecsForStrings(numStrings) * 8;
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x0600166A RID: 5738 RVA: 0x0005093D File Offset: 0x0004EB3D
		public override short Sid
		{
			get
			{
				return 255;
			}
		}

		// Token: 0x0600166B RID: 5739 RVA: 0x00050944 File Offset: 0x0004EB44
		public void SetBucketOffsets(int[] bucketAbsoluteOffsets, int[] bucketRelativeOffsets)
		{
			this._sstInfos = new InfoSubRecord[bucketAbsoluteOffsets.Length];
			for (int i = 0; i < bucketAbsoluteOffsets.Length; i++)
			{
				this._sstInfos[i] = new InfoSubRecord(bucketAbsoluteOffsets[i], bucketRelativeOffsets[i]);
			}
		}

		// Token: 0x04000D48 RID: 3400
		public const short DEFAULT_BUCKET_SIZE = 8;

		// Token: 0x04000D49 RID: 3401
		public const int MAX_BUCKETS = 128;

		// Token: 0x04000D4A RID: 3402
		public const short sid = 255;

		// Token: 0x04000D4B RID: 3403
		private short field_1_strings_per_bucket = 8;

		// Token: 0x04000D4C RID: 3404
		private InfoSubRecord[] _sstInfos;
	}
}

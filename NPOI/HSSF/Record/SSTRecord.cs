using System;
using System.Collections;
using System.Text;
using NPOI.HSSF.Record.Cont;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002B1 RID: 689
	public class SSTRecord : ContinuableRecord
	{
		// Token: 0x06001A01 RID: 6657 RVA: 0x0005B920 File Offset: 0x00059B20
		public SSTRecord()
		{
			this.field_1_num_strings = 0;
			this.field_2_num_unique_strings = 0;
			this.field_3_strings = new IntMapper<UnicodeString>();
			this.deserializer = new SSTDeserializer(this.field_3_strings);
		}

		// Token: 0x06001A02 RID: 6658 RVA: 0x0005B954 File Offset: 0x00059B54
		public SSTRecord(RecordInputStream in1)
		{
			this.field_1_num_strings = in1.ReadInt();
			this.field_2_num_unique_strings = in1.ReadInt();
			this.field_3_strings = new IntMapper<UnicodeString>();
			this.deserializer = new SSTDeserializer(this.field_3_strings);
			this.deserializer.ManufactureStrings(this.field_2_num_unique_strings, in1);
		}

		// Token: 0x06001A03 RID: 6659 RVA: 0x0005B9B0 File Offset: 0x00059BB0
		public int AddString(UnicodeString str)
		{
			this.field_1_num_strings++;
			UnicodeString unicodeString = (str == null) ? SSTRecord.EMPTY_STRING : str;
			int index = this.field_3_strings.GetIndex(unicodeString);
			int result;
			if (index != -1)
			{
				result = index;
			}
			else
			{
				result = this.field_3_strings.Size;
				this.field_2_num_unique_strings++;
				SSTDeserializer.AddToStringTable(this.field_3_strings, unicodeString);
			}
			return result;
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06001A04 RID: 6660 RVA: 0x0005BA13 File Offset: 0x00059C13
		// (set) Token: 0x06001A05 RID: 6661 RVA: 0x0005BA1B File Offset: 0x00059C1B
		public int NumStrings
		{
			get
			{
				return this.field_1_num_strings;
			}
			set
			{
				this.field_1_num_strings = value;
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06001A06 RID: 6662 RVA: 0x0005BA24 File Offset: 0x00059C24
		// (set) Token: 0x06001A07 RID: 6663 RVA: 0x0005BA2C File Offset: 0x00059C2C
		public int NumUniqueStrings
		{
			get
			{
				return this.field_2_num_unique_strings;
			}
			set
			{
				this.field_2_num_unique_strings = value;
			}
		}

		// Token: 0x06001A08 RID: 6664 RVA: 0x0005BA35 File Offset: 0x00059C35
		public UnicodeString GetString(int id)
		{
			return this.field_3_strings[id];
		}

		// Token: 0x06001A09 RID: 6665 RVA: 0x0005BA44 File Offset: 0x00059C44
		public bool IsString16bit(int id)
		{
			UnicodeString unicodeString = this.field_3_strings[id];
			return (unicodeString.OptionFlags & 1) == 1;
		}

		// Token: 0x06001A0A RID: 6666 RVA: 0x0005BA6C File Offset: 0x00059C6C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SST]\n");
			stringBuilder.Append("    .numstrings     = ").Append(StringUtil.ToHexString(this.NumStrings)).Append("\n");
			stringBuilder.Append("    .uniquestrings  = ").Append(StringUtil.ToHexString(this.NumUniqueStrings)).Append("\n");
			for (int i = 0; i < this.field_3_strings.Size; i++)
			{
				UnicodeString unicodeString = this.field_3_strings[i];
				stringBuilder.Append("    .string_" + i + "      = ").Append(unicodeString.GetDebugInfo()).Append("\n");
			}
			stringBuilder.Append("[/SST]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06001A0B RID: 6667 RVA: 0x0005BB3D File Offset: 0x00059D3D
		public override short Sid
		{
			get
			{
				return 252;
			}
		}

		// Token: 0x06001A0C RID: 6668 RVA: 0x0005BB44 File Offset: 0x00059D44
		public override int GetHashCode()
		{
			return this.field_2_num_unique_strings;
		}

		// Token: 0x06001A0D RID: 6669 RVA: 0x0005BB4C File Offset: 0x00059D4C
		public override bool Equals(object o)
		{
			if (o == null || o.GetType() != base.GetType())
			{
				return false;
			}
			SSTRecord sstrecord = (SSTRecord)o;
			return this.field_1_num_strings == sstrecord.field_1_num_strings && this.field_2_num_unique_strings == sstrecord.field_2_num_unique_strings && this.field_3_strings.Equals(sstrecord.field_3_strings);
		}

		// Token: 0x06001A0E RID: 6670 RVA: 0x0005BBA7 File Offset: 0x00059DA7
		public IEnumerator GetStrings()
		{
			return this.field_3_strings.GetEnumerator();
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06001A0F RID: 6671 RVA: 0x0005BBB4 File Offset: 0x00059DB4
		public int CountStrings
		{
			get
			{
				return this.field_3_strings.Size;
			}
		}

		// Token: 0x06001A10 RID: 6672 RVA: 0x0005BBC4 File Offset: 0x00059DC4
		protected override void Serialize(ContinuableRecordOutput out1)
		{
			SSTSerializer sstserializer = new SSTSerializer(this.field_3_strings, this.NumStrings, this.NumUniqueStrings);
			sstserializer.Serialize(out1);
			this.bucketAbsoluteOffsets = sstserializer.BucketAbsoluteOffsets;
			this.bucketRelativeOffsets = sstserializer.BucketRelativeOffsets;
		}

		// Token: 0x06001A11 RID: 6673 RVA: 0x0005BC08 File Offset: 0x00059E08
		private SSTDeserializer GetDeserializer()
		{
			return this.deserializer;
		}

		// Token: 0x06001A12 RID: 6674 RVA: 0x0005BC10 File Offset: 0x00059E10
		public ExtSSTRecord CreateExtSSTRecord(int sstOffset)
		{
			if (this.bucketAbsoluteOffsets == null || this.bucketAbsoluteOffsets == null)
			{
				throw new InvalidOperationException("SST record has not yet been Serialized.");
			}
			ExtSSTRecord extSSTRecord = new ExtSSTRecord();
			extSSTRecord.NumStringsPerBucket = 8;
			int[] array = (int[])this.bucketAbsoluteOffsets.Clone();
			int[] array2 = (int[])this.bucketRelativeOffsets.Clone();
			for (int i = 0; i < array.Length; i++)
			{
				array[i] += sstOffset;
			}
			extSSTRecord.SetBucketOffsets(array, array2);
			return extSSTRecord;
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x0005BC92 File Offset: 0x00059E92
		public int CalcExtSSTRecordSize()
		{
			return ExtSSTRecord.GetRecordSizeForStrings(this.field_3_strings.Size);
		}

		// Token: 0x04000EFD RID: 3837
		public const short sid = 252;

		// Token: 0x04000EFE RID: 3838
		public const int MAX_RECORD_SIZE = 8228;

		// Token: 0x04000EFF RID: 3839
		public const int STD_RECORD_OVERHEAD = 4;

		// Token: 0x04000F00 RID: 3840
		public const int SST_RECORD_OVERHEAD = 12;

		// Token: 0x04000F01 RID: 3841
		public const int MAX_DATA_SPACE = 8216;

		// Token: 0x04000F02 RID: 3842
		private static readonly UnicodeString EMPTY_STRING = new UnicodeString("");

		// Token: 0x04000F03 RID: 3843
		private int field_1_num_strings;

		// Token: 0x04000F04 RID: 3844
		private int field_2_num_unique_strings;

		// Token: 0x04000F05 RID: 3845
		private IntMapper<UnicodeString> field_3_strings;

		// Token: 0x04000F06 RID: 3846
		private SSTDeserializer deserializer;

		// Token: 0x04000F07 RID: 3847
		private int[] bucketAbsoluteOffsets;

		// Token: 0x04000F08 RID: 3848
		private int[] bucketRelativeOffsets;
	}
}

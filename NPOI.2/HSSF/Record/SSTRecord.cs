using System;
using System.Collections;
using System.Text;
using NPOI.HSSF.Record.Cont;
using NPOI.Util;
using NPOI.Util.Collections;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000326 RID: 806
	public class SSTRecord : ContinuableRecord
	{
		// Token: 0x06001DCC RID: 7628 RVA: 0x0005593E File Offset: 0x00053B3E
		public SSTRecord()
		{
			this.field_1_num_strings = 0;
			this.field_2_num_unique_strings = 0;
			this.field_3_strings = new IntMapper();
			this.deserializer = new SSTDeserializer(this.field_3_strings);
		}

		// Token: 0x06001DCD RID: 7629 RVA: 0x00055970 File Offset: 0x00053B70
		public SSTRecord(RecordInputStream in1)
		{
			this.field_1_num_strings = in1.ReadInt();
			this.field_2_num_unique_strings = in1.ReadInt();
			this.field_3_strings = new IntMapper();
			this.deserializer = new SSTDeserializer(this.field_3_strings);
			this.deserializer.ManufactureStrings(this.field_2_num_unique_strings, in1);
		}

		// Token: 0x06001DCE RID: 7630 RVA: 0x000559CC File Offset: 0x00053BCC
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

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06001DCF RID: 7631 RVA: 0x00055A2F File Offset: 0x00053C2F
		// (set) Token: 0x06001DD0 RID: 7632 RVA: 0x00055A37 File Offset: 0x00053C37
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

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x06001DD1 RID: 7633 RVA: 0x00055A40 File Offset: 0x00053C40
		// (set) Token: 0x06001DD2 RID: 7634 RVA: 0x00055A48 File Offset: 0x00053C48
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

		// Token: 0x06001DD3 RID: 7635 RVA: 0x00055A51 File Offset: 0x00053C51
		public UnicodeString GetString(int id)
		{
			return (UnicodeString)this.field_3_strings[id];
		}

		// Token: 0x06001DD4 RID: 7636 RVA: 0x00055A64 File Offset: 0x00053C64
		public bool IsString16bit(int id)
		{
			UnicodeString unicodeString = (UnicodeString)this.field_3_strings[id];
			return (unicodeString.OptionFlags & 1) == 1;
		}

		// Token: 0x06001DD5 RID: 7637 RVA: 0x00055A90 File Offset: 0x00053C90
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SST]\n");
			stringBuilder.Append("    .numstrings     = ").Append(StringUtil.ToHexString(this.NumStrings)).Append("\n");
			stringBuilder.Append("    .uniquestrings  = ").Append(StringUtil.ToHexString(this.NumUniqueStrings)).Append("\n");
			for (int i = 0; i < this.field_3_strings.Size; i++)
			{
				UnicodeString unicodeString = (UnicodeString)this.field_3_strings[i];
				stringBuilder.Append("    .string_" + i + "      = ").Append(unicodeString.GetDebugInfo()).Append("\n");
			}
			stringBuilder.Append("[/SST]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06001DD6 RID: 7638 RVA: 0x00055B66 File Offset: 0x00053D66
		public override short Sid
		{
			get
			{
				return 252;
			}
		}

		// Token: 0x06001DD7 RID: 7639 RVA: 0x00055B6D File Offset: 0x00053D6D
		public override int GetHashCode()
		{
			return this.field_2_num_unique_strings;
		}

		// Token: 0x06001DD8 RID: 7640 RVA: 0x00055B78 File Offset: 0x00053D78
		public override bool Equals(object o)
		{
			if (o == null || o.GetType() != base.GetType())
			{
				return false;
			}
			SSTRecord sstrecord = (SSTRecord)o;
			return this.field_1_num_strings == sstrecord.field_1_num_strings && this.field_2_num_unique_strings == sstrecord.field_2_num_unique_strings && this.field_3_strings.Equals(sstrecord.field_3_strings);
		}

		// Token: 0x06001DD9 RID: 7641 RVA: 0x00055BCE File Offset: 0x00053DCE
		public IEnumerator GetStrings()
		{
			return this.field_3_strings.GetEnumerator();
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06001DDA RID: 7642 RVA: 0x00055BDB File Offset: 0x00053DDB
		public int CountStrings
		{
			get
			{
				return this.field_3_strings.Size;
			}
		}

		// Token: 0x06001DDB RID: 7643 RVA: 0x00055BE8 File Offset: 0x00053DE8
		protected override void Serialize(ContinuableRecordOutput out1)
		{
			SSTSerializer sstserializer = new SSTSerializer(this.field_3_strings, this.NumStrings, this.NumUniqueStrings);
			sstserializer.Serialize(out1);
			this.bucketAbsoluteOffsets = sstserializer.BucketAbsoluteOffsets;
			this.bucketRelativeOffsets = sstserializer.BucketRelativeOffsets;
		}

		// Token: 0x06001DDC RID: 7644 RVA: 0x00055C2C File Offset: 0x00053E2C
		private SSTDeserializer GetDeserializer()
		{
			return this.deserializer;
		}

		// Token: 0x06001DDD RID: 7645 RVA: 0x00055C34 File Offset: 0x00053E34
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

		// Token: 0x06001DDE RID: 7646 RVA: 0x00055CB6 File Offset: 0x00053EB6
		public int CalcExtSSTRecordSize()
		{
			return ExtSSTRecord.GetRecordSizeForStrings(this.field_3_strings.Size);
		}

		// Token: 0x04000E4E RID: 3662
		public const int MAX_RECORD_SIZE = 8228;

		// Token: 0x04000E4F RID: 3663
		public const int STD_RECORD_OVERHEAD = 4;

		// Token: 0x04000E50 RID: 3664
		public const int SST_RECORD_OVERHEAD = 12;

		// Token: 0x04000E51 RID: 3665
		public const int MAX_DATA_SPACE = 8216;

		// Token: 0x04000E52 RID: 3666
		public const int STRING_MINIMAL_OVERHEAD = 3;

		// Token: 0x04000E53 RID: 3667
		public const short sid = 252;

		// Token: 0x04000E54 RID: 3668
		private static UnicodeString EMPTY_STRING = new UnicodeString("");

		// Token: 0x04000E55 RID: 3669
		private int field_1_num_strings;

		// Token: 0x04000E56 RID: 3670
		private int field_2_num_unique_strings;

		// Token: 0x04000E57 RID: 3671
		private IntMapper field_3_strings;

		// Token: 0x04000E58 RID: 3672
		private SSTDeserializer deserializer;

		// Token: 0x04000E59 RID: 3673
		private int[] bucketAbsoluteOffsets;

		// Token: 0x04000E5A RID: 3674
		private int[] bucketRelativeOffsets;
	}
}

using System;
using NPOI.HSSF.Record.Cont;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002B2 RID: 690
	public class SSTSerializer
	{
		// Token: 0x06001A15 RID: 6677 RVA: 0x0005BCB8 File Offset: 0x00059EB8
		public SSTSerializer(IntMapper<UnicodeString> strings, int numStrings, int numUniqueStrings)
		{
			this.strings = strings;
			this._numStrings = numStrings;
			this._numUniqueStrings = numUniqueStrings;
			int numberOfInfoRecsForStrings = ExtSSTRecord.GetNumberOfInfoRecsForStrings(strings.Size);
			this.bucketAbsoluteOffsets = new int[numberOfInfoRecsForStrings];
			this.bucketRelativeOffsets = new int[numberOfInfoRecsForStrings];
		}

		// Token: 0x06001A16 RID: 6678 RVA: 0x0005BD04 File Offset: 0x00059F04
		public void Serialize(ContinuableRecordOutput out1)
		{
			out1.WriteInt(this._numStrings);
			out1.WriteInt(this._numUniqueStrings);
			for (int i = 0; i < this.strings.Size; i++)
			{
				if (i % 8 == 0)
				{
					int totalSize = out1.TotalSize;
					int num = i / 8;
					if (num < 128)
					{
						this.bucketAbsoluteOffsets[num] = totalSize;
						this.bucketRelativeOffsets[num] = totalSize;
					}
				}
				UnicodeString unicodeString = this.GetUnicodeString(i);
				unicodeString.Serialize(out1);
			}
		}

		// Token: 0x06001A17 RID: 6679 RVA: 0x0005BD78 File Offset: 0x00059F78
		private UnicodeString GetUnicodeString(int index)
		{
			return SSTSerializer.GetUnicodeString(this.strings, index);
		}

		// Token: 0x06001A18 RID: 6680 RVA: 0x0005BD86 File Offset: 0x00059F86
		private static UnicodeString GetUnicodeString(IntMapper<UnicodeString> strings, int index)
		{
			return strings[index];
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06001A19 RID: 6681 RVA: 0x0005BD8F File Offset: 0x00059F8F
		public int[] BucketAbsoluteOffsets
		{
			get
			{
				return this.bucketAbsoluteOffsets;
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06001A1A RID: 6682 RVA: 0x0005BD97 File Offset: 0x00059F97
		public int[] BucketRelativeOffsets
		{
			get
			{
				return this.bucketRelativeOffsets;
			}
		}

		// Token: 0x04000F09 RID: 3849
		private int _numStrings;

		// Token: 0x04000F0A RID: 3850
		private int _numUniqueStrings;

		// Token: 0x04000F0B RID: 3851
		private IntMapper<UnicodeString> strings;

		// Token: 0x04000F0C RID: 3852
		private int[] bucketAbsoluteOffsets;

		// Token: 0x04000F0D RID: 3853
		private int[] bucketRelativeOffsets;
	}
}

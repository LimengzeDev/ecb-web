using System;
using NPOI.HSSF.Record.Cont;
using NPOI.Util.Collections;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000296 RID: 662
	public class SSTSerializer
	{
		// Token: 0x060017D3 RID: 6099 RVA: 0x00042FAC File Offset: 0x000411AC
		public SSTSerializer(IntMapper strings, int numStrings, int numUniqueStrings)
		{
			this.strings = strings;
			this._numStrings = numStrings;
			this._numUniqueStrings = numUniqueStrings;
			int numberOfInfoRecsForStrings = ExtSSTRecord.GetNumberOfInfoRecsForStrings(strings.Size);
			this.bucketAbsoluteOffsets = new int[numberOfInfoRecsForStrings];
			this.bucketRelativeOffsets = new int[numberOfInfoRecsForStrings];
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x00042FF8 File Offset: 0x000411F8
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

		// Token: 0x060017D5 RID: 6101 RVA: 0x0004306C File Offset: 0x0004126C
		private UnicodeString GetUnicodeString(int index)
		{
			return SSTSerializer.GetUnicodeString(this.strings, index);
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x0004307A File Offset: 0x0004127A
		private static UnicodeString GetUnicodeString(IntMapper strings, int index)
		{
			return (UnicodeString)strings[index];
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x060017D7 RID: 6103 RVA: 0x00043088 File Offset: 0x00041288
		public int[] BucketAbsoluteOffsets
		{
			get
			{
				return this.bucketAbsoluteOffsets;
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x060017D8 RID: 6104 RVA: 0x00043090 File Offset: 0x00041290
		public int[] BucketRelativeOffsets
		{
			get
			{
				return this.bucketRelativeOffsets;
			}
		}

		// Token: 0x04000B5E RID: 2910
		private int _numStrings;

		// Token: 0x04000B5F RID: 2911
		private int _numUniqueStrings;

		// Token: 0x04000B60 RID: 2912
		private IntMapper strings;

		// Token: 0x04000B61 RID: 2913
		private int[] bucketAbsoluteOffsets;

		// Token: 0x04000B62 RID: 2914
		private int[] bucketRelativeOffsets;

		// Token: 0x04000B63 RID: 2915
		private int startOfSST;

		// Token: 0x04000B64 RID: 2916
		private int startOfRecord;
	}
}

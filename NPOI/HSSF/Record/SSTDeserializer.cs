using System;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002B0 RID: 688
	public class SSTDeserializer
	{
		// Token: 0x060019FE RID: 6654 RVA: 0x0005B8A9 File Offset: 0x00059AA9
		public SSTDeserializer(IntMapper<UnicodeString> strings)
		{
			this.strings = strings;
		}

		// Token: 0x060019FF RID: 6655 RVA: 0x0005B8B8 File Offset: 0x00059AB8
		public void ManufactureStrings(int stringCount, RecordInputStream in1)
		{
			for (int i = 0; i < stringCount; i++)
			{
				UnicodeString str;
				if (in1.Available() == 0 && !in1.HasNextRecord)
				{
					Console.WriteLine("Ran out of data before creating all the strings! String at index " + i);
					str = new UnicodeString("");
				}
				else
				{
					str = new UnicodeString(in1);
				}
				SSTDeserializer.AddToStringTable(this.strings, str);
			}
		}

		// Token: 0x06001A00 RID: 6656 RVA: 0x0005B916 File Offset: 0x00059B16
		public static void AddToStringTable(IntMapper<UnicodeString> strings, UnicodeString str)
		{
			strings.Add(str);
		}

		// Token: 0x04000EFC RID: 3836
		private IntMapper<UnicodeString> strings;
	}
}

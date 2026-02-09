using System;
using NPOI.Util.Collections;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000387 RID: 903
	public class SSTDeserializer
	{
		// Token: 0x06002178 RID: 8568 RVA: 0x0006240C File Offset: 0x0006060C
		public SSTDeserializer(IntMapper strings)
		{
			this.strings = strings;
		}

		// Token: 0x06002179 RID: 8569 RVA: 0x0006241C File Offset: 0x0006061C
		public void ManufactureStrings(int stringCount, RecordInputStream in1)
		{
			for (int i = 0; i < stringCount; i++)
			{
				UnicodeString str = new UnicodeString(in1);
				SSTDeserializer.AddToStringTable(this.strings, str);
			}
		}

		// Token: 0x0600217A RID: 8570 RVA: 0x00062448 File Offset: 0x00060648
		public static void AddToStringTable(IntMapper strings, UnicodeString str)
		{
			strings.Add(str);
		}

		// Token: 0x04000FF1 RID: 4081
		private IntMapper strings;
	}
}

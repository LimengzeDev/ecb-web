using System;
using System.Text;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000101 RID: 257
	public class EndSubRecord : SubRecord
	{
		// Token: 0x06000930 RID: 2352 RVA: 0x00015EA3 File Offset: 0x000140A3
		public EndSubRecord()
		{
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x00015EAB File Offset: 0x000140AB
		public EndSubRecord(LittleEndianInput in1, int size)
		{
			if ((size & 255) != EndSubRecord.ENCODED_SIZE)
			{
				throw new RecordFormatException("Unexpected size (" + size + ")");
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x00015EDC File Offset: 0x000140DC
		public override bool IsTerminating
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x00015EE0 File Offset: 0x000140E0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[ftEnd]\n");
			stringBuilder.Append("[/ftEnd]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x00015F11 File Offset: 0x00014111
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(0);
			out1.WriteShort(EndSubRecord.ENCODED_SIZE);
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x00015F25 File Offset: 0x00014125
		public override int DataSize
		{
			get
			{
				return EndSubRecord.ENCODED_SIZE;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000936 RID: 2358 RVA: 0x00015F2C File Offset: 0x0001412C
		public override short Sid
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x00015F30 File Offset: 0x00014130
		public override object Clone()
		{
			return new EndSubRecord();
		}

		// Token: 0x040003C6 RID: 966
		public const short sid = 0;

		// Token: 0x040003C7 RID: 967
		private static int ENCODED_SIZE;
	}
}

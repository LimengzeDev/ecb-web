using System;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000148 RID: 328
	public class Excel9FileRecord : StandardRecord
	{
		// Token: 0x06000B9E RID: 2974 RVA: 0x0001C1A6 File Offset: 0x0001A3A6
		public Excel9FileRecord()
		{
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x0001C1AE File Offset: 0x0001A3AE
		public Excel9FileRecord(RecordInputStream in1)
		{
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x0001C1B6 File Offset: 0x0001A3B6
		public override short Sid
		{
			get
			{
				return Excel9FileRecord.sid;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000BA1 RID: 2977 RVA: 0x0001C1BD File Offset: 0x0001A3BD
		protected override int DataSize
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x0001C1C0 File Offset: 0x0001A3C0
		public override void Serialize(LittleEndianOutput out1)
		{
		}

		// Token: 0x0400045C RID: 1116
		public static short sid = 448;
	}
}

using System;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000074 RID: 116
	public class PrintSizeRecord : StandardRecord
	{
		// Token: 0x0600039F RID: 927 RVA: 0x0000932F File Offset: 0x0000752F
		public PrintSizeRecord(RecordInputStream in1)
		{
			this.printSize = in1.ReadShort();
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x00009343 File Offset: 0x00007543
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x0000934B File Offset: 0x0000754B
		public short PrintSize
		{
			get
			{
				return this.printSize;
			}
			set
			{
				this.printSize = value;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x00009354 File Offset: 0x00007554
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00009357 File Offset: 0x00007557
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.printSize);
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x00009365 File Offset: 0x00007565
		public override short Sid
		{
			get
			{
				return PrintSizeRecord.sid;
			}
		}

		// Token: 0x040001B0 RID: 432
		public static short sid = 51;

		// Token: 0x040001B1 RID: 433
		private short printSize;
	}
}

using System;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000274 RID: 628
	public class InterfaceEndRecord : StandardRecord
	{
		// Token: 0x0600177C RID: 6012 RVA: 0x00053ABD File Offset: 0x00051CBD
		private InterfaceEndRecord()
		{
		}

		// Token: 0x0600177D RID: 6013 RVA: 0x00053AC8 File Offset: 0x00051CC8
		public static Record Create(RecordInputStream in1)
		{
			switch (in1.Remaining)
			{
			case 0:
				return InterfaceEndRecord.Instance;
			case 2:
				return new InterfaceHdrRecord(in1);
			}
			throw new RecordFormatException("Invalid record data size: " + in1.Remaining);
		}

		// Token: 0x0600177E RID: 6014 RVA: 0x00053B17 File Offset: 0x00051D17
		public override string ToString()
		{
			return "[INTERFACEEND/]\n";
		}

		// Token: 0x0600177F RID: 6015 RVA: 0x00053B1E File Offset: 0x00051D1E
		public override void Serialize(ILittleEndianOutput out1)
		{
		}

		// Token: 0x06001780 RID: 6016 RVA: 0x00053B20 File Offset: 0x00051D20
		public int GetDataSize()
		{
			return this.DataSize;
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06001781 RID: 6017 RVA: 0x00053B28 File Offset: 0x00051D28
		protected override int DataSize
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06001782 RID: 6018 RVA: 0x00053B38 File Offset: 0x00051D38
		public override short Sid
		{
			get
			{
				return 226;
			}
		}

		// Token: 0x04000DC4 RID: 3524
		public const short sid = 226;

		// Token: 0x04000DC5 RID: 3525
		public static InterfaceEndRecord Instance = new InterfaceEndRecord();
	}
}

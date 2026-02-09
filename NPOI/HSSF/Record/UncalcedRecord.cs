using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002C5 RID: 709
	public class UncalcedRecord : StandardRecord
	{
		// Token: 0x06001B0B RID: 6923 RVA: 0x0005F414 File Offset: 0x0005D614
		public UncalcedRecord()
		{
			this._reserved = 0;
		}

		// Token: 0x06001B0C RID: 6924 RVA: 0x0005F423 File Offset: 0x0005D623
		public UncalcedRecord(RecordInputStream in1)
		{
			this._reserved = in1.ReadShort();
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06001B0D RID: 6925 RVA: 0x0005F437 File Offset: 0x0005D637
		public override short Sid
		{
			get
			{
				return 94;
			}
		}

		// Token: 0x06001B0E RID: 6926 RVA: 0x0005F43C File Offset: 0x0005D63C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[UNCALCED]\n");
			stringBuilder.Append("[/UNCALCED]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001B0F RID: 6927 RVA: 0x0005F46D File Offset: 0x0005D66D
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this._reserved);
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06001B10 RID: 6928 RVA: 0x0005F47B File Offset: 0x0005D67B
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06001B11 RID: 6929 RVA: 0x0005F47E File Offset: 0x0005D67E
		public static int StaticRecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x04000FB4 RID: 4020
		public const short sid = 94;

		// Token: 0x04000FB5 RID: 4021
		private short _reserved;
	}
}

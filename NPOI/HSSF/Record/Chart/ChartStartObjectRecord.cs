using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001D7 RID: 471
	public class ChartStartObjectRecord : StandardRecord
	{
		// Token: 0x06001076 RID: 4214 RVA: 0x0003DDCC File Offset: 0x0003BFCC
		public ChartStartObjectRecord(RecordInputStream in1)
		{
			this.rt = in1.ReadShort();
			this.grbitFrt = in1.ReadShort();
			this.iObjectKind = in1.ReadShort();
			this.iObjectContext = in1.ReadShort();
			this.iObjectInstance1 = in1.ReadShort();
			this.iObjectInstance2 = in1.ReadShort();
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06001077 RID: 4215 RVA: 0x0003DE27 File Offset: 0x0003C027
		protected override int DataSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06001078 RID: 4216 RVA: 0x0003DE2B File Offset: 0x0003C02B
		public override short Sid
		{
			get
			{
				return 2132;
			}
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x0003DE34 File Offset: 0x0003C034
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.rt);
			out1.WriteShort((int)this.grbitFrt);
			out1.WriteShort((int)this.iObjectKind);
			out1.WriteShort((int)this.iObjectContext);
			out1.WriteShort((int)this.iObjectInstance1);
			out1.WriteShort((int)this.iObjectInstance2);
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x0003DE8C File Offset: 0x0003C08C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[STARTOBJECT]\n");
			stringBuilder.Append("    .rt              =").Append(HexDump.ShortToHex((int)this.rt)).Append('\n');
			stringBuilder.Append("    .grbitFrt        =").Append(HexDump.ShortToHex((int)this.grbitFrt)).Append('\n');
			stringBuilder.Append("    .iObjectKind     =").Append(HexDump.ShortToHex((int)this.iObjectKind)).Append('\n');
			stringBuilder.Append("    .iObjectContext  =").Append(HexDump.ShortToHex((int)this.iObjectContext)).Append('\n');
			stringBuilder.Append("    .iObjectInstance1=").Append(HexDump.ShortToHex((int)this.iObjectInstance1)).Append('\n');
			stringBuilder.Append("    .iObjectInstance2=").Append(HexDump.ShortToHex((int)this.iObjectInstance2)).Append('\n');
			stringBuilder.Append("[/STARTOBJECT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0400098E RID: 2446
		public const short sid = 2132;

		// Token: 0x0400098F RID: 2447
		private short rt;

		// Token: 0x04000990 RID: 2448
		private short grbitFrt;

		// Token: 0x04000991 RID: 2449
		private short iObjectKind;

		// Token: 0x04000992 RID: 2450
		private short iObjectContext;

		// Token: 0x04000993 RID: 2451
		private short iObjectInstance1;

		// Token: 0x04000994 RID: 2452
		private short iObjectInstance2;
	}
}

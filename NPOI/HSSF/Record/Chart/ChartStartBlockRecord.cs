using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001D6 RID: 470
	public class ChartStartBlockRecord : StandardRecord
	{
		// Token: 0x0600106E RID: 4206 RVA: 0x0003DB98 File Offset: 0x0003BD98
		public ChartStartBlockRecord()
		{
		}

		// Token: 0x0600106F RID: 4207 RVA: 0x0003DBA0 File Offset: 0x0003BDA0
		public ChartStartBlockRecord(RecordInputStream in1)
		{
			this.rt = in1.ReadShort();
			this.grbitFrt = in1.ReadShort();
			this.iObjectKind = in1.ReadShort();
			this.iObjectContext = in1.ReadShort();
			this.iObjectInstance1 = in1.ReadShort();
			this.iObjectInstance2 = in1.ReadShort();
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06001070 RID: 4208 RVA: 0x0003DBFB File Offset: 0x0003BDFB
		protected override int DataSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06001071 RID: 4209 RVA: 0x0003DBFF File Offset: 0x0003BDFF
		public override short Sid
		{
			get
			{
				return ChartStartBlockRecord.sid;
			}
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x0003DC08 File Offset: 0x0003BE08
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.rt);
			out1.WriteShort((int)this.grbitFrt);
			out1.WriteShort((int)this.iObjectKind);
			out1.WriteShort((int)this.iObjectContext);
			out1.WriteShort((int)this.iObjectInstance1);
			out1.WriteShort((int)this.iObjectInstance2);
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x0003DC60 File Offset: 0x0003BE60
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[STARTBLOCK]\n");
			stringBuilder.Append("    .rt              =").Append(HexDump.ShortToHex((int)this.rt)).Append('\n');
			stringBuilder.Append("    .grbitFrt        =").Append(HexDump.ShortToHex((int)this.grbitFrt)).Append('\n');
			stringBuilder.Append("    .iObjectKind     =").Append(HexDump.ShortToHex((int)this.iObjectKind)).Append('\n');
			stringBuilder.Append("    .iObjectContext  =").Append(HexDump.ShortToHex((int)this.iObjectContext)).Append('\n');
			stringBuilder.Append("    .iObjectInstance1=").Append(HexDump.ShortToHex((int)this.iObjectInstance1)).Append('\n');
			stringBuilder.Append("    .iObjectInstance2=").Append(HexDump.ShortToHex((int)this.iObjectInstance2)).Append('\n');
			stringBuilder.Append("[/STARTBLOCK]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001074 RID: 4212 RVA: 0x0003DD64 File Offset: 0x0003BF64
		public override object Clone()
		{
			return new ChartStartBlockRecord
			{
				rt = this.rt,
				grbitFrt = this.grbitFrt,
				iObjectKind = this.iObjectKind,
				iObjectContext = this.iObjectContext,
				iObjectInstance1 = this.iObjectInstance1,
				iObjectInstance2 = this.iObjectInstance2
			};
		}

		// Token: 0x04000987 RID: 2439
		public static short sid = 2130;

		// Token: 0x04000988 RID: 2440
		private short rt;

		// Token: 0x04000989 RID: 2441
		private short grbitFrt;

		// Token: 0x0400098A RID: 2442
		private short iObjectKind;

		// Token: 0x0400098B RID: 2443
		private short iObjectContext;

		// Token: 0x0400098C RID: 2444
		private short iObjectInstance1;

		// Token: 0x0400098D RID: 2445
		private short iObjectInstance2;
	}
}

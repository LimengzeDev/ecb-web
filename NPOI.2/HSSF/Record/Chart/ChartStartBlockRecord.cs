using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200014B RID: 331
	public class ChartStartBlockRecord : StandardRecord
	{
		// Token: 0x06000BBB RID: 3003 RVA: 0x0001C4CD File Offset: 0x0001A6CD
		public ChartStartBlockRecord()
		{
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x0001C4D8 File Offset: 0x0001A6D8
		public ChartStartBlockRecord(RecordInputStream in1)
		{
			this.rt = in1.ReadShort();
			this.grbitFrt = in1.ReadShort();
			this.iObjectKind = in1.ReadShort();
			this.iObjectContext = in1.ReadShort();
			this.iObjectInstance1 = in1.ReadShort();
			this.iObjectInstance2 = in1.ReadShort();
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x0001C533 File Offset: 0x0001A733
		protected override int DataSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000BBE RID: 3006 RVA: 0x0001C537 File Offset: 0x0001A737
		public override short Sid
		{
			get
			{
				return ChartStartBlockRecord.sid;
			}
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x0001C540 File Offset: 0x0001A740
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.rt);
			out1.WriteShort((int)this.grbitFrt);
			out1.WriteShort((int)this.iObjectKind);
			out1.WriteShort((int)this.iObjectContext);
			out1.WriteShort((int)this.iObjectInstance1);
			out1.WriteShort((int)this.iObjectInstance2);
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x0001C598 File Offset: 0x0001A798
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

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0001C69C File Offset: 0x0001A89C
		public new ChartStartBlockRecord Clone()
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

		// Token: 0x04000468 RID: 1128
		public static short sid = 2130;

		// Token: 0x04000469 RID: 1129
		private short rt;

		// Token: 0x0400046A RID: 1130
		private short grbitFrt;

		// Token: 0x0400046B RID: 1131
		private short iObjectKind;

		// Token: 0x0400046C RID: 1132
		private short iObjectContext;

		// Token: 0x0400046D RID: 1133
		private short iObjectInstance1;

		// Token: 0x0400046E RID: 1134
		private short iObjectInstance2;
	}
}

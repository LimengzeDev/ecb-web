using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000041 RID: 65
	public class ChartStartObjectRecord : StandardRecord
	{
		// Token: 0x06000230 RID: 560 RVA: 0x00006578 File Offset: 0x00004778
		public ChartStartObjectRecord(RecordInputStream in1)
		{
			this.rt = in1.ReadShort();
			this.grbitFrt = in1.ReadShort();
			this.iObjectKind = in1.ReadShort();
			this.iObjectContext = in1.ReadShort();
			this.iObjectInstance1 = in1.ReadShort();
			this.iObjectInstance2 = in1.ReadShort();
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000231 RID: 561 RVA: 0x000065D3 File Offset: 0x000047D3
		protected override int DataSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000232 RID: 562 RVA: 0x000065D7 File Offset: 0x000047D7
		public override short Sid
		{
			get
			{
				return ChartStartObjectRecord.sid;
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x000065E0 File Offset: 0x000047E0
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.rt);
			out1.WriteShort((int)this.grbitFrt);
			out1.WriteShort((int)this.iObjectKind);
			out1.WriteShort((int)this.iObjectContext);
			out1.WriteShort((int)this.iObjectInstance1);
			out1.WriteShort((int)this.iObjectInstance2);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00006638 File Offset: 0x00004838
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

		// Token: 0x04000103 RID: 259
		public static short sid = 2132;

		// Token: 0x04000104 RID: 260
		private short rt;

		// Token: 0x04000105 RID: 261
		private short grbitFrt;

		// Token: 0x04000106 RID: 262
		private short iObjectKind;

		// Token: 0x04000107 RID: 263
		private short iObjectContext;

		// Token: 0x04000108 RID: 264
		private short iObjectInstance1;

		// Token: 0x04000109 RID: 265
		private short iObjectInstance2;
	}
}

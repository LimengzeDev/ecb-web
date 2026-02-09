using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200036D RID: 877
	public class ChartEndObjectRecord : StandardRecord
	{
		// Token: 0x0600206B RID: 8299 RVA: 0x0005E064 File Offset: 0x0005C264
		public ChartEndObjectRecord(RecordInputStream in1)
		{
			this.rt = in1.ReadShort();
			this.grbitFrt = in1.ReadShort();
			this.iObjectKind = in1.ReadShort();
			this.unused = new byte[6];
			in1.ReadFully(this.unused);
		}

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x0600206C RID: 8300 RVA: 0x0005E0B3 File Offset: 0x0005C2B3
		protected override int DataSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x0600206D RID: 8301 RVA: 0x0005E0B7 File Offset: 0x0005C2B7
		public override short Sid
		{
			get
			{
				return ChartEndObjectRecord.sid;
			}
		}

		// Token: 0x0600206E RID: 8302 RVA: 0x0005E0BE File Offset: 0x0005C2BE
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.rt);
			out1.WriteShort((int)this.grbitFrt);
			out1.WriteShort((int)this.iObjectKind);
			out1.Write(this.unused);
		}

		// Token: 0x0600206F RID: 8303 RVA: 0x0005E0F0 File Offset: 0x0005C2F0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[ENDOBJECT]\n");
			stringBuilder.Append("    .rt         =").Append(HexDump.ShortToHex((int)this.rt)).Append('\n');
			stringBuilder.Append("    .grbitFrt   =").Append(HexDump.ShortToHex((int)this.grbitFrt)).Append('\n');
			stringBuilder.Append("    .iObjectKind=").Append(HexDump.ShortToHex((int)this.iObjectKind)).Append('\n');
			stringBuilder.Append("    .unused     =").Append(HexDump.ToHex(this.unused)).Append('\n');
			stringBuilder.Append("[/ENDOBJECT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04000F96 RID: 3990
		public static short sid = 2133;

		// Token: 0x04000F97 RID: 3991
		private short rt;

		// Token: 0x04000F98 RID: 3992
		private short grbitFrt;

		// Token: 0x04000F99 RID: 3993
		private short iObjectKind;

		// Token: 0x04000F9A RID: 3994
		private byte[] unused;
	}
}

using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001D1 RID: 465
	public class ChartEndObjectRecord : StandardRecord
	{
		// Token: 0x0600103C RID: 4156 RVA: 0x0003D1E4 File Offset: 0x0003B3E4
		public ChartEndObjectRecord(RecordInputStream in1)
		{
			this.rt = in1.ReadShort();
			this.grbitFrt = in1.ReadShort();
			this.iObjectKind = in1.ReadShort();
			this.reserved = new byte[6];
			if (in1.Available() == 0)
			{
				return;
			}
			in1.ReadFully(this.reserved);
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x0600103D RID: 4157 RVA: 0x0003D23C File Offset: 0x0003B43C
		protected override int DataSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x0600103E RID: 4158 RVA: 0x0003D240 File Offset: 0x0003B440
		public override short Sid
		{
			get
			{
				return 2133;
			}
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x0003D247 File Offset: 0x0003B447
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.rt);
			out1.WriteShort((int)this.grbitFrt);
			out1.WriteShort((int)this.iObjectKind);
			out1.Write(this.reserved);
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x0003D27C File Offset: 0x0003B47C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[ENDOBJECT]\n");
			stringBuilder.Append("    .rt         =").Append(HexDump.ShortToHex((int)this.rt)).Append('\n');
			stringBuilder.Append("    .grbitFrt   =").Append(HexDump.ShortToHex((int)this.grbitFrt)).Append('\n');
			stringBuilder.Append("    .iObjectKind=").Append(HexDump.ShortToHex((int)this.iObjectKind)).Append('\n');
			stringBuilder.Append("    .unused     =").Append(HexDump.ToHex(this.reserved)).Append('\n');
			stringBuilder.Append("[/ENDOBJECT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0400096C RID: 2412
		public const short sid = 2133;

		// Token: 0x0400096D RID: 2413
		private short rt;

		// Token: 0x0400096E RID: 2414
		private short grbitFrt;

		// Token: 0x0400096F RID: 2415
		private short iObjectKind;

		// Token: 0x04000970 RID: 2416
		private byte[] reserved;
	}
}

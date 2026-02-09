using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001DA RID: 474
	public class DataLabelExtensionRecord : StandardRecord
	{
		// Token: 0x06001093 RID: 4243 RVA: 0x0003E2CD File Offset: 0x0003C4CD
		public DataLabelExtensionRecord(RecordInputStream in1)
		{
			this.rt = (int)in1.ReadShort();
			this.grbitFrt = (int)in1.ReadShort();
			in1.ReadFully(this.unused);
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06001094 RID: 4244 RVA: 0x0003E305 File Offset: 0x0003C505
		protected override int DataSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06001095 RID: 4245 RVA: 0x0003E309 File Offset: 0x0003C509
		public override short Sid
		{
			get
			{
				return DataLabelExtensionRecord.sid;
			}
		}

		// Token: 0x06001096 RID: 4246 RVA: 0x0003E310 File Offset: 0x0003C510
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.rt);
			out1.WriteShort(this.grbitFrt);
			out1.Write(this.unused);
		}

		// Token: 0x06001097 RID: 4247 RVA: 0x0003E338 File Offset: 0x0003C538
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[DATALABEXT]\n");
			stringBuilder.Append("    .rt      =").Append(HexDump.ShortToHex(this.rt)).Append('\n');
			stringBuilder.Append("    .grbitFrt=").Append(HexDump.ShortToHex(this.grbitFrt)).Append('\n');
			stringBuilder.Append("    .unused  =").Append(HexDump.ToHex(this.unused)).Append('\n');
			stringBuilder.Append("[/DATALABEXT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0400099C RID: 2460
		public static short sid = 2154;

		// Token: 0x0400099D RID: 2461
		private int rt;

		// Token: 0x0400099E RID: 2462
		private int grbitFrt;

		// Token: 0x0400099F RID: 2463
		private byte[] unused = new byte[8];
	}
}

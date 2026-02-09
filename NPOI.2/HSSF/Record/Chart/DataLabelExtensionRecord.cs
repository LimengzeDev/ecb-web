using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200009D RID: 157
	public class DataLabelExtensionRecord : StandardRecord
	{
		// Token: 0x060004CD RID: 1229 RVA: 0x0000C26D File Offset: 0x0000A46D
		public DataLabelExtensionRecord(RecordInputStream in1)
		{
			this.rt = (int)in1.ReadShort();
			this.grbitFrt = (int)in1.ReadShort();
			in1.ReadFully(this.unused);
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x0000C2A5 File Offset: 0x0000A4A5
		protected override int DataSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x0000C2A9 File Offset: 0x0000A4A9
		public override short Sid
		{
			get
			{
				return DataLabelExtensionRecord.sid;
			}
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0000C2B0 File Offset: 0x0000A4B0
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(this.rt);
			out1.WriteShort(this.grbitFrt);
			out1.Write(this.unused);
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0000C2D8 File Offset: 0x0000A4D8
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

		// Token: 0x04000234 RID: 564
		public static short sid = 2154;

		// Token: 0x04000235 RID: 565
		private int rt;

		// Token: 0x04000236 RID: 566
		private int grbitFrt;

		// Token: 0x04000237 RID: 567
		private byte[] unused = new byte[8];
	}
}

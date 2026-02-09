using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.PivotTable
{
	// Token: 0x02000389 RID: 905
	public class StreamIDRecord : StandardRecord
	{
		// Token: 0x06002181 RID: 8577 RVA: 0x000624E0 File Offset: 0x000606E0
		public StreamIDRecord(RecordInputStream in1)
		{
			this.idstm = (int)in1.ReadShort();
		}

		// Token: 0x06002182 RID: 8578 RVA: 0x000624F4 File Offset: 0x000606F4
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(this.idstm);
		}

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x06002183 RID: 8579 RVA: 0x00062502 File Offset: 0x00060702
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06002184 RID: 8580 RVA: 0x00062505 File Offset: 0x00060705
		public override short Sid
		{
			get
			{
				return StreamIDRecord.sid;
			}
		}

		// Token: 0x06002185 RID: 8581 RVA: 0x0006250C File Offset: 0x0006070C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SXIDSTM]\n");
			stringBuilder.Append("    .idstm      =").Append(HexDump.ShortToHex(this.idstm)).Append('\n');
			stringBuilder.Append("[/SXIDSTM]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04000FF4 RID: 4084
		public static short sid = 213;

		// Token: 0x04000FF5 RID: 4085
		private int idstm;
	}
}

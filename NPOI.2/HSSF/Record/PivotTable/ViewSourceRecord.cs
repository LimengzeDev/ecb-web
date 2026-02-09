using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.PivotTable
{
	// Token: 0x02000388 RID: 904
	public class ViewSourceRecord : StandardRecord
	{
		// Token: 0x0600217B RID: 8571 RVA: 0x00062452 File Offset: 0x00060652
		public ViewSourceRecord(RecordInputStream in1)
		{
			this.vs = (int)in1.ReadShort();
		}

		// Token: 0x0600217C RID: 8572 RVA: 0x00062466 File Offset: 0x00060666
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(this.vs);
		}

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x0600217D RID: 8573 RVA: 0x00062474 File Offset: 0x00060674
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x0600217E RID: 8574 RVA: 0x00062477 File Offset: 0x00060677
		public override short Sid
		{
			get
			{
				return ViewSourceRecord.sid;
			}
		}

		// Token: 0x0600217F RID: 8575 RVA: 0x00062480 File Offset: 0x00060680
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SXVS]\n");
			stringBuilder.Append("    .vs      =").Append(HexDump.ShortToHex(this.vs)).Append('\n');
			stringBuilder.Append("[/SXVS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04000FF2 RID: 4082
		public static short sid = 227;

		// Token: 0x04000FF3 RID: 4083
		private int vs;
	}
}

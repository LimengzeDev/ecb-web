using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.PivotTable
{
	// Token: 0x02000290 RID: 656
	public class StreamIDRecord : StandardRecord
	{
		// Token: 0x0600189E RID: 6302 RVA: 0x0005714F File Offset: 0x0005534F
		public StreamIDRecord(RecordInputStream in1)
		{
			this.idstm = (int)in1.ReadShort();
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x00057163 File Offset: 0x00055363
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.idstm);
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x060018A0 RID: 6304 RVA: 0x00057171 File Offset: 0x00055371
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x060018A1 RID: 6305 RVA: 0x00057174 File Offset: 0x00055374
		public override short Sid
		{
			get
			{
				return 213;
			}
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x0005717C File Offset: 0x0005537C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SXIDSTM]\n");
			stringBuilder.Append("    .idstm      =").Append(HexDump.ShortToHex(this.idstm)).Append('\n');
			stringBuilder.Append("[/SXIDSTM]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04000E5A RID: 3674
		public const short sid = 213;

		// Token: 0x04000E5B RID: 3675
		private int idstm;
	}
}

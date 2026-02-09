using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000226 RID: 550
	public class CatLabRecord : StandardRecord
	{
		// Token: 0x060013D0 RID: 5072 RVA: 0x00033F3C File Offset: 0x0003213C
		public CatLabRecord(RecordInputStream in1)
		{
			this.rt = in1.ReadShort();
			this.grbitFrt = in1.ReadShort();
			this.wOffset = in1.ReadShort();
			this.at = in1.ReadShort();
			this.grbit = in1.ReadShort();
			if (in1.Available() == 0)
			{
				this.unused = null;
				return;
			}
			this.unused = new short?(in1.ReadShort());
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x060013D1 RID: 5073 RVA: 0x00033FB4 File Offset: 0x000321B4
		protected override int DataSize
		{
			get
			{
				int num = 10;
				short? num2 = this.unused;
				int? num3 = (num2 != null) ? new int?((int)num2.GetValueOrDefault()) : null;
				return num + ((num3 == null) ? 0 : 2);
			}
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x060013D2 RID: 5074 RVA: 0x00033FF9 File Offset: 0x000321F9
		public override short Sid
		{
			get
			{
				return CatLabRecord.sid;
			}
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x00034000 File Offset: 0x00032200
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.rt);
			out1.WriteShort((int)this.grbitFrt);
			out1.WriteShort((int)this.wOffset);
			out1.WriteShort((int)this.at);
			out1.WriteShort((int)this.grbit);
			short? num = this.unused;
			int? num2 = (num != null) ? new int?((int)num.GetValueOrDefault()) : null;
			if (num2 != null)
			{
				out1.WriteShort((int)this.unused.Value);
			}
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x0003408C File Offset: 0x0003228C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CATLAB]\n");
			stringBuilder.Append("    .rt      =").Append(HexDump.ShortToHex((int)this.rt)).Append('\n');
			stringBuilder.Append("    .grbitFrt=").Append(HexDump.ShortToHex((int)this.grbitFrt)).Append('\n');
			stringBuilder.Append("    .wOffset =").Append(HexDump.ShortToHex((int)this.wOffset)).Append('\n');
			stringBuilder.Append("    .at      =").Append(HexDump.ShortToHex((int)this.at)).Append('\n');
			stringBuilder.Append("    .grbit   =").Append(HexDump.ShortToHex((int)this.grbit)).Append('\n');
			stringBuilder.Append("    .unused  =").Append(HexDump.ShortToHex((int)this.unused.Value)).Append('\n');
			stringBuilder.Append("[/CATLAB]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x040008F1 RID: 2289
		public static short sid = 2134;

		// Token: 0x040008F2 RID: 2290
		private short rt;

		// Token: 0x040008F3 RID: 2291
		private short grbitFrt;

		// Token: 0x040008F4 RID: 2292
		private short wOffset;

		// Token: 0x040008F5 RID: 2293
		private short at;

		// Token: 0x040008F6 RID: 2294
		private short grbit;

		// Token: 0x040008F7 RID: 2295
		private short? unused;
	}
}

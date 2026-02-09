using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001B6 RID: 438
	public class ChartEndBlockRecord : StandardRecord
	{
		// Token: 0x060010AE RID: 4270 RVA: 0x0002C584 File Offset: 0x0002A784
		public ChartEndBlockRecord()
		{
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x0002C58C File Offset: 0x0002A78C
		public ChartEndBlockRecord(RecordInputStream in1)
		{
			this.rt = in1.ReadShort();
			this.grbitFrt = in1.ReadShort();
			this.iObjectKind = in1.ReadShort();
			if (in1.Available() == 0)
			{
				this.unused = new byte[0];
				return;
			}
			this.unused = new byte[6];
			in1.ReadFully(this.unused);
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x060010B0 RID: 4272 RVA: 0x0002C5F0 File Offset: 0x0002A7F0
		protected override int DataSize
		{
			get
			{
				return 6 + this.unused.Length;
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x060010B1 RID: 4273 RVA: 0x0002C5FC File Offset: 0x0002A7FC
		public override short Sid
		{
			get
			{
				return 2131;
			}
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x0002C603 File Offset: 0x0002A803
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.rt);
			out1.WriteShort((int)this.grbitFrt);
			out1.WriteShort((int)this.iObjectKind);
			out1.Write(this.unused);
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x0002C638 File Offset: 0x0002A838
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[ENDBLOCK]\n");
			stringBuilder.Append("    .rt         =").Append(HexDump.ShortToHex((int)this.rt)).Append('\n');
			stringBuilder.Append("    .grbitFrt   =").Append(HexDump.ShortToHex((int)this.grbitFrt)).Append('\n');
			stringBuilder.Append("    .iObjectKind=").Append(HexDump.ShortToHex((int)this.iObjectKind)).Append('\n');
			stringBuilder.Append("    .unused     =").Append(HexDump.ToHex(this.unused)).Append('\n');
			stringBuilder.Append("[/ENDBLOCK]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x0002C6F8 File Offset: 0x0002A8F8
		public ChartEndBlockRecord clone()
		{
			return new ChartEndBlockRecord
			{
				rt = this.rt,
				grbitFrt = this.grbitFrt,
				iObjectKind = this.iObjectKind,
				unused = (byte[])this.unused.Clone()
			};
		}

		// Token: 0x04000743 RID: 1859
		public const short sid = 2131;

		// Token: 0x04000744 RID: 1860
		private short rt;

		// Token: 0x04000745 RID: 1861
		private short grbitFrt;

		// Token: 0x04000746 RID: 1862
		private short iObjectKind;

		// Token: 0x04000747 RID: 1863
		private byte[] unused;
	}
}

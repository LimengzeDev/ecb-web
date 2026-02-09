using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001D0 RID: 464
	public class ChartEndBlockRecord : StandardRecord
	{
		// Token: 0x06001035 RID: 4149 RVA: 0x0003D020 File Offset: 0x0003B220
		public ChartEndBlockRecord()
		{
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x0003D028 File Offset: 0x0003B228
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

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x0003D08C File Offset: 0x0003B28C
		protected override int DataSize
		{
			get
			{
				return 6 + this.unused.Length;
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x0003D098 File Offset: 0x0003B298
		public override short Sid
		{
			get
			{
				return 2131;
			}
		}

		// Token: 0x06001039 RID: 4153 RVA: 0x0003D09F File Offset: 0x0003B29F
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.rt);
			out1.WriteShort((int)this.grbitFrt);
			out1.WriteShort((int)this.iObjectKind);
			out1.Write(this.unused);
		}

		// Token: 0x0600103A RID: 4154 RVA: 0x0003D0D4 File Offset: 0x0003B2D4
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

		// Token: 0x0600103B RID: 4155 RVA: 0x0003D194 File Offset: 0x0003B394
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

		// Token: 0x04000967 RID: 2407
		public const short sid = 2131;

		// Token: 0x04000968 RID: 2408
		private short rt;

		// Token: 0x04000969 RID: 2409
		private short grbitFrt;

		// Token: 0x0400096A RID: 2410
		private short iObjectKind;

		// Token: 0x0400096B RID: 2411
		private byte[] unused;
	}
}

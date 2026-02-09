using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001CF RID: 463
	public class CatLabRecord : StandardRecord
	{
		// Token: 0x06001030 RID: 4144 RVA: 0x0003CDC8 File Offset: 0x0003AFC8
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

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06001031 RID: 4145 RVA: 0x0003CE40 File Offset: 0x0003B040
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

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06001032 RID: 4146 RVA: 0x0003CE85 File Offset: 0x0003B085
		public override short Sid
		{
			get
			{
				return 2134;
			}
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x0003CE8C File Offset: 0x0003B08C
		public override void Serialize(ILittleEndianOutput out1)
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

		// Token: 0x06001034 RID: 4148 RVA: 0x0003CF18 File Offset: 0x0003B118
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

		// Token: 0x04000960 RID: 2400
		public const short sid = 2134;

		// Token: 0x04000961 RID: 2401
		private short rt;

		// Token: 0x04000962 RID: 2402
		private short grbitFrt;

		// Token: 0x04000963 RID: 2403
		private short wOffset;

		// Token: 0x04000964 RID: 2404
		private short at;

		// Token: 0x04000965 RID: 2405
		private short grbit;

		// Token: 0x04000966 RID: 2406
		private short? unused;
	}
}

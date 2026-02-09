using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.PivotTable
{
	// Token: 0x0200028C RID: 652
	public class DataItemRecord : StandardRecord
	{
		// Token: 0x0600188C RID: 6284 RVA: 0x00056AD8 File Offset: 0x00054CD8
		public DataItemRecord(RecordInputStream in1)
		{
			this.isxvdData = in1.ReadUShort();
			this.iiftab = in1.ReadUShort();
			this.df = in1.ReadUShort();
			this.isxvd = in1.ReadUShort();
			this.isxvi = in1.ReadUShort();
			this.ifmt = in1.ReadUShort();
			this.name = in1.ReadString();
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x00056B40 File Offset: 0x00054D40
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.isxvdData);
			out1.WriteShort(this.iiftab);
			out1.WriteShort(this.df);
			out1.WriteShort(this.isxvd);
			out1.WriteShort(this.isxvi);
			out1.WriteShort(this.ifmt);
			StringUtil.WriteUnicodeString(out1, this.name);
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x0600188E RID: 6286 RVA: 0x00056BA1 File Offset: 0x00054DA1
		protected override int DataSize
		{
			get
			{
				return 12 + StringUtil.GetEncodedSize(this.name);
			}
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x0600188F RID: 6287 RVA: 0x00056BB1 File Offset: 0x00054DB1
		public override short Sid
		{
			get
			{
				return 197;
			}
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x00056BB8 File Offset: 0x00054DB8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SXDI]\n");
			stringBuilder.Append("  .isxvdData = ").Append(HexDump.ShortToHex(this.isxvdData)).Append("\n");
			stringBuilder.Append("  .iiftab = ").Append(HexDump.ShortToHex(this.iiftab)).Append("\n");
			stringBuilder.Append("  .df = ").Append(HexDump.ShortToHex(this.df)).Append("\n");
			stringBuilder.Append("  .isxvd = ").Append(HexDump.ShortToHex(this.isxvd)).Append("\n");
			stringBuilder.Append("  .isxvi = ").Append(HexDump.ShortToHex(this.isxvi)).Append("\n");
			stringBuilder.Append("  .ifmt = ").Append(HexDump.ShortToHex(this.ifmt)).Append("\n");
			stringBuilder.Append("[/SXDI]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04000E42 RID: 3650
		public const short sid = 197;

		// Token: 0x04000E43 RID: 3651
		private int isxvdData;

		// Token: 0x04000E44 RID: 3652
		private int iiftab;

		// Token: 0x04000E45 RID: 3653
		private int df;

		// Token: 0x04000E46 RID: 3654
		private int isxvd;

		// Token: 0x04000E47 RID: 3655
		private int isxvi;

		// Token: 0x04000E48 RID: 3656
		private int ifmt;

		// Token: 0x04000E49 RID: 3657
		private string name;
	}
}

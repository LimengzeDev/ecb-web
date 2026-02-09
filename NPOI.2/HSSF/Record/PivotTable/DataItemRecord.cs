using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.PivotTable
{
	// Token: 0x02000328 RID: 808
	public class DataItemRecord : StandardRecord
	{
		// Token: 0x06001DEA RID: 7658 RVA: 0x00055E60 File Offset: 0x00054060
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

		// Token: 0x06001DEB RID: 7659 RVA: 0x00055EC8 File Offset: 0x000540C8
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(this.isxvdData);
			out1.WriteShort(this.iiftab);
			out1.WriteShort(this.df);
			out1.WriteShort(this.isxvd);
			out1.WriteShort(this.isxvi);
			out1.WriteShort(this.ifmt);
			StringUtil.WriteUnicodeString(out1, this.name);
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06001DEC RID: 7660 RVA: 0x00055F29 File Offset: 0x00054129
		protected override int DataSize
		{
			get
			{
				return 12 + StringUtil.GetEncodedSize(this.name);
			}
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06001DED RID: 7661 RVA: 0x00055F39 File Offset: 0x00054139
		public override short Sid
		{
			get
			{
				return DataItemRecord.sid;
			}
		}

		// Token: 0x06001DEE RID: 7662 RVA: 0x00055F40 File Offset: 0x00054140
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

		// Token: 0x04000E5E RID: 3678
		public static short sid = 197;

		// Token: 0x04000E5F RID: 3679
		private int isxvdData;

		// Token: 0x04000E60 RID: 3680
		private int iiftab;

		// Token: 0x04000E61 RID: 3681
		private int df;

		// Token: 0x04000E62 RID: 3682
		private int isxvd;

		// Token: 0x04000E63 RID: 3683
		private int isxvi;

		// Token: 0x04000E64 RID: 3684
		private int ifmt;

		// Token: 0x04000E65 RID: 3685
		private string name;
	}
}

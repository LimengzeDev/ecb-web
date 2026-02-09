using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002C2 RID: 706
	public class TableStylesRecord : StandardRecord
	{
		// Token: 0x06001AE3 RID: 6883 RVA: 0x0005E88C File Offset: 0x0005CA8C
		public TableStylesRecord(RecordInputStream in1)
		{
			this.rt = in1.ReadUShort();
			this.grbitFrt = in1.ReadUShort();
			in1.ReadFully(this.unused);
			this.cts = in1.ReadInt();
			int requestedLength = in1.ReadUShort();
			int requestedLength2 = in1.ReadUShort();
			this.rgchDefListStyle = in1.ReadUnicodeLEString(requestedLength);
			this.rgchDefPivotStyle = in1.ReadUnicodeLEString(requestedLength2);
		}

		// Token: 0x06001AE4 RID: 6884 RVA: 0x0005E904 File Offset: 0x0005CB04
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.rt);
			out1.WriteShort(this.grbitFrt);
			out1.Write(this.unused);
			out1.WriteInt(this.cts);
			out1.WriteShort(this.rgchDefListStyle.Length);
			out1.WriteShort(this.rgchDefPivotStyle.Length);
			StringUtil.PutUnicodeLE(this.rgchDefListStyle, out1);
			StringUtil.PutUnicodeLE(this.rgchDefPivotStyle, out1);
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06001AE5 RID: 6885 RVA: 0x0005E97B File Offset: 0x0005CB7B
		protected override int DataSize
		{
			get
			{
				return 20 + 2 * this.rgchDefListStyle.Length + 2 * this.rgchDefPivotStyle.Length;
			}
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06001AE6 RID: 6886 RVA: 0x0005E99B File Offset: 0x0005CB9B
		public override short Sid
		{
			get
			{
				return 2190;
			}
		}

		// Token: 0x06001AE7 RID: 6887 RVA: 0x0005E9A4 File Offset: 0x0005CBA4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[TABLESTYLES]\n");
			stringBuilder.Append("    .rt      =").Append(HexDump.ShortToHex(this.rt)).Append('\n');
			stringBuilder.Append("    .grbitFrt=").Append(HexDump.ShortToHex(this.grbitFrt)).Append('\n');
			stringBuilder.Append("    .unused  =").Append(HexDump.ToHex(this.unused)).Append('\n');
			stringBuilder.Append("    .cts=").Append(HexDump.IntToHex(this.cts)).Append('\n');
			stringBuilder.Append("    .rgchDefListStyle=").Append(this.rgchDefListStyle).Append('\n');
			stringBuilder.Append("    .rgchDefPivotStyle=").Append(this.rgchDefPivotStyle).Append('\n');
			stringBuilder.Append("[/TABLESTYLES]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04000F9C RID: 3996
		public const short sid = 2190;

		// Token: 0x04000F9D RID: 3997
		private int rt;

		// Token: 0x04000F9E RID: 3998
		private int grbitFrt;

		// Token: 0x04000F9F RID: 3999
		private byte[] unused = new byte[8];

		// Token: 0x04000FA0 RID: 4000
		private int cts;

		// Token: 0x04000FA1 RID: 4001
		private string rgchDefListStyle;

		// Token: 0x04000FA2 RID: 4002
		private string rgchDefPivotStyle;
	}
}

using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000137 RID: 311
	public class TableStylesRecord : StandardRecord
	{
		// Token: 0x06000B40 RID: 2880 RVA: 0x0001AB90 File Offset: 0x00018D90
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

		// Token: 0x06000B41 RID: 2881 RVA: 0x0001AC08 File Offset: 0x00018E08
		public override void Serialize(LittleEndianOutput out1)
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

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000B42 RID: 2882 RVA: 0x0001AC7F File Offset: 0x00018E7F
		protected override int DataSize
		{
			get
			{
				return 20 + 2 * this.rgchDefListStyle.Length + 2 * this.rgchDefPivotStyle.Length;
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000B43 RID: 2883 RVA: 0x0001AC9F File Offset: 0x00018E9F
		public override short Sid
		{
			get
			{
				return TableStylesRecord.sid;
			}
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x0001ACA8 File Offset: 0x00018EA8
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

		// Token: 0x04000438 RID: 1080
		public static short sid = 2190;

		// Token: 0x04000439 RID: 1081
		private int rt;

		// Token: 0x0400043A RID: 1082
		private int grbitFrt;

		// Token: 0x0400043B RID: 1083
		private byte[] unused = new byte[8];

		// Token: 0x0400043C RID: 1084
		private int cts;

		// Token: 0x0400043D RID: 1085
		private string rgchDefListStyle;

		// Token: 0x0400043E RID: 1086
		private string rgchDefPivotStyle;
	}
}

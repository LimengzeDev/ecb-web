using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.PivotTable
{
	// Token: 0x020000BD RID: 189
	public class ExtendedPivotTableViewFieldsRecord : StandardRecord
	{
		// Token: 0x06000644 RID: 1604 RVA: 0x0000E094 File Offset: 0x0000C294
		public ExtendedPivotTableViewFieldsRecord(RecordInputStream in1)
		{
			this.grbit1 = in1.ReadInt();
			this.grbit2 = in1.ReadUByte();
			this.citmShow = in1.ReadUByte();
			this.isxdiSort = in1.ReadUShort();
			this.isxdiShow = in1.ReadUShort();
			int remaining = in1.Remaining;
			if (remaining == 0)
			{
				this.reserved1 = 0;
				this.reserved2 = 0;
				this.subName = null;
				return;
			}
			if (remaining != 10)
			{
				throw new RecordFormatException("Unexpected remaining size (" + in1.Remaining + ")");
			}
			int num = in1.ReadUShort();
			this.reserved1 = in1.ReadInt();
			this.reserved2 = in1.ReadInt();
			if (num != 65535)
			{
				this.subName = in1.ReadUnicodeLEString(num);
			}
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0000E160 File Offset: 0x0000C360
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteInt(this.grbit1);
			out1.WriteByte(this.grbit2);
			out1.WriteByte(this.citmShow);
			out1.WriteShort(this.isxdiSort);
			out1.WriteShort(this.isxdiShow);
			if (this.subName == null)
			{
				out1.WriteShort(65535);
			}
			else
			{
				out1.WriteShort(this.subName.Length);
			}
			out1.WriteInt(this.reserved1);
			out1.WriteInt(this.reserved2);
			if (this.subName != null)
			{
				StringUtil.PutUnicodeLE(this.subName, out1);
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x0000E1FB File Offset: 0x0000C3FB
		protected override int DataSize
		{
			get
			{
				return 20 + ((this.subName == null) ? 0 : (2 * this.subName.Length));
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x0000E218 File Offset: 0x0000C418
		public override short Sid
		{
			get
			{
				return 256;
			}
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0000E220 File Offset: 0x0000C420
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SXVDEX]\n");
			stringBuilder.Append("    .grbit1 =").Append(HexDump.IntToHex(this.grbit1)).Append("\n");
			stringBuilder.Append("    .grbit2 =").Append(HexDump.ByteToHex(this.grbit2)).Append("\n");
			stringBuilder.Append("    .citmShow =").Append(HexDump.ByteToHex(this.citmShow)).Append("\n");
			stringBuilder.Append("    .isxdiSort =").Append(HexDump.ShortToHex(this.isxdiSort)).Append("\n");
			stringBuilder.Append("    .isxdiShow =").Append(HexDump.ShortToHex(this.isxdiShow)).Append("\n");
			stringBuilder.Append("    .subName =").Append(this.subName).Append("\n");
			stringBuilder.Append("[/SXVDEX]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x040002B8 RID: 696
		public const short sid = 256;

		// Token: 0x040002B9 RID: 697
		private const int STRING_NOT_PRESENT_LEN = 65535;

		// Token: 0x040002BA RID: 698
		private int grbit1;

		// Token: 0x040002BB RID: 699
		private int grbit2;

		// Token: 0x040002BC RID: 700
		private int citmShow;

		// Token: 0x040002BD RID: 701
		private int isxdiSort;

		// Token: 0x040002BE RID: 702
		private int isxdiShow;

		// Token: 0x040002BF RID: 703
		private int reserved1;

		// Token: 0x040002C0 RID: 704
		private int reserved2;

		// Token: 0x040002C1 RID: 705
		private string subName;
	}
}

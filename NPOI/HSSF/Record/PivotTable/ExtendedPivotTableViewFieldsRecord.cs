using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.PivotTable
{
	// Token: 0x0200028D RID: 653
	public class ExtendedPivotTableViewFieldsRecord : StandardRecord
	{
		// Token: 0x06001891 RID: 6289 RVA: 0x00056CD0 File Offset: 0x00054ED0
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

		// Token: 0x06001892 RID: 6290 RVA: 0x00056D9C File Offset: 0x00054F9C
		public override void Serialize(ILittleEndianOutput out1)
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

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06001893 RID: 6291 RVA: 0x00056E37 File Offset: 0x00055037
		protected override int DataSize
		{
			get
			{
				return 20 + ((this.subName == null) ? 0 : (2 * this.subName.Length));
			}
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06001894 RID: 6292 RVA: 0x00056E54 File Offset: 0x00055054
		public override short Sid
		{
			get
			{
				return 256;
			}
		}

		// Token: 0x06001895 RID: 6293 RVA: 0x00056E5C File Offset: 0x0005505C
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

		// Token: 0x04000E4A RID: 3658
		public const short sid = 256;

		// Token: 0x04000E4B RID: 3659
		private const int STRING_NOT_PRESENT_LEN = 65535;

		// Token: 0x04000E4C RID: 3660
		private int grbit1;

		// Token: 0x04000E4D RID: 3661
		private int grbit2;

		// Token: 0x04000E4E RID: 3662
		private int citmShow;

		// Token: 0x04000E4F RID: 3663
		private int isxdiSort;

		// Token: 0x04000E50 RID: 3664
		private int isxdiShow;

		// Token: 0x04000E51 RID: 3665
		private int reserved1;

		// Token: 0x04000E52 RID: 3666
		private int reserved2;

		// Token: 0x04000E53 RID: 3667
		private string subName;
	}
}

using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000072 RID: 114
	public class FtCfSubRecord : SubRecord
	{
		// Token: 0x0600028E RID: 654 RVA: 0x0000AC4B File Offset: 0x00008E4B
		public FtCfSubRecord()
		{
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000AC53 File Offset: 0x00008E53
		public FtCfSubRecord(ILittleEndianInput in1, int size)
		{
			if (size != 2)
			{
				throw new RecordFormatException("Unexpected size (" + size + ")");
			}
			this.flags = in1.ReadShort();
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000AC88 File Offset: 0x00008E88
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[FtCf ]\n");
			stringBuilder.Append("  size     = ").Append(2).Append("\n");
			stringBuilder.Append("  flags    = ").Append(HexDump.ToHex(this.flags)).Append("\n");
			stringBuilder.Append("[/FtCf ]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000ACFB File Offset: 0x00008EFB
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(7);
			out1.WriteShort(2);
			out1.WriteShort((int)this.flags);
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0000AD17 File Offset: 0x00008F17
		public override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0000AD1A File Offset: 0x00008F1A
		public override short Sid
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000AD20 File Offset: 0x00008F20
		public override object Clone()
		{
			return new FtCfSubRecord
			{
				flags = this.flags
			};
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000295 RID: 661 RVA: 0x0000AD40 File Offset: 0x00008F40
		// (set) Token: 0x06000296 RID: 662 RVA: 0x0000AD48 File Offset: 0x00008F48
		public short Flags
		{
			get
			{
				return this.flags;
			}
			set
			{
				this.flags = value;
			}
		}

		// Token: 0x040001B8 RID: 440
		public const short sid = 7;

		// Token: 0x040001B9 RID: 441
		public const short length = 2;

		// Token: 0x040001BA RID: 442
		public static short METAFILE_BIT = 2;

		// Token: 0x040001BB RID: 443
		public static short BITMAP_BIT = 9;

		// Token: 0x040001BC RID: 444
		public static short UNSPECIFIED_BIT = -1;

		// Token: 0x040001BD RID: 445
		private short flags;
	}
}

using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000073 RID: 115
	public class FtPioGrbitSubRecord : SubRecord
	{
		// Token: 0x06000298 RID: 664 RVA: 0x0000AD66 File Offset: 0x00008F66
		public FtPioGrbitSubRecord()
		{
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000AD6E File Offset: 0x00008F6E
		public FtPioGrbitSubRecord(ILittleEndianInput in1, int size)
		{
			if (size != 2)
			{
				throw new RecordFormatException("Unexpected size (" + size + ")");
			}
			this.flags = in1.ReadShort();
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000ADA1 File Offset: 0x00008FA1
		public void SetFlagByBit(int bitmask, bool enabled)
		{
			if (enabled)
			{
				this.flags |= (short)bitmask;
				return;
			}
			this.flags &= (short)(65535 ^ bitmask);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000ADCD File Offset: 0x00008FCD
		public bool GetFlagByBit(int bitmask)
		{
			return ((int)this.flags & bitmask) != 0;
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000ADE0 File Offset: 0x00008FE0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[FtPioGrbit ]\n");
			stringBuilder.Append("  size     = ").Append(2).Append("\n");
			stringBuilder.Append("  flags    = ").Append(HexDump.ToHex(this.flags)).Append("\n");
			stringBuilder.Append("[/FtPioGrbit ]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000AE53 File Offset: 0x00009053
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(8);
			out1.WriteShort(2);
			out1.WriteShort((int)this.flags);
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0000AE6F File Offset: 0x0000906F
		public override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600029F RID: 671 RVA: 0x0000AE72 File Offset: 0x00009072
		public override short Sid
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000AE78 File Offset: 0x00009078
		public override object Clone()
		{
			return new FtPioGrbitSubRecord
			{
				flags = this.flags
			};
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x0000AE98 File Offset: 0x00009098
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x0000AEA0 File Offset: 0x000090A0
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

		// Token: 0x040001BE RID: 446
		public const short sid = 8;

		// Token: 0x040001BF RID: 447
		public const short length = 2;

		// Token: 0x040001C0 RID: 448
		public static int AUTO_PICT_BIT = 1;

		// Token: 0x040001C1 RID: 449
		public static int DDE_BIT = 2;

		// Token: 0x040001C2 RID: 450
		public static int PRINT_CALC_BIT = 4;

		// Token: 0x040001C3 RID: 451
		public static int ICON_BIT = 8;

		// Token: 0x040001C4 RID: 452
		public static int CTL_BIT = 16;

		// Token: 0x040001C5 RID: 453
		public static int PRSTM_BIT = 32;

		// Token: 0x040001C6 RID: 454
		public static int CAMERA_BIT = 128;

		// Token: 0x040001C7 RID: 455
		public static int DEFAULT_SIZE_BIT = 256;

		// Token: 0x040001C8 RID: 456
		public static int AUTO_LOAD_BIT = 512;

		// Token: 0x040001C9 RID: 457
		private short flags;
	}
}

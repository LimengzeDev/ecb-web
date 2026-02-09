using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000FB RID: 251
	public class FtCblsSubRecord : SubRecord
	{
		// Token: 0x06000689 RID: 1673 RVA: 0x0001727F File Offset: 0x0001547F
		public FtCblsSubRecord()
		{
			this.reserved = new byte[20];
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x00017294 File Offset: 0x00015494
		public FtCblsSubRecord(ILittleEndianInput in1, int size)
		{
			if (size != 20)
			{
				throw new RecordFormatException("Unexpected size (" + size + ")");
			}
			byte[] buf = new byte[size];
			in1.ReadFully(buf);
			this.reserved = buf;
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x000172DC File Offset: 0x000154DC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[FtCbls ]").Append("\n");
			stringBuilder.Append("  size     = ").Append(this.DataSize).Append("\n");
			stringBuilder.Append("  reserved = ").Append(HexDump.ToHex(this.reserved)).Append("\n");
			stringBuilder.Append("[/FtCbls ]").Append("\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00017368 File Offset: 0x00015568
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(12);
			out1.WriteShort(this.reserved.Length);
			out1.Write(this.reserved);
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x0600068D RID: 1677 RVA: 0x0001738C File Offset: 0x0001558C
		public override int DataSize
		{
			get
			{
				return this.reserved.Length;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x00017396 File Offset: 0x00015596
		public override short Sid
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x0001739C File Offset: 0x0001559C
		public override object Clone()
		{
			FtCblsSubRecord ftCblsSubRecord = new FtCblsSubRecord();
			byte[] array = new byte[this.reserved.Length];
			Array.Copy(this.reserved, 0, array, 0, array.Length);
			ftCblsSubRecord.reserved = array;
			return ftCblsSubRecord;
		}

		// Token: 0x04000458 RID: 1112
		public const short sid = 12;

		// Token: 0x04000459 RID: 1113
		private const int ENCODED_SIZE = 20;

		// Token: 0x0400045A RID: 1114
		private byte[] reserved;
	}
}

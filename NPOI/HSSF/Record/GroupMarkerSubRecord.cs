using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002B9 RID: 697
	public class GroupMarkerSubRecord : SubRecord
	{
		// Token: 0x06001A69 RID: 6761 RVA: 0x0005CFF0 File Offset: 0x0005B1F0
		public GroupMarkerSubRecord()
		{
			this.reserved = GroupMarkerSubRecord.EMPTY_BYTE_ARRAY;
		}

		// Token: 0x06001A6A RID: 6762 RVA: 0x0005D004 File Offset: 0x0005B204
		public GroupMarkerSubRecord(ILittleEndianInput in1, int size)
		{
			byte[] buf = new byte[size];
			in1.ReadFully(buf);
			this.reserved = buf;
		}

		// Token: 0x06001A6B RID: 6763 RVA: 0x0005D02C File Offset: 0x0005B22C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string newLine = Environment.NewLine;
			stringBuilder.Append("[ftGmo]" + newLine);
			stringBuilder.Append("  reserved = ").Append(HexDump.ToHex(this.reserved)).Append(newLine);
			stringBuilder.Append("[/ftGmo]" + newLine);
			return stringBuilder.ToString();
		}

		// Token: 0x06001A6C RID: 6764 RVA: 0x0005D091 File Offset: 0x0005B291
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(6);
			out1.WriteShort(this.reserved.Length);
			out1.Write(this.reserved);
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06001A6D RID: 6765 RVA: 0x0005D0B4 File Offset: 0x0005B2B4
		public override int DataSize
		{
			get
			{
				return this.reserved.Length;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06001A6E RID: 6766 RVA: 0x0005D0BE File Offset: 0x0005B2BE
		public override short Sid
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x06001A6F RID: 6767 RVA: 0x0005D0C4 File Offset: 0x0005B2C4
		public override object Clone()
		{
			GroupMarkerSubRecord groupMarkerSubRecord = new GroupMarkerSubRecord();
			groupMarkerSubRecord.reserved = new byte[this.reserved.Length];
			for (int i = 0; i < this.reserved.Length; i++)
			{
				groupMarkerSubRecord.reserved[i] = this.reserved[i];
			}
			return groupMarkerSubRecord;
		}

		// Token: 0x04000F51 RID: 3921
		public const short sid = 6;

		// Token: 0x04000F52 RID: 3922
		private byte[] reserved;

		// Token: 0x04000F53 RID: 3923
		private static byte[] EMPTY_BYTE_ARRAY = new byte[0];
	}
}

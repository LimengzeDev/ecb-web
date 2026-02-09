using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002BC RID: 700
	public class NoteStructureSubRecord : SubRecord
	{
		// Token: 0x06001A82 RID: 6786 RVA: 0x0005D8C7 File Offset: 0x0005BAC7
		public NoteStructureSubRecord()
		{
			this.reserved = new byte[22];
		}

		// Token: 0x06001A83 RID: 6787 RVA: 0x0005D8DC File Offset: 0x0005BADC
		public NoteStructureSubRecord(ILittleEndianInput in1, int size)
		{
			if (size != 22)
			{
				throw new RecordFormatException("Unexpected size (" + size + ")");
			}
			byte[] buf = new byte[size];
			in1.ReadFully(buf);
			this.reserved = buf;
		}

		// Token: 0x06001A84 RID: 6788 RVA: 0x0005D924 File Offset: 0x0005BB24
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string newLine = Environment.NewLine;
			stringBuilder.Append("[ftNts ]" + newLine);
			stringBuilder.Append("  size     = ").Append(this.DataSize).Append(newLine);
			stringBuilder.Append("  reserved = ").Append(HexDump.ToHex(this.reserved)).Append(newLine);
			stringBuilder.Append("[/ftNts ]" + newLine);
			return stringBuilder.ToString();
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x0005D9A6 File Offset: 0x0005BBA6
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(13);
			out1.WriteShort(this.reserved.Length);
			out1.Write(this.reserved);
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06001A86 RID: 6790 RVA: 0x0005D9CA File Offset: 0x0005BBCA
		public override int DataSize
		{
			get
			{
				return this.reserved.Length;
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06001A87 RID: 6791 RVA: 0x0005D9D4 File Offset: 0x0005BBD4
		public override short Sid
		{
			get
			{
				return 13;
			}
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x0005D9D8 File Offset: 0x0005BBD8
		public override object Clone()
		{
			NoteStructureSubRecord noteStructureSubRecord = new NoteStructureSubRecord();
			byte[] array = new byte[this.reserved.Length];
			Array.Copy(this.reserved, 0, array, 0, array.Length);
			noteStructureSubRecord.reserved = array;
			return noteStructureSubRecord;
		}

		// Token: 0x04000F68 RID: 3944
		public const short sid = 13;

		// Token: 0x04000F69 RID: 3945
		private const int ENCODED_SIZE = 22;

		// Token: 0x04000F6A RID: 3946
		private byte[] reserved;
	}
}

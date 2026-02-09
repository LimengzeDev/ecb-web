using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000350 RID: 848
	public class NoteStructureSubRecord : SubRecord
	{
		// Token: 0x06001FC5 RID: 8133 RVA: 0x0005C0EE File Offset: 0x0005A2EE
		public NoteStructureSubRecord()
		{
			this.reserved = new byte[NoteStructureSubRecord.ENCODED_SIZE];
		}

		// Token: 0x06001FC6 RID: 8134 RVA: 0x0005C108 File Offset: 0x0005A308
		public NoteStructureSubRecord(LittleEndianInput in1, int size)
		{
			if (size != NoteStructureSubRecord.ENCODED_SIZE)
			{
				throw new RecordFormatException("Unexpected size (" + size + ")");
			}
			byte[] buf = new byte[size];
			in1.ReadFully(buf);
			this.reserved = buf;
		}

		// Token: 0x06001FC7 RID: 8135 RVA: 0x0005C154 File Offset: 0x0005A354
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

		// Token: 0x06001FC8 RID: 8136 RVA: 0x0005C1D6 File Offset: 0x0005A3D6
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(13);
			out1.WriteShort(this.reserved.Length);
			out1.Write(this.reserved);
		}

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x06001FC9 RID: 8137 RVA: 0x0005C1FA File Offset: 0x0005A3FA
		public override int DataSize
		{
			get
			{
				return this.reserved.Length;
			}
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x06001FCA RID: 8138 RVA: 0x0005C204 File Offset: 0x0005A404
		public override short Sid
		{
			get
			{
				return 13;
			}
		}

		// Token: 0x06001FCB RID: 8139 RVA: 0x0005C208 File Offset: 0x0005A408
		public override object Clone()
		{
			NoteStructureSubRecord noteStructureSubRecord = new NoteStructureSubRecord();
			byte[] array = new byte[this.reserved.Length];
			Array.Copy(this.reserved, 0, array, 0, array.Length);
			noteStructureSubRecord.reserved = array;
			return noteStructureSubRecord;
		}

		// Token: 0x04000F5E RID: 3934
		public const short sid = 13;

		// Token: 0x04000F5F RID: 3935
		private static int ENCODED_SIZE = 22;

		// Token: 0x04000F60 RID: 3936
		private byte[] reserved;
	}
}

using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000100 RID: 256
	public class GroupMarkerSubRecord : SubRecord
	{
		// Token: 0x06000928 RID: 2344 RVA: 0x00015D77 File Offset: 0x00013F77
		public GroupMarkerSubRecord()
		{
			this.reserved = GroupMarkerSubRecord.EMPTY_BYTE_ARRAY;
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x00015D8C File Offset: 0x00013F8C
		public GroupMarkerSubRecord(LittleEndianInput in1, int size)
		{
			byte[] buf = new byte[size];
			in1.ReadFully(buf);
			this.reserved = buf;
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x00015DB4 File Offset: 0x00013FB4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string newLine = Environment.NewLine;
			stringBuilder.Append("[ftGmo]" + newLine);
			stringBuilder.Append("  reserved = ").Append(HexDump.ToHex(this.reserved)).Append(newLine);
			stringBuilder.Append("[/ftGmo]" + newLine);
			return stringBuilder.ToString();
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x00015E19 File Offset: 0x00014019
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(6);
			out1.WriteShort(this.reserved.Length);
			out1.Write(this.reserved);
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x0600092C RID: 2348 RVA: 0x00015E3C File Offset: 0x0001403C
		public override int DataSize
		{
			get
			{
				return this.reserved.Length;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x00015E46 File Offset: 0x00014046
		public override short Sid
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x00015E4C File Offset: 0x0001404C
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

		// Token: 0x040003C3 RID: 963
		public const short sid = 6;

		// Token: 0x040003C4 RID: 964
		private byte[] reserved;

		// Token: 0x040003C5 RID: 965
		private static byte[] EMPTY_BYTE_ARRAY = new byte[0];
	}
}

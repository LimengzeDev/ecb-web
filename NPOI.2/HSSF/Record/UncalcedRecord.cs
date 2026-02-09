using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000BB RID: 187
	public class UncalcedRecord : Record
	{
		// Token: 0x06000633 RID: 1587 RVA: 0x0000DF44 File Offset: 0x0000C144
		public UncalcedRecord()
		{
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x0000DF4C File Offset: 0x0000C14C
		public UncalcedRecord(RecordInputStream in1)
		{
			in1.ReadShort();
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0000DF5B File Offset: 0x0000C15B
		public override short Sid
		{
			get
			{
				return 94;
			}
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0000DF60 File Offset: 0x0000C160
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[UNCALCED]\n");
			stringBuilder.Append("[/UNCALCED]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0000DF91 File Offset: 0x0000C191
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 94);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, 0);
			return this.RecordSize;
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x0000DFB6 File Offset: 0x0000C1B6
		public override int RecordSize
		{
			get
			{
				return UncalcedRecord.StaticRecordSize;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x0000DFBD File Offset: 0x0000C1BD
		public static int StaticRecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x040002B4 RID: 692
		public const short sid = 94;
	}
}

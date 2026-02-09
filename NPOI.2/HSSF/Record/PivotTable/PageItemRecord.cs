using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.PivotTable
{
	// Token: 0x020002C0 RID: 704
	public class PageItemRecord : StandardRecord
	{
		// Token: 0x060019C1 RID: 6593 RVA: 0x0004865A File Offset: 0x0004685A
		public PageItemRecord(RecordInputStream in1)
		{
			this.isxvi = (int)in1.ReadShort();
			this.isxvd = (int)in1.ReadShort();
			this.idObj = (int)in1.ReadShort();
		}

		// Token: 0x060019C2 RID: 6594 RVA: 0x00048686 File Offset: 0x00046886
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(this.isxvi);
			out1.WriteShort(this.isxvd);
			out1.WriteShort(this.idObj);
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x060019C3 RID: 6595 RVA: 0x000486AC File Offset: 0x000468AC
		protected override int DataSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x060019C4 RID: 6596 RVA: 0x000486AF File Offset: 0x000468AF
		public override short Sid
		{
			get
			{
				return PageItemRecord.sid;
			}
		}

		// Token: 0x060019C5 RID: 6597 RVA: 0x000486B8 File Offset: 0x000468B8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SXPI]\n");
			stringBuilder.Append("    .isxvi      =").Append(HexDump.ShortToHex(this.isxvi)).Append('\n');
			stringBuilder.Append("    .isxvd      =").Append(HexDump.ShortToHex(this.isxvd)).Append('\n');
			stringBuilder.Append("    .idObj      =").Append(HexDump.ShortToHex(this.idObj)).Append('\n');
			stringBuilder.Append("[/SXPI]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04000C2D RID: 3117
		public static short sid = 182;

		// Token: 0x04000C2E RID: 3118
		private int isxvi;

		// Token: 0x04000C2F RID: 3119
		private int isxvd;

		// Token: 0x04000C30 RID: 3120
		private int idObj;
	}
}

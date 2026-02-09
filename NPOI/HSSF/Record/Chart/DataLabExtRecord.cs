using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000053 RID: 83
	public class DataLabExtRecord : StandardRecord
	{
		// Token: 0x060001BE RID: 446 RVA: 0x0000943C File Offset: 0x0000763C
		public DataLabExtRecord(RecordInputStream in1)
		{
			this.rt = (int)in1.ReadShort();
			this.grbitFrt = (int)in1.ReadShort();
			in1.ReadFully(this.unused);
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001BF RID: 447 RVA: 0x00009474 File Offset: 0x00007674
		protected override int DataSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x00009478 File Offset: 0x00007678
		public override short Sid
		{
			get
			{
				return 2154;
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000947F File Offset: 0x0000767F
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.rt);
			out1.WriteShort(this.grbitFrt);
			out1.Write(this.unused);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x000094A8 File Offset: 0x000076A8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[DATALABEXT]\n");
			stringBuilder.Append("    .rt      =").Append(HexDump.ShortToHex(this.rt)).Append('\n');
			stringBuilder.Append("    .grbitFrt=").Append(HexDump.ShortToHex(this.grbitFrt)).Append('\n');
			stringBuilder.Append("    .unused  =").Append(HexDump.ToHex(this.unused)).Append('\n');
			stringBuilder.Append("[/DATALABEXT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0400016D RID: 365
		public const short sid = 2154;

		// Token: 0x0400016E RID: 366
		private int rt;

		// Token: 0x0400016F RID: 367
		private int grbitFrt;

		// Token: 0x04000170 RID: 368
		private byte[] unused = new byte[8];
	}
}

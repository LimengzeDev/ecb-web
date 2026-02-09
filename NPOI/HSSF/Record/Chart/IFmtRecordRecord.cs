using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200005D RID: 93
	public class IFmtRecordRecord : StandardRecord
	{
		// Token: 0x06000200 RID: 512 RVA: 0x00009C8F File Offset: 0x00007E8F
		public IFmtRecordRecord()
		{
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00009C97 File Offset: 0x00007E97
		public IFmtRecordRecord(RecordInputStream in1)
		{
			this.field_1_formatIndex = in1.ReadShort();
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00009CAC File Offset: 0x00007EAC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[IFMT]\n");
			stringBuilder.Append("    .formatIndex          = ").Append("0x").Append(HexDump.ToHex(this.FormatIndex)).Append(" (").Append(this.FormatIndex).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/IFMT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00009D2E File Offset: 0x00007F2E
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_formatIndex);
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000204 RID: 516 RVA: 0x00009D3C File Offset: 0x00007F3C
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000205 RID: 517 RVA: 0x00009D3F File Offset: 0x00007F3F
		public override short Sid
		{
			get
			{
				return 4174;
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00009D48 File Offset: 0x00007F48
		public override object Clone()
		{
			return new IFmtRecordRecord
			{
				field_1_formatIndex = this.field_1_formatIndex
			};
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000207 RID: 519 RVA: 0x00009D68 File Offset: 0x00007F68
		// (set) Token: 0x06000208 RID: 520 RVA: 0x00009D70 File Offset: 0x00007F70
		public short FormatIndex
		{
			get
			{
				return this.field_1_formatIndex;
			}
			set
			{
				this.field_1_formatIndex = value;
			}
		}

		// Token: 0x04000189 RID: 393
		public const short sid = 4174;

		// Token: 0x0400018A RID: 394
		private short field_1_formatIndex;
	}
}

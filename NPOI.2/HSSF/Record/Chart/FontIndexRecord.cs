using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200014A RID: 330
	public class FontIndexRecord : StandardRecord
	{
		// Token: 0x06000BB2 RID: 2994 RVA: 0x0001C3E3 File Offset: 0x0001A5E3
		public FontIndexRecord()
		{
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0001C3EB File Offset: 0x0001A5EB
		public FontIndexRecord(RecordInputStream in1)
		{
			this.field_1_fontIndex = in1.ReadShort();
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x0001C400 File Offset: 0x0001A600
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[FONTX]\n");
			stringBuilder.Append("    .fontIndex            = ").Append("0x").Append(HexDump.ToHex(this.FontIndex)).Append(" (").Append(this.FontIndex).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/FONTX]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0001C482 File Offset: 0x0001A682
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_fontIndex);
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000BB6 RID: 2998 RVA: 0x0001C490 File Offset: 0x0001A690
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000BB7 RID: 2999 RVA: 0x0001C493 File Offset: 0x0001A693
		public override short Sid
		{
			get
			{
				return 4134;
			}
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x0001C49C File Offset: 0x0001A69C
		public override object Clone()
		{
			return new FontIndexRecord
			{
				field_1_fontIndex = this.field_1_fontIndex
			};
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x0001C4BC File Offset: 0x0001A6BC
		// (set) Token: 0x06000BBA RID: 3002 RVA: 0x0001C4C4 File Offset: 0x0001A6C4
		public short FontIndex
		{
			get
			{
				return this.field_1_fontIndex;
			}
			set
			{
				this.field_1_fontIndex = value;
			}
		}

		// Token: 0x04000466 RID: 1126
		public const short sid = 4134;

		// Token: 0x04000467 RID: 1127
		private short field_1_fontIndex;
	}
}

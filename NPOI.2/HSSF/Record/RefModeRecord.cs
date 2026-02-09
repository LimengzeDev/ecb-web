using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200001E RID: 30
	public class RefModeRecord : Record
	{
		// Token: 0x060000FC RID: 252 RVA: 0x00003AD1 File Offset: 0x00001CD1
		public RefModeRecord()
		{
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00003AD9 File Offset: 0x00001CD9
		public RefModeRecord(RecordInputStream in1)
		{
			this.field_1_mode = in1.ReadShort();
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000FE RID: 254 RVA: 0x00003AED File Offset: 0x00001CED
		// (set) Token: 0x060000FF RID: 255 RVA: 0x00003AF5 File Offset: 0x00001CF5
		public short Mode
		{
			get
			{
				return this.field_1_mode;
			}
			set
			{
				this.field_1_mode = value;
			}
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00003B00 File Offset: 0x00001D00
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[REFMODE]\n");
			stringBuilder.Append("    .mode           = ").Append(StringUtil.ToHexString(this.Mode)).Append("\n");
			stringBuilder.Append("[/REFMODE]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00003B57 File Offset: 0x00001D57
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 15);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.Mode);
			return this.RecordSize;
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00003B81 File Offset: 0x00001D81
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00003B84 File Offset: 0x00001D84
		public override short Sid
		{
			get
			{
				return 15;
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00003B88 File Offset: 0x00001D88
		public override object Clone()
		{
			return new RefModeRecord
			{
				field_1_mode = this.field_1_mode
			};
		}

		// Token: 0x040000A4 RID: 164
		public const short sid = 15;

		// Token: 0x040000A5 RID: 165
		public const short USE_A1_MODE = 1;

		// Token: 0x040000A6 RID: 166
		public const short USE_R1C1_MODE = 0;

		// Token: 0x040000A7 RID: 167
		private short field_1_mode;
	}
}

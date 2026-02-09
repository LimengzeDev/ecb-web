using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.PivotTable
{
	// Token: 0x020003C1 RID: 961
	public class ViewFieldsRecord : StandardRecord
	{
		// Token: 0x060022F7 RID: 8951 RVA: 0x00067698 File Offset: 0x00065898
		public ViewFieldsRecord(RecordInputStream in1)
		{
			this.sxaxis = (int)in1.ReadShort();
			this.cSub = (int)in1.ReadShort();
			this.grbitSub = (int)in1.ReadShort();
			this.cItm = (int)in1.ReadShort();
			int num = (int)in1.ReadShort();
			if (num != ViewFieldsRecord.STRING_NOT_PRESENT_LEN)
			{
				this.name = in1.ReadCompressedUnicode(num);
			}
		}

		// Token: 0x060022F8 RID: 8952 RVA: 0x000676F8 File Offset: 0x000658F8
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(this.sxaxis);
			out1.WriteShort(this.cSub);
			out1.WriteShort(this.grbitSub);
			out1.WriteShort(this.cItm);
			if (this.name != null)
			{
				StringUtil.WriteUnicodeString(out1, this.name);
				return;
			}
			out1.WriteShort(ViewFieldsRecord.STRING_NOT_PRESENT_LEN);
		}

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x060022F9 RID: 8953 RVA: 0x00067758 File Offset: 0x00065958
		protected override int DataSize
		{
			get
			{
				int num = 0;
				if (this.name != null)
				{
					num = this.name.Length;
				}
				return 10 + num;
			}
		}

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x060022FA RID: 8954 RVA: 0x0006777F File Offset: 0x0006597F
		public override short Sid
		{
			get
			{
				return ViewFieldsRecord.sid;
			}
		}

		// Token: 0x060022FB RID: 8955 RVA: 0x00067788 File Offset: 0x00065988
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SXVD]\n");
			stringBuilder.Append("    .sxaxis    = ").Append(HexDump.ShortToHex(this.sxaxis)).Append('\n');
			stringBuilder.Append("    .cSub      = ").Append(HexDump.ShortToHex(this.cSub)).Append('\n');
			stringBuilder.Append("    .grbitSub  = ").Append(HexDump.ShortToHex(this.grbitSub)).Append('\n');
			stringBuilder.Append("    .cItm      = ").Append(HexDump.ShortToHex(this.cItm)).Append('\n');
			stringBuilder.Append("    .name      = ").Append(this.name).Append('\n');
			stringBuilder.Append("[/SXVD]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04001079 RID: 4217
		public static short sid = 177;

		// Token: 0x0400107A RID: 4218
		private static int STRING_NOT_PRESENT_LEN = -1;

		// Token: 0x0400107B RID: 4219
		private int sxaxis;

		// Token: 0x0400107C RID: 4220
		private int cSub;

		// Token: 0x0400107D RID: 4221
		private int grbitSub;

		// Token: 0x0400107E RID: 4222
		private int cItm;

		// Token: 0x0400107F RID: 4223
		private string name;

		// Token: 0x020003C2 RID: 962
		private static class Axis
		{
			// Token: 0x04001080 RID: 4224
			public static int NO_AXIS = 0;

			// Token: 0x04001081 RID: 4225
			public static int ROW = 1;

			// Token: 0x04001082 RID: 4226
			public static int COLUMN = 2;

			// Token: 0x04001083 RID: 4227
			public static int PAGE = 4;

			// Token: 0x04001084 RID: 4228
			public static int DATA = 8;
		}
	}
}

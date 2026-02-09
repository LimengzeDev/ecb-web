using System;
using System.Text;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000299 RID: 665
	public class PrintGridlinesRecord : StandardRecord
	{
		// Token: 0x060017ED RID: 6125 RVA: 0x000432C8 File Offset: 0x000414C8
		public PrintGridlinesRecord()
		{
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x000432D0 File Offset: 0x000414D0
		public PrintGridlinesRecord(RecordInputStream in1)
		{
			this.field_1_print_gridlines = in1.ReadShort();
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x060017EF RID: 6127 RVA: 0x000432E4 File Offset: 0x000414E4
		// (set) Token: 0x060017F0 RID: 6128 RVA: 0x000432EF File Offset: 0x000414EF
		public bool PrintGridlines
		{
			get
			{
				return this.field_1_print_gridlines == 1;
			}
			set
			{
				if (value)
				{
					this.field_1_print_gridlines = 1;
					return;
				}
				this.field_1_print_gridlines = 0;
			}
		}

		// Token: 0x060017F1 RID: 6129 RVA: 0x00043304 File Offset: 0x00041504
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PRINTGRIDLINES]\n");
			stringBuilder.Append("    .printgridlines = ").Append(this.PrintGridlines).Append("\n");
			stringBuilder.Append("[/PRINTGRIDLINES]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060017F2 RID: 6130 RVA: 0x00043356 File Offset: 0x00041556
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_print_gridlines);
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x060017F3 RID: 6131 RVA: 0x00043364 File Offset: 0x00041564
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x060017F4 RID: 6132 RVA: 0x00043367 File Offset: 0x00041567
		public override short Sid
		{
			get
			{
				return 43;
			}
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x0004336C File Offset: 0x0004156C
		public override object Clone()
		{
			return new PrintGridlinesRecord
			{
				field_1_print_gridlines = this.field_1_print_gridlines
			};
		}

		// Token: 0x04000B6A RID: 2922
		public const short sid = 43;

		// Token: 0x04000B6B RID: 2923
		private short field_1_print_gridlines;
	}
}

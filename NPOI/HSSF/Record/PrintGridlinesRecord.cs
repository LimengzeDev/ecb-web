using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000296 RID: 662
	public class PrintGridlinesRecord : StandardRecord
	{
		// Token: 0x060018BA RID: 6330 RVA: 0x00057A93 File Offset: 0x00055C93
		public PrintGridlinesRecord()
		{
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x00057A9B File Offset: 0x00055C9B
		public PrintGridlinesRecord(RecordInputStream in1)
		{
			this.field_1_print_gridlines = in1.ReadShort();
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x060018BC RID: 6332 RVA: 0x00057AAF File Offset: 0x00055CAF
		// (set) Token: 0x060018BD RID: 6333 RVA: 0x00057ABA File Offset: 0x00055CBA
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

		// Token: 0x060018BE RID: 6334 RVA: 0x00057AD0 File Offset: 0x00055CD0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PRINTGRIDLINES]\n");
			stringBuilder.Append("    .printgridlines = ").Append(this.PrintGridlines).Append("\n");
			stringBuilder.Append("[/PRINTGRIDLINES]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060018BF RID: 6335 RVA: 0x00057B22 File Offset: 0x00055D22
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_print_gridlines);
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x060018C0 RID: 6336 RVA: 0x00057B30 File Offset: 0x00055D30
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x060018C1 RID: 6337 RVA: 0x00057B33 File Offset: 0x00055D33
		public override short Sid
		{
			get
			{
				return 43;
			}
		}

		// Token: 0x060018C2 RID: 6338 RVA: 0x00057B38 File Offset: 0x00055D38
		public override object Clone()
		{
			return new PrintGridlinesRecord
			{
				field_1_print_gridlines = this.field_1_print_gridlines
			};
		}

		// Token: 0x04000E85 RID: 3717
		public const short sid = 43;

		// Token: 0x04000E86 RID: 3718
		private short field_1_print_gridlines;
	}
}

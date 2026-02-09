using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002AC RID: 684
	public class ScenarioProtectRecord : StandardRecord
	{
		// Token: 0x060019CF RID: 6607 RVA: 0x0005B178 File Offset: 0x00059378
		public ScenarioProtectRecord()
		{
		}

		// Token: 0x060019D0 RID: 6608 RVA: 0x0005B180 File Offset: 0x00059380
		public ScenarioProtectRecord(RecordInputStream in1)
		{
			this.field_1_protect = in1.ReadShort();
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x060019D1 RID: 6609 RVA: 0x0005B194 File Offset: 0x00059394
		// (set) Token: 0x060019D2 RID: 6610 RVA: 0x0005B19F File Offset: 0x0005939F
		public bool Protect
		{
			get
			{
				return this.field_1_protect == 1;
			}
			set
			{
				if (value)
				{
					this.field_1_protect = 1;
					return;
				}
				this.field_1_protect = 0;
			}
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x060019D3 RID: 6611 RVA: 0x0005B1B3 File Offset: 0x000593B3
		public override short Sid
		{
			get
			{
				return 221;
			}
		}

		// Token: 0x060019D4 RID: 6612 RVA: 0x0005B1BC File Offset: 0x000593BC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SCENARIOPROTECT]\n");
			stringBuilder.Append("    .protect         = ").Append(this.Protect).Append("\n");
			stringBuilder.Append("[/SCENARIOPROTECT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060019D5 RID: 6613 RVA: 0x0005B20E File Offset: 0x0005940E
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_protect);
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x060019D6 RID: 6614 RVA: 0x0005B21C File Offset: 0x0005941C
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x060019D7 RID: 6615 RVA: 0x0005B220 File Offset: 0x00059420
		public override object Clone()
		{
			return new ScenarioProtectRecord
			{
				field_1_protect = this.field_1_protect
			};
		}

		// Token: 0x04000EEE RID: 3822
		public const short sid = 221;

		// Token: 0x04000EEF RID: 3823
		private short field_1_protect;
	}
}

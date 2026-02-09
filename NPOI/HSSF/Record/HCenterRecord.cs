using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200026B RID: 619
	public class HCenterRecord : StandardRecord
	{
		// Token: 0x06001711 RID: 5905 RVA: 0x000523E4 File Offset: 0x000505E4
		public HCenterRecord()
		{
		}

		// Token: 0x06001712 RID: 5906 RVA: 0x000523EC File Offset: 0x000505EC
		public HCenterRecord(RecordInputStream in1)
		{
			this.field_1_hcenter = in1.ReadShort();
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06001713 RID: 5907 RVA: 0x00052400 File Offset: 0x00050600
		// (set) Token: 0x06001714 RID: 5908 RVA: 0x0005240B File Offset: 0x0005060B
		public bool HCenter
		{
			get
			{
				return this.field_1_hcenter == 1;
			}
			set
			{
				if (value)
				{
					this.field_1_hcenter = 1;
					return;
				}
				this.field_1_hcenter = 0;
			}
		}

		// Token: 0x06001715 RID: 5909 RVA: 0x00052420 File Offset: 0x00050620
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[HCENTER]\n");
			stringBuilder.Append("    .hcenter        = ").Append(this.HCenter).Append("\n");
			stringBuilder.Append("[/HCENTER]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001716 RID: 5910 RVA: 0x00052472 File Offset: 0x00050672
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_hcenter);
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06001717 RID: 5911 RVA: 0x00052480 File Offset: 0x00050680
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06001718 RID: 5912 RVA: 0x00052483 File Offset: 0x00050683
		public override short Sid
		{
			get
			{
				return 131;
			}
		}

		// Token: 0x06001719 RID: 5913 RVA: 0x0005248C File Offset: 0x0005068C
		public override object Clone()
		{
			return new HCenterRecord
			{
				field_1_hcenter = this.field_1_hcenter
			};
		}

		// Token: 0x04000D90 RID: 3472
		public const short sid = 131;

		// Token: 0x04000D91 RID: 3473
		private short field_1_hcenter;
	}
}

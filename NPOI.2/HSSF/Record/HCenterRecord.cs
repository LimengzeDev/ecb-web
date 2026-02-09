using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020003C5 RID: 965
	public class HCenterRecord : Record
	{
		// Token: 0x0600230C RID: 8972 RVA: 0x00067A3B File Offset: 0x00065C3B
		public HCenterRecord()
		{
		}

		// Token: 0x0600230D RID: 8973 RVA: 0x00067A43 File Offset: 0x00065C43
		public HCenterRecord(RecordInputStream in1)
		{
			this.field_1_hcenter = in1.ReadShort();
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x0600230E RID: 8974 RVA: 0x00067A57 File Offset: 0x00065C57
		// (set) Token: 0x0600230F RID: 8975 RVA: 0x00067A62 File Offset: 0x00065C62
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

		// Token: 0x06002310 RID: 8976 RVA: 0x00067A78 File Offset: 0x00065C78
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[HCENTER]\n");
			stringBuilder.Append("    .hcenter        = ").Append(this.HCenter).Append("\n");
			stringBuilder.Append("[/HCENTER]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06002311 RID: 8977 RVA: 0x00067ACA File Offset: 0x00065CCA
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 131);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.field_1_hcenter);
			return this.RecordSize;
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06002312 RID: 8978 RVA: 0x00067AF7 File Offset: 0x00065CF7
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x06002313 RID: 8979 RVA: 0x00067AFA File Offset: 0x00065CFA
		public override short Sid
		{
			get
			{
				return 131;
			}
		}

		// Token: 0x06002314 RID: 8980 RVA: 0x00067B04 File Offset: 0x00065D04
		public override object Clone()
		{
			return new HCenterRecord
			{
				field_1_hcenter = this.field_1_hcenter
			};
		}

		// Token: 0x04001087 RID: 4231
		public const short sid = 131;

		// Token: 0x04001088 RID: 4232
		private short field_1_hcenter;
	}
}

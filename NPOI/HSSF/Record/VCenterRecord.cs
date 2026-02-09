using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002CA RID: 714
	public class VCenterRecord : StandardRecord
	{
		// Token: 0x06001B32 RID: 6962 RVA: 0x0005FE08 File Offset: 0x0005E008
		public VCenterRecord()
		{
		}

		// Token: 0x06001B33 RID: 6963 RVA: 0x0005FE10 File Offset: 0x0005E010
		public VCenterRecord(RecordInputStream in1)
		{
			this.field_1_vcenter = in1.ReadShort();
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06001B34 RID: 6964 RVA: 0x0005FE24 File Offset: 0x0005E024
		// (set) Token: 0x06001B35 RID: 6965 RVA: 0x0005FE2F File Offset: 0x0005E02F
		public bool VCenter
		{
			get
			{
				return this.field_1_vcenter == 1;
			}
			set
			{
				if (value)
				{
					this.field_1_vcenter = 1;
					return;
				}
				this.field_1_vcenter = 0;
			}
		}

		// Token: 0x06001B36 RID: 6966 RVA: 0x0005FE44 File Offset: 0x0005E044
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[VCENTER]\n");
			stringBuilder.Append("    .vcenter        = ").Append(this.VCenter).Append("\n");
			stringBuilder.Append("[/VCENTER]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001B37 RID: 6967 RVA: 0x0005FE96 File Offset: 0x0005E096
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_vcenter);
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06001B38 RID: 6968 RVA: 0x0005FEA4 File Offset: 0x0005E0A4
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06001B39 RID: 6969 RVA: 0x0005FEA7 File Offset: 0x0005E0A7
		public override short Sid
		{
			get
			{
				return 132;
			}
		}

		// Token: 0x06001B3A RID: 6970 RVA: 0x0005FEB0 File Offset: 0x0005E0B0
		public override object Clone()
		{
			return new VCenterRecord
			{
				field_1_vcenter = this.field_1_vcenter
			};
		}

		// Token: 0x04000FCB RID: 4043
		public const short sid = 132;

		// Token: 0x04000FCC RID: 4044
		private short field_1_vcenter;
	}
}

using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002A6 RID: 678
	public class RefModeRecord : StandardRecord
	{
		// Token: 0x06001971 RID: 6513 RVA: 0x0005A641 File Offset: 0x00058841
		public RefModeRecord()
		{
		}

		// Token: 0x06001972 RID: 6514 RVA: 0x0005A649 File Offset: 0x00058849
		public RefModeRecord(RecordInputStream in1)
		{
			this.field_1_mode = in1.ReadShort();
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06001973 RID: 6515 RVA: 0x0005A65D File Offset: 0x0005885D
		// (set) Token: 0x06001974 RID: 6516 RVA: 0x0005A665 File Offset: 0x00058865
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

		// Token: 0x06001975 RID: 6517 RVA: 0x0005A670 File Offset: 0x00058870
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[REFMODE]\n");
			stringBuilder.Append("    .mode           = ").Append(StringUtil.ToHexString(this.Mode)).Append("\n");
			stringBuilder.Append("[/REFMODE]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06001976 RID: 6518 RVA: 0x0005A6C7 File Offset: 0x000588C7
		public override short Sid
		{
			get
			{
				return 15;
			}
		}

		// Token: 0x06001977 RID: 6519 RVA: 0x0005A6CC File Offset: 0x000588CC
		public override object Clone()
		{
			return new RefModeRecord
			{
				field_1_mode = this.field_1_mode
			};
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06001978 RID: 6520 RVA: 0x0005A6EC File Offset: 0x000588EC
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06001979 RID: 6521 RVA: 0x0005A6EF File Offset: 0x000588EF
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.Mode);
		}

		// Token: 0x04000EC8 RID: 3784
		public const short sid = 15;

		// Token: 0x04000EC9 RID: 3785
		public const short USE_A1_MODE = 1;

		// Token: 0x04000ECA RID: 3786
		public const short USE_R1C1_MODE = 0;

		// Token: 0x04000ECB RID: 3787
		private short field_1_mode;
	}
}

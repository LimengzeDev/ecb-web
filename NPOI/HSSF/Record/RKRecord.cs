using System;
using System.Text;
using NPOI.HSSF.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002A9 RID: 681
	public class RKRecord : CellRecord
	{
		// Token: 0x0600198E RID: 6542 RVA: 0x0005A89C File Offset: 0x00058A9C
		public RKRecord()
		{
		}

		// Token: 0x0600198F RID: 6543 RVA: 0x0005A8A4 File Offset: 0x00058AA4
		public RKRecord(RecordInputStream in1) : base(in1)
		{
			this.field_4_rk_number = in1.ReadInt();
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06001990 RID: 6544 RVA: 0x0005A8B9 File Offset: 0x00058AB9
		public int RKField
		{
			get
			{
				return this.field_4_rk_number;
			}
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06001991 RID: 6545 RVA: 0x0005A8C1 File Offset: 0x00058AC1
		public short RKType
		{
			get
			{
				return (short)(this.field_4_rk_number & 3);
			}
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06001992 RID: 6546 RVA: 0x0005A8CC File Offset: 0x00058ACC
		public double RKNumber
		{
			get
			{
				return RKUtil.DecodeNumber(this.field_4_rk_number);
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06001993 RID: 6547 RVA: 0x0005A8D9 File Offset: 0x00058AD9
		protected override string RecordName
		{
			get
			{
				return "RK";
			}
		}

		// Token: 0x06001994 RID: 6548 RVA: 0x0005A8E0 File Offset: 0x00058AE0
		protected override void AppendValueText(StringBuilder sb)
		{
			sb.Append("  .value= ").Append(this.RKNumber);
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x0005A8F9 File Offset: 0x00058AF9
		protected override void SerializeValue(ILittleEndianOutput out1)
		{
			out1.WriteInt(this.field_4_rk_number);
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06001996 RID: 6550 RVA: 0x0005A907 File Offset: 0x00058B07
		protected override int ValueDataSize
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06001997 RID: 6551 RVA: 0x0005A90A File Offset: 0x00058B0A
		public override short Sid
		{
			get
			{
				return 638;
			}
		}

		// Token: 0x06001998 RID: 6552 RVA: 0x0005A914 File Offset: 0x00058B14
		public new object Clone()
		{
			RKRecord rkrecord = new RKRecord();
			base.CopyBaseFields(rkrecord);
			rkrecord.field_4_rk_number = this.field_4_rk_number;
			return rkrecord;
		}

		// Token: 0x04000ED1 RID: 3793
		public const short sid = 638;

		// Token: 0x04000ED2 RID: 3794
		public const short RK_IEEE_NUMBER = 0;

		// Token: 0x04000ED3 RID: 3795
		public const short RK_IEEE_NUMBER_TIMES_100 = 1;

		// Token: 0x04000ED4 RID: 3796
		public const short RK_INTEGER = 2;

		// Token: 0x04000ED5 RID: 3797
		public const short RK_INTEGER_TIMES_100 = 3;

		// Token: 0x04000ED6 RID: 3798
		private int field_4_rk_number;
	}
}

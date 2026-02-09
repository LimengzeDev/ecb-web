using System;
using System.Text;
using NPOI.HSSF.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x020003E9 RID: 1001
	public class RKRecord : CellRecord
	{
		// Token: 0x06002429 RID: 9257 RVA: 0x0006C95A File Offset: 0x0006AB5A
		public RKRecord()
		{
		}

		// Token: 0x0600242A RID: 9258 RVA: 0x0006C962 File Offset: 0x0006AB62
		public RKRecord(RecordInputStream in1) : base(in1)
		{
			this.field_4_rk_number = in1.ReadInt();
		}

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x0600242B RID: 9259 RVA: 0x0006C977 File Offset: 0x0006AB77
		public int RKField
		{
			get
			{
				return this.field_4_rk_number;
			}
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x0600242C RID: 9260 RVA: 0x0006C97F File Offset: 0x0006AB7F
		public short RKType
		{
			get
			{
				return (short)(this.field_4_rk_number & 3);
			}
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x0600242D RID: 9261 RVA: 0x0006C98A File Offset: 0x0006AB8A
		public double RKNumber
		{
			get
			{
				return RKUtil.DecodeNumber(this.field_4_rk_number);
			}
		}

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x0600242E RID: 9262 RVA: 0x0006C997 File Offset: 0x0006AB97
		protected override string RecordName
		{
			get
			{
				return "RK";
			}
		}

		// Token: 0x0600242F RID: 9263 RVA: 0x0006C99E File Offset: 0x0006AB9E
		protected override void AppendValueText(StringBuilder sb)
		{
			sb.Append("  .value= ").Append(this.RKNumber);
		}

		// Token: 0x06002430 RID: 9264 RVA: 0x0006C9B7 File Offset: 0x0006ABB7
		protected override void SerializeValue(LittleEndianOutput out1)
		{
			out1.WriteInt(this.field_4_rk_number);
		}

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x06002431 RID: 9265 RVA: 0x0006C9C5 File Offset: 0x0006ABC5
		protected override int ValueDataSize
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x06002432 RID: 9266 RVA: 0x0006C9C8 File Offset: 0x0006ABC8
		public override short Sid
		{
			get
			{
				return 638;
			}
		}

		// Token: 0x06002433 RID: 9267 RVA: 0x0006C9D0 File Offset: 0x0006ABD0
		public new object Clone()
		{
			RKRecord rkrecord = new RKRecord();
			base.CopyBaseFields(rkrecord);
			rkrecord.field_4_rk_number = this.field_4_rk_number;
			return rkrecord;
		}

		// Token: 0x04001111 RID: 4369
		public const short sid = 638;

		// Token: 0x04001112 RID: 4370
		public static short RK_IEEE_NUMBER = 0;

		// Token: 0x04001113 RID: 4371
		public static short RK_IEEE_NUMBER_TIMES_100 = 1;

		// Token: 0x04001114 RID: 4372
		public static short RK_INTEGER = 2;

		// Token: 0x04001115 RID: 4373
		public static short RK_INTEGER_TIMES_100 = 3;

		// Token: 0x04001116 RID: 4374
		private int field_4_rk_number;
	}
}

using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200024A RID: 586
	public class DeltaRecord : StandardRecord
	{
		// Token: 0x06001510 RID: 5392 RVA: 0x0004CD6C File Offset: 0x0004AF6C
		public DeltaRecord(double maxChange)
		{
			this.field_1_max_change = maxChange;
		}

		// Token: 0x06001511 RID: 5393 RVA: 0x0004CD7B File Offset: 0x0004AF7B
		public DeltaRecord(RecordInputStream in1)
		{
			this.field_1_max_change = in1.ReadDouble();
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06001512 RID: 5394 RVA: 0x0004CD8F File Offset: 0x0004AF8F
		// (set) Token: 0x06001513 RID: 5395 RVA: 0x0004CD97 File Offset: 0x0004AF97
		public double MaxChange
		{
			get
			{
				return this.field_1_max_change;
			}
			set
			{
				this.field_1_max_change = value;
			}
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x0004CDA0 File Offset: 0x0004AFA0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[DELTA]\n");
			stringBuilder.Append("    .maxChange      = ").Append(this.MaxChange).Append("\n");
			stringBuilder.Append("[/DELTA]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x0004CDF2 File Offset: 0x0004AFF2
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteDouble(this.MaxChange);
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06001516 RID: 5398 RVA: 0x0004CE00 File Offset: 0x0004B000
		protected override int DataSize
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06001517 RID: 5399 RVA: 0x0004CE03 File Offset: 0x0004B003
		public override short Sid
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x06001518 RID: 5400 RVA: 0x0004CE07 File Offset: 0x0004B007
		public override object Clone()
		{
			return this;
		}

		// Token: 0x04000BC1 RID: 3009
		public const short sid = 16;

		// Token: 0x04000BC2 RID: 3010
		public const double DEFAULT_VALUE = 0.001;

		// Token: 0x04000BC3 RID: 3011
		private double field_1_max_change;
	}
}

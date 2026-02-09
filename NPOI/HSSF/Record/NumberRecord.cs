using System;
using System.Text;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000284 RID: 644
	public class NumberRecord : CellRecord
	{
		// Token: 0x0600183B RID: 6203 RVA: 0x00055995 File Offset: 0x00053B95
		public NumberRecord()
		{
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x0005599D File Offset: 0x00053B9D
		public NumberRecord(RecordInputStream in1) : base(in1)
		{
			this.field_4_value = in1.ReadDouble();
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x0600183D RID: 6205 RVA: 0x000559B2 File Offset: 0x00053BB2
		protected override string RecordName
		{
			get
			{
				return "NUMBER";
			}
		}

		// Token: 0x0600183E RID: 6206 RVA: 0x000559B9 File Offset: 0x00053BB9
		protected override void AppendValueText(StringBuilder sb)
		{
			sb.Append("  .value= ").Append(NumberToTextConverter.ToText(this.field_4_value));
		}

		// Token: 0x0600183F RID: 6207 RVA: 0x000559D7 File Offset: 0x00053BD7
		protected override void SerializeValue(ILittleEndianOutput out1)
		{
			out1.WriteDouble(this.Value);
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06001840 RID: 6208 RVA: 0x000559E5 File Offset: 0x00053BE5
		protected override int ValueDataSize
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06001841 RID: 6209 RVA: 0x000559E8 File Offset: 0x00053BE8
		// (set) Token: 0x06001842 RID: 6210 RVA: 0x000559F0 File Offset: 0x00053BF0
		public double Value
		{
			get
			{
				return this.field_4_value;
			}
			set
			{
				this.field_4_value = value;
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06001843 RID: 6211 RVA: 0x000559F9 File Offset: 0x00053BF9
		public override short Sid
		{
			get
			{
				return 515;
			}
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x00055A00 File Offset: 0x00053C00
		public override object Clone()
		{
			NumberRecord numberRecord = new NumberRecord();
			base.CopyBaseFields(numberRecord);
			numberRecord.field_4_value = this.field_4_value;
			return numberRecord;
		}

		// Token: 0x04000E22 RID: 3618
		public const short sid = 515;

		// Token: 0x04000E23 RID: 3619
		private double field_4_value;
	}
}

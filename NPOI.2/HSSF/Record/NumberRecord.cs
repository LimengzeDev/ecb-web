using System;
using System.Text;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000077 RID: 119
	public class NumberRecord : CellRecord
	{
		// Token: 0x060003BE RID: 958 RVA: 0x000095CD File Offset: 0x000077CD
		public NumberRecord()
		{
		}

		// Token: 0x060003BF RID: 959 RVA: 0x000095D5 File Offset: 0x000077D5
		public NumberRecord(RecordInputStream in1) : base(in1)
		{
			this.field_4_value = in1.ReadDouble();
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x000095EA File Offset: 0x000077EA
		protected override string RecordName
		{
			get
			{
				return "NUMBER";
			}
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x000095F1 File Offset: 0x000077F1
		protected override void AppendValueText(StringBuilder sb)
		{
			sb.Append("  .value= ").Append(this.field_4_value.ToString());
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x0000960F File Offset: 0x0000780F
		protected override void SerializeValue(LittleEndianOutput out1)
		{
			out1.WriteDouble(this.Value);
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x0000961D File Offset: 0x0000781D
		protected override int ValueDataSize
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x00009620 File Offset: 0x00007820
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x00009628 File Offset: 0x00007828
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

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x00009631 File Offset: 0x00007831
		public override short Sid
		{
			get
			{
				return 515;
			}
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00009638 File Offset: 0x00007838
		public override object Clone()
		{
			NumberRecord numberRecord = new NumberRecord();
			base.CopyBaseFields(numberRecord);
			numberRecord.field_4_value = this.field_4_value;
			return numberRecord;
		}

		// Token: 0x040001B5 RID: 437
		public const short sid = 515;

		// Token: 0x040001B6 RID: 438
		private double field_4_value;
	}
}

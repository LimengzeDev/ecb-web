using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000278 RID: 632
	[Serializable]
	public class LabelSSTRecord : CellRecord
	{
		// Token: 0x060017A5 RID: 6053 RVA: 0x00053FA6 File Offset: 0x000521A6
		public LabelSSTRecord()
		{
		}

		// Token: 0x060017A6 RID: 6054 RVA: 0x00053FAE File Offset: 0x000521AE
		public LabelSSTRecord(RecordInputStream in1) : base(in1)
		{
			this.field_4_sst_index = in1.ReadInt();
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x060017A7 RID: 6055 RVA: 0x00053FC3 File Offset: 0x000521C3
		protected override string RecordName
		{
			get
			{
				return "LABELSST";
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x060017A8 RID: 6056 RVA: 0x00053FCA File Offset: 0x000521CA
		// (set) Token: 0x060017A9 RID: 6057 RVA: 0x00053FD2 File Offset: 0x000521D2
		public int SSTIndex
		{
			get
			{
				return this.field_4_sst_index;
			}
			set
			{
				this.field_4_sst_index = value;
			}
		}

		// Token: 0x060017AA RID: 6058 RVA: 0x00053FDB File Offset: 0x000521DB
		protected override void AppendValueText(StringBuilder sb)
		{
			sb.Append("  .sstIndex = ");
			sb.Append(HexDump.ShortToHex(this.SSTIndex));
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x00053FFB File Offset: 0x000521FB
		protected override void SerializeValue(ILittleEndianOutput out1)
		{
			out1.WriteInt(this.SSTIndex);
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x060017AC RID: 6060 RVA: 0x00054009 File Offset: 0x00052209
		protected override int ValueDataSize
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x060017AD RID: 6061 RVA: 0x0005400C File Offset: 0x0005220C
		public override short Sid
		{
			get
			{
				return 253;
			}
		}

		// Token: 0x060017AE RID: 6062 RVA: 0x00054014 File Offset: 0x00052214
		public override object Clone()
		{
			LabelSSTRecord labelSSTRecord = new LabelSSTRecord();
			base.CopyBaseFields(labelSSTRecord);
			labelSSTRecord.field_4_sst_index = this.field_4_sst_index;
			return labelSSTRecord;
		}

		// Token: 0x04000DD4 RID: 3540
		public const short sid = 253;

		// Token: 0x04000DD5 RID: 3541
		private int field_4_sst_index;
	}
}

using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200020F RID: 527
	[Serializable]
	public class LabelSSTRecord : CellRecord
	{
		// Token: 0x060012EE RID: 4846 RVA: 0x000313D8 File Offset: 0x0002F5D8
		public LabelSSTRecord()
		{
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x000313E0 File Offset: 0x0002F5E0
		public LabelSSTRecord(RecordInputStream in1) : base(in1)
		{
			this.field_4_sst_index = in1.ReadInt();
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x060012F0 RID: 4848 RVA: 0x000313F5 File Offset: 0x0002F5F5
		protected override string RecordName
		{
			get
			{
				return "LABELSST";
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x060012F1 RID: 4849 RVA: 0x000313FC File Offset: 0x0002F5FC
		// (set) Token: 0x060012F2 RID: 4850 RVA: 0x00031404 File Offset: 0x0002F604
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

		// Token: 0x060012F3 RID: 4851 RVA: 0x0003140D File Offset: 0x0002F60D
		protected override void AppendValueText(StringBuilder sb)
		{
			sb.Append("  .sstIndex = ");
			sb.Append(HexDump.ShortToHex((int)base.XFIndex));
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x0003142D File Offset: 0x0002F62D
		protected override void SerializeValue(LittleEndianOutput out1)
		{
			out1.WriteInt(this.SSTIndex);
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x060012F5 RID: 4853 RVA: 0x0003143B File Offset: 0x0002F63B
		protected override int ValueDataSize
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x060012F6 RID: 4854 RVA: 0x0003143E File Offset: 0x0002F63E
		public override short Sid
		{
			get
			{
				return 253;
			}
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x00031448 File Offset: 0x0002F648
		public override object Clone()
		{
			LabelSSTRecord labelSSTRecord = new LabelSSTRecord();
			base.CopyBaseFields(labelSSTRecord);
			labelSSTRecord.field_4_sst_index = this.field_4_sst_index;
			return labelSSTRecord;
		}

		// Token: 0x04000869 RID: 2153
		public const short sid = 253;

		// Token: 0x0400086A RID: 2154
		private int field_4_sst_index;
	}
}

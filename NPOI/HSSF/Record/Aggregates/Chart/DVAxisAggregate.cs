using System;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x02000033 RID: 51
	public class DVAxisAggregate : ChartRecordAggregate
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000EC RID: 236 RVA: 0x000067C6 File Offset: 0x000049C6
		public AxisRecord Axis
		{
			get
			{
				return this.axis;
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000067D0 File Offset: 0x000049D0
		public DVAxisAggregate(RecordStream rs, ChartRecordAggregate container, AxisRecord axis) : base("DVAXIS", container)
		{
			if (axis == null)
			{
				this.axis = (AxisRecord)rs.GetNext();
				rs.GetNext();
			}
			else
			{
				this.axis = axis;
			}
			if (rs.PeekNextChartSid() == 4127)
			{
				this.valueRange = (ValueRangeRecord)rs.GetNext();
			}
			if (rs.PeekNextChartSid() == 2135)
			{
				this.axm = new AXMAggregate(rs, this);
			}
			this.axs = new AXSAggregate(rs, this);
			if (rs.PeekNextChartSid() == 2206)
			{
				this.crtmlfrt = new CrtMlFrtAggregate(rs, this);
			}
			rs.GetNext();
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00006874 File Offset: 0x00004A74
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			rv.VisitRecord(this.axis);
			rv.VisitRecord(BeginRecord.instance);
			if (this.valueRange != null)
			{
				rv.VisitRecord(this.valueRange);
			}
			if (this.axm != null)
			{
				this.axm.VisitContainedRecords(rv);
			}
			this.axs.VisitContainedRecords(rv);
			if (this.crtmlfrt != null)
			{
				this.crtmlfrt.VisitContainedRecords(rv);
			}
			base.WriteEndBlock(rv);
			rv.VisitRecord(EndRecord.instance);
		}

		// Token: 0x040000DA RID: 218
		private AxisRecord axis;

		// Token: 0x040000DB RID: 219
		private ValueRangeRecord valueRange;

		// Token: 0x040000DC RID: 220
		private AXMAggregate axm;

		// Token: 0x040000DD RID: 221
		private AXSAggregate axs;

		// Token: 0x040000DE RID: 222
		private CrtMlFrtAggregate crtmlfrt;
	}
}

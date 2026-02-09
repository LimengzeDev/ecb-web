using System;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x02000028 RID: 40
	public class AxisParentAggregate : ChartRecordAggregate
	{
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00005450 File Offset: 0x00003650
		public AxisParentRecord AxisParent
		{
			get
			{
				return this.axisPraent;
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00005458 File Offset: 0x00003658
		public AxisParentAggregate(RecordStream rs, ChartRecordAggregate container) : base("AXISPARENT", container)
		{
			this.axisPraent = (AxisParentRecord)rs.GetNext();
			rs.GetNext();
			this.pos = (PosRecord)rs.GetNext();
			if (4116 == rs.PeekNextChartSid())
			{
				goto IL_78;
			}
			try
			{
				this.axes = new AxesAggregate(rs, this);
				goto IL_78;
			}
			catch
			{
				this.axes = null;
				goto IL_78;
			}
			IL_66:
			this.crtList.Add(new CRTAggregate(rs, this));
			IL_78:
			if (4116 != rs.PeekNextChartSid())
			{
				rs.GetNext();
				return;
			}
			goto IL_66;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00005504 File Offset: 0x00003704
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			rv.VisitRecord(this.axisPraent);
			rv.VisitRecord(BeginRecord.instance);
			rv.VisitRecord(this.pos);
			if (this.axes != null)
			{
				this.axes.VisitContainedRecords(rv);
			}
			foreach (CRTAggregate crtaggregate in this.crtList)
			{
				crtaggregate.VisitContainedRecords(rv);
			}
			base.WriteEndBlock(rv);
			rv.VisitRecord(EndRecord.instance);
		}

		// Token: 0x0400008E RID: 142
		private AxisParentRecord axisPraent;

		// Token: 0x0400008F RID: 143
		private PosRecord pos;

		// Token: 0x04000090 RID: 144
		private AxesAggregate axes;

		// Token: 0x04000091 RID: 145
		private List<CRTAggregate> crtList = new List<CRTAggregate>();
	}
}

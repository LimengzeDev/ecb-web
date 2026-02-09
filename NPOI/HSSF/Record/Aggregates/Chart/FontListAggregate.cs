using System;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x02000034 RID: 52
	public class FontListAggregate : ChartRecordAggregate
	{
		// Token: 0x060000EF RID: 239 RVA: 0x000068F4 File Offset: 0x00004AF4
		public FontListAggregate(RecordStream rs, ChartRecordAggregate container) : base("FONTLIST", container)
		{
			this.frtFontList = (FrtFontListRecord)rs.GetNext();
			this.startObject = (ChartStartObjectRecord)rs.GetNext();
			while (rs.PeekNextChartSid() == 49)
			{
				FontRecord key = (FontRecord)rs.GetNext();
				FbiRecord value;
				if (rs.PeekNextChartSid() == 4192)
				{
					value = (FbiRecord)rs.GetNext();
				}
				else
				{
					value = null;
				}
				this.dicFonts.Add(key, value);
			}
			this.endObject = (ChartEndObjectRecord)rs.GetNext();
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00006994 File Offset: 0x00004B94
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			base.WriteStartBlock(rv);
			rv.VisitRecord(this.frtFontList);
			rv.VisitRecord(this.startObject);
			base.IsInStartObject = true;
			foreach (KeyValuePair<FontRecord, FbiRecord> keyValuePair in this.dicFonts)
			{
				rv.VisitRecord(keyValuePair.Key);
				if (keyValuePair.Value != null)
				{
					rv.VisitRecord(keyValuePair.Value);
				}
			}
			base.IsInStartObject = false;
			rv.VisitRecord(this.endObject);
		}

		// Token: 0x040000DF RID: 223
		private FrtFontListRecord frtFontList;

		// Token: 0x040000E0 RID: 224
		private ChartStartObjectRecord startObject;

		// Token: 0x040000E1 RID: 225
		private Dictionary<FontRecord, FbiRecord> dicFonts = new Dictionary<FontRecord, FbiRecord>();

		// Token: 0x040000E2 RID: 226
		private ChartEndObjectRecord endObject;
	}
}

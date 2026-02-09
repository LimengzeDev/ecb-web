using System;
using System.Collections.Generic;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x02000024 RID: 36
	public abstract class ChartRecordAggregate : RecordAggregate
	{
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00004689 File Offset: 0x00002889
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00004691 File Offset: 0x00002891
		private protected string RuleName
		{
			protected get
			{
				return this._rulename;
			}
			private set
			{
				this._rulename = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000BC RID: 188 RVA: 0x0000469A File Offset: 0x0000289A
		// (set) Token: 0x060000BD RID: 189 RVA: 0x000046A2 File Offset: 0x000028A2
		private protected ChartRecordAggregate Container
		{
			protected get
			{
				return this._container;
			}
			private set
			{
				this._container = value;
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x000046AB File Offset: 0x000028AB
		protected ChartRecordAggregate(string ruleName, ChartRecordAggregate container)
		{
			this.RuleName = ruleName;
			this.Container = container;
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000046C1 File Offset: 0x000028C1
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x000046C9 File Offset: 0x000028C9
		protected bool IsInStartObject
		{
			get
			{
				return this._isInStartObject;
			}
			set
			{
				this._isInStartObject = value;
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000046D2 File Offset: 0x000028D2
		protected virtual bool ShoudWriteStartBlock()
		{
			return false;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x000046D8 File Offset: 0x000028D8
		private bool IsInRule(string ruleName)
		{
			for (ChartRecordAggregate chartRecordAggregate = this; chartRecordAggregate != null; chartRecordAggregate = chartRecordAggregate.Container)
			{
				if (chartRecordAggregate.RuleName == ruleName)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00004704 File Offset: 0x00002904
		protected T GetContainer<T>(string ruleName) where T : ChartRecordAggregate
		{
			ChartRecordAggregate chartRecordAggregate = this;
			while (chartRecordAggregate != null && !(chartRecordAggregate.RuleName == ruleName))
			{
				chartRecordAggregate = chartRecordAggregate.Container;
			}
			return chartRecordAggregate as T;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00004738 File Offset: 0x00002938
		protected void WriteStartBlock(RecordVisitor rv)
		{
			if (this.IsInStartObject)
			{
				return;
			}
			StartBlockRecord startBlockRecord = null;
			if (ChartRecordAggregate.blocks.Count == 0)
			{
				startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.Sheet);
				ChartRecordAggregate.blocks.Push(startBlockRecord);
				rv.VisitRecord(startBlockRecord);
			}
			if (this.IsInRule("DAT") && !ChartRecordAggregate.blocks.Contains(ObjectKind.DatRecord))
			{
				startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.DatRecord);
				ChartRecordAggregate.blocks.Push(startBlockRecord);
				rv.VisitRecord(startBlockRecord);
			}
			if (this.IsInRule("SERIESFORMAT") && !ChartRecordAggregate.blocks.Contains(ObjectKind.Series))
			{
				startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.Series, 0, this.GetContainer<SeriesFormatAggregate>("SERIESFORMAT").SeriesIndex);
				ChartRecordAggregate.blocks.Push(startBlockRecord);
				rv.VisitRecord(startBlockRecord);
			}
			if (this.IsInRule("SS") && !ChartRecordAggregate.blocks.Contains(ObjectKind.DataFormatRecord))
			{
				SSAggregate container = this.GetContainer<SSAggregate>("SS");
				startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.DataFormatRecord, container.DataFormat.SeriesIndex, container.DataFormat.PointNumber);
				ChartRecordAggregate.blocks.Push(startBlockRecord);
				rv.VisitRecord(startBlockRecord);
			}
			if (this.IsInRule("LEGENDEXCEPTION") && !ChartRecordAggregate.blocks.Contains(ObjectKind.LegendException))
			{
				SeriesFormatAggregate.LegendExceptionAggregate container2 = this.GetContainer<SeriesFormatAggregate.LegendExceptionAggregate>("LEGENDEXCEPTION");
				startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.LegendException, 0, container2.LegendException.LegendEntry);
				ChartRecordAggregate.blocks.Push(startBlockRecord);
				rv.VisitRecord(startBlockRecord);
			}
			if (this.IsInRule("AXISPARENT") && !ChartRecordAggregate.blocks.Contains(ObjectKind.AxisGroup))
			{
				AxisParentAggregate container3 = this.GetContainer<AxisParentAggregate>("AXISPARENT");
				startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.AxisGroup, 0, container3.AxisParent.AxisType);
				ChartRecordAggregate.blocks.Push(startBlockRecord);
				rv.VisitRecord(startBlockRecord);
			}
			if (this.IsInRule("CRT") && !ChartRecordAggregate.blocks.Contains(ObjectKind.ChartGroup))
			{
				AxisParentAggregate container4 = this.GetContainer<AxisParentAggregate>("AXISPARENT");
				startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.ChartGroup, 0, container4.AxisParent.AxisType);
				ChartRecordAggregate.blocks.Push(startBlockRecord);
				rv.VisitRecord(startBlockRecord);
			}
			if (this.IsInRule("AXES") && !ChartRecordAggregate.blocks.Contains(ObjectKind.Axis))
			{
				if (this.IsInRule("IVAXIS"))
				{
					startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.Axis, 0, 0);
					ChartRecordAggregate.blocks.Push(startBlockRecord);
					rv.VisitRecord(startBlockRecord);
				}
				if (this.IsInRule("SERIESAXIS"))
				{
					startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.Axis, 0, 2);
					ChartRecordAggregate.blocks.Push(startBlockRecord);
					rv.VisitRecord(startBlockRecord);
				}
				if (this.IsInRule("DVAXIS"))
				{
					DVAxisAggregate container5 = this.GetContainer<DVAxisAggregate>("DVAXIS");
					if (container5.Axis.AxisType == 0)
					{
						startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.Axis, 0, 1);
					}
					else
					{
						startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.Axis, 0, 3);
					}
					ChartRecordAggregate.blocks.Push(startBlockRecord);
					rv.VisitRecord(startBlockRecord);
				}
			}
			if (this.IsInRule("DROPBAR") && !ChartRecordAggregate.blocks.Contains(ObjectKind.DropBarRecord))
			{
				startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.DropBarRecord);
				ChartRecordAggregate.blocks.Push(startBlockRecord);
				rv.VisitRecord(startBlockRecord);
			}
			if (this.IsInRule("LD") && !ChartRecordAggregate.blocks.Contains(ObjectKind.Legend))
			{
				if (this.IsInRule("CRT"))
				{
					startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.Legend, 1);
				}
				else
				{
					startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.Legend, 0);
				}
				ChartRecordAggregate.blocks.Push(startBlockRecord);
				rv.VisitRecord(startBlockRecord);
			}
			if (this.IsInRule("ATTACHEDLABEL") && !ChartRecordAggregate.blocks.Contains(ObjectKind.AttachedLabelRecord))
			{
				if (this.IsInRule("DFTTEXT"))
				{
					DFTTextAggregate container6 = this.GetContainer<DFTTextAggregate>("DFTTEXT");
					if (this.IsInRule("CRT") && container6.DefaultText.FormatType >= TextFormatInfo.FontScaleNotSet)
					{
						startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.AttachedLabelRecord, 2, -1);
					}
					else
					{
						startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.AttachedLabelRecord, 2, (short)container6.DefaultText.FormatType);
					}
				}
				else
				{
					AttachedLabelAggregate container7 = this.GetContainer<AttachedLabelAggregate>("ATTACHEDLABEL");
					if (container7.ObjectLink.Link1 == 3)
					{
						startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.AttachedLabelRecord, 4, 0);
					}
					else if (container7.ObjectLink.Link1 == 2)
					{
						startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.AttachedLabelRecord, 4, 1);
					}
					else if (container7.ObjectLink.Link1 == 7)
					{
						startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.AttachedLabelRecord, 4, 2);
					}
					else if (container7.IsFirst)
					{
						startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.AttachedLabelRecord, 0);
					}
					else
					{
						startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.AttachedLabelRecord, 5, container7.ObjectLink.Link1, container7.ObjectLink.Link2);
					}
				}
				ChartRecordAggregate.blocks.Push(startBlockRecord);
				rv.VisitRecord(startBlockRecord);
			}
			if (this.IsInRule("FRAME") && !ChartRecordAggregate.blocks.Contains(ObjectKind.Frame))
			{
				if (this.IsInRule("ATTACHEDLABEL") || this.IsInRule("LD"))
				{
					startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.Frame, 0, 0);
				}
				else if (this.IsInRule("AXES"))
				{
					startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.Frame, 1, 0);
				}
				else if (this.IsInRule("CHARTSHEET"))
				{
					startBlockRecord = StartBlockRecord.CreateStartBlock(ObjectKind.Frame, 2, 0);
				}
				ChartRecordAggregate.blocks.Push(startBlockRecord);
				rv.VisitRecord(startBlockRecord);
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00004C08 File Offset: 0x00002E08
		protected void WriteEndBlock(RecordVisitor rv)
		{
			if (this.IsInStartObject)
			{
				return;
			}
			StartBlockRecord startBlockRecord = ChartRecordAggregate.blocks.Peek();
			if (this.RuleName == "AXISPARENT" && startBlockRecord.ObjectKind == ObjectKind.AxisGroup)
			{
				rv.VisitRecord(EndBlockRecord.CreateEndBlock(ObjectKind.AxisGroup));
				ChartRecordAggregate.blocks.Pop();
				return;
			}
			if (this.RuleName == "ATTACHEDLABEL" && startBlockRecord.ObjectKind == ObjectKind.AttachedLabelRecord)
			{
				rv.VisitRecord(EndBlockRecord.CreateEndBlock(ObjectKind.AttachedLabelRecord));
				ChartRecordAggregate.blocks.Pop();
				return;
			}
			if ((this.RuleName == "IVAXIS" || this.RuleName == "DVAXIS" || this.RuleName == "SERIESAXIS") && startBlockRecord.ObjectKind == ObjectKind.Axis)
			{
				rv.VisitRecord(EndBlockRecord.CreateEndBlock(ObjectKind.Axis));
				ChartRecordAggregate.blocks.Pop();
				return;
			}
			if (this.RuleName == "CRT" && startBlockRecord.ObjectKind == ObjectKind.ChartGroup)
			{
				rv.VisitRecord(EndBlockRecord.CreateEndBlock(ObjectKind.ChartGroup));
				ChartRecordAggregate.blocks.Pop();
				return;
			}
			if (this.RuleName == "DAT" && startBlockRecord.ObjectKind == ObjectKind.DatRecord)
			{
				rv.VisitRecord(EndBlockRecord.CreateEndBlock(ObjectKind.DatRecord));
				ChartRecordAggregate.blocks.Pop();
				return;
			}
			if (this.RuleName == "FRAME" && startBlockRecord.ObjectKind == ObjectKind.Frame)
			{
				rv.VisitRecord(EndBlockRecord.CreateEndBlock(ObjectKind.Frame));
				ChartRecordAggregate.blocks.Pop();
				return;
			}
			if (this.RuleName == "LD" && startBlockRecord.ObjectKind == ObjectKind.Legend)
			{
				rv.VisitRecord(EndBlockRecord.CreateEndBlock(ObjectKind.Legend));
				ChartRecordAggregate.blocks.Pop();
				return;
			}
			if (this.RuleName == "LEGENDEXCEPTION" && startBlockRecord.ObjectKind == ObjectKind.LegendException)
			{
				rv.VisitRecord(EndBlockRecord.CreateEndBlock(ObjectKind.LegendException));
				ChartRecordAggregate.blocks.Pop();
				return;
			}
			if (this.RuleName == "SERIESFORMAT" && startBlockRecord.ObjectKind == ObjectKind.Series)
			{
				rv.VisitRecord(EndBlockRecord.CreateEndBlock(ObjectKind.Series));
				ChartRecordAggregate.blocks.Pop();
				return;
			}
			if (this.RuleName == "CHARTFOMATS" && startBlockRecord.ObjectKind == ObjectKind.Sheet)
			{
				rv.VisitRecord(EndBlockRecord.CreateEndBlock(ObjectKind.Sheet));
				ChartRecordAggregate.blocks.Pop();
				return;
			}
			if (this.RuleName == "SS" && startBlockRecord.ObjectKind == ObjectKind.DataFormatRecord)
			{
				rv.VisitRecord(EndBlockRecord.CreateEndBlock(ObjectKind.DataFormatRecord));
				ChartRecordAggregate.blocks.Pop();
				return;
			}
			if (this.RuleName == "DROPBAR" && startBlockRecord.ObjectKind == ObjectKind.DropBarRecord)
			{
				rv.VisitRecord(EndBlockRecord.CreateEndBlock(ObjectKind.DropBarRecord));
				ChartRecordAggregate.blocks.Pop();
			}
		}

		// Token: 0x0400005B RID: 91
		public const string RuleName_DAT = "DAT";

		// Token: 0x0400005C RID: 92
		public const string RuleName_TEXTPROPS = "TEXTPROPS";

		// Token: 0x0400005D RID: 93
		public const string RuleName_SS = "SS";

		// Token: 0x0400005E RID: 94
		public const string RuleName_SHAPEPROPS = "SHAPEPROPS";

		// Token: 0x0400005F RID: 95
		public const string RuleName_SERIESFORMAT = "SERIESFORMAT";

		// Token: 0x04000060 RID: 96
		public const string RuleName_SERIESAXIS = "SERIESAXIS";

		// Token: 0x04000061 RID: 97
		public const string RuleName_LD = "LD";

		// Token: 0x04000062 RID: 98
		public const string RuleName_IVAXIS = "IVAXIS";

		// Token: 0x04000063 RID: 99
		public const string RuleName_GELFRAME = "GELFRAME";

		// Token: 0x04000064 RID: 100
		public const string RuleName_FRAME = "FRAME";

		// Token: 0x04000065 RID: 101
		public const string RuleName_FONTLIST = "FONTLIST";

		// Token: 0x04000066 RID: 102
		public const string RuleName_DVAXIS = "DVAXIS";

		// Token: 0x04000067 RID: 103
		public const string RuleName_DROPBAR = "DROPBAR";

		// Token: 0x04000068 RID: 104
		public const string RuleName_DFTTEXT = "DFTTEXT";

		// Token: 0x04000069 RID: 105
		public const string RuleName_CRTMLFRT = "CRTMLFRT";

		// Token: 0x0400006A RID: 106
		public const string RuleName_CRT = "CRT";

		// Token: 0x0400006B RID: 107
		public const string RuleName_CHARTFOMATS = "CHARTFOMATS";

		// Token: 0x0400006C RID: 108
		public const string RuleName_AXS = "AXS";

		// Token: 0x0400006D RID: 109
		public const string RuleName_AXM = "AXM";

		// Token: 0x0400006E RID: 110
		public const string RuleName_AXISPARENT = "AXISPARENT";

		// Token: 0x0400006F RID: 111
		public const string RuleName_AXES = "AXES";

		// Token: 0x04000070 RID: 112
		public const string RuleName_ATTACHEDLABEL = "ATTACHEDLABEL";

		// Token: 0x04000071 RID: 113
		public const string RuleName_LEGENDEXCEPTION = "LEGENDEXCEPTION";

		// Token: 0x04000072 RID: 114
		public const string RuleName_CHARTSHEET = "CHARTSHEET";

		// Token: 0x04000073 RID: 115
		public const short ChartSpecificFutureRecordLowerSid = 2048;

		// Token: 0x04000074 RID: 116
		public const short ChartSpecificFutureRecordHigherSid = 2303;

		// Token: 0x04000075 RID: 117
		private string _rulename;

		// Token: 0x04000076 RID: 118
		private ChartRecordAggregate _container;

		// Token: 0x04000077 RID: 119
		private static ChartRecordAggregate.StartBlockStack blocks = new ChartRecordAggregate.StartBlockStack();

		// Token: 0x04000078 RID: 120
		private bool _isInStartObject;

		// Token: 0x02000025 RID: 37
		private class StartBlockStack
		{
			// Token: 0x060000C7 RID: 199 RVA: 0x00004EC7 File Offset: 0x000030C7
			public void Push(StartBlockRecord item)
			{
				this.blockList.Add(item);
			}

			// Token: 0x060000C8 RID: 200 RVA: 0x00004ED8 File Offset: 0x000030D8
			public StartBlockRecord Pop()
			{
				if (this.blockList.Count == 0)
				{
					return null;
				}
				StartBlockRecord result = this.blockList[this.blockList.Count - 1];
				this.blockList.RemoveAt(this.blockList.Count - 1);
				return result;
			}

			// Token: 0x060000C9 RID: 201 RVA: 0x00004F26 File Offset: 0x00003126
			public StartBlockRecord Peek()
			{
				if (this.blockList.Count == 0)
				{
					return null;
				}
				return this.blockList[this.blockList.Count - 1];
			}

			// Token: 0x060000CA RID: 202 RVA: 0x00004F50 File Offset: 0x00003150
			public bool Contains(ObjectKind objectKind)
			{
				foreach (StartBlockRecord startBlockRecord in this.blockList)
				{
					if (startBlockRecord.ObjectKind == objectKind)
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x1700002C RID: 44
			// (get) Token: 0x060000CB RID: 203 RVA: 0x00004FAC File Offset: 0x000031AC
			public int Count
			{
				get
				{
					return this.blockList.Count;
				}
			}

			// Token: 0x04000079 RID: 121
			private List<StartBlockRecord> blockList = new List<StartBlockRecord>(16);
		}
	}
}

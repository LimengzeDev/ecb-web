using System;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.XSSF.Model;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000050 RID: 80
	public class XSSFConditionalFormattingRule : IConditionalFormattingRule
	{
		// Token: 0x060004CE RID: 1230 RVA: 0x0001534C File Offset: 0x0001354C
		public XSSFConditionalFormattingRule(XSSFSheet sh)
		{
			this._cfRule = new CT_CfRule();
			this._sh = sh;
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00015366 File Offset: 0x00013566
		internal XSSFConditionalFormattingRule(XSSFSheet sh, CT_CfRule cfRule)
		{
			this._cfRule = cfRule;
			this._sh = sh;
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0001537C File Offset: 0x0001357C
		internal CT_CfRule GetCTCfRule()
		{
			return this._cfRule;
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00015384 File Offset: 0x00013584
		internal CT_Dxf GetDxf(bool create)
		{
			StylesTable stylesSource = ((XSSFWorkbook)this._sh.Workbook).GetStylesSource();
			CT_Dxf ct_Dxf = null;
			if (stylesSource.DXfsSize > 0 && this._cfRule.IsSetDxfId())
			{
				int dxfId = (int)this._cfRule.dxfId;
				ct_Dxf = stylesSource.GetDxfAt(dxfId);
			}
			if (create && ct_Dxf == null)
			{
				ct_Dxf = new CT_Dxf();
				int num = stylesSource.PutDxf(ct_Dxf);
				this._cfRule.dxfId = (uint)(num - 1);
			}
			return ct_Dxf;
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x000153F8 File Offset: 0x000135F8
		public IBorderFormatting CreateBorderFormatting()
		{
			CT_Dxf dxf = this.GetDxf(true);
			CT_Border border;
			if (!dxf.IsSetBorder())
			{
				border = dxf.AddNewBorder();
			}
			else
			{
				border = dxf.border;
			}
			return new XSSFBorderFormatting(border);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0001542C File Offset: 0x0001362C
		public IBorderFormatting GetBorderFormatting()
		{
			CT_Dxf dxf = this.GetDxf(false);
			if (dxf == null || !dxf.IsSetBorder())
			{
				return null;
			}
			return new XSSFBorderFormatting(dxf.border);
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0001545C File Offset: 0x0001365C
		public IFontFormatting CreateFontFormatting()
		{
			CT_Dxf dxf = this.GetDxf(true);
			CT_Font font;
			if (!dxf.IsSetFont())
			{
				font = dxf.AddNewFont();
			}
			else
			{
				font = dxf.font;
			}
			return new XSSFFontFormatting(font);
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00015490 File Offset: 0x00013690
		public IFontFormatting GetFontFormatting()
		{
			CT_Dxf dxf = this.GetDxf(false);
			if (dxf == null || !dxf.IsSetFont())
			{
				return null;
			}
			return new XSSFFontFormatting(dxf.font);
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x000154C0 File Offset: 0x000136C0
		public IPatternFormatting CreatePatternFormatting()
		{
			CT_Dxf dxf = this.GetDxf(true);
			CT_Fill fill;
			if (!dxf.IsSetFill())
			{
				fill = dxf.AddNewFill();
			}
			else
			{
				fill = dxf.fill;
			}
			return new XSSFPatternFormatting(fill);
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x000154F4 File Offset: 0x000136F4
		public IPatternFormatting GetPatternFormatting()
		{
			CT_Dxf dxf = this.GetDxf(false);
			if (dxf == null || !dxf.IsSetFill())
			{
				return null;
			}
			return new XSSFPatternFormatting(dxf.fill);
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x00015524 File Offset: 0x00013724
		public ConditionType ConditionType
		{
			get
			{
				switch (this._cfRule.type)
				{
				case ST_CfType.expression:
					return 2;
				case ST_CfType.cellIs:
					return 1;
				default:
					return 0;
				}
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x00015554 File Offset: 0x00013754
		public ComparisonOperator ComparisonOperation
		{
			get
			{
				ST_ConditionalFormattingOperator? @operator = this._cfRule.@operator;
				if (@operator == null)
				{
					return 0;
				}
				ST_ConditionalFormattingOperator valueOrDefault = @operator.GetValueOrDefault();
				if (@operator != null)
				{
					switch (valueOrDefault)
					{
					case ST_ConditionalFormattingOperator.lessThan:
						return 6;
					case ST_ConditionalFormattingOperator.lessThanOrEqual:
						return 8;
					case ST_ConditionalFormattingOperator.equal:
						return 3;
					case ST_ConditionalFormattingOperator.notEqual:
						return 4;
					case ST_ConditionalFormattingOperator.greaterThanOrEqual:
						return 7;
					case ST_ConditionalFormattingOperator.greaterThan:
						return 5;
					case ST_ConditionalFormattingOperator.between:
						return 1;
					case ST_ConditionalFormattingOperator.notBetween:
						return 2;
					}
				}
				return 0;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x000155C1 File Offset: 0x000137C1
		public string Formula1
		{
			get
			{
				if (this._cfRule.sizeOfFormulaArray() <= 0)
				{
					return null;
				}
				return this._cfRule.GetFormulaArray(0);
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x000155DF File Offset: 0x000137DF
		public string Formula2
		{
			get
			{
				if (this._cfRule.sizeOfFormulaArray() != 2)
				{
					return null;
				}
				return this._cfRule.GetFormulaArray(1);
			}
		}

		// Token: 0x04000132 RID: 306
		private CT_CfRule _cfRule;

		// Token: 0x04000133 RID: 307
		private XSSFSheet _sh;
	}
}

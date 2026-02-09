using System;
using System.Collections.Generic;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200004F RID: 79
	public class XSSFConditionalFormatting : IConditionalFormatting
	{
		// Token: 0x060004C6 RID: 1222 RVA: 0x00015243 File Offset: 0x00013443
		internal XSSFConditionalFormatting(XSSFSheet sh)
		{
			this._cf = new CT_ConditionalFormatting();
			this._sh = sh;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0001525D File Offset: 0x0001345D
		internal XSSFConditionalFormatting(XSSFSheet sh, CT_ConditionalFormatting cf)
		{
			this._cf = cf;
			this._sh = sh;
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00015273 File Offset: 0x00013473
		internal CT_ConditionalFormatting GetCTConditionalFormatting()
		{
			return this._cf;
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0001527C File Offset: 0x0001347C
		public CellRangeAddress[] GetFormattingRanges()
		{
			List<CellRangeAddress> list = new List<CellRangeAddress>();
			string[] array = this._cf.sqref.Split(new char[]
			{
				' '
			});
			for (int i = 0; i < array.Length; i++)
			{
				list.Add(CellRangeAddress.ValueOf(array[i]));
			}
			return list.ToArray();
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x000152D0 File Offset: 0x000134D0
		public void SetRule(int idx, IConditionalFormattingRule cfRule)
		{
			XSSFConditionalFormattingRule xssfconditionalFormattingRule = (XSSFConditionalFormattingRule)cfRule;
			this._cf.GetCfRuleArray(idx).Set(xssfconditionalFormattingRule.GetCTCfRule());
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x000152FC File Offset: 0x000134FC
		public void AddRule(IConditionalFormattingRule cfRule)
		{
			XSSFConditionalFormattingRule xssfconditionalFormattingRule = (XSSFConditionalFormattingRule)cfRule;
			this._cf.AddNewCfRule().Set(xssfconditionalFormattingRule.GetCTCfRule());
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00015326 File Offset: 0x00013526
		public IConditionalFormattingRule GetRule(int idx)
		{
			return new XSSFConditionalFormattingRule(this._sh, this._cf.GetCfRuleArray(idx));
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x0001533F File Offset: 0x0001353F
		public int NumberOfRules
		{
			get
			{
				return this._cf.sizeOfCfRuleArray();
			}
		}

		// Token: 0x04000130 RID: 304
		private CT_ConditionalFormatting _cf;

		// Token: 0x04000131 RID: 305
		private XSSFSheet _sh;
	}
}

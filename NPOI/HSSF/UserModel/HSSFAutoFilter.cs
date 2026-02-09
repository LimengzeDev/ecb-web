using System;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.AutoFilter;
using NPOI.SS.Formula.PTG;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000345 RID: 837
	public class HSSFAutoFilter : IAutoFilter
	{
		// Token: 0x06001FB0 RID: 8112 RVA: 0x0006D8B4 File Offset: 0x0006BAB4
		public HSSFAutoFilter(HSSFSheet sheet)
		{
			this._sheet = sheet;
		}

		// Token: 0x06001FB1 RID: 8113 RVA: 0x0006D8C4 File Offset: 0x0006BAC4
		public HSSFAutoFilter(string formula, HSSFWorkbook workbook)
		{
			Ptg[] array = HSSFFormulaParser.Parse(formula, workbook);
			if (!(array[0] is Area3DPtg))
			{
				throw new ArgumentException("incorrect formula");
			}
			Area3DPtg area3DPtg = (Area3DPtg)array[0];
			HSSFSheet hssfsheet = (HSSFSheet)workbook.GetSheetAt(area3DPtg.ExternSheetIndex);
			int num = hssfsheet.Sheet.FindFirstRecordLocBySid(85);
			this.CreateFilterModeRecord(hssfsheet, num + 1);
			this.CreateAutoFilterInfoRecord(hssfsheet, num + 2, area3DPtg);
			NameRecord nameRecord = workbook.Workbook.GetSpecificBuiltinRecord(13, area3DPtg.ExternSheetIndex + 1);
			if (nameRecord == null)
			{
				nameRecord = workbook.Workbook.CreateBuiltInName(13, area3DPtg.ExternSheetIndex + 1);
			}
			nameRecord.IsHiddenName = true;
			nameRecord.NameDefinition = array;
		}

		// Token: 0x06001FB2 RID: 8114 RVA: 0x0006D974 File Offset: 0x0006BB74
		private void CreateFilterModeRecord(HSSFSheet sheet, int insertPos)
		{
			if (sheet.Sheet.FindFirstRecordBySid(155) == null)
			{
				this.filtermode = new FilterModeRecord();
				sheet.Sheet.Records.Insert(insertPos, this.filtermode);
			}
		}

		// Token: 0x06001FB3 RID: 8115 RVA: 0x0006D9B8 File Offset: 0x0006BBB8
		private void CreateAutoFilterInfoRecord(HSSFSheet sheet, int insertPos, Area3DPtg ptg)
		{
			Record record = sheet.Sheet.FindFirstRecordBySid(157);
			AutoFilterInfoRecord autoFilterInfoRecord;
			if (record == null)
			{
				autoFilterInfoRecord = new AutoFilterInfoRecord();
				sheet.Sheet.Records.Insert(insertPos, autoFilterInfoRecord);
			}
			else
			{
				autoFilterInfoRecord = (record as AutoFilterInfoRecord);
			}
			autoFilterInfoRecord.NumEntries = (short)(ptg.LastColumn - ptg.FirstColumn + 1);
		}

		// Token: 0x06001FB4 RID: 8116 RVA: 0x0006DA10 File Offset: 0x0006BC10
		private void RemoveFilterModeRecord(HSSFSheet sheet)
		{
			if (this.filtermode != null)
			{
				sheet.Sheet.Records.Remove(this.filtermode);
			}
		}

		// Token: 0x04001172 RID: 4466
		private FilterModeRecord filtermode;

		// Token: 0x04001173 RID: 4467
		private HSSFSheet _sheet;
	}
}

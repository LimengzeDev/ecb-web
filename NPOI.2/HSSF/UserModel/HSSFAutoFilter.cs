using System;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.AutoFilter;
using NPOI.HSSF.Record.Formula;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000013 RID: 19
	public class HSSFAutoFilter
	{
		// Token: 0x060000C0 RID: 192 RVA: 0x000032D4 File Offset: 0x000014D4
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

		// Token: 0x060000C1 RID: 193 RVA: 0x00003384 File Offset: 0x00001584
		private void CreateFilterModeRecord(HSSFSheet sheet, int insertPos)
		{
			if (sheet.Sheet.FindFirstRecordBySid(155) == null)
			{
				FilterModeRecord value = new FilterModeRecord();
				sheet.Sheet.Records.Insert(insertPos, value);
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x000033C0 File Offset: 0x000015C0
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
			autoFilterInfoRecord.NumberOfFilterColumns = (short)(ptg.LastColumn - ptg.FirstColumn + 1);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00003418 File Offset: 0x00001618
		private void RemoveFilterModeRecord(HSSFSheet sheet)
		{
			if (this.filtermode != null)
			{
				sheet.Sheet.Records.Remove(this.filtermode);
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00003438 File Offset: 0x00001638
		private void RemoveAutoFilterInfoRecord(HSSFSheet sheet)
		{
			if (this.autofilterinfo != null)
			{
				sheet.Sheet.Records.Remove(this.autofilterinfo);
			}
		}

		// Token: 0x04000093 RID: 147
		private AutoFilterInfoRecord autofilterinfo;

		// Token: 0x04000094 RID: 148
		private AutoFilterRecord autofilter;

		// Token: 0x04000095 RID: 149
		private FilterModeRecord filtermode;
	}
}

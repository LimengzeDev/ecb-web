using System;
using System.Collections;
using System.Text;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200033A RID: 826
	internal class EvaluationCycleDetector
	{
		// Token: 0x06001F41 RID: 8001 RVA: 0x0006CC71 File Offset: 0x0006AE71
		public EvaluationCycleDetector()
		{
			this._evaluationFrames = new ArrayList();
		}

		// Token: 0x06001F42 RID: 8002 RVA: 0x0006CC84 File Offset: 0x0006AE84
		public bool StartEvaluate(HSSFWorkbook workbook, HSSFSheet sheet, int srcRowNum, int srcColNum)
		{
			EvaluationCycleDetector.CellEvaluationFrame value = new EvaluationCycleDetector.CellEvaluationFrame(workbook, sheet, srcRowNum, srcColNum);
			if (this._evaluationFrames.Contains(value))
			{
				return false;
			}
			this._evaluationFrames.Add(value);
			return true;
		}

		// Token: 0x06001F43 RID: 8003 RVA: 0x0006CCBC File Offset: 0x0006AEBC
		public void EndEvaluate(HSSFWorkbook workbook, HSSFSheet sheet, int srcRowNum, int srcColNum)
		{
			int num = this._evaluationFrames.Count;
			if (num < 1)
			{
				throw new InvalidOperationException("Call to endEvaluate without matching call to startEvaluate");
			}
			num--;
			EvaluationCycleDetector.CellEvaluationFrame cellEvaluationFrame = (EvaluationCycleDetector.CellEvaluationFrame)this._evaluationFrames[num];
			EvaluationCycleDetector.CellEvaluationFrame cellEvaluationFrame2 = new EvaluationCycleDetector.CellEvaluationFrame(workbook, sheet, srcRowNum, srcColNum);
			if (!cellEvaluationFrame2.Equals(cellEvaluationFrame))
			{
				throw new Exception(string.Concat(new string[]
				{
					"Wrong cell specified. Corresponding startEvaluate() call was for cell {",
					cellEvaluationFrame.FormatAsString(),
					"} this endEvaluate() call Is for cell {",
					cellEvaluationFrame2.FormatAsString(),
					"}"
				}));
			}
			this._evaluationFrames.Remove(num);
		}

		// Token: 0x04001154 RID: 4436
		private IList _evaluationFrames;

		// Token: 0x0200033B RID: 827
		private class CellEvaluationFrame
		{
			// Token: 0x06001F44 RID: 8004 RVA: 0x0006CD5C File Offset: 0x0006AF5C
			public CellEvaluationFrame(HSSFWorkbook workbook, HSSFSheet sheet, int srcRowNum, int srcColNum)
			{
				if (workbook == null)
				{
					throw new ArgumentException("workbook must not be null");
				}
				if (sheet == null)
				{
					throw new ArgumentException("sheet must not be null");
				}
				this._workbook = workbook;
				this._sheet = sheet;
				this._srcRowNum = srcRowNum;
				this._srcColNum = srcColNum;
			}

			// Token: 0x06001F45 RID: 8005 RVA: 0x0006CDA8 File Offset: 0x0006AFA8
			public override bool Equals(object obj)
			{
				EvaluationCycleDetector.CellEvaluationFrame cellEvaluationFrame = (EvaluationCycleDetector.CellEvaluationFrame)obj;
				return this._workbook == cellEvaluationFrame._workbook && this._sheet == cellEvaluationFrame._sheet && this._srcRowNum == cellEvaluationFrame._srcRowNum && this._srcColNum == cellEvaluationFrame._srcColNum;
			}

			// Token: 0x06001F46 RID: 8006 RVA: 0x0006CDFD File Offset: 0x0006AFFD
			public override int GetHashCode()
			{
				return this._workbook.GetHashCode() ^ this._sheet.GetHashCode() ^ this._srcRowNum ^ this._srcColNum;
			}

			// Token: 0x06001F47 RID: 8007 RVA: 0x0006CE24 File Offset: 0x0006B024
			public string FormatAsString()
			{
				return string.Concat(new object[]
				{
					"R=",
					this._srcRowNum,
					" C=",
					this._srcColNum,
					" ShIx=",
					this._workbook.GetSheetIndex(this._sheet)
				});
			}

			// Token: 0x06001F48 RID: 8008 RVA: 0x0006CE8C File Offset: 0x0006B08C
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder(64);
				stringBuilder.Append(base.GetType().Name).Append(" [");
				stringBuilder.Append(this.FormatAsString());
				stringBuilder.Append("]");
				return stringBuilder.ToString();
			}

			// Token: 0x04001155 RID: 4437
			private HSSFWorkbook _workbook;

			// Token: 0x04001156 RID: 4438
			private HSSFSheet _sheet;

			// Token: 0x04001157 RID: 4439
			private int _srcRowNum;

			// Token: 0x04001158 RID: 4440
			private int _srcColNum;
		}
	}
}

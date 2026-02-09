using System;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000112 RID: 274
	public class HSSFDataValidation : IDataValidation
	{
		// Token: 0x060006FD RID: 1789 RVA: 0x00018DE7 File Offset: 0x00016FE7
		public HSSFDataValidation(CellRangeAddressList regions, IDataValidationConstraint constraint)
		{
			this._regions = regions;
			this._constraint = (DVConstraint)constraint;
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060006FE RID: 1790 RVA: 0x00018E17 File Offset: 0x00017017
		public IDataValidationConstraint ValidationConstraint
		{
			get
			{
				return this._constraint;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060006FF RID: 1791 RVA: 0x00018E1F File Offset: 0x0001701F
		public DVConstraint Constraint
		{
			get
			{
				return this._constraint;
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x00018E27 File Offset: 0x00017027
		public CellRangeAddressList Regions
		{
			get
			{
				return this._regions;
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000701 RID: 1793 RVA: 0x00018E2F File Offset: 0x0001702F
		// (set) Token: 0x06000702 RID: 1794 RVA: 0x00018E37 File Offset: 0x00017037
		public int ErrorStyle
		{
			get
			{
				return this._errorStyle;
			}
			set
			{
				this._errorStyle = value;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000703 RID: 1795 RVA: 0x00018E40 File Offset: 0x00017040
		// (set) Token: 0x06000704 RID: 1796 RVA: 0x00018E48 File Offset: 0x00017048
		public bool EmptyCellAllowed
		{
			get
			{
				return this._emptyCellAllowed;
			}
			set
			{
				this._emptyCellAllowed = value;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x00018E51 File Offset: 0x00017051
		// (set) Token: 0x06000706 RID: 1798 RVA: 0x00018E69 File Offset: 0x00017069
		public bool SuppressDropDownArrow
		{
			get
			{
				return this._constraint.GetValidationType() == 3 && this._suppress_dropdown_arrow;
			}
			set
			{
				this._suppress_dropdown_arrow = value;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x00018E72 File Offset: 0x00017072
		// (set) Token: 0x06000708 RID: 1800 RVA: 0x00018E7A File Offset: 0x0001707A
		public bool ShowPromptBox
		{
			get
			{
				return this._ShowPromptBox;
			}
			set
			{
				this._ShowPromptBox = value;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x00018E83 File Offset: 0x00017083
		// (set) Token: 0x0600070A RID: 1802 RVA: 0x00018E8B File Offset: 0x0001708B
		public bool ShowErrorBox
		{
			get
			{
				return this._ShowErrorBox;
			}
			set
			{
				this._ShowErrorBox = value;
			}
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x00018E94 File Offset: 0x00017094
		public void CreatePromptBox(string title, string text)
		{
			this._prompt_title = title;
			this._prompt_text = text;
			this.ShowPromptBox = true;
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x00018EAB File Offset: 0x000170AB
		public string PromptBoxTitle
		{
			get
			{
				return this._prompt_title;
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x00018EB3 File Offset: 0x000170B3
		public string PromptBoxText
		{
			get
			{
				return this._prompt_text;
			}
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00018EBB File Offset: 0x000170BB
		public void CreateErrorBox(string title, string text)
		{
			this._error_title = title;
			this._error_text = text;
			this.ShowErrorBox = true;
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x0600070F RID: 1807 RVA: 0x00018ED2 File Offset: 0x000170D2
		public string ErrorBoxTitle
		{
			get
			{
				return this._error_title;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x00018EDA File Offset: 0x000170DA
		public string ErrorBoxText
		{
			get
			{
				return this._error_text;
			}
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00018EE4 File Offset: 0x000170E4
		public DVRecord CreateDVRecord(HSSFSheet sheet)
		{
			DVConstraint.FormulaPair formulaPair = this._constraint.CreateFormulas(sheet);
			return new DVRecord(this._constraint.GetValidationType(), this._constraint.Operator, this._errorStyle, this._emptyCellAllowed, this.SuppressDropDownArrow, this._constraint.GetValidationType() == 3 && this._constraint.ExplicitListValues != null, this._ShowPromptBox, this._prompt_title, this._prompt_text, this._ShowErrorBox, this._error_title, this._error_text, formulaPair.Formula1, formulaPair.Formula2, this._regions);
		}

		// Token: 0x040004A8 RID: 1192
		private string _prompt_title;

		// Token: 0x040004A9 RID: 1193
		private string _prompt_text;

		// Token: 0x040004AA RID: 1194
		private string _error_title;

		// Token: 0x040004AB RID: 1195
		private string _error_text;

		// Token: 0x040004AC RID: 1196
		private int _errorStyle;

		// Token: 0x040004AD RID: 1197
		private bool _emptyCellAllowed = true;

		// Token: 0x040004AE RID: 1198
		private bool _suppress_dropdown_arrow;

		// Token: 0x040004AF RID: 1199
		private bool _ShowPromptBox = true;

		// Token: 0x040004B0 RID: 1200
		private bool _ShowErrorBox = true;

		// Token: 0x040004B1 RID: 1201
		private CellRangeAddressList _regions;

		// Token: 0x040004B2 RID: 1202
		private DVConstraint _constraint;
	}
}

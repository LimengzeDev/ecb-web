using System;
using NPOI.HSSF.Record;
using NPOI.SS.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200019A RID: 410
	public class HSSFDataValidation
	{
		// Token: 0x06000FCA RID: 4042 RVA: 0x0002A17D File Offset: 0x0002837D
		public HSSFDataValidation()
		{
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x0002A1A1 File Offset: 0x000283A1
		public HSSFDataValidation(CellRangeAddressList regions, DVConstraint constraint)
		{
			this._regions = regions;
			this._constraint = constraint;
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x0002A1D4 File Offset: 0x000283D4
		public DVRecord CreateDVRecord(HSSFWorkbook workbook)
		{
			FormulaPair formulaPair = this._constraint.CreateFormulas(workbook);
			return new DVRecord(this._constraint.GetValidationType(), this._constraint.Operator, (int)this._error_style, this._empty_cell_allowed, this.SuppressDropDownArrow, this._constraint.IsExplicitList, this._show_prompt_box, this._prompt_title, this._prompt_text, this._show_error_box, this._error_title, this._error_text, formulaPair.Formula1, formulaPair.Formula2, this._regions);
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06000FCE RID: 4046 RVA: 0x0002A265 File Offset: 0x00028465
		// (set) Token: 0x06000FCD RID: 4045 RVA: 0x0002A25C File Offset: 0x0002845C
		public HSSFDataValidation.DataType DataValidationType
		{
			get
			{
				return this._data_type;
			}
			set
			{
				this._data_type = value;
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000FD0 RID: 4048 RVA: 0x0002A276 File Offset: 0x00028476
		// (set) Token: 0x06000FCF RID: 4047 RVA: 0x0002A26D File Offset: 0x0002846D
		public HSSFDataValidation.ERRORSTYLE ErrorStyle
		{
			get
			{
				return this._error_style;
			}
			set
			{
				this._error_style = value;
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000FD2 RID: 4050 RVA: 0x0002A287 File Offset: 0x00028487
		// (set) Token: 0x06000FD1 RID: 4049 RVA: 0x0002A27E File Offset: 0x0002847E
		public bool ExplicitListFormula
		{
			get
			{
				return this._data_type == HSSFDataValidation.DataType.LIST && this._list_explicit_formula;
			}
			set
			{
				this._list_explicit_formula = value;
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06000FD4 RID: 4052 RVA: 0x0002A2A3 File Offset: 0x000284A3
		// (set) Token: 0x06000FD3 RID: 4051 RVA: 0x0002A29A File Offset: 0x0002849A
		public bool EmptyCellAllowed
		{
			get
			{
				return this._empty_cell_allowed;
			}
			set
			{
				this._empty_cell_allowed = value;
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000FD5 RID: 4053 RVA: 0x0002A2AB File Offset: 0x000284AB
		// (set) Token: 0x06000FD6 RID: 4054 RVA: 0x0002A2BE File Offset: 0x000284BE
		public bool SuppressDropDownArrow
		{
			get
			{
				return this._data_type == HSSFDataValidation.DataType.LIST && this._surpress_dropdown_arrow;
			}
			set
			{
				this._surpress_dropdown_arrow = value;
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000FD7 RID: 4055 RVA: 0x0002A2C7 File Offset: 0x000284C7
		// (set) Token: 0x06000FD8 RID: 4056 RVA: 0x0002A2E1 File Offset: 0x000284E1
		public bool ShowPromptBox
		{
			get
			{
				return (this.PromptBoxText != null || this.PromptBoxTitle != null) && this._show_prompt_box;
			}
			set
			{
				this._show_prompt_box = value;
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x0002A2EA File Offset: 0x000284EA
		// (set) Token: 0x06000FDA RID: 4058 RVA: 0x0002A304 File Offset: 0x00028504
		public bool ShowErrorBox
		{
			get
			{
				return (this.ErrorBoxText != null || this.ErrorBoxTitle != null) && this._show_error_box;
			}
			set
			{
				this._show_error_box = value;
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06000FDC RID: 4060 RVA: 0x0002A316 File Offset: 0x00028516
		// (set) Token: 0x06000FDB RID: 4059 RVA: 0x0002A30D File Offset: 0x0002850D
		public HSSFDataValidation.OperatorType Operator
		{
			get
			{
				return this._operator;
			}
			set
			{
				this._operator = value;
			}
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x0002A31E File Offset: 0x0002851E
		public void CreatePromptBox(string title, string text)
		{
			this._prompt_title = title;
			this._prompt_text = text;
			this.ShowPromptBox = true;
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06000FDE RID: 4062 RVA: 0x0002A335 File Offset: 0x00028535
		public string PromptBoxTitle
		{
			get
			{
				return this._prompt_title;
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06000FDF RID: 4063 RVA: 0x0002A33D File Offset: 0x0002853D
		public string PromptBoxText
		{
			get
			{
				return this._prompt_text;
			}
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x0002A345 File Offset: 0x00028545
		public void CreateErrorBox(string title, string text)
		{
			this._error_title = title;
			this._error_text = text;
			this.ShowErrorBox = true;
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x0002A35C File Offset: 0x0002855C
		public string ErrorBoxTitle
		{
			get
			{
				return this._error_title;
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x0002A364 File Offset: 0x00028564
		public string ErrorBoxText
		{
			get
			{
				return this._error_text;
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06000FE4 RID: 4068 RVA: 0x0002A375 File Offset: 0x00028575
		// (set) Token: 0x06000FE3 RID: 4067 RVA: 0x0002A36C File Offset: 0x0002856C
		public string FirstFormula
		{
			get
			{
				return this._string_first_formula;
			}
			set
			{
				this._string_first_formula = value;
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06000FE6 RID: 4070 RVA: 0x0002A386 File Offset: 0x00028586
		// (set) Token: 0x06000FE5 RID: 4069 RVA: 0x0002A37D File Offset: 0x0002857D
		public string SecondFormula
		{
			get
			{
				return this._string_sec_formula;
			}
			set
			{
				this._string_sec_formula = value;
			}
		}

		// Token: 0x040006C9 RID: 1737
		private string _prompt_title;

		// Token: 0x040006CA RID: 1738
		private string _prompt_text;

		// Token: 0x040006CB RID: 1739
		private string _error_title;

		// Token: 0x040006CC RID: 1740
		private string _error_text;

		// Token: 0x040006CD RID: 1741
		private string _string_first_formula;

		// Token: 0x040006CE RID: 1742
		private string _string_sec_formula;

		// Token: 0x040006CF RID: 1743
		private HSSFDataValidation.DataType _data_type;

		// Token: 0x040006D0 RID: 1744
		private HSSFDataValidation.ERRORSTYLE _error_style;

		// Token: 0x040006D1 RID: 1745
		private bool _list_explicit_formula = true;

		// Token: 0x040006D2 RID: 1746
		private bool _empty_cell_allowed = true;

		// Token: 0x040006D3 RID: 1747
		private bool _surpress_dropdown_arrow;

		// Token: 0x040006D4 RID: 1748
		private bool _show_prompt_box = true;

		// Token: 0x040006D5 RID: 1749
		private bool _show_error_box = true;

		// Token: 0x040006D6 RID: 1750
		private HSSFDataValidation.OperatorType _operator;

		// Token: 0x040006D7 RID: 1751
		private DVConstraint _constraint;

		// Token: 0x040006D8 RID: 1752
		private CellRangeAddressList _regions;

		// Token: 0x0200019B RID: 411
		public enum ERRORSTYLE
		{
			// Token: 0x040006DA RID: 1754
			STOP,
			// Token: 0x040006DB RID: 1755
			WARNING,
			// Token: 0x040006DC RID: 1756
			INFO
		}

		// Token: 0x0200019C RID: 412
		public enum DataType
		{
			// Token: 0x040006DE RID: 1758
			ANY,
			// Token: 0x040006DF RID: 1759
			INTEGER,
			// Token: 0x040006E0 RID: 1760
			DECIMAL,
			// Token: 0x040006E1 RID: 1761
			LIST,
			// Token: 0x040006E2 RID: 1762
			DATE,
			// Token: 0x040006E3 RID: 1763
			TIME,
			// Token: 0x040006E4 RID: 1764
			TEXT_LENGTH,
			// Token: 0x040006E5 RID: 1765
			FORMULA
		}

		// Token: 0x0200019D RID: 413
		public enum OperatorType
		{
			// Token: 0x040006E7 RID: 1767
			BETWEEN,
			// Token: 0x040006E8 RID: 1768
			NOT_BETWEEN,
			// Token: 0x040006E9 RID: 1769
			EQUAL,
			// Token: 0x040006EA RID: 1770
			NOT_EQUAL,
			// Token: 0x040006EB RID: 1771
			GREATER_THAN,
			// Token: 0x040006EC RID: 1772
			LESS_THAN,
			// Token: 0x040006ED RID: 1773
			GREATER_OR_EQUAL,
			// Token: 0x040006EE RID: 1774
			LESS_OR_EQUAL
		}
	}
}

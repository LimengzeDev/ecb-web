using System;
using System.Text;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000252 RID: 594
	public class DVRecord : StandardRecord
	{
		// Token: 0x06001563 RID: 5475 RVA: 0x0004D650 File Offset: 0x0004B850
		public DVRecord()
		{
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x0004D6E8 File Offset: 0x0004B8E8
		public DVRecord(int validationType, int operator1, int errorStyle, bool emptyCellAllowed, bool suppressDropDownArrow, bool isExplicitList, bool showPromptBox, string promptTitle, string promptText, bool showErrorBox, string errorTitle, string errorText, Ptg[] formula1, Ptg[] formula2, CellRangeAddressList regions)
		{
			int num = 0;
			num = this.opt_data_type.SetValue(num, validationType);
			num = this.opt_condition_operator.SetValue(num, operator1);
			num = this.opt_error_style.SetValue(num, errorStyle);
			num = this.opt_empty_cell_allowed.SetBoolean(num, emptyCellAllowed);
			num = this.opt_suppress_dropdown_arrow.SetBoolean(num, suppressDropDownArrow);
			num = this.opt_string_list_formula.SetBoolean(num, isExplicitList);
			num = this.opt_show_prompt_on_cell_selected.SetBoolean(num, showPromptBox);
			num = this.opt_show_error_on_invalid_value.SetBoolean(num, showErrorBox);
			this._option_flags = num;
			this._promptTitle = DVRecord.ResolveTitleText(promptTitle);
			this._promptText = DVRecord.ResolveTitleText(promptText);
			this._errorTitle = DVRecord.ResolveTitleText(errorTitle);
			this._errorText = DVRecord.ResolveTitleText(errorText);
			this._formula1 = Formula.Create(formula1);
			this._formula2 = Formula.Create(formula2);
			this._regions = regions;
		}

		// Token: 0x06001565 RID: 5477 RVA: 0x0004D854 File Offset: 0x0004BA54
		public DVRecord(RecordInputStream in1)
		{
			this._option_flags = in1.ReadInt();
			this._promptTitle = DVRecord.ReadUnicodeString(in1);
			this._errorTitle = DVRecord.ReadUnicodeString(in1);
			this._promptText = DVRecord.ReadUnicodeString(in1);
			this._errorText = DVRecord.ReadUnicodeString(in1);
			int encodedTokenLen = in1.ReadUShort();
			this._not_used_1 = in1.ReadShort();
			this._formula1 = Formula.Read(encodedTokenLen, in1);
			int encodedTokenLen2 = in1.ReadUShort();
			this._not_used_2 = in1.ReadShort();
			this._formula2 = Formula.Read(encodedTokenLen2, in1);
			this._regions = new CellRangeAddressList(in1);
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x0004D974 File Offset: 0x0004BB74
		private static UnicodeString ResolveTitleText(string str)
		{
			if (str == null || str.Length < 1)
			{
				return DVRecord.NULL_TEXT_STRING;
			}
			return new UnicodeString(str);
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x0004D98E File Offset: 0x0004BB8E
		private static string ResolveTitleString(UnicodeString us)
		{
			if (us == null || us.Equals(DVRecord.NULL_TEXT_STRING))
			{
				return null;
			}
			return us.String;
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x0004D9A8 File Offset: 0x0004BBA8
		private static UnicodeString ReadUnicodeString(RecordInputStream in1)
		{
			return new UnicodeString(in1);
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06001569 RID: 5481 RVA: 0x0004D9B0 File Offset: 0x0004BBB0
		// (set) Token: 0x0600156A RID: 5482 RVA: 0x0004D9C3 File Offset: 0x0004BBC3
		public int DataType
		{
			get
			{
				return this.opt_data_type.GetValue(this._option_flags);
			}
			set
			{
				this._option_flags = this.opt_data_type.SetValue(this._option_flags, value);
			}
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x0600156B RID: 5483 RVA: 0x0004D9DD File Offset: 0x0004BBDD
		// (set) Token: 0x0600156C RID: 5484 RVA: 0x0004D9F0 File Offset: 0x0004BBF0
		public int ErrorStyle
		{
			get
			{
				return this.opt_error_style.GetValue(this._option_flags);
			}
			set
			{
				this._option_flags = this.opt_error_style.SetValue(this._option_flags, value);
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x0600156D RID: 5485 RVA: 0x0004DA0A File Offset: 0x0004BC0A
		// (set) Token: 0x0600156E RID: 5486 RVA: 0x0004DA1D File Offset: 0x0004BC1D
		public bool ListExplicitFormula
		{
			get
			{
				return this.opt_string_list_formula.IsSet(this._option_flags);
			}
			set
			{
				this._option_flags = this.opt_string_list_formula.SetBoolean(this._option_flags, value);
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x0600156F RID: 5487 RVA: 0x0004DA37 File Offset: 0x0004BC37
		// (set) Token: 0x06001570 RID: 5488 RVA: 0x0004DA4A File Offset: 0x0004BC4A
		public bool EmptyCellAllowed
		{
			get
			{
				return this.opt_empty_cell_allowed.IsSet(this._option_flags);
			}
			set
			{
				this._option_flags = this.opt_empty_cell_allowed.SetBoolean(this._option_flags, value);
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06001571 RID: 5489 RVA: 0x0004DA64 File Offset: 0x0004BC64
		public bool SuppressDropdownArrow
		{
			get
			{
				return this.opt_suppress_dropdown_arrow.IsSet(this._option_flags);
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001572 RID: 5490 RVA: 0x0004DA77 File Offset: 0x0004BC77
		public bool ShowPromptOnCellSelected
		{
			get
			{
				return this.opt_show_prompt_on_cell_selected.IsSet(this._option_flags);
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001573 RID: 5491 RVA: 0x0004DA8A File Offset: 0x0004BC8A
		// (set) Token: 0x06001574 RID: 5492 RVA: 0x0004DA9D File Offset: 0x0004BC9D
		public bool ShowErrorOnInvalidValue
		{
			get
			{
				return this.opt_show_error_on_invalid_value.IsSet(this._option_flags);
			}
			set
			{
				this._option_flags = this.opt_show_error_on_invalid_value.SetBoolean(this._option_flags, value);
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001575 RID: 5493 RVA: 0x0004DAB7 File Offset: 0x0004BCB7
		// (set) Token: 0x06001576 RID: 5494 RVA: 0x0004DACA File Offset: 0x0004BCCA
		public int ConditionOperator
		{
			get
			{
				return this.opt_condition_operator.GetValue(this._option_flags);
			}
			set
			{
				this._option_flags = this.opt_condition_operator.SetValue(this._option_flags, value);
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06001577 RID: 5495 RVA: 0x0004DAE4 File Offset: 0x0004BCE4
		public string PromptTitle
		{
			get
			{
				return DVRecord.ResolveTitleString(this._promptTitle);
			}
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06001578 RID: 5496 RVA: 0x0004DAF1 File Offset: 0x0004BCF1
		public string ErrorTitle
		{
			get
			{
				return DVRecord.ResolveTitleString(this._errorTitle);
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06001579 RID: 5497 RVA: 0x0004DAFE File Offset: 0x0004BCFE
		public string PromptText
		{
			get
			{
				return DVRecord.ResolveTitleString(this._promptText);
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x0600157A RID: 5498 RVA: 0x0004DB0B File Offset: 0x0004BD0B
		public string ErrorText
		{
			get
			{
				return DVRecord.ResolveTitleString(this._errorText);
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x0600157B RID: 5499 RVA: 0x0004DB18 File Offset: 0x0004BD18
		public Ptg[] Formula1
		{
			get
			{
				return Formula.GetTokens(this._formula1);
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x0600157C RID: 5500 RVA: 0x0004DB25 File Offset: 0x0004BD25
		public Ptg[] Formula2
		{
			get
			{
				return Formula.GetTokens(this._formula2);
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x0600157D RID: 5501 RVA: 0x0004DB32 File Offset: 0x0004BD32
		// (set) Token: 0x0600157E RID: 5502 RVA: 0x0004DB3A File Offset: 0x0004BD3A
		public CellRangeAddressList CellRangeAddress
		{
			get
			{
				return this._regions;
			}
			set
			{
				this._regions = value;
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x0600157F RID: 5503 RVA: 0x0004DB43 File Offset: 0x0004BD43
		public int OptionFlags
		{
			get
			{
				return this._option_flags;
			}
		}

		// Token: 0x06001580 RID: 5504 RVA: 0x0004DB4C File Offset: 0x0004BD4C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			return stringBuilder.ToString();
		}

		// Token: 0x06001581 RID: 5505 RVA: 0x0004DB68 File Offset: 0x0004BD68
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteInt(this._option_flags);
			DVRecord.SerializeUnicodeString(this._promptTitle, out1);
			DVRecord.SerializeUnicodeString(this._errorTitle, out1);
			DVRecord.SerializeUnicodeString(this._promptText, out1);
			DVRecord.SerializeUnicodeString(this._errorText, out1);
			out1.WriteShort(this._formula1.EncodedTokenSize);
			out1.WriteShort((int)this._not_used_1);
			this._formula1.SerializeTokens(out1);
			out1.WriteShort(this._formula2.EncodedTokenSize);
			out1.WriteShort((int)this._not_used_2);
			this._formula2.SerializeTokens(out1);
			this._regions.Serialize(out1);
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x0004DC0F File Offset: 0x0004BE0F
		private static void SerializeUnicodeString(UnicodeString us, ILittleEndianOutput out1)
		{
			StringUtil.WriteUnicodeString(out1, us.String);
		}

		// Token: 0x06001583 RID: 5507 RVA: 0x0004DC20 File Offset: 0x0004BE20
		private static int GetUnicodeStringSize(UnicodeString us)
		{
			string @string = us.String;
			return 3 + @string.Length * (StringUtil.HasMultibyte(@string) ? 2 : 1);
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06001584 RID: 5508 RVA: 0x0004DC4C File Offset: 0x0004BE4C
		protected override int DataSize
		{
			get
			{
				int num = 12;
				num += DVRecord.GetUnicodeStringSize(this._promptTitle);
				num += DVRecord.GetUnicodeStringSize(this._errorTitle);
				num += DVRecord.GetUnicodeStringSize(this._promptText);
				num += DVRecord.GetUnicodeStringSize(this._errorText);
				num += this._formula1.EncodedTokenSize;
				num += this._formula2.EncodedTokenSize;
				return num + this._regions.Size;
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06001585 RID: 5509 RVA: 0x0004DCBF File Offset: 0x0004BEBF
		public override short Sid
		{
			get
			{
				return 446;
			}
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x0004DCC6 File Offset: 0x0004BEC6
		public override object Clone()
		{
			return base.CloneViaReserialise();
		}

		// Token: 0x04000BDC RID: 3036
		public const short sid = 446;

		// Token: 0x04000BDD RID: 3037
		public const int STRING_PROMPT_TITLE = 0;

		// Token: 0x04000BDE RID: 3038
		public const int STRING_ERROR_TITLE = 1;

		// Token: 0x04000BDF RID: 3039
		public const int STRING_PROMPT_TEXT = 2;

		// Token: 0x04000BE0 RID: 3040
		public const int STRING_ERROR_TEXT = 3;

		// Token: 0x04000BE1 RID: 3041
		private static readonly UnicodeString NULL_TEXT_STRING = new UnicodeString("\0");

		// Token: 0x04000BE2 RID: 3042
		private int _option_flags;

		// Token: 0x04000BE3 RID: 3043
		private UnicodeString _promptTitle;

		// Token: 0x04000BE4 RID: 3044
		private UnicodeString _errorTitle;

		// Token: 0x04000BE5 RID: 3045
		private UnicodeString _promptText;

		// Token: 0x04000BE6 RID: 3046
		private UnicodeString _errorText;

		// Token: 0x04000BE7 RID: 3047
		private short _not_used_1 = 16352;

		// Token: 0x04000BE8 RID: 3048
		private Formula _formula1;

		// Token: 0x04000BE9 RID: 3049
		private short _not_used_2;

		// Token: 0x04000BEA RID: 3050
		private Formula _formula2;

		// Token: 0x04000BEB RID: 3051
		private CellRangeAddressList _regions;

		// Token: 0x04000BEC RID: 3052
		private BitField opt_data_type = new BitField(15);

		// Token: 0x04000BED RID: 3053
		private BitField opt_error_style = new BitField(112);

		// Token: 0x04000BEE RID: 3054
		private BitField opt_string_list_formula = new BitField(128);

		// Token: 0x04000BEF RID: 3055
		private BitField opt_empty_cell_allowed = new BitField(256);

		// Token: 0x04000BF0 RID: 3056
		private BitField opt_suppress_dropdown_arrow = new BitField(512);

		// Token: 0x04000BF1 RID: 3057
		private BitField opt_show_prompt_on_cell_selected = new BitField(262144);

		// Token: 0x04000BF2 RID: 3058
		private BitField opt_show_error_on_invalid_value = new BitField(524288);

		// Token: 0x04000BF3 RID: 3059
		private BitField opt_condition_operator = new BitField(15728640);
	}
}

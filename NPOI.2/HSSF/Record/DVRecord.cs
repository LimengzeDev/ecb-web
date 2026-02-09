using System;
using System.Text;
using NPOI.HSSF.Record.Formula;
using NPOI.SS.Formula;
using NPOI.SS.Util;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000330 RID: 816
	public class DVRecord : StandardRecord
	{
		// Token: 0x06001E2B RID: 7723 RVA: 0x00056F74 File Offset: 0x00055174
		public DVRecord()
		{
		}

		// Token: 0x06001E2C RID: 7724 RVA: 0x0005700C File Offset: 0x0005520C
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

		// Token: 0x06001E2D RID: 7725 RVA: 0x00057178 File Offset: 0x00055378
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

		// Token: 0x06001E2E RID: 7726 RVA: 0x00057298 File Offset: 0x00055498
		private static UnicodeString ResolveTitleText(string str)
		{
			if (str == null || str.Length < 1)
			{
				return DVRecord.NULL_TEXT_STRING;
			}
			return new UnicodeString(str);
		}

		// Token: 0x06001E2F RID: 7727 RVA: 0x000572B2 File Offset: 0x000554B2
		private static UnicodeString ReadUnicodeString(RecordInputStream in1)
		{
			return new UnicodeString(in1);
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06001E30 RID: 7728 RVA: 0x000572BA File Offset: 0x000554BA
		// (set) Token: 0x06001E31 RID: 7729 RVA: 0x000572CD File Offset: 0x000554CD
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

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06001E32 RID: 7730 RVA: 0x000572E7 File Offset: 0x000554E7
		// (set) Token: 0x06001E33 RID: 7731 RVA: 0x000572FA File Offset: 0x000554FA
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

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06001E34 RID: 7732 RVA: 0x00057314 File Offset: 0x00055514
		// (set) Token: 0x06001E35 RID: 7733 RVA: 0x00057327 File Offset: 0x00055527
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

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06001E36 RID: 7734 RVA: 0x00057341 File Offset: 0x00055541
		// (set) Token: 0x06001E37 RID: 7735 RVA: 0x00057354 File Offset: 0x00055554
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

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06001E38 RID: 7736 RVA: 0x0005736E File Offset: 0x0005556E
		public bool ShowPromptOnCellSelected
		{
			get
			{
				return this.opt_show_prompt_on_cell_selected.IsSet(this._option_flags);
			}
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06001E39 RID: 7737 RVA: 0x00057381 File Offset: 0x00055581
		// (set) Token: 0x06001E3A RID: 7738 RVA: 0x00057394 File Offset: 0x00055594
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

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06001E3B RID: 7739 RVA: 0x000573AE File Offset: 0x000555AE
		// (set) Token: 0x06001E3C RID: 7740 RVA: 0x000573C1 File Offset: 0x000555C1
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

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06001E3D RID: 7741 RVA: 0x000573DB File Offset: 0x000555DB
		// (set) Token: 0x06001E3E RID: 7742 RVA: 0x000573E3 File Offset: 0x000555E3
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

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06001E3F RID: 7743 RVA: 0x000573EC File Offset: 0x000555EC
		public int OptionFlags
		{
			get
			{
				return this._option_flags;
			}
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x000573F4 File Offset: 0x000555F4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			return stringBuilder.ToString();
		}

		// Token: 0x06001E41 RID: 7745 RVA: 0x00057410 File Offset: 0x00055610
		public override void Serialize(LittleEndianOutput out1)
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

		// Token: 0x06001E42 RID: 7746 RVA: 0x000574B7 File Offset: 0x000556B7
		private static void SerializeUnicodeString(UnicodeString us, LittleEndianOutput out1)
		{
			StringUtil.WriteUnicodeString(out1, us.String);
		}

		// Token: 0x06001E43 RID: 7747 RVA: 0x000574C8 File Offset: 0x000556C8
		private static int GetUnicodeStringSize(UnicodeString us)
		{
			string @string = us.String;
			return 3 + @string.Length * (StringUtil.HasMultibyte(@string) ? 2 : 1);
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06001E44 RID: 7748 RVA: 0x000574F4 File Offset: 0x000556F4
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

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06001E45 RID: 7749 RVA: 0x00057567 File Offset: 0x00055767
		public override short Sid
		{
			get
			{
				return 446;
			}
		}

		// Token: 0x06001E46 RID: 7750 RVA: 0x0005756E File Offset: 0x0005576E
		public override object Clone()
		{
			return this.CloneViaReserialise();
		}

		// Token: 0x04000E85 RID: 3717
		public const short sid = 446;

		// Token: 0x04000E86 RID: 3718
		private static UnicodeString NULL_TEXT_STRING = new UnicodeString("\0");

		// Token: 0x04000E87 RID: 3719
		private int _option_flags;

		// Token: 0x04000E88 RID: 3720
		private UnicodeString _promptTitle;

		// Token: 0x04000E89 RID: 3721
		private UnicodeString _errorTitle;

		// Token: 0x04000E8A RID: 3722
		private UnicodeString _promptText;

		// Token: 0x04000E8B RID: 3723
		private UnicodeString _errorText;

		// Token: 0x04000E8C RID: 3724
		private short _not_used_1 = 16352;

		// Token: 0x04000E8D RID: 3725
		private Formula _formula1;

		// Token: 0x04000E8E RID: 3726
		private short _not_used_2;

		// Token: 0x04000E8F RID: 3727
		private Formula _formula2;

		// Token: 0x04000E90 RID: 3728
		private CellRangeAddressList _regions;

		// Token: 0x04000E91 RID: 3729
		public static int STRING_PROMPT_TITLE = 0;

		// Token: 0x04000E92 RID: 3730
		public static int STRING_ERROR_TITLE = 1;

		// Token: 0x04000E93 RID: 3731
		public static int STRING_PROMPT_TEXT = 2;

		// Token: 0x04000E94 RID: 3732
		public static int STRING_ERROR_TEXT = 3;

		// Token: 0x04000E95 RID: 3733
		private BitField opt_data_type = new BitField(15);

		// Token: 0x04000E96 RID: 3734
		private BitField opt_error_style = new BitField(112);

		// Token: 0x04000E97 RID: 3735
		private BitField opt_string_list_formula = new BitField(128);

		// Token: 0x04000E98 RID: 3736
		private BitField opt_empty_cell_allowed = new BitField(256);

		// Token: 0x04000E99 RID: 3737
		private BitField opt_suppress_dropdown_arrow = new BitField(512);

		// Token: 0x04000E9A RID: 3738
		private BitField opt_show_prompt_on_cell_selected = new BitField(262144);

		// Token: 0x04000E9B RID: 3739
		private BitField opt_show_error_on_invalid_value = new BitField(524288);

		// Token: 0x04000E9C RID: 3740
		private BitField opt_condition_operator = new BitField(15728640);
	}
}

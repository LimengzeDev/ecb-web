using System;
using System.Text;
using NPOI.HSSF.Record.Cont;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000281 RID: 641
	public class NameRecord : ContinuableRecord
	{
		// Token: 0x060017FD RID: 6141 RVA: 0x00054C5A File Offset: 0x00052E5A
		public static bool IsFormula(int optValue)
		{
			return (optValue & 15) == 0;
		}

		// Token: 0x060017FE RID: 6142 RVA: 0x00054C64 File Offset: 0x00052E64
		public NameRecord()
		{
			this.field_13_name_definition = Formula.Create(Ptg.EMPTY_PTG_ARRAY);
			this.field_12_name_text = "";
			this.field_14_custom_menu_text = "";
			this.field_15_description_text = "";
			this.field_16_help_topic_text = "";
			this.field_17_status_bar_text = "";
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x060017FF RID: 6143 RVA: 0x00054CC0 File Offset: 0x00052EC0
		protected int DataSize
		{
			get
			{
				return 13 + this.NameRawSize + this.field_14_custom_menu_text.Length + this.field_15_description_text.Length + this.field_16_help_topic_text.Length + this.field_17_status_bar_text.Length + this.field_13_name_definition.EncodedSize;
			}
		}

		// Token: 0x06001800 RID: 6144 RVA: 0x00054D14 File Offset: 0x00052F14
		public NameRecord(RecordInputStream ris)
		{
			byte[] buf = ris.ReadAllContinuedRemainder();
			ILittleEndianInput littleEndianInput = new LittleEndianByteArrayInputStream(buf);
			this.field_1_option_flag = littleEndianInput.ReadShort();
			this.field_2_keyboard_shortcut = (byte)littleEndianInput.ReadByte();
			int nChars = littleEndianInput.ReadByte();
			int encodedTokenLen = (int)littleEndianInput.ReadShort();
			this.field_5_externSheetIndex_plus1 = littleEndianInput.ReadShort();
			this.field_6_sheetNumber = littleEndianInput.ReadUShort();
			int num = littleEndianInput.ReadUByte();
			int num2 = littleEndianInput.ReadUByte();
			int num3 = littleEndianInput.ReadUByte();
			int num4 = littleEndianInput.ReadUByte();
			this.field_11_nameIsMultibyte = (littleEndianInput.ReadByte() != 0);
			if (this.IsBuiltInName)
			{
				this.field_12_built_in_code = (byte)littleEndianInput.ReadByte();
			}
			else if (this.field_11_nameIsMultibyte)
			{
				this.field_12_name_text = StringUtil.ReadUnicodeLE(littleEndianInput, nChars);
			}
			else
			{
				this.field_12_name_text = StringUtil.ReadCompressedUnicode(littleEndianInput, nChars);
			}
			int totalEncodedLen = littleEndianInput.Available() - (num + num2 + num3 + num4);
			this.field_13_name_definition = Formula.Read(encodedTokenLen, littleEndianInput, totalEncodedLen);
			this.field_14_custom_menu_text = StringUtil.ReadCompressedUnicode(littleEndianInput, num);
			this.field_15_description_text = StringUtil.ReadCompressedUnicode(littleEndianInput, num2);
			this.field_16_help_topic_text = StringUtil.ReadCompressedUnicode(littleEndianInput, num3);
			this.field_17_status_bar_text = StringUtil.ReadCompressedUnicode(littleEndianInput, num4);
		}

		// Token: 0x06001801 RID: 6145 RVA: 0x00054E3C File Offset: 0x0005303C
		public NameRecord(byte builtin, int sheetNumber) : this()
		{
			this.field_12_built_in_code = builtin;
			this.OptionFlag = (this.field_1_option_flag | 32);
			this.field_6_sheetNumber = sheetNumber;
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06001802 RID: 6146 RVA: 0x00054E64 File Offset: 0x00053064
		public byte FnGroup
		{
			get
			{
				int num = (int)(this.field_1_option_flag & 4032);
				return (byte)(num >> 4);
			}
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06001803 RID: 6147 RVA: 0x00054E82 File Offset: 0x00053082
		// (set) Token: 0x06001804 RID: 6148 RVA: 0x00054E8A File Offset: 0x0005308A
		public short OptionFlag
		{
			get
			{
				return this.field_1_option_flag;
			}
			set
			{
				this.field_1_option_flag = value;
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06001805 RID: 6149 RVA: 0x00054E93 File Offset: 0x00053093
		// (set) Token: 0x06001806 RID: 6150 RVA: 0x00054E9B File Offset: 0x0005309B
		public byte KeyboardShortcut
		{
			get
			{
				return this.field_2_keyboard_shortcut;
			}
			set
			{
				this.field_2_keyboard_shortcut = value;
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06001807 RID: 6151 RVA: 0x00054EA4 File Offset: 0x000530A4
		public byte NameTextLength
		{
			get
			{
				if (this.IsBuiltInName)
				{
					return 1;
				}
				return (byte)this.field_12_name_text.Length;
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06001808 RID: 6152 RVA: 0x00054EBC File Offset: 0x000530BC
		private int NameRawSize
		{
			get
			{
				if (this.IsBuiltInName)
				{
					return 1;
				}
				int length = this.field_12_name_text.Length;
				if (this.field_11_nameIsMultibyte)
				{
					return 2 * length;
				}
				return length;
			}
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x00054EEC File Offset: 0x000530EC
		public void SetFunction(bool function)
		{
			if (function)
			{
				this.field_1_option_flag |= 2;
				return;
			}
			this.field_1_option_flag &= -3;
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x0600180A RID: 6154 RVA: 0x00054F11 File Offset: 0x00053111
		public bool HasFormula
		{
			get
			{
				return NameRecord.IsFormula((int)this.field_1_option_flag) && this.field_13_name_definition.EncodedTokenSize > 0;
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x0600180B RID: 6155 RVA: 0x00054F30 File Offset: 0x00053130
		// (set) Token: 0x0600180C RID: 6156 RVA: 0x00054F40 File Offset: 0x00053140
		public bool IsHiddenName
		{
			get
			{
				return (this.field_1_option_flag & 1) != 0;
			}
			set
			{
				if (value)
				{
					this.field_1_option_flag |= 1;
					return;
				}
				this.field_1_option_flag &= -2;
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x0600180D RID: 6157 RVA: 0x00054F65 File Offset: 0x00053165
		// (set) Token: 0x0600180E RID: 6158 RVA: 0x00054F75 File Offset: 0x00053175
		public bool IsFunctionName
		{
			get
			{
				return (this.field_1_option_flag & 2) != 0;
			}
			set
			{
				if (value)
				{
					this.field_1_option_flag |= 2;
					return;
				}
				this.field_1_option_flag &= -3;
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x0600180F RID: 6159 RVA: 0x00054F9A File Offset: 0x0005319A
		public bool IsCommandName
		{
			get
			{
				return (this.field_1_option_flag & 4) != 0;
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06001810 RID: 6160 RVA: 0x00054FAA File Offset: 0x000531AA
		public bool IsMacro
		{
			get
			{
				return (this.field_1_option_flag & 8) != 0;
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06001811 RID: 6161 RVA: 0x00054FBA File Offset: 0x000531BA
		public bool IsComplexFunction
		{
			get
			{
				return (this.field_1_option_flag & 16) != 0;
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06001812 RID: 6162 RVA: 0x00054FCB File Offset: 0x000531CB
		public bool IsBuiltInName
		{
			get
			{
				return (this.OptionFlag & 32) != 0;
			}
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06001813 RID: 6163 RVA: 0x00054FDC File Offset: 0x000531DC
		// (set) Token: 0x06001814 RID: 6164 RVA: 0x00054FF9 File Offset: 0x000531F9
		public string NameText
		{
			get
			{
				if (!this.IsBuiltInName)
				{
					return this.field_12_name_text;
				}
				return this.TranslateBuiltInName(this.BuiltInName);
			}
			set
			{
				this.field_12_name_text = value;
				this.field_11_nameIsMultibyte = StringUtil.HasMultibyte(value);
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06001815 RID: 6165 RVA: 0x0005500E File Offset: 0x0005320E
		public byte BuiltInName
		{
			get
			{
				return this.field_12_built_in_code;
			}
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06001816 RID: 6166 RVA: 0x00055016 File Offset: 0x00053216
		// (set) Token: 0x06001817 RID: 6167 RVA: 0x00055023 File Offset: 0x00053223
		public Ptg[] NameDefinition
		{
			get
			{
				return this.field_13_name_definition.Tokens;
			}
			set
			{
				this.field_13_name_definition = Formula.Create(value);
			}
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06001818 RID: 6168 RVA: 0x00055031 File Offset: 0x00053231
		// (set) Token: 0x06001819 RID: 6169 RVA: 0x00055039 File Offset: 0x00053239
		public string CustomMenuText
		{
			get
			{
				return this.field_14_custom_menu_text;
			}
			set
			{
				this.field_14_custom_menu_text = value;
			}
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x0600181A RID: 6170 RVA: 0x00055042 File Offset: 0x00053242
		// (set) Token: 0x0600181B RID: 6171 RVA: 0x0005504A File Offset: 0x0005324A
		public string DescriptionText
		{
			get
			{
				return this.field_15_description_text;
			}
			set
			{
				this.field_15_description_text = value;
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x0600181C RID: 6172 RVA: 0x00055053 File Offset: 0x00053253
		// (set) Token: 0x0600181D RID: 6173 RVA: 0x0005505B File Offset: 0x0005325B
		public string HelpTopicText
		{
			get
			{
				return this.field_16_help_topic_text;
			}
			set
			{
				this.field_16_help_topic_text = value;
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x0600181E RID: 6174 RVA: 0x00055064 File Offset: 0x00053264
		// (set) Token: 0x0600181F RID: 6175 RVA: 0x0005506C File Offset: 0x0005326C
		public string StatusBarText
		{
			get
			{
				return this.field_17_status_bar_text;
			}
			set
			{
				this.field_17_status_bar_text = value;
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06001820 RID: 6176 RVA: 0x00055075 File Offset: 0x00053275
		// (set) Token: 0x06001821 RID: 6177 RVA: 0x0005507D File Offset: 0x0005327D
		public int SheetNumber
		{
			get
			{
				return this.field_6_sheetNumber;
			}
			set
			{
				this.field_6_sheetNumber = value;
			}
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x00055088 File Offset: 0x00053288
		protected override void Serialize(ContinuableRecordOutput out1)
		{
			int length = this.field_14_custom_menu_text.Length;
			int length2 = this.field_15_description_text.Length;
			int length3 = this.field_16_help_topic_text.Length;
			int length4 = this.field_17_status_bar_text.Length;
			out1.WriteShort((int)this.OptionFlag);
			out1.WriteByte((int)this.KeyboardShortcut);
			out1.WriteByte((int)this.NameTextLength);
			out1.WriteShort(this.field_13_name_definition.EncodedTokenSize);
			out1.WriteShort((int)this.field_5_externSheetIndex_plus1);
			out1.WriteShort(this.field_6_sheetNumber);
			out1.WriteByte(length);
			out1.WriteByte(length2);
			out1.WriteByte(length3);
			out1.WriteByte(length4);
			out1.WriteByte(this.field_11_nameIsMultibyte ? 1 : 0);
			if (this.IsBuiltInName)
			{
				out1.WriteByte((int)this.field_12_built_in_code);
			}
			else
			{
				string input = this.field_12_name_text;
				if (this.field_11_nameIsMultibyte)
				{
					StringUtil.PutUnicodeLE(input, out1);
				}
				else
				{
					StringUtil.PutCompressedUnicode(input, out1);
				}
			}
			this.field_13_name_definition.SerializeTokens(out1);
			this.field_13_name_definition.SerializeArrayConstantData(out1);
			StringUtil.PutCompressedUnicode(this.CustomMenuText, out1);
			StringUtil.PutCompressedUnicode(this.DescriptionText, out1);
			StringUtil.PutCompressedUnicode(this.HelpTopicText, out1);
			StringUtil.PutCompressedUnicode(this.StatusBarText, out1);
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06001823 RID: 6179 RVA: 0x000551C0 File Offset: 0x000533C0
		public int ExternSheetNumber
		{
			get
			{
				if (this.field_13_name_definition.EncodedSize < 1)
				{
					return 0;
				}
				Ptg ptg = this.field_13_name_definition.Tokens[0];
				if (ptg.GetType() == typeof(Area3DPtg))
				{
					return ((Area3DPtg)ptg).ExternSheetIndex;
				}
				if (ptg.GetType() == typeof(Ref3DPtg))
				{
					return ((Ref3DPtg)ptg).ExternSheetIndex;
				}
				return 0;
			}
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x00055232 File Offset: 0x00053432
		private Ptg CreateNewPtg()
		{
			return new Area3DPtg("A1:A1", 0);
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06001825 RID: 6181 RVA: 0x0005523F File Offset: 0x0005343F
		public override short Sid
		{
			get
			{
				return 24;
			}
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x00055244 File Offset: 0x00053444
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[NAME]\n");
			stringBuilder.Append("    .option flags         = ").Append(HexDump.ToHex(this.field_1_option_flag)).Append("\n");
			stringBuilder.Append("    .keyboard shortcut    = ").Append(HexDump.ToHex(this.field_2_keyboard_shortcut)).Append("\n");
			stringBuilder.Append("    .Length of the name   = ").Append(this.NameTextLength).Append("\n");
			stringBuilder.Append("    .extSheetIx(1-based, 0=Global)= ").Append(this.field_5_externSheetIndex_plus1).Append("\n");
			stringBuilder.Append("    .sheetTabIx           = ").Append(this.field_6_sheetNumber).Append("\n");
			stringBuilder.Append("    .Length of menu text (Char count)        = ").Append(this.field_14_custom_menu_text.Length).Append("\n");
			stringBuilder.Append("    .Length of description text (Char count) = ").Append(this.field_15_description_text.Length).Append("\n");
			stringBuilder.Append("    .Length of help topic text (Char count)  = ").Append(this.field_16_help_topic_text.Length).Append("\n");
			stringBuilder.Append("    .Length of status bar text (Char count)  = ").Append(this.field_17_status_bar_text.Length).Append("\n");
			stringBuilder.Append("    .Name (Unicode flag)  = ").Append(this.field_11_nameIsMultibyte).Append("\n");
			stringBuilder.Append("    .Name (Unicode text)  = ").Append(this.NameText).Append("\n");
			Ptg[] tokens = this.field_13_name_definition.Tokens;
			stringBuilder.AppendLine("    .Formula (nTokens=" + tokens.Length + "):");
			foreach (Ptg ptg in tokens)
			{
				stringBuilder.Append("       " + ptg.ToString()).Append(ptg.RVAType).Append("\n");
			}
			stringBuilder.Append("    .Menu text (Unicode string without Length field)        = ").Append(this.field_14_custom_menu_text).Append("\n");
			stringBuilder.Append("    .Description text (Unicode string without Length field) = ").Append(this.field_15_description_text).Append("\n");
			stringBuilder.Append("    .Help topic text (Unicode string without Length field)  = ").Append(this.field_16_help_topic_text).Append("\n");
			stringBuilder.Append("    .Status bar text (Unicode string without Length field)  = ").Append(this.field_17_status_bar_text).Append("\n");
			stringBuilder.Append("[/NAME]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x000554EC File Offset: 0x000536EC
		protected string TranslateBuiltInName(byte name)
		{
			switch (name)
			{
			case 0:
				return "Consolidate_Area";
			case 1:
				return "Auto_Open";
			case 2:
				return "Auto_Close";
			case 3:
				return "Extract";
			case 4:
				return "Database";
			case 5:
				return "Criteria";
			case 6:
				return "Print_Area";
			case 7:
				return "Print_Titles";
			case 8:
				return "Recorder";
			case 9:
				return "Data_Form";
			case 10:
				return "Auto_Activate";
			case 11:
				return "Auto_Deactivate";
			case 12:
				return "Sheet_Title";
			case 13:
				return "_FilterDatabase";
			default:
				return "Unknown";
			}
		}

		// Token: 0x04000DF3 RID: 3571
		public const short sid = 24;

		// Token: 0x04000DF4 RID: 3572
		public const byte BUILTIN_CONSOLIDATE_AREA = 0;

		// Token: 0x04000DF5 RID: 3573
		public const byte BUILTIN_AUTO_OPEN = 1;

		// Token: 0x04000DF6 RID: 3574
		public const byte BUILTIN_AUTO_CLOSE = 2;

		// Token: 0x04000DF7 RID: 3575
		public const byte BUILTIN_EXTRACT = 3;

		// Token: 0x04000DF8 RID: 3576
		public const byte BUILTIN_DATABASE = 4;

		// Token: 0x04000DF9 RID: 3577
		public const byte BUILTIN_CRITERIA = 5;

		// Token: 0x04000DFA RID: 3578
		public const byte BUILTIN_PRINT_AREA = 6;

		// Token: 0x04000DFB RID: 3579
		public const byte BUILTIN_PRINT_TITLE = 7;

		// Token: 0x04000DFC RID: 3580
		public const byte BUILTIN_RECORDER = 8;

		// Token: 0x04000DFD RID: 3581
		public const byte BUILTIN_DATA_FORM = 9;

		// Token: 0x04000DFE RID: 3582
		public const byte BUILTIN_AUTO_ACTIVATE = 10;

		// Token: 0x04000DFF RID: 3583
		public const byte BUILTIN_AUTO_DEACTIVATE = 11;

		// Token: 0x04000E00 RID: 3584
		public const byte BUILTIN_SHEET_TITLE = 12;

		// Token: 0x04000E01 RID: 3585
		public const byte BUILTIN_FILTER_DB = 13;

		// Token: 0x04000E02 RID: 3586
		private short field_1_option_flag;

		// Token: 0x04000E03 RID: 3587
		private byte field_2_keyboard_shortcut;

		// Token: 0x04000E04 RID: 3588
		private short field_5_externSheetIndex_plus1;

		// Token: 0x04000E05 RID: 3589
		private int field_6_sheetNumber;

		// Token: 0x04000E06 RID: 3590
		private bool field_11_nameIsMultibyte;

		// Token: 0x04000E07 RID: 3591
		private byte field_12_built_in_code;

		// Token: 0x04000E08 RID: 3592
		private string field_12_name_text;

		// Token: 0x04000E09 RID: 3593
		private Formula field_13_name_definition;

		// Token: 0x04000E0A RID: 3594
		private string field_14_custom_menu_text;

		// Token: 0x04000E0B RID: 3595
		private string field_15_description_text;

		// Token: 0x04000E0C RID: 3596
		private string field_16_help_topic_text;

		// Token: 0x04000E0D RID: 3597
		private string field_17_status_bar_text;

		// Token: 0x02000282 RID: 642
		private enum Option : short
		{
			// Token: 0x04000E0F RID: 3599
			OPT_HIDDEN_NAME = 1,
			// Token: 0x04000E10 RID: 3600
			OPT_FUNCTION_NAME,
			// Token: 0x04000E11 RID: 3601
			OPT_COMMAND_NAME = 4,
			// Token: 0x04000E12 RID: 3602
			OPT_MACRO = 8,
			// Token: 0x04000E13 RID: 3603
			OPT_COMPLEX = 16,
			// Token: 0x04000E14 RID: 3604
			OPT_BUILTIN = 32,
			// Token: 0x04000E15 RID: 3605
			OPT_BINDATA = 4096
		}
	}
}

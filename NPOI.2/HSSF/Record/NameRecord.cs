using System;
using System.Text;
using NPOI.HSSF.Record.Formula;
using NPOI.SS.Formula;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200016D RID: 365
	public class NameRecord : StandardRecord
	{
		// Token: 0x06000DB3 RID: 3507 RVA: 0x0002268D File Offset: 0x0002088D
		public static bool IsFormula(int optValue)
		{
			return (optValue & 15) == 0;
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x00022698 File Offset: 0x00020898
		public NameRecord()
		{
			this.field_13_name_definition = Formula.Create(Ptg.EMPTY_PTG_ARRAY);
			this.field_12_name_text = "";
			this.field_14_custom_menu_text = "";
			this.field_15_description_text = "";
			this.field_16_help_topic_text = "";
			this.field_17_status_bar_text = "";
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000DB5 RID: 3509 RVA: 0x000226F4 File Offset: 0x000208F4
		protected override int DataSize
		{
			get
			{
				return 13 + this.NameRawSize + this.field_14_custom_menu_text.Length + this.field_15_description_text.Length + this.field_16_help_topic_text.Length + this.field_17_status_bar_text.Length + this.field_13_name_definition.EncodedSize;
			}
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x00022748 File Offset: 0x00020948
		public NameRecord(RecordInputStream in1)
		{
			this.field_1_option_flag = in1.ReadShort();
			this.field_2_keyboard_shortcut = (byte)in1.ReadByte();
			int requestedLength = in1.ReadByte();
			int encodedTokenLen = (int)in1.ReadShort();
			this.field_5_externSheetIndex_plus1 = in1.ReadShort();
			this.field_6_sheetNumber = in1.ReadUShort();
			int num = in1.ReadUByte();
			int num2 = in1.ReadUByte();
			int num3 = in1.ReadUByte();
			int num4 = in1.ReadUByte();
			this.field_11_nameIsMultibyte = (in1.ReadByte() != 0);
			if (this.IsBuiltInName)
			{
				this.field_12_built_in_code = (byte)in1.ReadByte();
			}
			else if (this.field_11_nameIsMultibyte)
			{
				this.field_12_name_text = in1.ReadUnicodeLEString(requestedLength);
			}
			else
			{
				this.field_12_name_text = in1.ReadCompressedUnicode(requestedLength);
			}
			int totalEncodedLen = in1.Available() - (num + num2 + num3 + num4);
			this.field_13_name_definition = Formula.Read(encodedTokenLen, in1, totalEncodedLen);
			this.field_14_custom_menu_text = in1.ReadCompressedUnicode(num);
			this.field_15_description_text = in1.ReadCompressedUnicode(num2);
			this.field_16_help_topic_text = in1.ReadCompressedUnicode(num3);
			this.field_17_status_bar_text = in1.ReadCompressedUnicode(num4);
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x0002285C File Offset: 0x00020A5C
		public NameRecord(byte builtin, int sheetNumber) : this()
		{
			this.field_12_built_in_code = builtin;
			this.OptionFlag = (this.field_1_option_flag | 32);
			this.field_6_sheetNumber = sheetNumber;
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000DB8 RID: 3512 RVA: 0x00022884 File Offset: 0x00020A84
		public byte FnGroup
		{
			get
			{
				int num = (int)(this.field_1_option_flag & 4032);
				return (byte)(num >> 4);
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000DB9 RID: 3513 RVA: 0x000228A2 File Offset: 0x00020AA2
		// (set) Token: 0x06000DBA RID: 3514 RVA: 0x000228AA File Offset: 0x00020AAA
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

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000DBB RID: 3515 RVA: 0x000228B3 File Offset: 0x00020AB3
		// (set) Token: 0x06000DBC RID: 3516 RVA: 0x000228BB File Offset: 0x00020ABB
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

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000DBD RID: 3517 RVA: 0x000228C4 File Offset: 0x00020AC4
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

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000DBE RID: 3518 RVA: 0x000228DC File Offset: 0x00020ADC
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

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000DBF RID: 3519 RVA: 0x0002290C File Offset: 0x00020B0C
		public bool HasFormula
		{
			get
			{
				return NameRecord.IsFormula((int)this.field_1_option_flag) && this.field_13_name_definition.EncodedTokenSize > 0;
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000DC0 RID: 3520 RVA: 0x0002292B File Offset: 0x00020B2B
		// (set) Token: 0x06000DC1 RID: 3521 RVA: 0x0002293B File Offset: 0x00020B3B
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

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000DC2 RID: 3522 RVA: 0x00022960 File Offset: 0x00020B60
		// (set) Token: 0x06000DC3 RID: 3523 RVA: 0x00022970 File Offset: 0x00020B70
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

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000DC4 RID: 3524 RVA: 0x00022995 File Offset: 0x00020B95
		public bool IsCommandName
		{
			get
			{
				return (this.field_1_option_flag & 4) != 0;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000DC5 RID: 3525 RVA: 0x000229A5 File Offset: 0x00020BA5
		public bool IsMacro
		{
			get
			{
				return (this.field_1_option_flag & 8) != 0;
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x000229B5 File Offset: 0x00020BB5
		public bool IsComplexFunction
		{
			get
			{
				return (this.field_1_option_flag & 16) != 0;
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x000229C6 File Offset: 0x00020BC6
		public bool IsBuiltInName
		{
			get
			{
				return (this.OptionFlag & 32) != 0;
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x000229D7 File Offset: 0x00020BD7
		// (set) Token: 0x06000DC9 RID: 3529 RVA: 0x000229F4 File Offset: 0x00020BF4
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

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x00022A09 File Offset: 0x00020C09
		public byte BuiltInName
		{
			get
			{
				return this.field_12_built_in_code;
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000DCB RID: 3531 RVA: 0x00022A11 File Offset: 0x00020C11
		// (set) Token: 0x06000DCC RID: 3532 RVA: 0x00022A1E File Offset: 0x00020C1E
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

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x00022A2C File Offset: 0x00020C2C
		// (set) Token: 0x06000DCE RID: 3534 RVA: 0x00022A34 File Offset: 0x00020C34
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

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000DCF RID: 3535 RVA: 0x00022A3D File Offset: 0x00020C3D
		// (set) Token: 0x06000DD0 RID: 3536 RVA: 0x00022A45 File Offset: 0x00020C45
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

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x00022A4E File Offset: 0x00020C4E
		// (set) Token: 0x06000DD2 RID: 3538 RVA: 0x00022A56 File Offset: 0x00020C56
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

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x00022A5F File Offset: 0x00020C5F
		// (set) Token: 0x06000DD4 RID: 3540 RVA: 0x00022A67 File Offset: 0x00020C67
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

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x00022A70 File Offset: 0x00020C70
		// (set) Token: 0x06000DD6 RID: 3542 RVA: 0x00022A78 File Offset: 0x00020C78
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

		// Token: 0x06000DD7 RID: 3543 RVA: 0x00022A84 File Offset: 0x00020C84
		public override void Serialize(LittleEndianOutput out1)
		{
			int length = this.field_14_custom_menu_text.Length;
			int length2 = this.field_15_description_text.Length;
			int length3 = this.field_16_help_topic_text.Length;
			int length4 = this.field_17_status_bar_text.Length;
			int nameRawSize = this.NameRawSize;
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

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x00022BC4 File Offset: 0x00020DC4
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

		// Token: 0x06000DD9 RID: 3545 RVA: 0x00022C2C File Offset: 0x00020E2C
		private Ptg CreateNewPtg()
		{
			return new Area3DPtg("A1:A1", 0);
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000DDA RID: 3546 RVA: 0x00022C39 File Offset: 0x00020E39
		public override short Sid
		{
			get
			{
				return 24;
			}
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x00022C40 File Offset: 0x00020E40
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

		// Token: 0x06000DDC RID: 3548 RVA: 0x00022EE8 File Offset: 0x000210E8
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

		// Token: 0x04000524 RID: 1316
		public const short sid = 24;

		// Token: 0x04000525 RID: 1317
		public const byte BUILTIN_CONSOLIDATE_AREA = 0;

		// Token: 0x04000526 RID: 1318
		public const byte BUILTIN_AUTO_OPEN = 1;

		// Token: 0x04000527 RID: 1319
		public const byte BUILTIN_AUTO_CLOSE = 2;

		// Token: 0x04000528 RID: 1320
		public const byte BUILTIN_EXTRACT = 3;

		// Token: 0x04000529 RID: 1321
		public const byte BUILTIN_DATABASE = 4;

		// Token: 0x0400052A RID: 1322
		public const byte BUILTIN_CRITERIA = 5;

		// Token: 0x0400052B RID: 1323
		public const byte BUILTIN_PRINT_AREA = 6;

		// Token: 0x0400052C RID: 1324
		public const byte BUILTIN_PRINT_TITLE = 7;

		// Token: 0x0400052D RID: 1325
		public const byte BUILTIN_RECORDER = 8;

		// Token: 0x0400052E RID: 1326
		public const byte BUILTIN_DATA_FORM = 9;

		// Token: 0x0400052F RID: 1327
		public const byte BUILTIN_AUTO_ACTIVATE = 10;

		// Token: 0x04000530 RID: 1328
		public const byte BUILTIN_AUTO_DEACTIVATE = 11;

		// Token: 0x04000531 RID: 1329
		public const byte BUILTIN_SHEET_TITLE = 12;

		// Token: 0x04000532 RID: 1330
		public const byte BUILTIN_FILTER_DB = 13;

		// Token: 0x04000533 RID: 1331
		private short field_1_option_flag;

		// Token: 0x04000534 RID: 1332
		private byte field_2_keyboard_shortcut;

		// Token: 0x04000535 RID: 1333
		private short field_5_externSheetIndex_plus1;

		// Token: 0x04000536 RID: 1334
		private int field_6_sheetNumber;

		// Token: 0x04000537 RID: 1335
		private bool field_11_nameIsMultibyte;

		// Token: 0x04000538 RID: 1336
		private byte field_12_built_in_code;

		// Token: 0x04000539 RID: 1337
		private string field_12_name_text;

		// Token: 0x0400053A RID: 1338
		private Formula field_13_name_definition;

		// Token: 0x0400053B RID: 1339
		private string field_14_custom_menu_text;

		// Token: 0x0400053C RID: 1340
		private string field_15_description_text;

		// Token: 0x0400053D RID: 1341
		private string field_16_help_topic_text;

		// Token: 0x0400053E RID: 1342
		private string field_17_status_bar_text;

		// Token: 0x0200016E RID: 366
		private enum Option : short
		{
			// Token: 0x04000540 RID: 1344
			OPT_HIDDEN_NAME = 1,
			// Token: 0x04000541 RID: 1345
			OPT_FUNCTION_NAME,
			// Token: 0x04000542 RID: 1346
			OPT_COMMAND_NAME = 4,
			// Token: 0x04000543 RID: 1347
			OPT_MACRO = 8,
			// Token: 0x04000544 RID: 1348
			OPT_COMPLEX = 16,
			// Token: 0x04000545 RID: 1349
			OPT_BUILTIN = 32,
			// Token: 0x04000546 RID: 1350
			OPT_BINDATA = 4096
		}
	}
}

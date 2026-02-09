using System;
using System.Globalization;
using System.Text;
using NPOI.HSSF.Record.Cont;
using NPOI.HSSF.UserModel;
using NPOI.SS.Formula.PTG;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002C3 RID: 707
	public class TextObjectRecord : ContinuableRecord
	{
		// Token: 0x06001AE8 RID: 6888 RVA: 0x0005EA9D File Offset: 0x0005CC9D
		public TextObjectRecord()
		{
		}

		// Token: 0x06001AE9 RID: 6889 RVA: 0x0005EAD0 File Offset: 0x0005CCD0
		public TextObjectRecord(RecordInputStream in1)
		{
			this.field_1_options = in1.ReadUShort();
			this.field_2_textOrientation = in1.ReadUShort();
			this.field_3_reserved4 = in1.ReadUShort();
			this.field_4_reserved5 = in1.ReadUShort();
			this.field_5_reserved6 = in1.ReadUShort();
			int num = in1.ReadUShort();
			int num2 = in1.ReadUShort();
			this.field_8_reserved7 = in1.ReadInt();
			if (in1.Remaining > 0)
			{
				if (in1.Remaining < 11)
				{
					throw new RecordFormatException("Not enough remaining data for a link formula");
				}
				int size = in1.ReadUShort();
				this._unknownPreFormulaInt = in1.ReadInt();
				Ptg[] array = Ptg.ReadTokens(size, in1);
				if (array.Length != 1)
				{
					throw new RecordFormatException("Read " + array.Length + " tokens but expected exactly 1");
				}
				this._linkRefPtg = (OperandPtg)array[0];
				if (in1.Remaining > 0)
				{
					this._unknownPostFormulaByte = new byte?((byte)in1.ReadByte());
				}
				else
				{
					this._unknownPostFormulaByte = null;
				}
			}
			else
			{
				this._linkRefPtg = null;
			}
			if (in1.Remaining > 0)
			{
				throw new RecordFormatException("Unused " + in1.Remaining + " bytes at end of record");
			}
			string str;
			if (num > 0)
			{
				str = TextObjectRecord.ReadRawString(in1, num);
			}
			else
			{
				str = "";
			}
			this._text = new HSSFRichTextString(str);
			if (num2 > 0)
			{
				TextObjectRecord.ProcessFontRuns(in1, this._text, num2);
			}
		}

		// Token: 0x06001AEA RID: 6890 RVA: 0x0005EC60 File Offset: 0x0005CE60
		private static void ProcessFontRuns(RecordInputStream in1, IRichTextString str, int formattingRunDataLength)
		{
			if (formattingRunDataLength % 8 != 0)
			{
				throw new RecordFormatException("Bad format run data length " + formattingRunDataLength + ")");
			}
			int num = formattingRunDataLength / 8;
			for (int i = 0; i < num; i++)
			{
				short startIndex = in1.ReadShort();
				short fontIndex = in1.ReadShort();
				in1.ReadInt();
				str.ApplyFont((int)startIndex, str.Length, fontIndex);
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06001AEB RID: 6891 RVA: 0x0005ECC0 File Offset: 0x0005CEC0
		private int TrailingRecordsSize
		{
			get
			{
				if (this._text.Length < 1)
				{
					return 0;
				}
				int num = 0;
				int i = this._text.Length * 2;
				while (i > 0)
				{
					int num2 = Math.Min(8222, i);
					i -= num2;
					num += 4;
					num += 1 + num2;
				}
				int num3 = (this._text.NumFormattingRuns + 1) * 8 + 4;
				return num + num3;
			}
		}

		// Token: 0x06001AEC RID: 6892 RVA: 0x0005ED24 File Offset: 0x0005CF24
		private static byte[] CreateFormatData(IRichTextString str)
		{
			int numFormattingRuns = str.NumFormattingRuns;
			byte[] array = new byte[(numFormattingRuns + 1) * 8];
			int num = 0;
			for (int i = 0; i < numFormattingRuns; i++)
			{
				LittleEndian.PutUShort(array, num, str.GetIndexOfFormattingRun(i));
				num += 2;
				int fontOfFormattingRun = (int)((HSSFRichTextString)str).GetFontOfFormattingRun(i);
				LittleEndian.PutUShort(array, num, (fontOfFormattingRun == 0) ? 0 : fontOfFormattingRun);
				num += 2;
				num += 4;
			}
			LittleEndian.PutUShort(array, num, str.Length);
			num += 2;
			LittleEndian.PutUShort(array, num, 0);
			num += 2;
			num += 4;
			return array;
		}

		// Token: 0x06001AED RID: 6893 RVA: 0x0005EDAB File Offset: 0x0005CFAB
		private void SerializeTrailingRecords(ContinuableRecordOutput out1)
		{
			out1.WriteContinue();
			out1.WriteStringData(this._text.String);
			out1.WriteContinue();
			this.WriteFormatData(out1, this._text);
		}

		// Token: 0x06001AEE RID: 6894 RVA: 0x0005EDD8 File Offset: 0x0005CFD8
		private void WriteFormatData(ContinuableRecordOutput out1, IRichTextString str)
		{
			int numFormattingRuns = str.NumFormattingRuns;
			for (int i = 0; i < numFormattingRuns; i++)
			{
				out1.WriteShort(str.GetIndexOfFormattingRun(i));
				int fontOfFormattingRun = (int)((HSSFRichTextString)str).GetFontOfFormattingRun(i);
				out1.WriteShort((fontOfFormattingRun == 0) ? 0 : fontOfFormattingRun);
				out1.WriteInt(0);
			}
			out1.WriteShort(str.Length);
			out1.WriteShort(0);
			out1.WriteInt(0);
		}

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06001AEF RID: 6895 RVA: 0x0005EE40 File Offset: 0x0005D040
		private int FormattingDataLength
		{
			get
			{
				if (this._text.Length < 1)
				{
					return 0;
				}
				return (this._text.NumFormattingRuns + 1) * 8;
			}
		}

		// Token: 0x06001AF0 RID: 6896 RVA: 0x0005EE64 File Offset: 0x0005D064
		private void SerializeTXORecord(ContinuableRecordOutput out1)
		{
			out1.WriteShort(this.field_1_options);
			out1.WriteShort(this.field_2_textOrientation);
			out1.WriteShort(this.field_3_reserved4);
			out1.WriteShort(this.field_4_reserved5);
			out1.WriteShort(this.field_5_reserved6);
			out1.WriteShort(this._text.Length);
			out1.WriteShort(this.FormattingDataLength);
			out1.WriteInt(this.field_8_reserved7);
			if (this._linkRefPtg != null)
			{
				int size = this._linkRefPtg.Size;
				out1.WriteShort(size);
				out1.WriteInt(this._unknownPreFormulaInt);
				this._linkRefPtg.Write(out1);
				byte? unknownPostFormulaByte = this._unknownPostFormulaByte;
				int? num = (unknownPostFormulaByte != null) ? new int?((int)unknownPostFormulaByte.GetValueOrDefault()) : null;
				if (num != null)
				{
					out1.WriteByte((int)Convert.ToByte(this._unknownPostFormulaByte, CultureInfo.InvariantCulture));
				}
			}
		}

		// Token: 0x06001AF1 RID: 6897 RVA: 0x0005EF55 File Offset: 0x0005D155
		protected override void Serialize(ContinuableRecordOutput out1)
		{
			this.SerializeTXORecord(out1);
			if (this._text.String.Length > 0)
			{
				this.SerializeTrailingRecords(out1);
			}
		}

		// Token: 0x06001AF2 RID: 6898 RVA: 0x0005EF78 File Offset: 0x0005D178
		private void ProcessFontRuns(RecordInputStream in1)
		{
			while (in1.Remaining > 0)
			{
				short startIndex = in1.ReadShort();
				short fontIndex = in1.ReadShort();
				in1.ReadInt();
				this._text.ApplyFont((int)startIndex, this._text.Length, fontIndex);
			}
		}

		// Token: 0x06001AF3 RID: 6899 RVA: 0x0005EFC0 File Offset: 0x0005D1C0
		private static string ReadRawString(RecordInputStream in1, int textLength)
		{
			byte b = (byte)in1.ReadByte();
			bool flag = (b & 1) == 0;
			if (flag)
			{
				return in1.ReadCompressedUnicode(textLength);
			}
			return in1.ReadUnicodeLEString(textLength);
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06001AF4 RID: 6900 RVA: 0x0005EFEE File Offset: 0x0005D1EE
		// (set) Token: 0x06001AF5 RID: 6901 RVA: 0x0005EFF6 File Offset: 0x0005D1F6
		public IRichTextString Str
		{
			get
			{
				return this._text;
			}
			set
			{
				this._text = value;
			}
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06001AF6 RID: 6902 RVA: 0x0005EFFF File Offset: 0x0005D1FF
		public override short Sid
		{
			get
			{
				return 438;
			}
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06001AF7 RID: 6903 RVA: 0x0005F006 File Offset: 0x0005D206
		// (set) Token: 0x06001AF8 RID: 6904 RVA: 0x0005F00E File Offset: 0x0005D20E
		public TextOrientation TextOrientation
		{
			get
			{
				return (TextOrientation)this.field_2_textOrientation;
			}
			set
			{
				this.field_2_textOrientation = (int)value;
			}
		}

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06001AF9 RID: 6905 RVA: 0x0005F017 File Offset: 0x0005D217
		// (set) Token: 0x06001AFA RID: 6906 RVA: 0x0005F02A File Offset: 0x0005D22A
		public HorizontalTextAlignment HorizontalTextAlignment
		{
			get
			{
				return (HorizontalTextAlignment)this._HorizontalTextAlignment.GetValue(this.field_1_options);
			}
			set
			{
				this.field_1_options = this._HorizontalTextAlignment.SetValue(this.field_1_options, (int)value);
			}
		}

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06001AFB RID: 6907 RVA: 0x0005F044 File Offset: 0x0005D244
		// (set) Token: 0x06001AFC RID: 6908 RVA: 0x0005F057 File Offset: 0x0005D257
		public VerticalTextAlignment VerticalTextAlignment
		{
			get
			{
				return (VerticalTextAlignment)this._VerticalTextAlignment.GetValue(this.field_1_options);
			}
			set
			{
				this.field_1_options = this._VerticalTextAlignment.SetValue(this.field_1_options, (int)value);
			}
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06001AFD RID: 6909 RVA: 0x0005F071 File Offset: 0x0005D271
		// (set) Token: 0x06001AFE RID: 6910 RVA: 0x0005F084 File Offset: 0x0005D284
		public bool IsTextLocked
		{
			get
			{
				return this.textLocked.IsSet(this.field_1_options);
			}
			set
			{
				this.field_1_options = this.textLocked.SetBoolean(this.field_1_options, value);
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06001AFF RID: 6911 RVA: 0x0005F09E File Offset: 0x0005D29E
		public Ptg LinkRefPtg
		{
			get
			{
				return this._linkRefPtg;
			}
		}

		// Token: 0x06001B00 RID: 6912 RVA: 0x0005F0A8 File Offset: 0x0005D2A8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[TXO]\n");
			stringBuilder.Append("    .options        = ").Append(HexDump.ShortToHex(this.field_1_options)).Append("\n");
			stringBuilder.Append("         .IsHorizontal = ").Append(this.HorizontalTextAlignment).Append('\n');
			stringBuilder.Append("         .IsVertical   = ").Append(this.VerticalTextAlignment).Append('\n');
			stringBuilder.Append("         .textLocked   = ").Append(this.IsTextLocked).Append('\n');
			stringBuilder.Append("    .textOrientation= ").Append(HexDump.ShortToHex((int)this.TextOrientation)).Append("\n");
			stringBuilder.Append("    .reserved4      = ").Append(HexDump.ShortToHex(this.field_3_reserved4)).Append("\n");
			stringBuilder.Append("    .reserved5      = ").Append(HexDump.ShortToHex(this.field_4_reserved5)).Append("\n");
			stringBuilder.Append("    .reserved6      = ").Append(HexDump.ShortToHex(this.field_5_reserved6)).Append("\n");
			stringBuilder.Append("    .textLength     = ").Append(HexDump.ShortToHex(this._text.Length)).Append("\n");
			stringBuilder.Append("    .reserved7      = ").Append(HexDump.IntToHex(this.field_8_reserved7)).Append("\n");
			stringBuilder.Append("    .string = ").Append(this._text).Append('\n');
			for (int i = 0; i < this._text.NumFormattingRuns; i++)
			{
				stringBuilder.Append("    .textrun = ").Append(((HSSFRichTextString)this._text).GetFontOfFormattingRun(i)).Append('\n');
			}
			stringBuilder.Append("[/TXO]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001B01 RID: 6913 RVA: 0x0005F2AC File Offset: 0x0005D4AC
		public override object Clone()
		{
			TextObjectRecord textObjectRecord = new TextObjectRecord();
			textObjectRecord._text = this._text;
			textObjectRecord.field_1_options = this.field_1_options;
			textObjectRecord.field_2_textOrientation = this.field_2_textOrientation;
			textObjectRecord.field_3_reserved4 = this.field_3_reserved4;
			textObjectRecord.field_4_reserved5 = this.field_4_reserved5;
			textObjectRecord.field_5_reserved6 = this.field_5_reserved6;
			textObjectRecord.field_8_reserved7 = this.field_8_reserved7;
			textObjectRecord._text = this._text;
			if (this._linkRefPtg != null)
			{
				textObjectRecord._unknownPreFormulaInt = this._unknownPreFormulaInt;
				textObjectRecord._linkRefPtg = this._linkRefPtg.Copy();
				textObjectRecord._unknownPostFormulaByte = this._unknownPostFormulaByte;
			}
			return textObjectRecord;
		}

		// Token: 0x04000FA3 RID: 4003
		public const short sid = 438;

		// Token: 0x04000FA4 RID: 4004
		private const int FORMAT_RUN_ENCODED_SIZE = 8;

		// Token: 0x04000FA5 RID: 4005
		private IRichTextString _text;

		// Token: 0x04000FA6 RID: 4006
		private BitField _HorizontalTextAlignment = BitFieldFactory.GetInstance(14);

		// Token: 0x04000FA7 RID: 4007
		private BitField _VerticalTextAlignment = BitFieldFactory.GetInstance(112);

		// Token: 0x04000FA8 RID: 4008
		private BitField textLocked = BitFieldFactory.GetInstance(512);

		// Token: 0x04000FA9 RID: 4009
		private int field_1_options;

		// Token: 0x04000FAA RID: 4010
		private int field_2_textOrientation;

		// Token: 0x04000FAB RID: 4011
		private int field_3_reserved4;

		// Token: 0x04000FAC RID: 4012
		private int field_4_reserved5;

		// Token: 0x04000FAD RID: 4013
		private int field_5_reserved6;

		// Token: 0x04000FAE RID: 4014
		private int field_8_reserved7;

		// Token: 0x04000FAF RID: 4015
		private int _unknownPreFormulaInt;

		// Token: 0x04000FB0 RID: 4016
		private OperandPtg _linkRefPtg;

		// Token: 0x04000FB1 RID: 4017
		private byte? _unknownPostFormulaByte;
	}
}

using System;
using System.Text;
using NPOI.HSSF.Record.Formula;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000322 RID: 802
	public class TextObjectRecord : Record
	{
		// Token: 0x06001D90 RID: 7568 RVA: 0x00054871 File Offset: 0x00052A71
		public TextObjectRecord()
		{
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x000548A4 File Offset: 0x00052AA4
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
				this._linkRefPtg = array[0];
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
			if (num2 <= 0)
			{
				return;
			}
			if (in1.IsContinueNext && in1.Remaining == 0)
			{
				in1.NextRecord();
				TextObjectRecord.ProcessFontRuns(in1, this._text, num2);
				return;
			}
			throw new RecordFormatException("Expected Continue Record to hold font runs for TextObjectRecord");
		}

		// Token: 0x06001D92 RID: 7570 RVA: 0x00054A50 File Offset: 0x00052C50
		private static void ProcessFontRuns(RecordInputStream in1, RichTextString str, int formattingRunDataLength)
		{
			if (formattingRunDataLength % TextObjectRecord.FORMAT_RUN_ENCODED_SIZE != 0)
			{
				throw new RecordFormatException("Bad format run data length " + formattingRunDataLength + ")");
			}
			if (in1.Remaining != formattingRunDataLength)
			{
				throw new RecordFormatException(string.Concat(new object[]
				{
					"Expected ",
					formattingRunDataLength,
					" bytes but got ",
					in1.Remaining
				}));
			}
			int num = formattingRunDataLength / TextObjectRecord.FORMAT_RUN_ENCODED_SIZE;
			for (int i = 0; i < num; i++)
			{
				short startIndex = in1.ReadShort();
				short fontIndex = in1.ReadShort();
				in1.ReadInt();
				str.ApplyFont((int)startIndex, str.Length, fontIndex);
			}
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06001D93 RID: 7571 RVA: 0x00054B04 File Offset: 0x00052D04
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
					int num2 = Math.Min((int)(RecordInputStream.MAX_RECORD_DATA_SIZE - 2), i);
					i -= num2;
					num += 4;
					num += 1 + num2;
				}
				int num3 = (this._text.NumFormattingRuns + 1) * TextObjectRecord.FORMAT_RUN_ENCODED_SIZE + 4;
				return num + num3;
			}
		}

		// Token: 0x06001D94 RID: 7572 RVA: 0x00054B6C File Offset: 0x00052D6C
		private static byte[] CreateFormatData(RichTextString str)
		{
			int numFormattingRuns = str.NumFormattingRuns;
			byte[] array = new byte[(numFormattingRuns + 1) * TextObjectRecord.FORMAT_RUN_ENCODED_SIZE];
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

		// Token: 0x06001D95 RID: 7573 RVA: 0x00054BF8 File Offset: 0x00052DF8
		private int SerializeTrailingRecords(int offset, byte[] data)
		{
			byte[] bytes;
			try
			{
				bytes = Encoding.GetEncoding("UTF-16LE").GetBytes(this._text.String);
			}
			catch (EncoderFallbackException)
			{
				throw;
			}
			int i = bytes.Length;
			int num = 0;
			int num2 = offset;
			byte value = 1;
			while (i > 0)
			{
				int num3 = Math.Min((int)(RecordInputStream.MAX_RECORD_DATA_SIZE - 2), i);
				i -= num3;
				num2 += ContinueRecord.Write(data, num2, new byte?(value), bytes, num, num3);
				num += num3;
			}
			byte[] srcData = TextObjectRecord.CreateFormatData(this._text);
			num2 += ContinueRecord.Write(data, num2, null, srcData);
			return num2 - offset;
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06001D96 RID: 7574 RVA: 0x00054C9C File Offset: 0x00052E9C
		private int FormattingDataLength
		{
			get
			{
				if (this._text.Length < 1)
				{
					return 0;
				}
				return (this._text.NumFormattingRuns + 1) * TextObjectRecord.FORMAT_RUN_ENCODED_SIZE;
			}
		}

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06001D97 RID: 7575 RVA: 0x00054CC4 File Offset: 0x00052EC4
		protected int DataSize
		{
			get
			{
				int num = 18;
				if (this._linkRefPtg != null)
				{
					num += 6 + this._linkRefPtg.Size;
					byte? unknownPostFormulaByte = this._unknownPostFormulaByte;
					int? num2 = (unknownPostFormulaByte != null) ? new int?((int)unknownPostFormulaByte.GetValueOrDefault()) : null;
					if (num2 != null)
					{
						num++;
					}
				}
				return num;
			}
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06001D98 RID: 7576 RVA: 0x00054D24 File Offset: 0x00052F24
		public override int RecordSize
		{
			get
			{
				int num = 4 + this.DataSize;
				return num + this.TrailingRecordsSize;
			}
		}

		// Token: 0x06001D99 RID: 7577 RVA: 0x00054D44 File Offset: 0x00052F44
		private int SerializeTXORecord(int offset, byte[] data)
		{
			int dataSize = this.DataSize;
			LittleEndian.PutUShort(data, offset, 438);
			LittleEndian.PutUShort(data, 2 + offset, dataSize);
			LittleEndian.PutUShort(data, 4 + offset, this.field_1_options);
			LittleEndian.PutUShort(data, 6 + offset, this.field_2_textOrientation);
			LittleEndian.PutUShort(data, 8 + offset, this.field_3_reserved4);
			LittleEndian.PutUShort(data, 10 + offset, this.field_4_reserved5);
			LittleEndian.PutUShort(data, 12 + offset, this.field_5_reserved6);
			LittleEndian.PutUShort(data, 14 + offset, this._text.Length);
			LittleEndian.PutUShort(data, 16 + offset, this.FormattingDataLength);
			LittleEndian.PutInt(data, 18 + offset, this.field_8_reserved7);
			if (this._linkRefPtg != null)
			{
				int num = offset + 22;
				int size = this._linkRefPtg.Size;
				LittleEndian.PutUShort(data, num, size);
				num += 2;
				LittleEndian.PutInt(data, num, this._unknownPreFormulaInt);
				num += 4;
				this._linkRefPtg.WriteBytes(data, num);
				num += size;
				byte? unknownPostFormulaByte = this._unknownPostFormulaByte;
				int? num2 = (unknownPostFormulaByte != null) ? new int?((int)unknownPostFormulaByte.GetValueOrDefault()) : null;
				if (num2 != null)
				{
					LittleEndian.PutByte(data, num, (int)Convert.ToByte(this._unknownPostFormulaByte));
					num++;
				}
			}
			return 4 + dataSize;
		}

		// Token: 0x06001D9A RID: 7578 RVA: 0x00054E8C File Offset: 0x0005308C
		public override int Serialize(int offset, byte[] data)
		{
			int recordSize = this.RecordSize;
			int num = this.SerializeTXORecord(offset, data);
			if (this._text.String.Length > 0)
			{
				num += this.SerializeTrailingRecords(offset + num, data);
			}
			if (num != recordSize)
			{
				throw new RecordFormatException(num + " bytes written but getRecordSize() reports " + recordSize);
			}
			return num;
		}

		// Token: 0x06001D9B RID: 7579 RVA: 0x00054EEC File Offset: 0x000530EC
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

		// Token: 0x06001D9C RID: 7580 RVA: 0x00054F34 File Offset: 0x00053134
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

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06001D9D RID: 7581 RVA: 0x00054F62 File Offset: 0x00053162
		// (set) Token: 0x06001D9E RID: 7582 RVA: 0x00054F6A File Offset: 0x0005316A
		public RichTextString Str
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

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06001D9F RID: 7583 RVA: 0x00054F73 File Offset: 0x00053173
		public override short Sid
		{
			get
			{
				return 438;
			}
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06001DA0 RID: 7584 RVA: 0x00054F7A File Offset: 0x0005317A
		// (set) Token: 0x06001DA1 RID: 7585 RVA: 0x00054F82 File Offset: 0x00053182
		public int TextOrientation
		{
			get
			{
				return this.field_2_textOrientation;
			}
			set
			{
				this.field_2_textOrientation = value;
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06001DA2 RID: 7586 RVA: 0x00054F8B File Offset: 0x0005318B
		// (set) Token: 0x06001DA3 RID: 7587 RVA: 0x00054F9E File Offset: 0x0005319E
		public int HorizontalTextAlignment
		{
			get
			{
				return this._HorizontalTextAlignment.GetValue(this.field_1_options);
			}
			set
			{
				this.field_1_options = this._HorizontalTextAlignment.SetValue(this.field_1_options, value);
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06001DA4 RID: 7588 RVA: 0x00054FB8 File Offset: 0x000531B8
		// (set) Token: 0x06001DA5 RID: 7589 RVA: 0x00054FCB File Offset: 0x000531CB
		public int VerticalTextAlignment
		{
			get
			{
				return this._VerticalTextAlignment.GetValue(this.field_1_options);
			}
			set
			{
				this.field_1_options = this._VerticalTextAlignment.SetValue(this.field_1_options, value);
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06001DA6 RID: 7590 RVA: 0x00054FE5 File Offset: 0x000531E5
		// (set) Token: 0x06001DA7 RID: 7591 RVA: 0x00054FF8 File Offset: 0x000531F8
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

		// Token: 0x06001DA8 RID: 7592 RVA: 0x00055014 File Offset: 0x00053214
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[TXO]\n");
			stringBuilder.Append("    .options        = ").Append(HexDump.ShortToHex(this.field_1_options)).Append("\n");
			stringBuilder.Append("         .IsHorizontal = ").Append(this.HorizontalTextAlignment).Append('\n');
			stringBuilder.Append("         .IsVertical   = ").Append(this.VerticalTextAlignment).Append('\n');
			stringBuilder.Append("         .textLocked   = ").Append(this.IsTextLocked).Append('\n');
			stringBuilder.Append("    .textOrientation= ").Append(HexDump.ShortToHex(this.TextOrientation)).Append("\n");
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

		// Token: 0x06001DA9 RID: 7593 RVA: 0x0005520C File Offset: 0x0005340C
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

		// Token: 0x04000E06 RID: 3590
		public const short sid = 438;

		// Token: 0x04000E07 RID: 3591
		public const short TEXT_ORIENTATION_NONE = 0;

		// Token: 0x04000E08 RID: 3592
		public const short TEXT_ORIENTATION_TOP_TO_BOTTOM = 1;

		// Token: 0x04000E09 RID: 3593
		public const short TEXT_ORIENTATION_ROT_RIGHT = 2;

		// Token: 0x04000E0A RID: 3594
		public const short TEXT_ORIENTATION_ROT_LEFT = 3;

		// Token: 0x04000E0B RID: 3595
		public const short HORIZONTAL_TEXT_ALIGNMENT_LEFT_ALIGNED = 1;

		// Token: 0x04000E0C RID: 3596
		public const short HORIZONTAL_TEXT_ALIGNMENT_CENTERED = 2;

		// Token: 0x04000E0D RID: 3597
		public const short HORIZONTAL_TEXT_ALIGNMENT_RIGHT_ALIGNED = 3;

		// Token: 0x04000E0E RID: 3598
		public const short HORIZONTAL_TEXT_ALIGNMENT_JUSTIFIED = 4;

		// Token: 0x04000E0F RID: 3599
		public const short VERTICAL_TEXT_ALIGNMENT_TOP = 1;

		// Token: 0x04000E10 RID: 3600
		public const short VERTICAL_TEXT_ALIGNMENT_CENTER = 2;

		// Token: 0x04000E11 RID: 3601
		public const short VERTICAL_TEXT_ALIGNMENT_BOTTOM = 3;

		// Token: 0x04000E12 RID: 3602
		public const short VERTICAL_TEXT_ALIGNMENT_JUSTIFY = 4;

		// Token: 0x04000E13 RID: 3603
		private RichTextString _text;

		// Token: 0x04000E14 RID: 3604
		private static int FORMAT_RUN_ENCODED_SIZE = 8;

		// Token: 0x04000E15 RID: 3605
		private BitField _HorizontalTextAlignment = BitFieldFactory.GetInstance(14);

		// Token: 0x04000E16 RID: 3606
		private BitField _VerticalTextAlignment = BitFieldFactory.GetInstance(112);

		// Token: 0x04000E17 RID: 3607
		private BitField textLocked = BitFieldFactory.GetInstance(512);

		// Token: 0x04000E18 RID: 3608
		private int field_1_options;

		// Token: 0x04000E19 RID: 3609
		private int field_2_textOrientation;

		// Token: 0x04000E1A RID: 3610
		private int field_3_reserved4;

		// Token: 0x04000E1B RID: 3611
		private int field_4_reserved5;

		// Token: 0x04000E1C RID: 3612
		private int field_5_reserved6;

		// Token: 0x04000E1D RID: 3613
		private int field_8_reserved7;

		// Token: 0x04000E1E RID: 3614
		private int _unknownPreFormulaInt;

		// Token: 0x04000E1F RID: 3615
		private Ptg _linkRefPtg;

		// Token: 0x04000E20 RID: 3616
		private byte? _unknownPostFormulaByte;
	}
}

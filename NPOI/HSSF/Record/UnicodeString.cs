using System;
using System.Collections.Generic;
using System.Text;
using NPOI.HSSF.Record.Cont;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000F3 RID: 243
	public class UnicodeString : IComparable<UnicodeString>
	{
		// Token: 0x06000625 RID: 1573 RVA: 0x00015CD2 File Offset: 0x00013ED2
		private UnicodeString()
		{
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00015CDA File Offset: 0x00013EDA
		public UnicodeString(string str)
		{
			this.String = str;
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00015CEC File Offset: 0x00013EEC
		public override int GetHashCode()
		{
			int num = 0;
			if (this.field_3_string != null)
			{
				num = this.field_3_string.GetHashCode();
			}
			return (int)this.field_1_charCount + num;
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00015D18 File Offset: 0x00013F18
		public override bool Equals(object o)
		{
			if (!(o is UnicodeString))
			{
				return false;
			}
			UnicodeString unicodeString = (UnicodeString)o;
			if (this.field_1_charCount != unicodeString.field_1_charCount || this.field_2_optionflags != unicodeString.field_2_optionflags || !this.field_3_string.Equals(unicodeString.field_3_string))
			{
				return false;
			}
			if (this.field_4_format_Runs == null && unicodeString.field_4_format_Runs == null)
			{
				return true;
			}
			if ((this.field_4_format_Runs == null && unicodeString.field_4_format_Runs != null) || (this.field_4_format_Runs != null && unicodeString.field_4_format_Runs == null))
			{
				return false;
			}
			int count = this.field_4_format_Runs.Count;
			if (count != unicodeString.field_4_format_Runs.Count)
			{
				return false;
			}
			for (int i = 0; i < count; i++)
			{
				UnicodeString.FormatRun formatRun = this.field_4_format_Runs[i];
				UnicodeString.FormatRun obj = unicodeString.field_4_format_Runs[i];
				if (!formatRun.Equals(obj))
				{
					return false;
				}
			}
			if (this.field_5_ext_rst != null || unicodeString.field_5_ext_rst != null)
			{
				if (this.field_5_ext_rst == null || unicodeString.field_5_ext_rst == null)
				{
					return false;
				}
				int num = this.field_5_ext_rst.CompareTo(unicodeString.field_5_ext_rst);
				if (num != 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00015E30 File Offset: 0x00014030
		public UnicodeString(RecordInputStream in1)
		{
			this.field_1_charCount = in1.ReadShort();
			this.field_2_optionflags = (byte)in1.ReadByte();
			int num = 0;
			int num2 = 0;
			if (this.IsRichText)
			{
				num = (int)in1.ReadShort();
			}
			if (this.IsExtendedText)
			{
				num2 = in1.ReadInt();
			}
			bool flag = (this.field_2_optionflags & 1) == 0;
			if (flag)
			{
				this.field_3_string = in1.ReadCompressedUnicode(this.CharCount);
			}
			else
			{
				this.field_3_string = in1.ReadUnicodeLEString(this.CharCount);
			}
			if (this.IsRichText && num > 0)
			{
				this.field_4_format_Runs = new List<UnicodeString.FormatRun>(num);
				for (int i = 0; i < num; i++)
				{
					this.field_4_format_Runs.Add(new UnicodeString.FormatRun(in1));
				}
			}
			if (this.IsExtendedText && num2 > 0)
			{
				this.field_5_ext_rst = new UnicodeString.ExtRst(new ContinuableRecordInput(in1), num2);
				if (this.field_5_ext_rst.DataSize + 4 != num2)
				{
					UnicodeString._logger.Log(5, string.Concat(new object[]
					{
						"ExtRst was supposed to be ",
						num2,
						" bytes long, but seems to actually be ",
						this.field_5_ext_rst.DataSize + 4
					}));
				}
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x00015F62 File Offset: 0x00014162
		// (set) Token: 0x0600062B RID: 1579 RVA: 0x00015F80 File Offset: 0x00014180
		public int CharCount
		{
			get
			{
				if (this.field_1_charCount < 0)
				{
					return (int)this.field_1_charCount + 65536;
				}
				return (int)this.field_1_charCount;
			}
			set
			{
				this.field_1_charCount = (short)value;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x00015F8A File Offset: 0x0001418A
		public short CharCountShort
		{
			get
			{
				return this.field_1_charCount;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x00015F92 File Offset: 0x00014192
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x00015F9A File Offset: 0x0001419A
		public byte OptionFlags
		{
			get
			{
				return this.field_2_optionflags;
			}
			set
			{
				this.field_2_optionflags = value;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x00015FA3 File Offset: 0x000141A3
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x00015FAC File Offset: 0x000141AC
		public string String
		{
			get
			{
				return this.field_3_string;
			}
			set
			{
				this.field_3_string = value;
				this.CharCount = (int)((short)this.field_3_string.Length);
				bool flag = false;
				int length = value.Length;
				for (int i = 0; i < length; i++)
				{
					if (value[i] > 'ÿ')
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					this.field_2_optionflags = UnicodeString.highByte.SetByte(this.field_2_optionflags);
					return;
				}
				this.field_2_optionflags = UnicodeString.highByte.ClearByte(this.field_2_optionflags);
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x00016029 File Offset: 0x00014229
		public int FormatRunCount
		{
			get
			{
				if (this.field_4_format_Runs == null)
				{
					return 0;
				}
				return this.field_4_format_Runs.Count;
			}
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00016040 File Offset: 0x00014240
		public UnicodeString.FormatRun GetFormatRun(int index)
		{
			if (this.field_4_format_Runs == null)
			{
				return null;
			}
			if (index < 0 || index >= this.field_4_format_Runs.Count)
			{
				return null;
			}
			return this.field_4_format_Runs[index];
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x0001606C File Offset: 0x0001426C
		private int FindFormatRunAt(int characterPos)
		{
			int count = this.field_4_format_Runs.Count;
			for (int i = 0; i < count; i++)
			{
				UnicodeString.FormatRun formatRun = this.field_4_format_Runs[i];
				if ((int)formatRun._character == characterPos)
				{
					return i;
				}
				if ((int)formatRun._character > characterPos)
				{
					return -1;
				}
			}
			return -1;
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x000160B8 File Offset: 0x000142B8
		public void AddFormatRun(UnicodeString.FormatRun r)
		{
			if (this.field_4_format_Runs == null)
			{
				this.field_4_format_Runs = new List<UnicodeString.FormatRun>();
			}
			int num = this.FindFormatRunAt((int)r._character);
			if (num != -1)
			{
				this.field_4_format_Runs.RemoveAt(num);
			}
			this.field_4_format_Runs.Add(r);
			this.field_4_format_Runs.Sort();
			this.field_2_optionflags = UnicodeString.richText.SetByte(this.field_2_optionflags);
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00016122 File Offset: 0x00014322
		public List<UnicodeString.FormatRun> FormatIterator()
		{
			if (this.field_4_format_Runs != null)
			{
				return this.field_4_format_Runs;
			}
			return null;
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00016134 File Offset: 0x00014334
		public void RemoveFormatRun(UnicodeString.FormatRun r)
		{
			this.field_4_format_Runs.Remove(r);
			if (this.field_4_format_Runs.Count == 0)
			{
				this.field_4_format_Runs = null;
				this.field_2_optionflags = UnicodeString.richText.ClearByte(this.field_2_optionflags);
			}
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0001616D File Offset: 0x0001436D
		public void ClearFormatting()
		{
			this.field_4_format_Runs = null;
			this.field_2_optionflags = UnicodeString.richText.ClearByte(this.field_2_optionflags);
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x0001618C File Offset: 0x0001438C
		// (set) Token: 0x06000639 RID: 1593 RVA: 0x00016194 File Offset: 0x00014394
		public UnicodeString.ExtRst ExtendedRst
		{
			get
			{
				return this.field_5_ext_rst;
			}
			set
			{
				if (value != null)
				{
					this.field_2_optionflags = UnicodeString.extBit.SetByte(this.field_2_optionflags);
				}
				else
				{
					this.field_2_optionflags = UnicodeString.extBit.ClearByte(this.field_2_optionflags);
				}
				this.field_5_ext_rst = value;
			}
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x000161D0 File Offset: 0x000143D0
		public void SwapFontUse(short oldFontIndex, short newFontIndex)
		{
			foreach (UnicodeString.FormatRun formatRun in this.field_4_format_Runs)
			{
				if (formatRun._fontIndex == oldFontIndex)
				{
					formatRun._fontIndex = newFontIndex;
				}
			}
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0001622C File Offset: 0x0001442C
		public override string ToString()
		{
			return this.String;
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00016234 File Offset: 0x00014434
		public string GetDebugInfo()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[UNICODESTRING]\n");
			stringBuilder.Append("    .charcount       = ").Append(StringUtil.ToHexString(this.CharCount)).Append("\n");
			stringBuilder.Append("    .optionflags     = ").Append(StringUtil.ToHexString((short)this.OptionFlags)).Append("\n");
			stringBuilder.Append("    .string          = ").Append(this.String).Append("\n");
			if (this.field_4_format_Runs != null)
			{
				for (int i = 0; i < this.field_4_format_Runs.Count; i++)
				{
					UnicodeString.FormatRun formatRun = this.field_4_format_Runs[i];
					stringBuilder.Append("      .format_Run" + i + "          = ").Append(formatRun.ToString()).Append("\n");
				}
			}
			if (this.field_5_ext_rst != null)
			{
				stringBuilder.Append("    .field_5_ext_rst          = ").Append("\n");
				stringBuilder.Append(this.field_5_ext_rst.ToString()).Append("\n");
			}
			stringBuilder.Append("[/UNICODESTRING]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x00016368 File Offset: 0x00014568
		public void Serialize(ContinuableRecordOutput out1)
		{
			int num = 0;
			int num2 = 0;
			if (this.IsRichText && this.field_4_format_Runs != null)
			{
				num = this.field_4_format_Runs.Count;
			}
			if (this.IsExtendedText && this.field_5_ext_rst != null)
			{
				num2 = 4 + this.field_5_ext_rst.DataSize;
			}
			out1.WriteString(this.field_3_string, num, num2);
			if (num > 0)
			{
				for (int i = 0; i < num; i++)
				{
					if (out1.AvailableSpace < 4)
					{
						out1.WriteContinue();
					}
					UnicodeString.FormatRun formatRun = this.field_4_format_Runs[i];
					formatRun.Serialize(out1);
				}
			}
			if (num2 > 0)
			{
				this.field_5_ext_rst.Serialize(out1);
			}
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00016404 File Offset: 0x00014604
		public int CompareTo(UnicodeString str)
		{
			int num = string.Compare(this.String, str.String, StringComparison.CurrentCulture);
			if (num != 0)
			{
				return num;
			}
			if (this.field_4_format_Runs == null && str.field_4_format_Runs == null)
			{
				return 0;
			}
			if (this.field_4_format_Runs == null && str.field_4_format_Runs != null)
			{
				return 1;
			}
			if (this.field_4_format_Runs != null && str.field_4_format_Runs == null)
			{
				return -1;
			}
			int count = this.field_4_format_Runs.Count;
			if (count != str.field_4_format_Runs.Count)
			{
				return count - str.field_4_format_Runs.Count;
			}
			for (int i = 0; i < count; i++)
			{
				UnicodeString.FormatRun formatRun = this.field_4_format_Runs[i];
				UnicodeString.FormatRun r = str.field_4_format_Runs[i];
				num = formatRun.CompareTo(r);
				if (num != 0)
				{
					return num;
				}
			}
			if (this.field_5_ext_rst == null && str.field_5_ext_rst == null)
			{
				return 0;
			}
			if (this.field_5_ext_rst == null && str.field_5_ext_rst != null)
			{
				return 1;
			}
			if (this.field_5_ext_rst != null && str.field_5_ext_rst == null)
			{
				return -1;
			}
			num = this.field_5_ext_rst.CompareTo(str.field_5_ext_rst);
			if (num != 0)
			{
				return num;
			}
			return 0;
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x0001650A File Offset: 0x0001470A
		private bool IsRichText
		{
			get
			{
				return UnicodeString.richText.IsSet((int)this.OptionFlags);
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x0001651C File Offset: 0x0001471C
		private bool IsExtendedText
		{
			get
			{
				return UnicodeString.extBit.IsSet((int)this.OptionFlags);
			}
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00016530 File Offset: 0x00014730
		public object Clone()
		{
			UnicodeString unicodeString = new UnicodeString();
			unicodeString.field_1_charCount = this.field_1_charCount;
			unicodeString.field_2_optionflags = this.field_2_optionflags;
			unicodeString.field_3_string = this.field_3_string;
			if (this.field_4_format_Runs != null)
			{
				unicodeString.field_4_format_Runs = new List<UnicodeString.FormatRun>();
				foreach (UnicodeString.FormatRun formatRun in this.field_4_format_Runs)
				{
					unicodeString.field_4_format_Runs.Add(new UnicodeString.FormatRun(formatRun._character, formatRun._fontIndex));
				}
			}
			if (this.field_5_ext_rst != null)
			{
				unicodeString.field_5_ext_rst = this.field_5_ext_rst.Clone();
			}
			return unicodeString;
		}

		// Token: 0x0400042E RID: 1070
		private static POILogger _logger = POILogFactory.GetLogger(typeof(UnicodeString));

		// Token: 0x0400042F RID: 1071
		private short field_1_charCount;

		// Token: 0x04000430 RID: 1072
		private byte field_2_optionflags;

		// Token: 0x04000431 RID: 1073
		private string field_3_string;

		// Token: 0x04000432 RID: 1074
		private List<UnicodeString.FormatRun> field_4_format_Runs;

		// Token: 0x04000433 RID: 1075
		private UnicodeString.ExtRst field_5_ext_rst;

		// Token: 0x04000434 RID: 1076
		private static BitField highByte = BitFieldFactory.GetInstance(1);

		// Token: 0x04000435 RID: 1077
		private static BitField extBit = BitFieldFactory.GetInstance(4);

		// Token: 0x04000436 RID: 1078
		private static BitField richText = BitFieldFactory.GetInstance(8);

		// Token: 0x020000F4 RID: 244
		public class FormatRun : IComparable<UnicodeString.FormatRun>
		{
			// Token: 0x06000643 RID: 1603 RVA: 0x00016627 File Offset: 0x00014827
			public FormatRun(short character, short fontIndex)
			{
				this._character = character;
				this._fontIndex = fontIndex;
			}

			// Token: 0x06000644 RID: 1604 RVA: 0x0001663D File Offset: 0x0001483D
			public FormatRun(ILittleEndianInput in1) : this(in1.ReadShort(), in1.ReadShort())
			{
			}

			// Token: 0x170001D0 RID: 464
			// (get) Token: 0x06000645 RID: 1605 RVA: 0x00016651 File Offset: 0x00014851
			public short CharacterPos
			{
				get
				{
					return this._character;
				}
			}

			// Token: 0x170001D1 RID: 465
			// (get) Token: 0x06000646 RID: 1606 RVA: 0x00016659 File Offset: 0x00014859
			public short FontIndex
			{
				get
				{
					return this._fontIndex;
				}
			}

			// Token: 0x06000647 RID: 1607 RVA: 0x00016664 File Offset: 0x00014864
			public override bool Equals(object o)
			{
				if (!(o is UnicodeString.FormatRun))
				{
					return false;
				}
				UnicodeString.FormatRun formatRun = (UnicodeString.FormatRun)o;
				return this._character == formatRun._character && this._fontIndex == formatRun._fontIndex;
			}

			// Token: 0x06000648 RID: 1608 RVA: 0x000166A0 File Offset: 0x000148A0
			public override int GetHashCode()
			{
				return base.GetHashCode();
			}

			// Token: 0x06000649 RID: 1609 RVA: 0x000166A8 File Offset: 0x000148A8
			public int CompareTo(UnicodeString.FormatRun r)
			{
				if (this._character == r._character && this._fontIndex == r._fontIndex)
				{
					return 0;
				}
				if (this._character == r._character)
				{
					return (int)(this._fontIndex - r._fontIndex);
				}
				return (int)(this._character - r._character);
			}

			// Token: 0x0600064A RID: 1610 RVA: 0x000166FC File Offset: 0x000148FC
			public override string ToString()
			{
				return string.Concat(new object[]
				{
					"character=",
					this._character,
					",fontIndex=",
					this._fontIndex
				});
			}

			// Token: 0x0600064B RID: 1611 RVA: 0x00016742 File Offset: 0x00014942
			public void Serialize(ILittleEndianOutput out1)
			{
				out1.WriteShort((int)this._character);
				out1.WriteShort((int)this._fontIndex);
			}

			// Token: 0x04000437 RID: 1079
			internal short _character;

			// Token: 0x04000438 RID: 1080
			internal short _fontIndex;
		}

		// Token: 0x020000F5 RID: 245
		public class ExtRst : IComparable<UnicodeString.ExtRst>
		{
			// Token: 0x0600064C RID: 1612 RVA: 0x0001675C File Offset: 0x0001495C
			private void populateEmpty()
			{
				this.reserved = 1;
				this.phoneticText = "";
				this.phRuns = new UnicodeString.PhRun[0];
				this.extraData = new byte[0];
			}

			// Token: 0x0600064D RID: 1613 RVA: 0x00016788 File Offset: 0x00014988
			public override int GetHashCode()
			{
				int num = (int)this.reserved;
				num = 31 * num + (int)this.formattingFontIndex;
				num = 31 * num + (int)this.formattingOptions;
				num = 31 * num + this.numberOfRuns;
				num = 31 * num + this.phoneticText.GetHashCode();
				if (this.phRuns != null)
				{
					foreach (UnicodeString.PhRun phRun in this.phRuns)
					{
						num = 31 * num + phRun.phoneticTextFirstCharacterOffset;
						num = 31 * num + phRun.realTextFirstCharacterOffset;
						num = 31 * num + phRun.realTextLength;
					}
				}
				return num;
			}

			// Token: 0x0600064E RID: 1614 RVA: 0x00016817 File Offset: 0x00014A17
			internal ExtRst()
			{
				this.populateEmpty();
			}

			// Token: 0x0600064F RID: 1615 RVA: 0x00016828 File Offset: 0x00014A28
			internal ExtRst(ILittleEndianInput in1, int expectedLength)
			{
				this.reserved = in1.ReadShort();
				if (this.reserved == -1)
				{
					this.populateEmpty();
					return;
				}
				if (this.reserved != 1)
				{
					UnicodeString._logger.Log(5, "Warning - ExtRst has wrong magic marker, expecting 1 but found " + this.reserved + " - ignoring");
					for (int i = 0; i < expectedLength - 2; i++)
					{
						in1.ReadByte();
					}
					this.populateEmpty();
					return;
				}
				short num = in1.ReadShort();
				this.formattingFontIndex = in1.ReadShort();
				this.formattingOptions = in1.ReadShort();
				this.numberOfRuns = in1.ReadUShort();
				short num2 = in1.ReadShort();
				short num3 = in1.ReadShort();
				if (num2 == 0 && num3 > 0)
				{
					num3 = 0;
				}
				if (num2 != num3)
				{
					throw new InvalidOperationException(string.Concat(new object[]
					{
						"The two length fields of the Phonetic Text don't agree! ",
						num2,
						" vs ",
						num3
					}));
				}
				this.phoneticText = StringUtil.ReadUnicodeLE(in1, (int)num2);
				int num4 = (int)(num - 4 - 6) - 2 * this.phoneticText.Length;
				int num5 = num4 / 6;
				this.phRuns = new UnicodeString.PhRun[num5];
				for (int j = 0; j < this.phRuns.Length; j++)
				{
					this.phRuns[j] = new UnicodeString.PhRun(in1);
				}
				int num6 = num4 - num5 * 6;
				if (num6 < 0)
				{
					num6 = 0;
				}
				this.extraData = new byte[num6];
				for (int k = 0; k < this.extraData.Length; k++)
				{
					this.extraData[k] = (byte)in1.ReadByte();
				}
			}

			// Token: 0x170001D2 RID: 466
			// (get) Token: 0x06000650 RID: 1616 RVA: 0x000169C2 File Offset: 0x00014BC2
			internal int DataSize
			{
				get
				{
					return 10 + 2 * this.phoneticText.Length + 6 * this.phRuns.Length + this.extraData.Length;
				}
			}

			// Token: 0x06000651 RID: 1617 RVA: 0x000169E8 File Offset: 0x00014BE8
			internal void Serialize(ContinuableRecordOutput out1)
			{
				int dataSize = this.DataSize;
				out1.WriteContinueIfRequired(8);
				out1.WriteShort((int)this.reserved);
				out1.WriteShort(dataSize);
				out1.WriteShort((int)this.formattingFontIndex);
				out1.WriteShort((int)this.formattingOptions);
				out1.WriteContinueIfRequired(6);
				out1.WriteShort(this.numberOfRuns);
				out1.WriteShort(this.phoneticText.Length);
				out1.WriteShort(this.phoneticText.Length);
				out1.WriteContinueIfRequired(this.phoneticText.Length * 2);
				StringUtil.PutUnicodeLE(this.phoneticText, out1);
				for (int i = 0; i < this.phRuns.Length; i++)
				{
					this.phRuns[i].Serialize(out1);
				}
				out1.Write(this.extraData);
			}

			// Token: 0x06000652 RID: 1618 RVA: 0x00016AB0 File Offset: 0x00014CB0
			public override bool Equals(object obj)
			{
				if (!(obj is UnicodeString.ExtRst))
				{
					return false;
				}
				UnicodeString.ExtRst o = (UnicodeString.ExtRst)obj;
				return this.CompareTo(o) == 0;
			}

			// Token: 0x06000653 RID: 1619 RVA: 0x00016AD8 File Offset: 0x00014CD8
			public override string ToString()
			{
				return base.ToString();
			}

			// Token: 0x06000654 RID: 1620 RVA: 0x00016AE0 File Offset: 0x00014CE0
			public int CompareTo(UnicodeString.ExtRst o)
			{
				int num = (int)(this.reserved - o.reserved);
				if (num != 0)
				{
					return num;
				}
				num = (int)(this.formattingFontIndex - o.formattingFontIndex);
				if (num != 0)
				{
					return num;
				}
				num = (int)(this.formattingOptions - o.formattingOptions);
				if (num != 0)
				{
					return num;
				}
				num = this.numberOfRuns - o.numberOfRuns;
				if (num != 0)
				{
					return num;
				}
				num = string.Compare(this.phoneticText, o.phoneticText, StringComparison.CurrentCulture);
				if (num != 0)
				{
					return num;
				}
				num = this.phRuns.Length - o.phRuns.Length;
				if (num != 0)
				{
					return num;
				}
				for (int i = 0; i < this.phRuns.Length; i++)
				{
					num = this.phRuns[i].phoneticTextFirstCharacterOffset - o.phRuns[i].phoneticTextFirstCharacterOffset;
					if (num != 0)
					{
						return num;
					}
					num = this.phRuns[i].realTextFirstCharacterOffset - o.phRuns[i].realTextFirstCharacterOffset;
					if (num != 0)
					{
						return num;
					}
					num = this.phRuns[i].realTextLength - o.phRuns[i].realTextLength;
					if (num != 0)
					{
						return num;
					}
				}
				return Arrays.HashCode(this.extraData) - Arrays.HashCode(o.extraData);
			}

			// Token: 0x06000655 RID: 1621 RVA: 0x00016BF8 File Offset: 0x00014DF8
			internal UnicodeString.ExtRst Clone()
			{
				UnicodeString.ExtRst extRst = new UnicodeString.ExtRst();
				extRst.reserved = this.reserved;
				extRst.formattingFontIndex = this.formattingFontIndex;
				extRst.formattingOptions = this.formattingOptions;
				extRst.numberOfRuns = this.numberOfRuns;
				extRst.phoneticText = this.phoneticText;
				extRst.phRuns = new UnicodeString.PhRun[this.phRuns.Length];
				for (int i = 0; i < extRst.phRuns.Length; i++)
				{
					extRst.phRuns[i] = new UnicodeString.PhRun(this.phRuns[i].phoneticTextFirstCharacterOffset, this.phRuns[i].realTextFirstCharacterOffset, this.phRuns[i].realTextLength);
				}
				return extRst;
			}

			// Token: 0x170001D3 RID: 467
			// (get) Token: 0x06000656 RID: 1622 RVA: 0x00016CA2 File Offset: 0x00014EA2
			public short FormattingFontIndex
			{
				get
				{
					return this.formattingFontIndex;
				}
			}

			// Token: 0x170001D4 RID: 468
			// (get) Token: 0x06000657 RID: 1623 RVA: 0x00016CAA File Offset: 0x00014EAA
			public short FormattingOptions
			{
				get
				{
					return this.formattingOptions;
				}
			}

			// Token: 0x170001D5 RID: 469
			// (get) Token: 0x06000658 RID: 1624 RVA: 0x00016CB2 File Offset: 0x00014EB2
			public int NumberOfRuns
			{
				get
				{
					return this.numberOfRuns;
				}
			}

			// Token: 0x170001D6 RID: 470
			// (get) Token: 0x06000659 RID: 1625 RVA: 0x00016CBA File Offset: 0x00014EBA
			public string PhoneticText
			{
				get
				{
					return this.phoneticText;
				}
			}

			// Token: 0x170001D7 RID: 471
			// (get) Token: 0x0600065A RID: 1626 RVA: 0x00016CC2 File Offset: 0x00014EC2
			public UnicodeString.PhRun[] PhRuns
			{
				get
				{
					return this.phRuns;
				}
			}

			// Token: 0x04000439 RID: 1081
			private short reserved;

			// Token: 0x0400043A RID: 1082
			private short formattingFontIndex;

			// Token: 0x0400043B RID: 1083
			private short formattingOptions;

			// Token: 0x0400043C RID: 1084
			private int numberOfRuns;

			// Token: 0x0400043D RID: 1085
			private string phoneticText;

			// Token: 0x0400043E RID: 1086
			private UnicodeString.PhRun[] phRuns;

			// Token: 0x0400043F RID: 1087
			private byte[] extraData;
		}

		// Token: 0x020000F6 RID: 246
		public class PhRun
		{
			// Token: 0x0600065B RID: 1627 RVA: 0x00016CCA File Offset: 0x00014ECA
			public PhRun(int phoneticTextFirstCharacterOffset, int realTextFirstCharacterOffset, int realTextLength)
			{
				this.phoneticTextFirstCharacterOffset = phoneticTextFirstCharacterOffset;
				this.realTextFirstCharacterOffset = realTextFirstCharacterOffset;
				this.realTextLength = realTextLength;
			}

			// Token: 0x0600065C RID: 1628 RVA: 0x00016CE7 File Offset: 0x00014EE7
			internal PhRun(ILittleEndianInput in1)
			{
				this.phoneticTextFirstCharacterOffset = in1.ReadUShort();
				this.realTextFirstCharacterOffset = in1.ReadUShort();
				this.realTextLength = in1.ReadUShort();
			}

			// Token: 0x0600065D RID: 1629 RVA: 0x00016D13 File Offset: 0x00014F13
			internal void Serialize(ContinuableRecordOutput out1)
			{
				out1.WriteContinueIfRequired(6);
				out1.WriteShort(this.phoneticTextFirstCharacterOffset);
				out1.WriteShort(this.realTextFirstCharacterOffset);
				out1.WriteShort(this.realTextLength);
			}

			// Token: 0x04000440 RID: 1088
			internal int phoneticTextFirstCharacterOffset;

			// Token: 0x04000441 RID: 1089
			internal int realTextFirstCharacterOffset;

			// Token: 0x04000442 RID: 1090
			internal int realTextLength;
		}
	}
}

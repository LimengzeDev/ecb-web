using System;
using System.Collections.Generic;
using System.Text;
using NPOI.HSSF.Record.Cont;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002F3 RID: 755
	public class UnicodeString : IComparable
	{
		// Token: 0x06001BD3 RID: 7123 RVA: 0x0004F2C4 File Offset: 0x0004D4C4
		private UnicodeString()
		{
		}

		// Token: 0x06001BD4 RID: 7124 RVA: 0x0004F2CC File Offset: 0x0004D4CC
		public UnicodeString(string str)
		{
			this.String = str;
		}

		// Token: 0x06001BD5 RID: 7125 RVA: 0x0004F2DC File Offset: 0x0004D4DC
		public override int GetHashCode()
		{
			int num = 0;
			if (this.field_3_string != null)
			{
				num = this.field_3_string.GetHashCode();
			}
			return (int)this.field_1_charCount + num;
		}

		// Token: 0x06001BD6 RID: 7126 RVA: 0x0004F308 File Offset: 0x0004D508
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
			int num = this.field_4_format_Runs.Count;
			if (num != unicodeString.field_4_format_Runs.Count)
			{
				return false;
			}
			for (int i = 0; i < num; i++)
			{
				FormatRun formatRun = this.field_4_format_Runs[i];
				FormatRun obj = unicodeString.field_4_format_Runs[i];
				if (!formatRun.Equals(obj))
				{
					return false;
				}
			}
			if (this.field_5_ext_rst == null && unicodeString.field_5_ext_rst == null)
			{
				return true;
			}
			if ((this.field_5_ext_rst == null && unicodeString.field_5_ext_rst != null) || (this.field_5_ext_rst != null && unicodeString.field_5_ext_rst == null))
			{
				return false;
			}
			num = this.field_5_ext_rst.Length;
			if (num != this.field_5_ext_rst.Length)
			{
				return false;
			}
			for (int j = 0; j < num; j++)
			{
				if (this.field_5_ext_rst[j] != unicodeString.field_5_ext_rst[j])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001BD7 RID: 7127 RVA: 0x0004F454 File Offset: 0x0004D654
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
				this.field_4_format_Runs = new List<FormatRun>(num);
				for (int i = 0; i < num; i++)
				{
					this.field_4_format_Runs.Add(new FormatRun(in1));
				}
			}
			if (this.IsExtendedText && num2 > 0)
			{
				this.field_5_ext_rst = new byte[num2];
				for (int j = 0; j < num2; j++)
				{
					this.field_5_ext_rst[j] = (byte)in1.ReadByte();
				}
			}
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06001BD8 RID: 7128 RVA: 0x0004F544 File Offset: 0x0004D744
		// (set) Token: 0x06001BD9 RID: 7129 RVA: 0x0004F562 File Offset: 0x0004D762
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

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06001BDA RID: 7130 RVA: 0x0004F56C File Offset: 0x0004D76C
		// (set) Token: 0x06001BDB RID: 7131 RVA: 0x0004F574 File Offset: 0x0004D774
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

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06001BDC RID: 7132 RVA: 0x0004F57D File Offset: 0x0004D77D
		// (set) Token: 0x06001BDD RID: 7133 RVA: 0x0004F588 File Offset: 0x0004D788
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

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06001BDE RID: 7134 RVA: 0x0004F605 File Offset: 0x0004D805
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

		// Token: 0x06001BDF RID: 7135 RVA: 0x0004F61C File Offset: 0x0004D81C
		public FormatRun GetFormatRun(int index)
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

		// Token: 0x06001BE0 RID: 7136 RVA: 0x0004F648 File Offset: 0x0004D848
		private int FindFormatRunAt(int characterPos)
		{
			int count = this.field_4_format_Runs.Count;
			for (int i = 0; i < count; i++)
			{
				FormatRun formatRun = this.field_4_format_Runs[i];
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

		// Token: 0x06001BE1 RID: 7137 RVA: 0x0004F694 File Offset: 0x0004D894
		public void AddFormatRun(FormatRun r)
		{
			if (this.field_4_format_Runs == null)
			{
				this.field_4_format_Runs = new List<FormatRun>();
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

		// Token: 0x06001BE2 RID: 7138 RVA: 0x0004F6FE File Offset: 0x0004D8FE
		public List<FormatRun> FormatIterator()
		{
			if (this.field_4_format_Runs != null)
			{
				return this.field_4_format_Runs;
			}
			return null;
		}

		// Token: 0x06001BE3 RID: 7139 RVA: 0x0004F710 File Offset: 0x0004D910
		public void RemoveFormatRun(FormatRun r)
		{
			this.field_4_format_Runs.Remove(r);
			if (this.field_4_format_Runs.Count == 0)
			{
				this.field_4_format_Runs = null;
				this.field_2_optionflags = UnicodeString.richText.ClearByte(this.field_2_optionflags);
			}
		}

		// Token: 0x06001BE4 RID: 7140 RVA: 0x0004F749 File Offset: 0x0004D949
		public void ClearFormatting()
		{
			this.field_4_format_Runs = null;
			this.field_2_optionflags = UnicodeString.richText.ClearByte(this.field_2_optionflags);
		}

		// Token: 0x06001BE5 RID: 7141 RVA: 0x0004F768 File Offset: 0x0004D968
		public void SetExtendedRst(byte[] ext_rst)
		{
			if (ext_rst != null)
			{
				this.field_2_optionflags = UnicodeString.extBit.SetByte(this.field_2_optionflags);
			}
			else
			{
				this.field_2_optionflags = UnicodeString.extBit.ClearByte(this.field_2_optionflags);
			}
			this.field_5_ext_rst = ext_rst;
		}

		// Token: 0x06001BE6 RID: 7142 RVA: 0x0004F7A4 File Offset: 0x0004D9A4
		public void SwapFontUse(short oldFontIndex, short newFontIndex)
		{
			foreach (FormatRun formatRun in this.field_4_format_Runs)
			{
				if (formatRun._fontIndex == oldFontIndex)
				{
					formatRun._fontIndex = newFontIndex;
				}
			}
		}

		// Token: 0x06001BE7 RID: 7143 RVA: 0x0004F800 File Offset: 0x0004DA00
		public override string ToString()
		{
			return this.String;
		}

		// Token: 0x06001BE8 RID: 7144 RVA: 0x0004F808 File Offset: 0x0004DA08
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
					FormatRun formatRun = this.field_4_format_Runs[i];
					stringBuilder.Append("      .format_Run" + i + "          = ").Append(formatRun.ToString()).Append("\n");
				}
			}
			if (this.field_5_ext_rst != null)
			{
				stringBuilder.Append("    .field_5_ext_rst          = ").Append("\n").Append(HexDump.ToHex(this.field_5_ext_rst)).Append("\n");
			}
			stringBuilder.Append("[/UNICODESTRING]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001BE9 RID: 7145 RVA: 0x0004F93C File Offset: 0x0004DB3C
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
				num2 = this.field_5_ext_rst.Length;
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
					FormatRun formatRun = this.field_4_format_Runs[i];
					formatRun.Serialize(out1);
				}
			}
			if (num2 > 0)
			{
				int num3 = 0;
				for (;;)
				{
					int num4 = Math.Min(num2 - num3, out1.AvailableSpace);
					out1.Write(this.field_5_ext_rst, num3, num4);
					num3 += num4;
					if (num3 >= num2)
					{
						break;
					}
					out1.WriteContinue();
				}
				return;
			}
		}

		// Token: 0x06001BEA RID: 7146 RVA: 0x0004FA00 File Offset: 0x0004DC00
		public int CompareTo(object obj)
		{
			UnicodeString unicodeString = (UnicodeString)obj;
			int num = this.String.CompareTo(unicodeString.String);
			if (num != 0)
			{
				return num;
			}
			if (this.field_4_format_Runs == null && unicodeString.field_4_format_Runs == null)
			{
				return 0;
			}
			if (this.field_4_format_Runs == null && unicodeString.field_4_format_Runs != null)
			{
				return 1;
			}
			if (this.field_4_format_Runs != null && unicodeString.field_4_format_Runs == null)
			{
				return -1;
			}
			int num2 = this.field_4_format_Runs.Count;
			if (num2 != unicodeString.field_4_format_Runs.Count)
			{
				return num2 - unicodeString.field_4_format_Runs.Count;
			}
			for (int i = 0; i < num2; i++)
			{
				FormatRun formatRun = this.field_4_format_Runs[i];
				FormatRun r = unicodeString.field_4_format_Runs[i];
				num = formatRun.CompareTo(r);
				if (num != 0)
				{
					return num;
				}
			}
			if (this.field_5_ext_rst == null && unicodeString.field_5_ext_rst == null)
			{
				return 0;
			}
			if (this.field_5_ext_rst == null && unicodeString.field_5_ext_rst != null)
			{
				return 1;
			}
			if (this.field_5_ext_rst != null && unicodeString.field_5_ext_rst == null)
			{
				return -1;
			}
			num2 = this.field_5_ext_rst.Length;
			if (num2 != this.field_5_ext_rst.Length)
			{
				return num2 - this.field_5_ext_rst.Length;
			}
			for (int j = 0; j < num2; j++)
			{
				if (this.field_5_ext_rst[j] != unicodeString.field_5_ext_rst[j])
				{
					return (int)(this.field_5_ext_rst[j] - unicodeString.field_5_ext_rst[j]);
				}
			}
			return 0;
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06001BEB RID: 7147 RVA: 0x0004FB4E File Offset: 0x0004DD4E
		private bool IsRichText
		{
			get
			{
				return UnicodeString.richText.IsSet((int)this.OptionFlags);
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06001BEC RID: 7148 RVA: 0x0004FB60 File Offset: 0x0004DD60
		private bool IsExtendedText
		{
			get
			{
				return UnicodeString.extBit.IsSet((int)this.OptionFlags);
			}
		}

		// Token: 0x06001BED RID: 7149 RVA: 0x0004FB74 File Offset: 0x0004DD74
		public object Clone()
		{
			UnicodeString unicodeString = new UnicodeString();
			unicodeString.field_1_charCount = this.field_1_charCount;
			unicodeString.field_2_optionflags = this.field_2_optionflags;
			unicodeString.field_3_string = this.field_3_string;
			if (this.field_4_format_Runs != null)
			{
				unicodeString.field_4_format_Runs = new List<FormatRun>();
				foreach (FormatRun formatRun in this.field_4_format_Runs)
				{
					unicodeString.field_4_format_Runs.Add(new FormatRun(formatRun._character, formatRun._fontIndex));
				}
			}
			if (this.field_5_ext_rst != null)
			{
				unicodeString.field_5_ext_rst = new byte[this.field_5_ext_rst.Length];
				Array.Copy(this.field_5_ext_rst, 0, unicodeString.field_5_ext_rst, 0, this.field_5_ext_rst.Length);
			}
			return unicodeString;
		}

		// Token: 0x04000D39 RID: 3385
		private short field_1_charCount;

		// Token: 0x04000D3A RID: 3386
		private byte field_2_optionflags;

		// Token: 0x04000D3B RID: 3387
		private string field_3_string;

		// Token: 0x04000D3C RID: 3388
		private List<FormatRun> field_4_format_Runs;

		// Token: 0x04000D3D RID: 3389
		private byte[] field_5_ext_rst;

		// Token: 0x04000D3E RID: 3390
		private static BitField highByte = BitFieldFactory.GetInstance(1);

		// Token: 0x04000D3F RID: 3391
		private static BitField extBit = BitFieldFactory.GetInstance(4);

		// Token: 0x04000D40 RID: 3392
		private static BitField richText = BitFieldFactory.GetInstance(8);
	}
}

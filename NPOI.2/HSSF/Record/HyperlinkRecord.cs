using System;
using System.Text;
using NPOI.HSSF.Util;
using NPOI.SS.Util;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000329 RID: 809
	public class HyperlinkRecord : StandardRecord
	{
		// Token: 0x06001DF0 RID: 7664 RVA: 0x00056061 File Offset: 0x00054261
		public HyperlinkRecord()
		{
		}

		// Token: 0x06001DF1 RID: 7665 RVA: 0x000560A0 File Offset: 0x000542A0
		public HyperlinkRecord(RecordInputStream in1)
		{
			this._range = new CellRangeAddress(in1);
			this._guid = new GUID(in1);
			int num = in1.ReadInt();
			if (num != 2)
			{
				throw new RecordFormatException("Stream Version must be 0x2 but found " + num);
			}
			this._linkOpts = in1.ReadInt();
			if ((this._linkOpts & 20) != 0)
			{
				int requestedLength = in1.ReadInt();
				this._label = in1.ReadUnicodeLEString(requestedLength);
			}
			if ((this._linkOpts & 128) != 0)
			{
				int requestedLength2 = in1.ReadInt();
				this._targetFrame = in1.ReadUnicodeLEString(requestedLength2);
			}
			if ((this._linkOpts & 1) != 0 && (this._linkOpts & 256) != 0)
			{
				this._moniker = null;
				int requestedLength3 = in1.ReadInt();
				this._address = in1.ReadUnicodeLEString(requestedLength3);
			}
			if ((this._linkOpts & 1) != 0 && (this._linkOpts & 256) == 0)
			{
				this._moniker = new GUID(in1);
				if (HyperlinkRecord.URL_MONIKER.Equals(this._moniker))
				{
					int num2 = in1.ReadInt();
					int remaining = in1.Remaining;
					if (num2 == remaining)
					{
						int requestedLength4 = num2 / 2;
						this._address = in1.ReadUnicodeLEString(requestedLength4);
					}
					else
					{
						int requestedLength5 = (num2 - HyperlinkRecord.TAIL_SIZE) / 2;
						this._address = in1.ReadUnicodeLEString(requestedLength5);
						this._uninterpretedTail = HyperlinkRecord.ReadTail(HyperlinkRecord.URL_uninterpretedTail, in1);
					}
				}
				else if (HyperlinkRecord.FILE_MONIKER.Equals(this._moniker))
				{
					this._fileOpts = in1.ReadShort();
					int nChars = in1.ReadInt();
					this._shortFilename = StringUtil.ReadCompressedUnicode(in1, nChars);
					this._uninterpretedTail = HyperlinkRecord.ReadTail(HyperlinkRecord.FILE_uninterpretedTail, in1);
					int num3 = in1.ReadInt();
					if (num3 > 0)
					{
						int num4 = in1.ReadInt();
						int num5 = in1.ReadUShort();
						if (num5 != 3)
						{
							throw new RecordFormatException("Expected 0x3 but found " + num5);
						}
						this._address = StringUtil.ReadUnicodeLE(in1, num4 / 2);
					}
					else
					{
						this._address = null;
					}
				}
				else if (HyperlinkRecord.STD_MONIKER.Equals(this._moniker))
				{
					this._fileOpts = in1.ReadShort();
					int num6 = in1.ReadInt();
					byte[] array = new byte[num6];
					in1.ReadFully(array);
					this._address = Encoding.UTF8.GetString(array);
				}
			}
			if ((this._linkOpts & 8) != 0)
			{
				int requestedLength6 = in1.ReadInt();
				this._textMark = in1.ReadUnicodeLEString(requestedLength6);
			}
			if (in1.Remaining > 0)
			{
				Console.WriteLine(HexDump.ToHex(in1.ReadRemainder()));
			}
		}

		// Token: 0x06001DF2 RID: 7666 RVA: 0x0005635C File Offset: 0x0005455C
		private static byte[] ReadTail(byte[] expectedTail, LittleEndianInput in1)
		{
			byte[] array = new byte[HyperlinkRecord.TAIL_SIZE];
			in1.ReadFully(array);
			return array;
		}

		// Token: 0x06001DF3 RID: 7667 RVA: 0x0005637C File Offset: 0x0005457C
		private static void WriteTail(byte[] tail, LittleEndianOutput out1)
		{
			out1.Write(tail);
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06001DF4 RID: 7668 RVA: 0x00056385 File Offset: 0x00054585
		// (set) Token: 0x06001DF5 RID: 7669 RVA: 0x00056392 File Offset: 0x00054592
		public int FirstColumn
		{
			get
			{
				return this._range.FirstColumn;
			}
			set
			{
				this._range.FirstColumn = value;
			}
		}

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06001DF6 RID: 7670 RVA: 0x000563A0 File Offset: 0x000545A0
		// (set) Token: 0x06001DF7 RID: 7671 RVA: 0x000563AD File Offset: 0x000545AD
		public int LastColumn
		{
			get
			{
				return this._range.LastColumn;
			}
			set
			{
				this._range.LastColumn = value;
			}
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06001DF8 RID: 7672 RVA: 0x000563BB File Offset: 0x000545BB
		// (set) Token: 0x06001DF9 RID: 7673 RVA: 0x000563C8 File Offset: 0x000545C8
		public int FirstRow
		{
			get
			{
				return this._range.FirstRow;
			}
			set
			{
				this._range.FirstRow = value;
			}
		}

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06001DFA RID: 7674 RVA: 0x000563D6 File Offset: 0x000545D6
		// (set) Token: 0x06001DFB RID: 7675 RVA: 0x000563E3 File Offset: 0x000545E3
		public int LastRow
		{
			get
			{
				return this._range.LastRow;
			}
			set
			{
				this._range.LastRow = value;
			}
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06001DFC RID: 7676 RVA: 0x000563F1 File Offset: 0x000545F1
		public GUID Guid
		{
			get
			{
				return this._guid;
			}
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06001DFD RID: 7677 RVA: 0x000563F9 File Offset: 0x000545F9
		public GUID Moniker
		{
			get
			{
				return this._moniker;
			}
		}

		// Token: 0x06001DFE RID: 7678 RVA: 0x00056404 File Offset: 0x00054604
		private static string CleanString(string s)
		{
			if (s == null)
			{
				return null;
			}
			int num = s.IndexOf('\0');
			if (num < 0)
			{
				return s;
			}
			return s.Substring(0, num);
		}

		// Token: 0x06001DFF RID: 7679 RVA: 0x0005642C File Offset: 0x0005462C
		private static string AppendNullTerm(string s)
		{
			if (s == null)
			{
				return null;
			}
			return s + '\0';
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06001E00 RID: 7680 RVA: 0x0005643F File Offset: 0x0005463F
		// (set) Token: 0x06001E01 RID: 7681 RVA: 0x0005644C File Offset: 0x0005464C
		public string Label
		{
			get
			{
				return HyperlinkRecord.CleanString(this._label);
			}
			set
			{
				this._label = HyperlinkRecord.AppendNullTerm(value);
			}
		}

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x06001E02 RID: 7682 RVA: 0x0005645C File Offset: 0x0005465C
		// (set) Token: 0x06001E03 RID: 7683 RVA: 0x000564CC File Offset: 0x000546CC
		public string Address
		{
			get
			{
				if ((this._linkOpts & 1) != 0 && this._moniker != null && HyperlinkRecord.FILE_MONIKER.Equals(this._moniker))
				{
					return HyperlinkRecord.CleanString((this._address != null) ? this._address : this._shortFilename);
				}
				if ((this._linkOpts & 8) != 0)
				{
					return HyperlinkRecord.CleanString(this._textMark);
				}
				return HyperlinkRecord.CleanString(this._address);
			}
			set
			{
				if ((this._linkOpts & 1) != 0 && this._moniker != null && HyperlinkRecord.FILE_MONIKER.Equals(this._moniker))
				{
					this._shortFilename = HyperlinkRecord.AppendNullTerm(value);
					return;
				}
				if ((this._linkOpts & 8) != 0)
				{
					this._textMark = HyperlinkRecord.AppendNullTerm(value);
					return;
				}
				this._address = HyperlinkRecord.AppendNullTerm(value);
			}
		}

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x06001E04 RID: 7684 RVA: 0x0005652D File Offset: 0x0005472D
		// (set) Token: 0x06001E05 RID: 7685 RVA: 0x0005653A File Offset: 0x0005473A
		public string TextMark
		{
			get
			{
				return HyperlinkRecord.CleanString(this._textMark);
			}
			set
			{
				this._textMark = HyperlinkRecord.AppendNullTerm(value);
			}
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06001E06 RID: 7686 RVA: 0x00056548 File Offset: 0x00054748
		public int LinkOptions
		{
			get
			{
				return this._linkOpts;
			}
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06001E07 RID: 7687 RVA: 0x00056550 File Offset: 0x00054750
		public string TargetFrame
		{
			get
			{
				return HyperlinkRecord.CleanString(this._targetFrame);
			}
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06001E08 RID: 7688 RVA: 0x0005655D File Offset: 0x0005475D
		// (set) Token: 0x06001E09 RID: 7689 RVA: 0x0005656A File Offset: 0x0005476A
		public string ShortFilename
		{
			get
			{
				return HyperlinkRecord.CleanString(this._shortFilename);
			}
			set
			{
				this._shortFilename = HyperlinkRecord.AppendNullTerm(value);
			}
		}

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06001E0A RID: 7690 RVA: 0x00056578 File Offset: 0x00054778
		public int LabelOptions
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06001E0B RID: 7691 RVA: 0x0005657B File Offset: 0x0005477B
		public int FileOptions
		{
			get
			{
				return (int)this._fileOpts;
			}
		}

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06001E0C RID: 7692 RVA: 0x00056583 File Offset: 0x00054783
		public override short Sid
		{
			get
			{
				return 440;
			}
		}

		// Token: 0x06001E0D RID: 7693 RVA: 0x0005658C File Offset: 0x0005478C
		public override void Serialize(LittleEndianOutput out1)
		{
			this._range.Serialize(out1);
			this._guid.Serialize(out1);
			out1.WriteInt(2);
			out1.WriteInt(this._linkOpts);
			if ((this._linkOpts & 20) != 0)
			{
				out1.WriteInt(this._label.Length);
				StringUtil.PutUnicodeLE(this._label, out1);
			}
			if ((this._linkOpts & 128) != 0)
			{
				out1.WriteInt(this._targetFrame.Length);
				StringUtil.PutUnicodeLE(this._targetFrame, out1);
			}
			if ((this._linkOpts & 1) != 0 && (this._linkOpts & 256) != 0)
			{
				out1.WriteInt(this._address.Length);
				StringUtil.PutUnicodeLE(this._address, out1);
			}
			if ((this._linkOpts & 1) != 0 && (this._linkOpts & 256) == 0)
			{
				this._moniker.Serialize(out1);
				if (this._moniker != null && HyperlinkRecord.URL_MONIKER.Equals(this._moniker))
				{
					if (this._uninterpretedTail == null)
					{
						out1.WriteInt(this._address.Length * 2);
						StringUtil.PutUnicodeLE(this._address, out1);
					}
					else
					{
						out1.WriteInt(this._address.Length * 2 + HyperlinkRecord.TAIL_SIZE);
						StringUtil.PutUnicodeLE(this._address, out1);
						HyperlinkRecord.WriteTail(this._uninterpretedTail, out1);
					}
				}
				else if (this._moniker != null && HyperlinkRecord.FILE_MONIKER.Equals(this._moniker))
				{
					out1.WriteShort((int)this._fileOpts);
					out1.WriteInt(this._shortFilename.Length);
					StringUtil.PutCompressedUnicode(this._shortFilename, out1);
					HyperlinkRecord.WriteTail(this._uninterpretedTail, out1);
					if (string.IsNullOrEmpty(this._address))
					{
						out1.WriteInt(0);
					}
					else
					{
						int num = this._address.Length * 2;
						out1.WriteInt(num + 6);
						out1.WriteInt(num);
						out1.WriteShort(3);
						StringUtil.PutUnicodeLE(this._address, out1);
					}
				}
			}
			if ((this._linkOpts & 8) != 0)
			{
				out1.WriteInt(this._textMark.Length);
				StringUtil.PutUnicodeLE(this._textMark, out1);
			}
		}

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06001E0E RID: 7694 RVA: 0x000567B4 File Offset: 0x000549B4
		protected override int DataSize
		{
			get
			{
				int num = 0;
				num += 8;
				num += GUID.ENCODED_SIZE;
				num += 4;
				num += 4;
				if ((this._linkOpts & 20) != 0)
				{
					num += 4;
					num += this._label.Length * 2;
				}
				if ((this._linkOpts & 128) != 0)
				{
					num += 4;
					num += this._targetFrame.Length * 2;
				}
				if ((this._linkOpts & 1) != 0 && (this._linkOpts & 256) != 0)
				{
					num += 4;
					num += this._address.Length * 2;
				}
				if ((this._linkOpts & 1) != 0 && (this._linkOpts & 256) == 0)
				{
					num += GUID.ENCODED_SIZE;
					if (this._moniker != null && HyperlinkRecord.URL_MONIKER.Equals(this._moniker))
					{
						num += 4;
						num += this._address.Length * 2;
						if (this._uninterpretedTail != null)
						{
							num += HyperlinkRecord.TAIL_SIZE;
						}
					}
					else if (this._moniker != null && HyperlinkRecord.FILE_MONIKER.Equals(this._moniker))
					{
						num += 2;
						num += 4;
						num += ((this._shortFilename == null) ? 0 : this._shortFilename.Length);
						num += HyperlinkRecord.TAIL_SIZE;
						num += 4;
						if (!string.IsNullOrEmpty(this._address))
						{
							num += 6;
							num += this._address.Length * 2;
						}
					}
				}
				if ((this._linkOpts & 8) != 0)
				{
					num += 4;
					num += this._textMark.Length * 2;
				}
				return num;
			}
		}

		// Token: 0x06001E0F RID: 7695 RVA: 0x00056934 File Offset: 0x00054B34
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[HYPERLINK RECORD]\n");
			stringBuilder.Append("    .range            = ").Append(this._range.FormatAsString()).Append("\n");
			stringBuilder.Append("    .guid        = ").Append(this._guid.FormatAsString()).Append("\n");
			stringBuilder.Append("    .linkOpts          = ").Append(HexDump.IntToHex(this._linkOpts)).Append("\n");
			stringBuilder.Append("    .label          = ").Append(this.Label).Append("\n");
			if ((this._linkOpts & 128) != 0)
			{
				stringBuilder.Append("    .targetFrame= ").Append(this.TargetFrame).Append("\n");
			}
			if ((this._linkOpts & 1) != 0 && this._moniker != null)
			{
				stringBuilder.Append("    .moniker          = ").Append(this._moniker.FormatAsString()).Append("\n");
			}
			if ((this._linkOpts & 8) != 0)
			{
				stringBuilder.Append("    .targetFrame= ").Append(this.TextMark).Append("\n");
			}
			stringBuilder.Append("    .address            = ").Append(this.Address).Append("\n");
			stringBuilder.Append("[/HYPERLINK RECORD]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001E10 RID: 7696 RVA: 0x00056AAC File Offset: 0x00054CAC
		public void CreateUrlLink()
		{
			this._range = new CellRangeAddress(0, 0, 0, 0);
			this._guid = HyperlinkRecord.STD_MONIKER;
			this._linkOpts = 23;
			this.Label = "";
			this._moniker = HyperlinkRecord.URL_MONIKER;
			this.Address = "";
			this._uninterpretedTail = HyperlinkRecord.URL_uninterpretedTail;
		}

		// Token: 0x06001E11 RID: 7697 RVA: 0x00056B08 File Offset: 0x00054D08
		public void CreateFileLink()
		{
			this._range = new CellRangeAddress(0, 0, 0, 0);
			this._guid = HyperlinkRecord.STD_MONIKER;
			this._linkOpts = 21;
			this._fileOpts = 0;
			this.Label = "";
			this._moniker = HyperlinkRecord.FILE_MONIKER;
			this.Address = null;
			this.ShortFilename = "";
			this._uninterpretedTail = HyperlinkRecord.FILE_uninterpretedTail;
		}

		// Token: 0x06001E12 RID: 7698 RVA: 0x00056B74 File Offset: 0x00054D74
		public void CreateDocumentLink()
		{
			this._range = new CellRangeAddress(0, 0, 0, 0);
			this._guid = HyperlinkRecord.STD_MONIKER;
			this._linkOpts = 28;
			this.Label = "";
			this._moniker = HyperlinkRecord.FILE_MONIKER;
			this.Address = "";
			this.TextMark = "";
		}

		// Token: 0x06001E13 RID: 7699 RVA: 0x00056BD0 File Offset: 0x00054DD0
		public override object Clone()
		{
			return new HyperlinkRecord
			{
				_range = this._range.Copy(),
				_guid = this._guid,
				_linkOpts = this._linkOpts,
				_fileOpts = this._fileOpts,
				_label = this._label,
				_address = this._address,
				_moniker = this._moniker,
				_shortFilename = this._shortFilename,
				_targetFrame = this._targetFrame,
				_textMark = this._textMark,
				_uninterpretedTail = this._uninterpretedTail
			};
		}

		// Token: 0x04000E66 RID: 3686
		public const int HLINK_URL = 1;

		// Token: 0x04000E67 RID: 3687
		public const int HLINK_ABS = 2;

		// Token: 0x04000E68 RID: 3688
		public const int HLINK_LABEL = 20;

		// Token: 0x04000E69 RID: 3689
		public const int HLINK_PLACE = 8;

		// Token: 0x04000E6A RID: 3690
		private const int HLINK_TARGET_FRAME = 128;

		// Token: 0x04000E6B RID: 3691
		private const int HLINK_UNC_PATH = 256;

		// Token: 0x04000E6C RID: 3692
		public const short sid = 440;

		// Token: 0x04000E6D RID: 3693
		public static GUID STD_MONIKER = GUID.Parse("79EAC9D0-BAF9-11CE-8C82-00AA004BA90B");

		// Token: 0x04000E6E RID: 3694
		public static GUID URL_MONIKER = GUID.Parse("79EAC9E0-BAF9-11CE-8C82-00AA004BA90B");

		// Token: 0x04000E6F RID: 3695
		public static GUID FILE_MONIKER = GUID.Parse("00000303-0000-0000-C000-000000000046");

		// Token: 0x04000E70 RID: 3696
		public static byte[] URL_uninterpretedTail = HexRead.ReadFromString("79 58 81 F4  3B 1D 7F 48   AF 2C 82 5D  C4 85 27 63   00 00 00 00  A5 AB 00 00");

		// Token: 0x04000E71 RID: 3697
		public static byte[] FILE_uninterpretedTail = HexRead.ReadFromString("FF FF AD DE  00 00 00 00   00 00 00 00  00 00 00 00   00 00 00 00  00 00 00 00");

		// Token: 0x04000E72 RID: 3698
		private static int TAIL_SIZE = HyperlinkRecord.FILE_uninterpretedTail.Length;

		// Token: 0x04000E73 RID: 3699
		private CellRangeAddress _range;

		// Token: 0x04000E74 RID: 3700
		private GUID _guid;

		// Token: 0x04000E75 RID: 3701
		private short _fileOpts;

		// Token: 0x04000E76 RID: 3702
		private int _linkOpts;

		// Token: 0x04000E77 RID: 3703
		private string _label = string.Empty;

		// Token: 0x04000E78 RID: 3704
		private string _targetFrame = string.Empty;

		// Token: 0x04000E79 RID: 3705
		private GUID _moniker;

		// Token: 0x04000E7A RID: 3706
		private string _shortFilename = string.Empty;

		// Token: 0x04000E7B RID: 3707
		private string _address = string.Empty;

		// Token: 0x04000E7C RID: 3708
		private string _textMark = string.Empty;

		// Token: 0x04000E7D RID: 3709
		private byte[] _uninterpretedTail;
	}
}

using System;
using System.Text;
using NPOI.HSSF.Util;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000272 RID: 626
	public class HyperlinkRecord : StandardRecord
	{
		// Token: 0x06001747 RID: 5959 RVA: 0x00052BA4 File Offset: 0x00050DA4
		public HyperlinkRecord()
		{
		}

		// Token: 0x06001748 RID: 5960 RVA: 0x00052BE4 File Offset: 0x00050DE4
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
						in1.ReadUShort();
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
					int num5 = in1.ReadInt();
					byte[] array = new byte[num5];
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

		// Token: 0x06001749 RID: 5961 RVA: 0x00052E80 File Offset: 0x00051080
		private static byte[] ReadTail(byte[] expectedTail, ILittleEndianInput in1)
		{
			byte[] array = new byte[HyperlinkRecord.TAIL_SIZE];
			in1.ReadFully(array);
			return array;
		}

		// Token: 0x0600174A RID: 5962 RVA: 0x00052EA0 File Offset: 0x000510A0
		private static void WriteTail(byte[] tail, ILittleEndianOutput out1)
		{
			out1.Write(tail);
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x0600174B RID: 5963 RVA: 0x00052EA9 File Offset: 0x000510A9
		// (set) Token: 0x0600174C RID: 5964 RVA: 0x00052EB6 File Offset: 0x000510B6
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

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x0600174D RID: 5965 RVA: 0x00052EC4 File Offset: 0x000510C4
		// (set) Token: 0x0600174E RID: 5966 RVA: 0x00052ED1 File Offset: 0x000510D1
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

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x0600174F RID: 5967 RVA: 0x00052EDF File Offset: 0x000510DF
		// (set) Token: 0x06001750 RID: 5968 RVA: 0x00052EEC File Offset: 0x000510EC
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

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06001751 RID: 5969 RVA: 0x00052EFA File Offset: 0x000510FA
		// (set) Token: 0x06001752 RID: 5970 RVA: 0x00052F07 File Offset: 0x00051107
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

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06001753 RID: 5971 RVA: 0x00052F15 File Offset: 0x00051115
		public GUID Guid
		{
			get
			{
				return this._guid;
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06001754 RID: 5972 RVA: 0x00052F1D File Offset: 0x0005111D
		public GUID Moniker
		{
			get
			{
				return this._moniker;
			}
		}

		// Token: 0x06001755 RID: 5973 RVA: 0x00052F28 File Offset: 0x00051128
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

		// Token: 0x06001756 RID: 5974 RVA: 0x00052F50 File Offset: 0x00051150
		private static string AppendNullTerm(string s)
		{
			if (s == null)
			{
				return null;
			}
			return s + '\0';
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06001757 RID: 5975 RVA: 0x00052F63 File Offset: 0x00051163
		// (set) Token: 0x06001758 RID: 5976 RVA: 0x00052F70 File Offset: 0x00051170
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

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06001759 RID: 5977 RVA: 0x00052F80 File Offset: 0x00051180
		// (set) Token: 0x0600175A RID: 5978 RVA: 0x00052FF0 File Offset: 0x000511F0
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

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x0600175B RID: 5979 RVA: 0x00053051 File Offset: 0x00051251
		// (set) Token: 0x0600175C RID: 5980 RVA: 0x0005305E File Offset: 0x0005125E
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

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x0600175D RID: 5981 RVA: 0x0005306C File Offset: 0x0005126C
		public int LinkOptions
		{
			get
			{
				return this._linkOpts;
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x0600175E RID: 5982 RVA: 0x00053074 File Offset: 0x00051274
		public string TargetFrame
		{
			get
			{
				return HyperlinkRecord.CleanString(this._targetFrame);
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x0600175F RID: 5983 RVA: 0x00053081 File Offset: 0x00051281
		// (set) Token: 0x06001760 RID: 5984 RVA: 0x0005308E File Offset: 0x0005128E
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

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06001761 RID: 5985 RVA: 0x0005309C File Offset: 0x0005129C
		public int LabelOptions
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06001762 RID: 5986 RVA: 0x0005309F File Offset: 0x0005129F
		public int FileOptions
		{
			get
			{
				return (int)this._fileOpts;
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06001763 RID: 5987 RVA: 0x000530A7 File Offset: 0x000512A7
		public override short Sid
		{
			get
			{
				return 440;
			}
		}

		// Token: 0x06001764 RID: 5988 RVA: 0x000530B0 File Offset: 0x000512B0
		public override void Serialize(ILittleEndianOutput out1)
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

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06001765 RID: 5989 RVA: 0x000532D8 File Offset: 0x000514D8
		protected override int DataSize
		{
			get
			{
				int num = 0;
				num += 8;
				num += 16;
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
					num += 16;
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

		// Token: 0x06001766 RID: 5990 RVA: 0x00053450 File Offset: 0x00051650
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

		// Token: 0x06001767 RID: 5991 RVA: 0x000535C8 File Offset: 0x000517C8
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

		// Token: 0x06001768 RID: 5992 RVA: 0x00053624 File Offset: 0x00051824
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

		// Token: 0x06001769 RID: 5993 RVA: 0x00053690 File Offset: 0x00051890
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

		// Token: 0x0600176A RID: 5994 RVA: 0x000536EC File Offset: 0x000518EC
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

		// Token: 0x04000DA5 RID: 3493
		public const int HLINK_URL = 1;

		// Token: 0x04000DA6 RID: 3494
		public const int HLINK_ABS = 2;

		// Token: 0x04000DA7 RID: 3495
		public const int HLINK_LABEL = 20;

		// Token: 0x04000DA8 RID: 3496
		public const int HLINK_PLACE = 8;

		// Token: 0x04000DA9 RID: 3497
		private const int HLINK_TARGET_FRAME = 128;

		// Token: 0x04000DAA RID: 3498
		private const int HLINK_UNC_PATH = 256;

		// Token: 0x04000DAB RID: 3499
		public const short sid = 440;

		// Token: 0x04000DAC RID: 3500
		private static POILogger logger = POILogFactory.GetLogger(typeof(HyperlinkRecord));

		// Token: 0x04000DAD RID: 3501
		public static readonly GUID STD_MONIKER = GUID.Parse("79EAC9D0-BAF9-11CE-8C82-00AA004BA90B");

		// Token: 0x04000DAE RID: 3502
		public static readonly GUID URL_MONIKER = GUID.Parse("79EAC9E0-BAF9-11CE-8C82-00AA004BA90B");

		// Token: 0x04000DAF RID: 3503
		public static readonly GUID FILE_MONIKER = GUID.Parse("00000303-0000-0000-C000-000000000046");

		// Token: 0x04000DB0 RID: 3504
		public static readonly byte[] URL_uninterpretedTail = HexRead.ReadFromString("79 58 81 F4  3B 1D 7F 48   AF 2C 82 5D  C4 85 27 63   00 00 00 00  A5 AB 00 00");

		// Token: 0x04000DB1 RID: 3505
		public static readonly byte[] FILE_uninterpretedTail = HexRead.ReadFromString("FF FF AD DE  00 00 00 00   00 00 00 00  00 00 00 00   00 00 00 00  00 00 00 00");

		// Token: 0x04000DB2 RID: 3506
		private static readonly int TAIL_SIZE = HyperlinkRecord.FILE_uninterpretedTail.Length;

		// Token: 0x04000DB3 RID: 3507
		private CellRangeAddress _range;

		// Token: 0x04000DB4 RID: 3508
		private GUID _guid;

		// Token: 0x04000DB5 RID: 3509
		private short _fileOpts;

		// Token: 0x04000DB6 RID: 3510
		private int _linkOpts;

		// Token: 0x04000DB7 RID: 3511
		private string _label = string.Empty;

		// Token: 0x04000DB8 RID: 3512
		private string _targetFrame = string.Empty;

		// Token: 0x04000DB9 RID: 3513
		private GUID _moniker;

		// Token: 0x04000DBA RID: 3514
		private string _shortFilename = string.Empty;

		// Token: 0x04000DBB RID: 3515
		private string _address = string.Empty;

		// Token: 0x04000DBC RID: 3516
		private string _textMark = string.Empty;

		// Token: 0x04000DBD RID: 3517
		private byte[] _uninterpretedTail;
	}
}

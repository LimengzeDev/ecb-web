using System;
using System.Text;
using NPOI.HSSF.Record.Formula;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001A3 RID: 419
	public class LbsDataSubRecord : SubRecord
	{
		// Token: 0x06001036 RID: 4150 RVA: 0x0002AC78 File Offset: 0x00028E78
		public LbsDataSubRecord(LittleEndianInput in1, int cbFContinued, int cmoOt)
		{
			this._cbFContinued = cbFContinued;
			int num = in1.ReadUShort();
			if (num > 0)
			{
				int num2 = in1.ReadUShort();
				this._unknownPreFormulaInt = in1.ReadInt();
				Ptg[] array = Ptg.ReadTokens(num2, in1);
				if (array.Length != 1)
				{
					throw new RecordFormatException("Read " + array.Length + " tokens but expected exactly 1");
				}
				this._linkPtg = array[0];
				switch (num - num2)
				{
				case 6:
					this._unknownPostFormulaByte = null;
					break;
				case 7:
					this._unknownPostFormulaByte = new byte?((byte)in1.ReadByte());
					break;
				default:
					throw new RecordFormatException("Unexpected leftover bytes");
				}
			}
			this._cLines = in1.ReadUShort();
			this._iSel = in1.ReadUShort();
			this._flags = in1.ReadUShort();
			this._idEdit = in1.ReadUShort();
			if (cmoOt == 20)
			{
				this._dropData = new LbsDropData(in1);
			}
			if ((this._flags & 2) != 0)
			{
				this._rgLines = new string[this._cLines];
				for (int i = 0; i < this._cLines; i++)
				{
					this._rgLines[i] = StringUtil.ReadUnicodeString(in1);
				}
			}
			if ((this._flags >> 4 & 2) != 0)
			{
				this._bsels = new bool[this._cLines];
				for (int j = 0; j < this._cLines; j++)
				{
					this._bsels[j] = (in1.ReadByte() == 1);
				}
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x0002ADEB File Offset: 0x00028FEB
		public override bool IsTerminating
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x0002ADEE File Offset: 0x00028FEE
		public Ptg Formula
		{
			get
			{
				return this._linkPtg;
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06001039 RID: 4153 RVA: 0x0002ADF6 File Offset: 0x00028FF6
		public int NumberOfItems
		{
			get
			{
				return this._cLines;
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x0600103A RID: 4154 RVA: 0x0002ADFE File Offset: 0x00028FFE
		public override short Sid
		{
			get
			{
				return 19;
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x0600103B RID: 4155 RVA: 0x0002AE04 File Offset: 0x00029004
		public override int DataSize
		{
			get
			{
				int num = 2;
				if (this._linkPtg != null)
				{
					num += 2;
					num += 4;
					num += this._linkPtg.Size;
					byte? unknownPostFormulaByte = this._unknownPostFormulaByte;
					int? num2 = (unknownPostFormulaByte != null) ? new int?((int)unknownPostFormulaByte.GetValueOrDefault()) : null;
					if (num2 != null)
					{
						num++;
					}
				}
				num += 8;
				if (this._dropData != null)
				{
					num += this._dropData.DataSize;
				}
				if (this._rgLines != null)
				{
					foreach (string value in this._rgLines)
					{
						num += StringUtil.GetEncodedSize(value);
					}
				}
				if (this._bsels != null)
				{
					num += this._bsels.Length;
				}
				return num;
			}
		}

		// Token: 0x0600103C RID: 4156 RVA: 0x0002AEC8 File Offset: 0x000290C8
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(19);
			out1.WriteShort(this._cbFContinued);
			if (this._linkPtg == null)
			{
				out1.WriteShort(0);
			}
			else
			{
				int size = this._linkPtg.Size;
				int num = size + 6;
				byte? unknownPostFormulaByte = this._unknownPostFormulaByte;
				int? num2 = (unknownPostFormulaByte != null) ? new int?((int)unknownPostFormulaByte.GetValueOrDefault()) : null;
				if (num2 != null)
				{
					num++;
				}
				out1.WriteShort(num);
				out1.WriteShort(size);
				out1.WriteInt(this._unknownPreFormulaInt);
				this._linkPtg.Write(out1);
				byte? unknownPostFormulaByte2 = this._unknownPostFormulaByte;
				int? num3 = (unknownPostFormulaByte2 != null) ? new int?((int)unknownPostFormulaByte2.GetValueOrDefault()) : null;
				if (num3 != null)
				{
					out1.WriteByte((int)Convert.ToByte(this._unknownPostFormulaByte));
				}
			}
			out1.WriteShort(this._cLines);
			out1.WriteShort(this._iSel);
			out1.WriteShort(this._flags);
			out1.WriteShort(this._idEdit);
			if (this._dropData != null)
			{
				this._dropData.Serialize(out1);
			}
			if (this._rgLines != null)
			{
				foreach (string value in this._rgLines)
				{
					StringUtil.WriteUnicodeString(out1, value);
				}
			}
			if (this._bsels != null)
			{
				bool[] bsels = this._bsels;
				for (int j = 0; j < bsels.Length; j++)
				{
					out1.WriteByte(bsels[j] ? 1 : 0);
				}
			}
		}

		// Token: 0x0600103D RID: 4157 RVA: 0x0002B060 File Offset: 0x00029260
		private static Ptg ReadRefPtg(byte[] formulaRawBytes)
		{
			LittleEndianInput littleEndianInput = new LittleEndianByteArrayInputStream(formulaRawBytes);
			byte b = (byte)littleEndianInput.ReadByte();
			byte b2 = b;
			switch (b2)
			{
			case 36:
				return new RefPtg(littleEndianInput);
			case 37:
				return new AreaPtg(littleEndianInput);
			default:
				switch (b2)
				{
				case 58:
					return new Ref3DPtg(littleEndianInput);
				case 59:
					return new Area3DPtg(littleEndianInput);
				default:
					return null;
				}
				break;
			}
		}

		// Token: 0x0600103E RID: 4158 RVA: 0x0002B0BF File Offset: 0x000292BF
		public override object Clone()
		{
			return this;
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x0002B0C4 File Offset: 0x000292C4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			stringBuilder.Append("[ftLbsData]\n");
			stringBuilder.Append("    .unknownshort1 =").Append(HexDump.ShortToHex(this._cbFContinued)).Append("\n");
			stringBuilder.Append("    .formula        = ").Append('\n');
			stringBuilder.Append(this._linkPtg.ToString()).Append(this._linkPtg.RVAType).Append('\n');
			stringBuilder.Append("    .nEntryCount   =").Append(HexDump.ShortToHex(this._cLines)).Append("\n");
			stringBuilder.Append("    .selEntryIx    =").Append(HexDump.ShortToHex(this._iSel)).Append("\n");
			stringBuilder.Append("    .style         =").Append(HexDump.ShortToHex(this._flags)).Append("\n");
			stringBuilder.Append("    .unknownshort10=").Append(HexDump.ShortToHex(this._idEdit)).Append("\n");
			if (this._dropData != null)
			{
				stringBuilder.Append('\n').Append(this._dropData.ToString());
			}
			stringBuilder.Append("[/ftLbsData]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04000704 RID: 1796
		public const int sid = 19;

		// Token: 0x04000705 RID: 1797
		private int _cbFContinued;

		// Token: 0x04000706 RID: 1798
		private int _unknownPreFormulaInt;

		// Token: 0x04000707 RID: 1799
		private Ptg _linkPtg;

		// Token: 0x04000708 RID: 1800
		private byte? _unknownPostFormulaByte;

		// Token: 0x04000709 RID: 1801
		private int _cLines;

		// Token: 0x0400070A RID: 1802
		private int _iSel;

		// Token: 0x0400070B RID: 1803
		private int _flags;

		// Token: 0x0400070C RID: 1804
		private int _idEdit;

		// Token: 0x0400070D RID: 1805
		private LbsDropData _dropData;

		// Token: 0x0400070E RID: 1806
		private string[] _rgLines;

		// Token: 0x0400070F RID: 1807
		private bool[] _bsels;
	}
}

using System;
using System.Globalization;
using System.Text;
using NPOI.SS.Formula.PTG;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002BA RID: 698
	public class LbsDataSubRecord : SubRecord
	{
		// Token: 0x06001A71 RID: 6769 RVA: 0x0005D11B File Offset: 0x0005B31B
		private LbsDataSubRecord()
		{
		}

		// Token: 0x06001A72 RID: 6770 RVA: 0x0005D124 File Offset: 0x0005B324
		public LbsDataSubRecord(ILittleEndianInput in1, int cbFContinued, int cmoOt)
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

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06001A73 RID: 6771 RVA: 0x0005D297 File Offset: 0x0005B497
		public override bool IsTerminating
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06001A74 RID: 6772 RVA: 0x0005D29A File Offset: 0x0005B49A
		public Ptg Formula
		{
			get
			{
				return this._linkPtg;
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06001A75 RID: 6773 RVA: 0x0005D2A2 File Offset: 0x0005B4A2
		public int NumberOfItems
		{
			get
			{
				return this._cLines;
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06001A76 RID: 6774 RVA: 0x0005D2AA File Offset: 0x0005B4AA
		public override short Sid
		{
			get
			{
				return 19;
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06001A77 RID: 6775 RVA: 0x0005D2B0 File Offset: 0x0005B4B0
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

		// Token: 0x06001A78 RID: 6776 RVA: 0x0005D374 File Offset: 0x0005B574
		public override void Serialize(ILittleEndianOutput out1)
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
					out1.WriteByte((int)Convert.ToByte(this._unknownPostFormulaByte, CultureInfo.InvariantCulture));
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

		// Token: 0x06001A79 RID: 6777 RVA: 0x0005D510 File Offset: 0x0005B710
		private static Ptg ReadRefPtg(byte[] formulaRawBytes)
		{
			ILittleEndianInput littleEndianInput = new LittleEndianByteArrayInputStream(formulaRawBytes);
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

		// Token: 0x06001A7A RID: 6778 RVA: 0x0005D56F File Offset: 0x0005B76F
		public override object Clone()
		{
			return this;
		}

		// Token: 0x06001A7B RID: 6779 RVA: 0x0005D574 File Offset: 0x0005B774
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

		// Token: 0x06001A7C RID: 6780 RVA: 0x0005D6C8 File Offset: 0x0005B8C8
		public static LbsDataSubRecord CreateAutoFilterInstance()
		{
			return new LbsDataSubRecord
			{
				_cbFContinued = 8174,
				_iSel = 0,
				_flags = 769,
				_dropData = new LbsDropData(),
				_dropData = 
				{
					_wStyle = 2,
					_cLine = 8
				}
			};
		}

		// Token: 0x04000F54 RID: 3924
		public const int sid = 19;

		// Token: 0x04000F55 RID: 3925
		private int _cbFContinued;

		// Token: 0x04000F56 RID: 3926
		private int _unknownPreFormulaInt;

		// Token: 0x04000F57 RID: 3927
		private Ptg _linkPtg;

		// Token: 0x04000F58 RID: 3928
		private byte? _unknownPostFormulaByte;

		// Token: 0x04000F59 RID: 3929
		private int _cLines;

		// Token: 0x04000F5A RID: 3930
		private int _iSel;

		// Token: 0x04000F5B RID: 3931
		private int _flags;

		// Token: 0x04000F5C RID: 3932
		private int _idEdit;

		// Token: 0x04000F5D RID: 3933
		private LbsDropData _dropData;

		// Token: 0x04000F5E RID: 3934
		private string[] _rgLines;

		// Token: 0x04000F5F RID: 3935
		private bool[] _bsels;
	}
}

using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002BB RID: 699
	public class LbsDropData
	{
		// Token: 0x06001A7D RID: 6781 RVA: 0x0005D71C File Offset: 0x0005B91C
		public LbsDropData()
		{
			this._str = "";
			this._unused = 0;
		}

		// Token: 0x06001A7E RID: 6782 RVA: 0x0005D738 File Offset: 0x0005B938
		public LbsDropData(ILittleEndianInput in1)
		{
			this._wStyle = in1.ReadUShort();
			this._cLine = in1.ReadUShort();
			this._dxMin = in1.ReadUShort();
			this._str = StringUtil.ReadUnicodeString(in1);
			if (StringUtil.GetEncodedSize(this._str) % 2 != 0)
			{
				this._unused = (byte)in1.ReadByte();
			}
		}

		// Token: 0x06001A7F RID: 6783 RVA: 0x0005D797 File Offset: 0x0005B997
		public void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this._wStyle);
			out1.WriteShort(this._cLine);
			out1.WriteShort(this._dxMin);
			StringUtil.WriteUnicodeString(out1, this._str);
			out1.WriteByte((int)this._unused);
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06001A80 RID: 6784 RVA: 0x0005D7D8 File Offset: 0x0005B9D8
		public int DataSize
		{
			get
			{
				int num = 6;
				num += StringUtil.GetEncodedSize(this._str);
				return num + (int)this._unused;
			}
		}

		// Token: 0x06001A81 RID: 6785 RVA: 0x0005D800 File Offset: 0x0005BA00
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[LbsDropData]\n");
			stringBuilder.Append("  ._wStyle:  ").Append(this._wStyle).Append('\n');
			stringBuilder.Append("  ._cLine:  ").Append(this._cLine).Append('\n');
			stringBuilder.Append("  ._dxMin:  ").Append(this._dxMin).Append('\n');
			stringBuilder.Append("  ._str:  ").Append(this._str).Append('\n');
			stringBuilder.Append("  ._unused:  ").Append(this._unused).Append('\n');
			stringBuilder.Append("[/LbsDropData]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04000F60 RID: 3936
		public const int STYLE_COMBO_DROPDOWN = 0;

		// Token: 0x04000F61 RID: 3937
		public const int STYLE_COMBO_EDIT_DROPDOWN = 1;

		// Token: 0x04000F62 RID: 3938
		public const int STYLE_COMBO_SIMPLE_DROPDOWN = 2;

		// Token: 0x04000F63 RID: 3939
		internal int _wStyle;

		// Token: 0x04000F64 RID: 3940
		internal int _cLine;

		// Token: 0x04000F65 RID: 3941
		private int _dxMin;

		// Token: 0x04000F66 RID: 3942
		private string _str;

		// Token: 0x04000F67 RID: 3943
		private byte _unused;
	}
}

using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001A4 RID: 420
	public class LbsDropData
	{
		// Token: 0x06001040 RID: 4160 RVA: 0x0002B218 File Offset: 0x00029418
		public LbsDropData(LittleEndianInput in1)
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

		// Token: 0x06001041 RID: 4161 RVA: 0x0002B277 File Offset: 0x00029477
		public void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(this._wStyle);
			out1.WriteShort(this._cLine);
			out1.WriteShort(this._dxMin);
			StringUtil.WriteUnicodeString(out1, this._str);
			out1.WriteByte((int)this._unused);
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06001042 RID: 4162 RVA: 0x0002B2B8 File Offset: 0x000294B8
		public int DataSize
		{
			get
			{
				int num = 6;
				num += StringUtil.GetEncodedSize(this._str);
				return num + (int)this._unused;
			}
		}

		// Token: 0x06001043 RID: 4163 RVA: 0x0002B2E0 File Offset: 0x000294E0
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

		// Token: 0x04000710 RID: 1808
		private int _wStyle;

		// Token: 0x04000711 RID: 1809
		private int _cLine;

		// Token: 0x04000712 RID: 1810
		private int _dxMin;

		// Token: 0x04000713 RID: 1811
		private string _str;

		// Token: 0x04000714 RID: 1812
		private byte _unused;
	}
}

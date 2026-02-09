using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000288 RID: 648
	internal class PColor
	{
		// Token: 0x06001866 RID: 6246 RVA: 0x00056511 File Offset: 0x00054711
		public PColor(int red, int green, int blue)
		{
			this._red = (byte)red;
			this._green = (byte)green;
			this._blue = (byte)blue;
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x00056531 File Offset: 0x00054731
		public PColor(RecordInputStream in1)
		{
			this._red = (byte)in1.ReadByte();
			this._green = (byte)in1.ReadByte();
			this._blue = (byte)in1.ReadByte();
			in1.ReadByte();
		}

		// Token: 0x06001868 RID: 6248 RVA: 0x00056567 File Offset: 0x00054767
		public void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)this._red);
			out1.WriteByte((int)this._green);
			out1.WriteByte((int)this._blue);
			out1.WriteByte(0);
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x00056594 File Offset: 0x00054794
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("  red           = ").Append((int)(this._red & byte.MaxValue)).Append('\n');
			stringBuilder.Append("  green         = ").Append((int)(this._green & byte.MaxValue)).Append('\n');
			stringBuilder.Append("  blue          = ").Append((int)(this._blue & byte.MaxValue)).Append('\n');
			return stringBuilder.ToString();
		}

		// Token: 0x04000E30 RID: 3632
		public const short ENCODED_SIZE = 4;

		// Token: 0x04000E31 RID: 3633
		public byte _red;

		// Token: 0x04000E32 RID: 3634
		public byte _green;

		// Token: 0x04000E33 RID: 3635
		public byte _blue;
	}
}

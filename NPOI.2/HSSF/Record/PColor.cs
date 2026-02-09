using System;
using System.Text;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200020C RID: 524
	internal class PColor
	{
		// Token: 0x060012D3 RID: 4819 RVA: 0x00030FC0 File Offset: 0x0002F1C0
		public PColor(int red, int green, int blue)
		{
			this.red = (byte)red;
			this.green = (byte)green;
			this.blue = (byte)blue;
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x00030FE0 File Offset: 0x0002F1E0
		public PColor(RecordInputStream in1)
		{
			this.red = (byte)in1.ReadByte();
			this.green = (byte)in1.ReadByte();
			this.blue = (byte)in1.ReadByte();
			in1.ReadByte();
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x00031016 File Offset: 0x0002F216
		public void Serialize(byte[] data, int offset)
		{
			data[offset] = this.red;
			data[offset + 1] = this.green;
			data[offset + 2] = this.blue;
			data[offset + 3] = 0;
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x00031040 File Offset: 0x0002F240
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("  red           = ").Append((int)(this.red & byte.MaxValue)).Append('\n');
			stringBuilder.Append("  green         = ").Append((int)(this.green & byte.MaxValue)).Append('\n');
			stringBuilder.Append("  blue          = ").Append((int)(this.blue & byte.MaxValue)).Append('\n');
			return stringBuilder.ToString();
		}

		// Token: 0x0400085F RID: 2143
		public byte red;

		// Token: 0x04000860 RID: 2144
		public byte green;

		// Token: 0x04000861 RID: 2145
		public byte blue;
	}
}

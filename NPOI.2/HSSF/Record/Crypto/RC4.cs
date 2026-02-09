using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Crypto
{
	// Token: 0x02000222 RID: 546
	internal class RC4
	{
		// Token: 0x060013AE RID: 5038 RVA: 0x00033A3C File Offset: 0x00031C3C
		public RC4(byte[] key)
		{
			int num = key.Length;
			for (int i = 0; i < 256; i++)
			{
				this._s[i] = (byte)i;
			}
			int j = 0;
			int num2 = 0;
			while (j < 256)
			{
				num2 = (num2 + (int)key[j % num] + (int)this._s[j] & 255);
				byte b = this._s[j];
				this._s[j] = this._s[num2];
				this._s[num2] = b;
				j++;
			}
			this._i = 0;
			this._j = 0;
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x00033AD8 File Offset: 0x00031CD8
		public byte Output()
		{
			this._i = (this._i + 1 & 255);
			this._j = (this._j + (int)this._s[this._i] & 255);
			byte b = this._s[this._i];
			this._s[this._i] = this._s[this._j];
			this._s[this._j] = b;
			return this._s[(int)(this._s[this._i] + this._s[this._j] & byte.MaxValue)];
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x00033B78 File Offset: 0x00031D78
		public void Encrypt(byte[] in1)
		{
			for (int i = 0; i < in1.Length; i++)
			{
				in1[i] ^= this.Output();
			}
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x00033BA4 File Offset: 0x00031DA4
		public void Encrypt(byte[] in1, int OffSet, int len)
		{
			int num = OffSet + len;
			for (int i = OffSet; i < num; i++)
			{
				in1[i] ^= this.Output();
			}
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x00033BD0 File Offset: 0x00031DD0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append("i=").Append(this._i);
			stringBuilder.Append(" j=").Append(this._j);
			stringBuilder.Append("]");
			stringBuilder.Append("\n");
			stringBuilder.Append(HexDump.Dump(this._s, 0L, 0));
			return stringBuilder.ToString();
		}

		// Token: 0x040008E8 RID: 2280
		private int _i;

		// Token: 0x040008E9 RID: 2281
		private int _j;

		// Token: 0x040008EA RID: 2282
		private byte[] _s = new byte[256];
	}
}

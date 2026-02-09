using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Crypto
{
	// Token: 0x02000244 RID: 580
	internal class RC4
	{
		// Token: 0x060014DD RID: 5341 RVA: 0x0004C6B8 File Offset: 0x0004A8B8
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

		// Token: 0x060014DE RID: 5342 RVA: 0x0004C754 File Offset: 0x0004A954
		public byte Output()
		{
			this._i = (this._i + 1 & 255);
			this._j = (this._j + (int)this._s[this._i] & 255);
			byte b = this._s[this._i];
			this._s[this._i] = this._s[this._j];
			this._s[this._j] = b;
			return this._s[(int)(this._s[this._i] + this._s[this._j] & byte.MaxValue)];
		}

		// Token: 0x060014DF RID: 5343 RVA: 0x0004C7F4 File Offset: 0x0004A9F4
		public void Encrypt(byte[] in1)
		{
			for (int i = 0; i < in1.Length; i++)
			{
				in1[i] ^= this.Output();
			}
		}

		// Token: 0x060014E0 RID: 5344 RVA: 0x0004C820 File Offset: 0x0004AA20
		public void Encrypt(byte[] in1, int OffSet, int len)
		{
			int num = OffSet + len;
			for (int i = OffSet; i < num; i++)
			{
				in1[i] ^= this.Output();
			}
		}

		// Token: 0x060014E1 RID: 5345 RVA: 0x0004C84C File Offset: 0x0004AA4C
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

		// Token: 0x04000BB0 RID: 2992
		private int _i;

		// Token: 0x04000BB1 RID: 2993
		private int _j;

		// Token: 0x04000BB2 RID: 2994
		private byte[] _s = new byte[256];
	}
}

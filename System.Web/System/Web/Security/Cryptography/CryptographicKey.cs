using System;

namespace System.Web.Security.Cryptography
{
	// Token: 0x02000609 RID: 1545
	internal sealed class CryptographicKey
	{
		// Token: 0x06004DB4 RID: 19892 RVA: 0x0010DAA8 File Offset: 0x0010BCA8
		public CryptographicKey(byte[] keyMaterial)
		{
			this._keyMaterial = keyMaterial;
		}

		// Token: 0x170016C4 RID: 5828
		// (get) Token: 0x06004DB5 RID: 19893 RVA: 0x0010DAB7 File Offset: 0x0010BCB7
		public int KeyLength
		{
			get
			{
				return checked(this._keyMaterial.Length * 8);
			}
		}

		// Token: 0x06004DB6 RID: 19894 RVA: 0x0010DAC4 File Offset: 0x0010BCC4
		public CryptographicKey ExtractBits(int offset, int count)
		{
			int srcOffset = offset / 8;
			int num = count / 8;
			byte[] array = new byte[num];
			Buffer.BlockCopy(this._keyMaterial, srcOffset, array, 0, num);
			return new CryptographicKey(array);
		}

		// Token: 0x06004DB7 RID: 19895 RVA: 0x0010DAF5 File Offset: 0x0010BCF5
		public byte[] GetKeyMaterial()
		{
			return this._keyMaterial;
		}

		// Token: 0x0400296B RID: 10603
		private readonly byte[] _keyMaterial;
	}
}

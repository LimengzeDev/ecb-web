using System;

namespace NPOI.HSSF.Record.Crypto
{
	// Token: 0x02000243 RID: 579
	public class Biff8RC4
	{
		// Token: 0x060014D2 RID: 5330 RVA: 0x0004C37C File Offset: 0x0004A57C
		public Biff8RC4(int InitialOffset, Biff8EncryptionKey key)
		{
			if (InitialOffset >= 1024)
			{
				throw new Exception(string.Concat(new object[]
				{
					"InitialOffset (",
					InitialOffset,
					")>",
					1024,
					" not supported yet"
				}));
			}
			this._key = key;
			this._streamPos = 0;
			this.RekeyForNextBlock();
			this._streamPos = InitialOffset;
			for (int i = InitialOffset; i > 0; i--)
			{
				this._rc4.Output();
			}
			this._shouldSkipEncryptionOnCurrentRecord = false;
		}

		// Token: 0x060014D3 RID: 5331 RVA: 0x0004C412 File Offset: 0x0004A612
		private void RekeyForNextBlock()
		{
			this._currentKeyIndex = this._streamPos / 1024;
			this._rc4 = this._key.CreateRC4(this._currentKeyIndex);
			this._nextRC4BlockStart = (this._currentKeyIndex + 1) * 1024;
		}

		// Token: 0x060014D4 RID: 5332 RVA: 0x0004C454 File Offset: 0x0004A654
		private int GetNextRC4Byte()
		{
			if (this._streamPos >= this._nextRC4BlockStart)
			{
				this.RekeyForNextBlock();
			}
			byte b = this._rc4.Output();
			this._streamPos++;
			if (this._shouldSkipEncryptionOnCurrentRecord)
			{
				return 0;
			}
			return (int)(b & byte.MaxValue);
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x0004C4A0 File Offset: 0x0004A6A0
		public void StartRecord(int currentSid)
		{
			this._shouldSkipEncryptionOnCurrentRecord = Biff8RC4.IsNeverEncryptedRecord(currentSid);
		}

		// Token: 0x060014D6 RID: 5334 RVA: 0x0004C4B0 File Offset: 0x0004A6B0
		private static bool IsNeverEncryptedRecord(int sid)
		{
			return sid == 47 || sid == 225 || sid == 2057;
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x0004C4D7 File Offset: 0x0004A6D7
		public void SkipTwoBytes()
		{
			this.GetNextRC4Byte();
			this.GetNextRC4Byte();
		}

		// Token: 0x060014D8 RID: 5336 RVA: 0x0004C4E8 File Offset: 0x0004A6E8
		public void Xor(byte[] buf, int pOffSet, int pLen)
		{
			int num = this._nextRC4BlockStart - this._streamPos;
			if (pLen <= num)
			{
				this._rc4.Encrypt(buf, pOffSet, pLen);
				this._streamPos += pLen;
				return;
			}
			int num2 = pOffSet;
			int i = pLen;
			if (i > num)
			{
				if (num > 0)
				{
					this._rc4.Encrypt(buf, num2, num);
					this._streamPos += num;
					num2 += num;
					i -= num;
				}
				this.RekeyForNextBlock();
			}
			while (i > 1024)
			{
				this._rc4.Encrypt(buf, num2, 1024);
				this._streamPos += 1024;
				num2 += 1024;
				i -= 1024;
				this.RekeyForNextBlock();
			}
			this._rc4.Encrypt(buf, num2, i);
			this._streamPos += i;
		}

		// Token: 0x060014D9 RID: 5337 RVA: 0x0004C5BC File Offset: 0x0004A7BC
		public int XorByte(int rawVal)
		{
			int nextRC4Byte = this.GetNextRC4Byte();
			return (int)((byte)(rawVal ^ nextRC4Byte));
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x0004C5D4 File Offset: 0x0004A7D4
		public int Xorshort(int rawVal)
		{
			int nextRC4Byte = this.GetNextRC4Byte();
			int nextRC4Byte2 = this.GetNextRC4Byte();
			int num = (nextRC4Byte2 << 8) + nextRC4Byte;
			return rawVal ^ num;
		}

		// Token: 0x060014DB RID: 5339 RVA: 0x0004C5F8 File Offset: 0x0004A7F8
		public int XorInt(int rawVal)
		{
			int nextRC4Byte = this.GetNextRC4Byte();
			int nextRC4Byte2 = this.GetNextRC4Byte();
			int nextRC4Byte3 = this.GetNextRC4Byte();
			int nextRC4Byte4 = this.GetNextRC4Byte();
			int num = (nextRC4Byte4 << 24) + (nextRC4Byte3 << 16) + (nextRC4Byte2 << 8) + nextRC4Byte;
			return rawVal ^ num;
		}

		// Token: 0x060014DC RID: 5340 RVA: 0x0004C638 File Offset: 0x0004A838
		public long XorLong(long rawVal)
		{
			int nextRC4Byte = this.GetNextRC4Byte();
			int nextRC4Byte2 = this.GetNextRC4Byte();
			int nextRC4Byte3 = this.GetNextRC4Byte();
			int nextRC4Byte4 = this.GetNextRC4Byte();
			int nextRC4Byte5 = this.GetNextRC4Byte();
			int nextRC4Byte6 = this.GetNextRC4Byte();
			int nextRC4Byte7 = this.GetNextRC4Byte();
			int nextRC4Byte8 = this.GetNextRC4Byte();
			long num = ((long)nextRC4Byte8 << 56) + ((long)nextRC4Byte7 << 48) + ((long)nextRC4Byte6 << 40) + ((long)nextRC4Byte5 << 32) + ((long)nextRC4Byte4 << 24) + (long)((long)nextRC4Byte3 << 16) + (long)((long)nextRC4Byte2 << 8) + (long)nextRC4Byte;
			return rawVal ^ num;
		}

		// Token: 0x04000BA9 RID: 2985
		private const int RC4_REKEYING_INTERVAL = 1024;

		// Token: 0x04000BAA RID: 2986
		private RC4 _rc4;

		// Token: 0x04000BAB RID: 2987
		private int _streamPos;

		// Token: 0x04000BAC RID: 2988
		private int _nextRC4BlockStart;

		// Token: 0x04000BAD RID: 2989
		private int _currentKeyIndex;

		// Token: 0x04000BAE RID: 2990
		private bool _shouldSkipEncryptionOnCurrentRecord;

		// Token: 0x04000BAF RID: 2991
		private Biff8EncryptionKey _key;
	}
}

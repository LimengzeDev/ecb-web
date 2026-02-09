using System;

namespace NPOI.HSSF.Record.Crypto
{
	// Token: 0x020000D2 RID: 210
	public class Biff8RC4
	{
		// Token: 0x060006D5 RID: 1749 RVA: 0x0000FC44 File Offset: 0x0000DE44
		public Biff8RC4(int InitialOffset, Biff8EncryptionKey key)
		{
			if (InitialOffset >= Biff8RC4.RC4_REKEYING_INTERVAL)
			{
				throw new Exception(string.Concat(new object[]
				{
					"InitialOffset (",
					InitialOffset,
					")>",
					Biff8RC4.RC4_REKEYING_INTERVAL,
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

		// Token: 0x060006D6 RID: 1750 RVA: 0x0000FCDA File Offset: 0x0000DEDA
		private void RekeyForNextBlock()
		{
			this._currentKeyIndex = this._streamPos / Biff8RC4.RC4_REKEYING_INTERVAL;
			this._rc4 = this._key.CreateRC4(this._currentKeyIndex);
			this._nextRC4BlockStart = (this._currentKeyIndex + 1) * Biff8RC4.RC4_REKEYING_INTERVAL;
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x0000FD1C File Offset: 0x0000DF1C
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

		// Token: 0x060006D8 RID: 1752 RVA: 0x0000FD68 File Offset: 0x0000DF68
		public void StartRecord(int currentSid)
		{
			this._shouldSkipEncryptionOnCurrentRecord = Biff8RC4.IsNeverEncryptedRecord(currentSid);
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x0000FD78 File Offset: 0x0000DF78
		private static bool IsNeverEncryptedRecord(int sid)
		{
			return sid == 47 || sid == 225 || sid == 2057;
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0000FD9F File Offset: 0x0000DF9F
		public void SkipTwoBytes()
		{
			this.GetNextRC4Byte();
			this.GetNextRC4Byte();
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0000FDB0 File Offset: 0x0000DFB0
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
			while (i > Biff8RC4.RC4_REKEYING_INTERVAL)
			{
				this._rc4.Encrypt(buf, num2, Biff8RC4.RC4_REKEYING_INTERVAL);
				this._streamPos += Biff8RC4.RC4_REKEYING_INTERVAL;
				num2 += Biff8RC4.RC4_REKEYING_INTERVAL;
				i -= Biff8RC4.RC4_REKEYING_INTERVAL;
				this.RekeyForNextBlock();
			}
			this._rc4.Encrypt(buf, num2, i);
			this._streamPos += i;
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0000FE84 File Offset: 0x0000E084
		public int XorByte(int rawVal)
		{
			int nextRC4Byte = this.GetNextRC4Byte();
			return (int)((byte)(rawVal ^ nextRC4Byte));
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x0000FE9C File Offset: 0x0000E09C
		public int Xorshort(int rawVal)
		{
			int nextRC4Byte = this.GetNextRC4Byte();
			int nextRC4Byte2 = this.GetNextRC4Byte();
			int num = (nextRC4Byte2 << 8) + nextRC4Byte;
			return rawVal ^ num;
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x0000FEC0 File Offset: 0x0000E0C0
		public int XorInt(int rawVal)
		{
			int nextRC4Byte = this.GetNextRC4Byte();
			int nextRC4Byte2 = this.GetNextRC4Byte();
			int nextRC4Byte3 = this.GetNextRC4Byte();
			int nextRC4Byte4 = this.GetNextRC4Byte();
			int num = (nextRC4Byte4 << 24) + (nextRC4Byte3 << 16) + (nextRC4Byte2 << 8) + nextRC4Byte;
			return rawVal ^ num;
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0000FF00 File Offset: 0x0000E100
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

		// Token: 0x04000309 RID: 777
		private static int RC4_REKEYING_INTERVAL = 1024;

		// Token: 0x0400030A RID: 778
		private RC4 _rc4;

		// Token: 0x0400030B RID: 779
		private int _streamPos;

		// Token: 0x0400030C RID: 780
		private int _nextRC4BlockStart;

		// Token: 0x0400030D RID: 781
		private int _currentKeyIndex;

		// Token: 0x0400030E RID: 782
		private bool _shouldSkipEncryptionOnCurrentRecord;

		// Token: 0x0400030F RID: 783
		private Biff8EncryptionKey _key;
	}
}

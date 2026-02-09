using System;

namespace MySql.Data.Common
{
	// Token: 0x02000037 RID: 55
	internal class SHA1Hash
	{
		// Token: 0x060002E3 RID: 739 RVA: 0x000116B2 File Offset: 0x000106B2
		public SHA1Hash()
		{
			this.intermediateHash = new uint[5];
			this.messageBlock = new byte[64];
			this.Reset();
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000116DC File Offset: 0x000106DC
		public void Reset()
		{
			this.length = 0UL;
			this.messageBlockIndex = 0;
			this.intermediateHash[0] = SHA1Hash.sha_const_key[0];
			this.intermediateHash[1] = SHA1Hash.sha_const_key[1];
			this.intermediateHash[2] = SHA1Hash.sha_const_key[2];
			this.intermediateHash[3] = SHA1Hash.sha_const_key[3];
			this.intermediateHash[4] = SHA1Hash.sha_const_key[4];
			this.computed = false;
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0001174A File Offset: 0x0001074A
		public byte[] ComputeHash(byte[] buffer)
		{
			this.Reset();
			this.Input(buffer, 0, buffer.Length);
			return this.Result();
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00011764 File Offset: 0x00010764
		public void Input(byte[] buffer, int index, int bufLen)
		{
			if (buffer == null || bufLen == 0)
			{
				return;
			}
			if (index < 0 || index > buffer.Length - 1)
			{
				throw new ArgumentException("Index must be a value between 0 and buffer.Length-1", "index");
			}
			if (bufLen < 0)
			{
				throw new ArgumentException("Length must be a value > 0", "length");
			}
			if (bufLen + index > buffer.Length)
			{
				throw new ArgumentException("Length + index would extend past the end of buffer", "length");
			}
			while (bufLen-- > 0)
			{
				byte[] array = this.messageBlock;
				short num;
				this.messageBlockIndex = (num = this.messageBlockIndex) + 1;
				array[(int)num] = (buffer[index++] & byte.MaxValue);
				this.length += 8UL;
				if (this.messageBlockIndex == 64)
				{
					this.ProcessMessageBlock();
				}
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00011810 File Offset: 0x00010810
		private void ProcessMessageBlock()
		{
			uint[] array = new uint[80];
			for (int i = 0; i < 16; i++)
			{
				int num = i * 4;
				array[i] = (uint)((uint)this.messageBlock[num] << 24);
				array[i] |= (uint)((uint)this.messageBlock[num + 1] << 16);
				array[i] |= (uint)((uint)this.messageBlock[num + 2] << 8);
				array[i] |= (uint)this.messageBlock[num + 3];
			}
			for (int j = 16; j < 80; j++)
			{
				array[j] = SHA1Hash.CircularShift(1, array[j - 3] ^ array[j - 8] ^ array[j - 14] ^ array[j - 16]);
			}
			uint num2 = this.intermediateHash[0];
			uint num3 = this.intermediateHash[1];
			uint num4 = this.intermediateHash[2];
			uint num5 = this.intermediateHash[3];
			uint num6 = this.intermediateHash[4];
			for (int k = 0; k < 20; k++)
			{
				uint num7 = SHA1Hash.CircularShift(5, num2) + ((num3 & num4) | (~num3 & num5)) + num6 + array[k] + SHA1Hash.K[0];
				num6 = num5;
				num5 = num4;
				num4 = SHA1Hash.CircularShift(30, num3);
				num3 = num2;
				num2 = num7;
			}
			for (int l = 20; l < 40; l++)
			{
				uint num7 = SHA1Hash.CircularShift(5, num2) + (num3 ^ num4 ^ num5) + num6 + array[l] + SHA1Hash.K[1];
				num6 = num5;
				num5 = num4;
				num4 = SHA1Hash.CircularShift(30, num3);
				num3 = num2;
				num2 = num7;
			}
			for (int m = 40; m < 60; m++)
			{
				uint num7 = SHA1Hash.CircularShift(5, num2) + ((num3 & num4) | (num3 & num5) | (num4 & num5)) + num6 + array[m] + SHA1Hash.K[2];
				num6 = num5;
				num5 = num4;
				num4 = SHA1Hash.CircularShift(30, num3);
				num3 = num2;
				num2 = num7;
			}
			for (int n = 60; n < 80; n++)
			{
				uint num7 = SHA1Hash.CircularShift(5, num2) + (num3 ^ num4 ^ num5) + num6 + array[n] + SHA1Hash.K[3];
				num6 = num5;
				num5 = num4;
				num4 = SHA1Hash.CircularShift(30, num3);
				num3 = num2;
				num2 = num7;
			}
			this.intermediateHash[0] += num2;
			this.intermediateHash[1] += num3;
			this.intermediateHash[2] += num4;
			this.intermediateHash[3] += num5;
			this.intermediateHash[4] += num6;
			this.messageBlockIndex = 0;
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00011ACB File Offset: 0x00010ACB
		private static uint CircularShift(int bits, uint word)
		{
			return word << bits | word >> 32 - bits;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00011AE0 File Offset: 0x00010AE0
		private void PadMessage()
		{
			int num = (int)this.messageBlockIndex;
			if (num > 55)
			{
				this.messageBlock[num++] = 128;
				Array.Clear(this.messageBlock, num, 64 - num);
				this.messageBlockIndex = 64;
				this.ProcessMessageBlock();
				Array.Clear(this.messageBlock, 0, 56);
				this.messageBlockIndex = 56;
			}
			else
			{
				this.messageBlock[num++] = 128;
				Array.Clear(this.messageBlock, num, 56 - num);
				this.messageBlockIndex = 56;
			}
			this.messageBlock[56] = (byte)(this.length >> 56);
			this.messageBlock[57] = (byte)(this.length >> 48);
			this.messageBlock[58] = (byte)(this.length >> 40);
			this.messageBlock[59] = (byte)(this.length >> 32);
			this.messageBlock[60] = (byte)(this.length >> 24);
			this.messageBlock[61] = (byte)(this.length >> 16);
			this.messageBlock[62] = (byte)(this.length >> 8);
			this.messageBlock[63] = (byte)this.length;
			this.ProcessMessageBlock();
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00011C04 File Offset: 0x00010C04
		public byte[] Result()
		{
			if (!this.computed)
			{
				this.PadMessage();
				Array.Clear(this.messageBlock, 0, 64);
				this.length = 0UL;
				this.computed = true;
			}
			byte[] array = new byte[20];
			for (int i = 0; i < 20; i++)
			{
				array[i] = (byte)(this.intermediateHash[i >> 2] >> 8 * (3 - (i & 3)));
			}
			return array;
		}

		// Token: 0x04000203 RID: 515
		private const int SHA1_HASH_SIZE = 20;

		// Token: 0x04000204 RID: 516
		private static uint[] K = new uint[]
		{
			1518500249U,
			1859775393U,
			2400959708U,
			3395469782U
		};

		// Token: 0x04000205 RID: 517
		private static uint[] sha_const_key = new uint[]
		{
			1732584193U,
			4023233417U,
			2562383102U,
			271733878U,
			3285377520U
		};

		// Token: 0x04000206 RID: 518
		private ulong length;

		// Token: 0x04000207 RID: 519
		private uint[] intermediateHash;

		// Token: 0x04000208 RID: 520
		private bool computed;

		// Token: 0x04000209 RID: 521
		private short messageBlockIndex;

		// Token: 0x0400020A RID: 522
		private byte[] messageBlock;
	}
}

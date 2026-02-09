using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x0200058F RID: 1423
	public abstract class LZWDecompresser
	{
		// Token: 0x06003074 RID: 12404 RVA: 0x0009D810 File Offset: 0x0009BA10
		protected LZWDecompresser(bool maskMeansCompressed, int codeLengthIncrease, bool positionIsBigEndian)
		{
			this.maskMeansCompressed = maskMeansCompressed;
			this.codeLengthIncrease = codeLengthIncrease;
			this.positionIsBigEndian = positionIsBigEndian;
		}

		// Token: 0x06003075 RID: 12405
		protected abstract int populateDictionary(byte[] dict);

		// Token: 0x06003076 RID: 12406
		protected abstract int adjustDictionaryOffset(int offset);

		// Token: 0x06003077 RID: 12407 RVA: 0x0009D830 File Offset: 0x0009BA30
		public byte[] decompress(Stream src)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				this.decompress(src, memoryStream);
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x06003078 RID: 12408 RVA: 0x0009D870 File Offset: 0x0009BA70
		public void decompress(Stream src, Stream res)
		{
			byte[] array = new byte[4096];
			int num = this.populateDictionary(array);
			byte[] array2 = new byte[16 + this.codeLengthIncrease];
			int num2;
			while ((num2 = src.ReadByte()) != -1)
			{
				for (int i = 1; i < 256; i <<= 1)
				{
					bool flag = (num2 & i) > 0;
					if (flag ^ this.maskMeansCompressed)
					{
						int b;
						if ((b = src.ReadByte()) != -1)
						{
							array[num & 4095] = LZWDecompresser.fromInt(b);
							num++;
							res.WriteByte(LZWDecompresser.fromInt(b));
						}
					}
					else
					{
						int num3 = src.ReadByte();
						int num4 = src.ReadByte();
						if (num3 == -1 || num4 == -1)
						{
							break;
						}
						int num5 = (num4 & 15) + this.codeLengthIncrease;
						int num6;
						if (this.positionIsBigEndian)
						{
							num6 = (num3 << 4) + (num4 >> 4);
						}
						else
						{
							num6 = num3 + ((num4 & 240) << 4);
						}
						num6 = this.adjustDictionaryOffset(num6);
						for (int j = 0; j < num5; j++)
						{
							array2[j] = array[num6 + j & 4095];
							array[num + j & 4095] = array2[j];
						}
						res.Write(array2, 0, num5);
						num += num5;
					}
				}
			}
		}

		// Token: 0x06003079 RID: 12409 RVA: 0x0009D9B1 File Offset: 0x0009BBB1
		public static byte fromInt(int b)
		{
			if (b < 128)
			{
				return (byte)b;
			}
			return (byte)(b - 256);
		}

		// Token: 0x0600307A RID: 12410 RVA: 0x0009D9C6 File Offset: 0x0009BBC6
		public static int fromByte(byte b)
		{
			if (b >= 0)
			{
				return (int)b;
			}
			return (int)b + 256;
		}

		// Token: 0x040017F6 RID: 6134
		private bool maskMeansCompressed;

		// Token: 0x040017F7 RID: 6135
		private int codeLengthIncrease;

		// Token: 0x040017F8 RID: 6136
		private bool positionIsBigEndian;
	}
}

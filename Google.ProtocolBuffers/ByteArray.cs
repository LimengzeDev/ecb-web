using System;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000013 RID: 19
	internal static class ByteArray
	{
		// Token: 0x060000E9 RID: 233 RVA: 0x00002E6B File Offset: 0x0000106B
		public static void Copy(byte[] src, int srcOffset, byte[] dst, int dstOffset, int count)
		{
			if (count > 12)
			{
				Buffer.BlockCopy(src, srcOffset, dst, dstOffset, count);
				return;
			}
			ByteArray.ByteCopy(src, srcOffset, dst, dstOffset, count);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00002E8C File Offset: 0x0000108C
		public static void ByteCopy(byte[] src, int srcOffset, byte[] dst, int dstOffset, int count)
		{
			int num = srcOffset + count;
			for (int i = srcOffset; i < num; i++)
			{
				dst[dstOffset++] = src[i];
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00002EB8 File Offset: 0x000010B8
		public static void Reverse(byte[] bytes)
		{
			int i = 0;
			int num = bytes.Length - 1;
			while (i < num)
			{
				byte b = bytes[i];
				bytes[i] = bytes[num];
				bytes[num] = b;
				i++;
				num--;
			}
		}

		// Token: 0x04000009 RID: 9
		private const int CopyThreshold = 12;
	}
}

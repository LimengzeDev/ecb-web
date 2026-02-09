using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x02000585 RID: 1413
	public class IOUtils
	{
		// Token: 0x06002FF9 RID: 12281 RVA: 0x0009C49C File Offset: 0x0009A69C
		public static byte[] ToByteArray(Stream stream)
		{
			byte[] array = new byte[stream.Length];
			stream.Read(array, 0, (int)stream.Length);
			return array;
		}

		// Token: 0x06002FFA RID: 12282 RVA: 0x0009C4C8 File Offset: 0x0009A6C8
		public static byte[] ToByteArray(ByteBuffer buffer, int length)
		{
			if (buffer.HasBuffer && buffer.Offset == 0)
			{
				return buffer.Buffer;
			}
			byte[] array = new byte[length];
			buffer.Read(array);
			return array;
		}

		// Token: 0x06002FFB RID: 12283 RVA: 0x0009C4FC File Offset: 0x0009A6FC
		public static int ReadFully(Stream stream, byte[] b)
		{
			return IOUtils.ReadFully(stream, b, 0, b.Length);
		}

		// Token: 0x06002FFC RID: 12284 RVA: 0x0009C50C File Offset: 0x0009A70C
		public static int ReadFully(Stream stream, byte[] b, int off, int len)
		{
			int num = 0;
			for (;;)
			{
				int num2 = stream.Read(b, off + num, len - num - off);
				num += num2;
				if (stream.Position == stream.Length)
				{
					break;
				}
				if (num == len)
				{
					return num;
				}
			}
			return num;
		}

		// Token: 0x06002FFD RID: 12285 RVA: 0x0009C544 File Offset: 0x0009A744
		public static void Copy(Stream inp, Stream out1)
		{
			byte[] array = new byte[4096];
			inp.Position = 0L;
			int count;
			while ((count = inp.Read(array, 0, array.Length)) > 0)
			{
				out1.Write(array, 0, count);
			}
		}

		// Token: 0x06002FFE RID: 12286 RVA: 0x0009C580 File Offset: 0x0009A780
		public static long CalculateChecksum(byte[] data)
		{
			CRC32 crc = new CRC32();
			return (long)crc.ByteCRC(ref data);
		}
	}
}

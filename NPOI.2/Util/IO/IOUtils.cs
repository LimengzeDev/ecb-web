using System;
using System.IO;

namespace NPOI.Util.IO
{
	// Token: 0x02000232 RID: 562
	public class IOUtils
	{
		// Token: 0x06001496 RID: 5270 RVA: 0x00037834 File Offset: 0x00035A34
		public static byte[] ToByteArray(Stream stream)
		{
			MemoryStream memoryStream = new MemoryStream();
			byte[] array = new byte[4096];
			int num = -2;
			while (num != -1 && num != 0)
			{
				num = stream.Read(array, 0, array.Length);
				if (num > 0)
				{
					memoryStream.Write(array, 0, num);
				}
			}
			return memoryStream.ToArray();
		}

		// Token: 0x06001497 RID: 5271 RVA: 0x0003787D File Offset: 0x00035A7D
		public static int ReadFully(Stream stream, byte[] b)
		{
			return IOUtils.ReadFully(stream, b, 0, b.Length);
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x0003788C File Offset: 0x00035A8C
		public static int ReadFully(Stream stream, byte[] b, int off, int len)
		{
			if (stream.Position == stream.Length)
			{
				return -1;
			}
			int num = 0;
			for (;;)
			{
				int num2 = stream.Read(b, off + num, len - num);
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
	}
}

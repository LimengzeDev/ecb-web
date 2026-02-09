using System;

namespace NPOI.Util
{
	// Token: 0x02000594 RID: 1428
	public class PngUtils
	{
		// Token: 0x060030B5 RID: 12469 RVA: 0x0009E2BB File Offset: 0x0009C4BB
		private PngUtils()
		{
		}

		// Token: 0x060030B6 RID: 12470 RVA: 0x0009E2C4 File Offset: 0x0009C4C4
		public static bool MatchesPngHeader(byte[] data, int offset)
		{
			if (data == null || data.Length - offset < PngUtils.PNG_FILE_HEADER.Length)
			{
				return false;
			}
			for (int i = 0; i < PngUtils.PNG_FILE_HEADER.Length; i++)
			{
				if (PngUtils.PNG_FILE_HEADER[i] != data[i + offset])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04001803 RID: 6147
		private static byte[] PNG_FILE_HEADER = new byte[]
		{
			137,
			80,
			78,
			71,
			13,
			10,
			26,
			10
		};
	}
}

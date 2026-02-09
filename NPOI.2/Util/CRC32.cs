using System;
using System.IO;
using System.Text;

namespace NPOI.Util
{
	// Token: 0x02000344 RID: 836
	public class CRC32
	{
		// Token: 0x06001F83 RID: 8067 RVA: 0x0005B5B8 File Offset: 0x000597B8
		public CRC32()
		{
			this.crc32Table = new ulong[256];
			for (int i = 0; i < 256; i++)
			{
				ulong num = (ulong)((long)i);
				for (int j = 8; j > 0; j--)
				{
					if ((num & 1UL) == 1UL)
					{
						num = (num >> 1 ^ (ulong)-306674912);
					}
					else
					{
						num >>= 1;
					}
				}
				this.crc32Table[i] = num;
			}
		}

		// Token: 0x06001F84 RID: 8068 RVA: 0x0005B61C File Offset: 0x0005981C
		public ulong ByteCRC(ref byte[] buffer)
		{
			ulong num = (ulong)-1;
			ulong num2 = (ulong)((long)buffer.Length);
			for (ulong num3 = 0UL; num3 < num2; num3 += 1UL)
			{
				ulong num4 = num & 255UL;
				num4 ^= (ulong)buffer[(int)(checked((IntPtr)num3))];
				num >>= 8;
				num ^= this.crc32Table[(int)(checked((IntPtr)num4))];
			}
			return num ^ (ulong)-1;
		}

		// Token: 0x06001F85 RID: 8069 RVA: 0x0005B668 File Offset: 0x00059868
		public ulong StringCRC(string sInputString)
		{
			byte[] bytes = Encoding.Default.GetBytes(sInputString);
			return this.ByteCRC(ref bytes);
		}

		// Token: 0x06001F86 RID: 8070 RVA: 0x0005B68C File Offset: 0x0005988C
		public long FileCRC(string sInputFilename)
		{
			FileStream fileStream = new FileStream(sInputFilename, FileMode.Open, FileAccess.Read);
			byte[] array = new byte[fileStream.Length];
			fileStream.Read(array, 0, array.Length);
			fileStream.Close();
			return (long)this.ByteCRC(ref array);
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x0005B6CC File Offset: 0x000598CC
		public long StreamCRC(Stream inFile)
		{
			long result;
			try
			{
				byte[] array = new byte[inFile.Length];
				inFile.Read(array, 0, array.Length);
				inFile.Close();
				result = (long)this.ByteCRC(ref array);
			}
			catch (IOException)
			{
				throw;
			}
			return result;
		}

		// Token: 0x04000F28 RID: 3880
		protected ulong[] crc32Table;
	}
}

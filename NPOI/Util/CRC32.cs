using System;
using System.IO;
using System.Text;

namespace NPOI.Util
{
	// Token: 0x0200057F RID: 1407
	public class CRC32
	{
		// Token: 0x06002FA5 RID: 12197 RVA: 0x0009AFE4 File Offset: 0x000991E4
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

		// Token: 0x06002FA6 RID: 12198 RVA: 0x0009B048 File Offset: 0x00099248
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

		// Token: 0x06002FA7 RID: 12199 RVA: 0x0009B094 File Offset: 0x00099294
		public ulong StringCRC(string sInputString)
		{
			byte[] bytes = Encoding.Default.GetBytes(sInputString);
			return this.ByteCRC(ref bytes);
		}

		// Token: 0x06002FA8 RID: 12200 RVA: 0x0009B0B8 File Offset: 0x000992B8
		public long FileCRC(string sInputFilename)
		{
			long result;
			using (FileStream fileStream = new FileStream(sInputFilename, FileMode.Open, FileAccess.Read))
			{
				byte[] array = new byte[fileStream.Length];
				fileStream.Read(array, 0, array.Length);
				result = (long)this.ByteCRC(ref array);
			}
			return result;
		}

		// Token: 0x06002FA9 RID: 12201 RVA: 0x0009B110 File Offset: 0x00099310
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

		// Token: 0x040017D8 RID: 6104
		protected ulong[] crc32Table;
	}
}

using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Ionic.Zlib
{
	// Token: 0x0200003B RID: 59
	[ComVisible(true)]
	[Guid("ebc25cf6-9120-4283-b972-0e5520d0000C")]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	public class CRC32
	{
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600030D RID: 781 RVA: 0x00012340 File Offset: 0x00010540
		public long TotalBytesRead
		{
			get
			{
				return this._TotalBytesRead;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600030E RID: 782 RVA: 0x00012360 File Offset: 0x00010560
		public int Crc32Result
		{
			get
			{
				return (int)(~(int)this._RunningCrc32Result);
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00012380 File Offset: 0x00010580
		public int GetCrc32(Stream input)
		{
			return this.GetCrc32AndCopy(input, null);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x000123A4 File Offset: 0x000105A4
		public int GetCrc32AndCopy(Stream input, Stream output)
		{
			if (input == null)
			{
				throw new ZlibException("The input stream must not be null.");
			}
			byte[] array = new byte[8192];
			int count = 8192;
			this._TotalBytesRead = 0L;
			int i = input.Read(array, 0, count);
			if (output != null)
			{
				output.Write(array, 0, i);
			}
			this._TotalBytesRead += (long)i;
			while (i > 0)
			{
				this.SlurpBlock(array, 0, i);
				i = input.Read(array, 0, count);
				if (output != null)
				{
					output.Write(array, 0, i);
				}
				this._TotalBytesRead += (long)i;
			}
			return (int)(~(int)this._RunningCrc32Result);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00012470 File Offset: 0x00010670
		public int ComputeCrc32(int W, byte B)
		{
			return this._InternalComputeCrc32((uint)W, B);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00012494 File Offset: 0x00010694
		internal int _InternalComputeCrc32(uint W, byte B)
		{
			return (int)(CRC32.crc32Table[(int)((UIntPtr)((W ^ (uint)B) & 255U))] ^ W >> 8);
		}

		// Token: 0x06000313 RID: 787 RVA: 0x000124C4 File Offset: 0x000106C4
		public void SlurpBlock(byte[] block, int offset, int count)
		{
			if (block == null)
			{
				throw new ZlibException("The data buffer must not be null.");
			}
			for (int i = 0; i < count; i++)
			{
				int num = offset + i;
				this._RunningCrc32Result = (this._RunningCrc32Result >> 8 ^ CRC32.crc32Table[(int)((UIntPtr)((uint)block[num] ^ (this._RunningCrc32Result & 255U)))]);
			}
			this._TotalBytesRead += (long)count;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00012540 File Offset: 0x00010740
		static CRC32()
		{
			uint num = 3988292384U;
			CRC32.crc32Table = new uint[256];
			for (uint num2 = 0U; num2 < 256U; num2 += 1U)
			{
				uint num3 = num2;
				for (uint num4 = 8U; num4 > 0U; num4 -= 1U)
				{
					if ((num3 & 1U) == 1U)
					{
						num3 = (num3 >> 1 ^ num);
					}
					else
					{
						num3 >>= 1;
					}
				}
				CRC32.crc32Table[(int)((UIntPtr)num2)] = num3;
			}
		}

		// Token: 0x06000315 RID: 789 RVA: 0x000125CC File Offset: 0x000107CC
		private uint gf2_matrix_times(uint[] matrix, uint vec)
		{
			uint num = 0U;
			int num2 = 0;
			while (vec != 0U)
			{
				if ((vec & 1U) == 1U)
				{
					num ^= matrix[num2];
				}
				vec >>= 1;
				num2++;
			}
			return num;
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0001261C File Offset: 0x0001081C
		private void gf2_matrix_square(uint[] square, uint[] mat)
		{
			for (int i = 0; i < 32; i++)
			{
				square[i] = this.gf2_matrix_times(mat, mat[i]);
			}
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00012650 File Offset: 0x00010850
		public void Combine(int crc, int length)
		{
			uint[] array = new uint[32];
			uint[] array2 = new uint[32];
			if (length != 0)
			{
				uint num = ~this._RunningCrc32Result;
				array2[0] = 3988292384U;
				uint num2 = 1U;
				for (int i = 1; i < 32; i++)
				{
					array2[i] = num2;
					num2 <<= 1;
				}
				this.gf2_matrix_square(array, array2);
				this.gf2_matrix_square(array2, array);
				uint num3 = (uint)length;
				do
				{
					this.gf2_matrix_square(array, array2);
					if ((num3 & 1U) == 1U)
					{
						num = this.gf2_matrix_times(array, num);
					}
					num3 >>= 1;
					if (num3 == 0U)
					{
						break;
					}
					this.gf2_matrix_square(array2, array);
					if ((num3 & 1U) == 1U)
					{
						num = this.gf2_matrix_times(array2, num);
					}
					num3 >>= 1;
				}
				while (num3 != 0U);
				num ^= (uint)crc;
				this._RunningCrc32Result = ~num;
			}
		}

		// Token: 0x0400017D RID: 381
		private const int BUFFER_SIZE = 8192;

		// Token: 0x0400017E RID: 382
		private long _TotalBytesRead;

		// Token: 0x0400017F RID: 383
		private static readonly uint[] crc32Table;

		// Token: 0x04000180 RID: 384
		private uint _RunningCrc32Result = uint.MaxValue;
	}
}

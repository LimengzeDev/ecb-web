using System;
using System.IO;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000136 RID: 310
	public class DocumentBlock : BigBlock
	{
		// Token: 0x06000B35 RID: 2869 RVA: 0x0001A953 File Offset: 0x00018B53
		public override void Dispose()
		{
			this._data = null;
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x0001A95C File Offset: 0x00018B5C
		public DocumentBlock(RawDataBlock block)
		{
			this._data = block.Data;
			this._bytes_Read = this._data.Length;
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x0001A980 File Offset: 0x00018B80
		public DocumentBlock(Stream stream) : this()
		{
			int num = IOUtils.ReadFully(stream, this._data);
			this._bytes_Read = ((num == -1) ? 0 : num);
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x0001A9AE File Offset: 0x00018BAE
		private DocumentBlock()
		{
			this._data = new byte[512];
			Arrays.Fill(this._data, DocumentBlock._default_value);
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000B39 RID: 2873 RVA: 0x0001A9D6 File Offset: 0x00018BD6
		public int Size
		{
			get
			{
				return this._bytes_Read;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000B3A RID: 2874 RVA: 0x0001A9DE File Offset: 0x00018BDE
		public bool PartiallyRead
		{
			get
			{
				return this._bytes_Read != 512;
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x0001A9F0 File Offset: 0x00018BF0
		public static byte FillByte
		{
			get
			{
				return DocumentBlock._default_value;
			}
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x0001A9F8 File Offset: 0x00018BF8
		public static DocumentBlock[] Convert(byte[] array, int size)
		{
			DocumentBlock[] array2 = new DocumentBlock[(size + 512 - 1) / 512];
			int num = 0;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = new DocumentBlock();
				if (num < array.Length)
				{
					int num2 = Math.Min(512, array.Length - num);
					Array.Copy(array, num, array2[i]._data, 0, num2);
					if (num2 != 512)
					{
						for (int j = (num2 > 0) ? (num2 - 1) : num2; j < 512; j++)
						{
							array2[i]._data[j] = DocumentBlock._default_value;
						}
					}
				}
				else
				{
					for (int k = 0; k < array2[i]._data.Length; k++)
					{
						array2[i]._data[k] = DocumentBlock._default_value;
					}
				}
				num += 512;
			}
			return array2;
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x0001AAC8 File Offset: 0x00018CC8
		public static void Read(DocumentBlock[] blocks, byte[] buffer, int offset)
		{
			int num = offset / 512;
			int num2 = offset % 512;
			int num3 = (offset + buffer.Length - 1) / 512;
			if (num == num3)
			{
				Array.Copy(blocks[num]._data, num2, buffer, 0, buffer.Length);
				return;
			}
			int num4 = 0;
			Array.Copy(blocks[num]._data, num2, buffer, num4, 512 - num2);
			num4 += 512 - num2;
			for (int i = num + 1; i < num3; i++)
			{
				Array.Copy(blocks[i]._data, 0, buffer, num4, 512);
				num4 += 512;
			}
			Array.Copy(blocks[num3]._data, 0, buffer, num4, buffer.Length - num4);
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x0001AB73 File Offset: 0x00018D73
		internal override void WriteData(Stream stream)
		{
			base.WriteData(stream, this._data);
		}

		// Token: 0x04000435 RID: 1077
		private static byte _default_value = byte.MaxValue;

		// Token: 0x04000436 RID: 1078
		private byte[] _data;

		// Token: 0x04000437 RID: 1079
		private int _bytes_Read;
	}
}

using System;
using System.IO;
using NPOI.POIFS.Common;
using NPOI.Util;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000329 RID: 809
	public class DocumentBlock : BigBlock
	{
		// Token: 0x06001EA3 RID: 7843 RVA: 0x0006A521 File Offset: 0x00068721
		public DocumentBlock(RawDataBlock block) : base((block.BigBlockSize == 512) ? POIFSConstants.SMALLER_BIG_BLOCK_SIZE_DETAILS : POIFSConstants.LARGER_BIG_BLOCK_SIZE_DETAILS)
		{
			this._data = block.Data;
			this._bytes_Read = this._data.Length;
		}

		// Token: 0x06001EA4 RID: 7844 RVA: 0x0006A55C File Offset: 0x0006875C
		public DocumentBlock(Stream stream, POIFSBigBlockSize bigBlockSize) : this(bigBlockSize)
		{
			int num = IOUtils.ReadFully(stream, this._data);
			this._bytes_Read = ((num == -1) ? 0 : num);
		}

		// Token: 0x06001EA5 RID: 7845 RVA: 0x0006A58B File Offset: 0x0006878B
		public DocumentBlock(POIFSBigBlockSize bigBlockSize) : base(bigBlockSize)
		{
			this._data = new byte[512];
			Arrays.Fill(this._data, DocumentBlock._default_value);
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06001EA6 RID: 7846 RVA: 0x0006A5B4 File Offset: 0x000687B4
		public int Size
		{
			get
			{
				return this._bytes_Read;
			}
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06001EA7 RID: 7847 RVA: 0x0006A5BC File Offset: 0x000687BC
		public bool PartiallyRead
		{
			get
			{
				return this._bytes_Read != 512;
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06001EA8 RID: 7848 RVA: 0x0006A5CE File Offset: 0x000687CE
		public static byte FillByte
		{
			get
			{
				return DocumentBlock._default_value;
			}
		}

		// Token: 0x06001EA9 RID: 7849 RVA: 0x0006A5D8 File Offset: 0x000687D8
		public static DocumentBlock[] Convert(POIFSBigBlockSize bigBlockSize, byte[] array, int size)
		{
			DocumentBlock[] array2 = new DocumentBlock[(size + 512 - 1) / 512];
			int num = 0;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = new DocumentBlock(bigBlockSize);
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

		// Token: 0x06001EAA RID: 7850 RVA: 0x0006A6AC File Offset: 0x000688AC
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

		// Token: 0x06001EAB RID: 7851 RVA: 0x0006A758 File Offset: 0x00068958
		public static DataInputBlock GetDataInputBlock(DocumentBlock[] blocks, int offset)
		{
			if (blocks == null || blocks.Length == 0)
			{
				return null;
			}
			POIFSBigBlockSize bigBlockSize = blocks[0].bigBlockSize;
			int headerValue = (int)bigBlockSize.GetHeaderValue();
			int bigBlockSize2 = bigBlockSize.GetBigBlockSize();
			int num = bigBlockSize2 - 1;
			int num2 = offset >> headerValue;
			int startOffset = offset & num;
			return new DataInputBlock(blocks[num2]._data, startOffset);
		}

		// Token: 0x06001EAC RID: 7852 RVA: 0x0006A7A7 File Offset: 0x000689A7
		public override void WriteData(Stream stream)
		{
			base.WriteData(stream, this._data);
		}

		// Token: 0x04001116 RID: 4374
		private static byte _default_value = byte.MaxValue;

		// Token: 0x04001117 RID: 4375
		private byte[] _data;

		// Token: 0x04001118 RID: 4376
		private int _bytes_Read;
	}
}

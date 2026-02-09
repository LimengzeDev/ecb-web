using System;
using System.Collections.Generic;
using System.IO;
using NPOI.POIFS.Common;
using NPOI.POIFS.FileSystem;
using NPOI.POIFS.Storage;
using NPOI.Util;

namespace NPOI.POIFS.Properties
{
	// Token: 0x02000210 RID: 528
	public class NPropertyTable : PropertyTableBase
	{
		// Token: 0x06001392 RID: 5010 RVA: 0x0004695E File Offset: 0x00044B5E
		public NPropertyTable(HeaderBlock headerBlock) : base(headerBlock)
		{
			this._bigBigBlockSize = headerBlock.BigBlockSize;
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x00046973 File Offset: 0x00044B73
		public NPropertyTable(HeaderBlock headerBlock, NPOIFSFileSystem fileSystem) : base(headerBlock, NPropertyTable.BuildProperties(new NPOIFSStream(fileSystem, headerBlock.PropertyStart).GetEnumerator(), headerBlock.BigBlockSize))
		{
			this._bigBigBlockSize = headerBlock.BigBlockSize;
		}

		// Token: 0x06001394 RID: 5012 RVA: 0x000469A4 File Offset: 0x00044BA4
		private static List<Property> BuildProperties(IEnumerator<ByteBuffer> dataSource, POIFSBigBlockSize bigBlockSize)
		{
			List<Property> list = new List<Property>();
			while (dataSource.MoveNext())
			{
				ByteBuffer byteBuffer = dataSource.Current;
				byte[] array;
				if (byteBuffer.HasBuffer && byteBuffer.Offset == 0 && byteBuffer.Buffer.Length == bigBlockSize.GetBigBlockSize())
				{
					array = byteBuffer.Buffer;
				}
				else
				{
					array = new byte[bigBlockSize.GetBigBlockSize()];
					int length = array.Length;
					if (byteBuffer.Remaining() < bigBlockSize.GetBigBlockSize())
					{
						length = byteBuffer.Remaining();
					}
					byteBuffer.Read(array, 0, length);
				}
				PropertyFactory.ConvertToProperties(array, list);
			}
			return list;
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06001395 RID: 5013 RVA: 0x00046A28 File Offset: 0x00044C28
		public override int CountBlocks
		{
			get
			{
				int num = this._properties.Count * 128;
				return (int)Math.Ceiling(1.0 * (double)num / (double)this._bigBigBlockSize.GetBigBlockSize());
			}
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x00046A68 File Offset: 0x00044C68
		public void PreWrite()
		{
			List<Property> list = new List<Property>();
			int num = 0;
			foreach (Property property in this._properties)
			{
				if (property != null)
				{
					property.Index = num++;
					list.Add(property);
				}
			}
			foreach (Property property2 in list)
			{
				property2.PreWrite();
			}
		}

		// Token: 0x06001397 RID: 5015 RVA: 0x00046B10 File Offset: 0x00044D10
		public void Write(NPOIFSStream stream)
		{
			Stream outputStream = stream.GetOutputStream();
			try
			{
				new MemoryStream();
				foreach (Property property in this._properties)
				{
					if (property != null)
					{
						property.WriteData(outputStream);
					}
				}
				outputStream.Close();
				if (this.StartBlock != stream.GetStartBlock())
				{
					this.StartBlock = stream.GetStartBlock();
				}
			}
			catch (IOException ex)
			{
				throw ex;
			}
		}

		// Token: 0x04000AEE RID: 2798
		private POIFSBigBlockSize _bigBigBlockSize;
	}
}

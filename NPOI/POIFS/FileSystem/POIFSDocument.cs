using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using NPOI.POIFS.Common;
using NPOI.POIFS.Dev;
using NPOI.POIFS.EventFileSystem;
using NPOI.POIFS.Properties;
using NPOI.POIFS.Storage;
using NPOI.Util;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000209 RID: 521
	public class POIFSDocument : BATManaged, BlockWritable, POIFSViewable
	{
		// Token: 0x06001349 RID: 4937 RVA: 0x000459B0 File Offset: 0x00043BB0
		public POIFSDocument(string name, RawDataBlock[] blocks, int length)
		{
			this._size = length;
			if (blocks.Length == 0)
			{
				this._bigBigBlockSize = POIFSConstants.SMALLER_BIG_BLOCK_SIZE_DETAILS;
			}
			else
			{
				this._bigBigBlockSize = ((blocks[0].BigBlockSize == 512) ? POIFSConstants.SMALLER_BIG_BLOCK_SIZE_DETAILS : POIFSConstants.LARGER_BIG_BLOCK_SIZE_DETAILS);
			}
			this._big_store = new POIFSDocument.BigBlockStore(this._bigBigBlockSize, POIFSDocument.ConvertRawBlocksToBigBlocks(blocks));
			this._property = new DocumentProperty(name, this._size);
			this._small_store = new POIFSDocument.SmallBlockStore(this._bigBigBlockSize, POIFSDocument.EMPTY_SMALL_BLOCK_ARRAY);
			this._property.Document = this;
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x00045A48 File Offset: 0x00043C48
		private static DocumentBlock[] ConvertRawBlocksToBigBlocks(ListManagedBlock[] blocks)
		{
			DocumentBlock[] array = new DocumentBlock[blocks.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new DocumentBlock((RawDataBlock)blocks[i]);
			}
			return array;
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x00045A80 File Offset: 0x00043C80
		private static SmallDocumentBlock[] ConvertRawBlocksToSmallBlocks(ListManagedBlock[] blocks)
		{
			if (blocks is SmallDocumentBlock[])
			{
				return (SmallDocumentBlock[])blocks;
			}
			SmallDocumentBlock[] array = new SmallDocumentBlock[blocks.Length];
			Array.Copy(blocks, 0, array, 0, blocks.Length);
			return array;
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x00045AB4 File Offset: 0x00043CB4
		public POIFSDocument(string name, SmallDocumentBlock[] blocks, int length)
		{
			this._size = length;
			if (blocks.Length == 0)
			{
				this._bigBigBlockSize = POIFSConstants.SMALLER_BIG_BLOCK_SIZE_DETAILS;
			}
			else
			{
				this._bigBigBlockSize = blocks[0].BigBlockSize;
			}
			this._big_store = new POIFSDocument.BigBlockStore(this._bigBigBlockSize, POIFSDocument.EMPTY_BIG_BLOCK_ARRAY);
			this._property = new DocumentProperty(name, this._size);
			this._small_store = new POIFSDocument.SmallBlockStore(this._bigBigBlockSize, blocks);
			this._property.Document = this;
		}

		// Token: 0x0600134D RID: 4941 RVA: 0x00045B34 File Offset: 0x00043D34
		public POIFSDocument(string name, POIFSBigBlockSize bigBlockSize, ListManagedBlock[] blocks, int length)
		{
			this._size = length;
			this._bigBigBlockSize = bigBlockSize;
			this._property = new DocumentProperty(name, this._size);
			this._property.Document = this;
			if (Property.IsSmall(this._size))
			{
				this._big_store = new POIFSDocument.BigBlockStore(bigBlockSize, POIFSDocument.EMPTY_BIG_BLOCK_ARRAY);
				this._small_store = new POIFSDocument.SmallBlockStore(bigBlockSize, POIFSDocument.ConvertRawBlocksToSmallBlocks(blocks));
				return;
			}
			this._big_store = new POIFSDocument.BigBlockStore(bigBlockSize, POIFSDocument.ConvertRawBlocksToBigBlocks(blocks));
			this._small_store = new POIFSDocument.SmallBlockStore(bigBlockSize, POIFSDocument.EMPTY_SMALL_BLOCK_ARRAY);
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x00045BC8 File Offset: 0x00043DC8
		public POIFSDocument(string name, POIFSBigBlockSize bigBlockSize, Stream stream)
		{
			List<DocumentBlock> list = new List<DocumentBlock>();
			this._size = 0;
			this._bigBigBlockSize = bigBlockSize;
			DocumentBlock documentBlock;
			do
			{
				documentBlock = new DocumentBlock(stream, bigBlockSize);
				int size = documentBlock.Size;
				if (size > 0)
				{
					list.Add(documentBlock);
					this._size += size;
				}
			}
			while (!documentBlock.PartiallyRead);
			DocumentBlock[] array = list.ToArray();
			this._big_store = new POIFSDocument.BigBlockStore(bigBlockSize, array);
			this._property = new DocumentProperty(name, this._size);
			this._property.Document = this;
			if (this._property.ShouldUseSmallBlocks)
			{
				this._small_store = new POIFSDocument.SmallBlockStore(bigBlockSize, SmallDocumentBlock.Convert(bigBlockSize, array, this._size));
				this._big_store = new POIFSDocument.BigBlockStore(bigBlockSize, new DocumentBlock[0]);
				return;
			}
			this._small_store = new POIFSDocument.SmallBlockStore(bigBlockSize, POIFSDocument.EMPTY_SMALL_BLOCK_ARRAY);
		}

		// Token: 0x0600134F RID: 4943 RVA: 0x00045C9B File Offset: 0x00043E9B
		public POIFSDocument(string name, Stream stream) : this(name, POIFSConstants.SMALLER_BIG_BLOCK_SIZE_DETAILS, stream)
		{
		}

		// Token: 0x06001350 RID: 4944 RVA: 0x00045CAC File Offset: 0x00043EAC
		public POIFSDocument(string name, int size, POIFSBigBlockSize bigBlockSize, POIFSDocumentPath path, POIFSWriterListener writer)
		{
			this._size = size;
			this._bigBigBlockSize = bigBlockSize;
			this._property = new DocumentProperty(name, this._size);
			this._property.Document = this;
			if (this._property.ShouldUseSmallBlocks)
			{
				this._small_store = new POIFSDocument.SmallBlockStore(this._bigBigBlockSize, path, name, size, writer);
				this._big_store = new POIFSDocument.BigBlockStore(this._bigBigBlockSize, POIFSDocument.EMPTY_BIG_BLOCK_ARRAY);
				return;
			}
			this._small_store = new POIFSDocument.SmallBlockStore(this._bigBigBlockSize, POIFSDocument.EMPTY_SMALL_BLOCK_ARRAY);
			this._big_store = new POIFSDocument.BigBlockStore(this._bigBigBlockSize, path, name, size, writer);
		}

		// Token: 0x06001351 RID: 4945 RVA: 0x00045D53 File Offset: 0x00043F53
		public POIFSDocument(string name, int size, POIFSDocumentPath path, POIFSWriterListener writer) : this(name, size, POIFSConstants.SMALLER_BIG_BLOCK_SIZE_DETAILS, path, writer)
		{
		}

		// Token: 0x06001352 RID: 4946 RVA: 0x00045D65 File Offset: 0x00043F65
		public POIFSDocument(string name, ListManagedBlock[] blocks, int length) : this(name, POIFSConstants.SMALLER_BIG_BLOCK_SIZE_DETAILS, blocks, length)
		{
		}

		// Token: 0x06001353 RID: 4947 RVA: 0x00045D75 File Offset: 0x00043F75
		public virtual void Read(byte[] buffer, int offset)
		{
			if (this._property.ShouldUseSmallBlocks)
			{
				SmallDocumentBlock.Read(this._small_store.Blocks, buffer, offset);
				return;
			}
			DocumentBlock.Read(this._big_store.Blocks, buffer, offset);
		}

		// Token: 0x06001354 RID: 4948 RVA: 0x00045DA9 File Offset: 0x00043FA9
		public virtual void WriteBlocks(Stream stream)
		{
			this._big_store.WriteBlocks(stream);
		}

		// Token: 0x06001355 RID: 4949 RVA: 0x00045DB8 File Offset: 0x00043FB8
		public DataInputBlock GetDataInputBlock(int offset)
		{
			if (offset >= this._size)
			{
				if (offset > this._size)
				{
					throw new Exception(string.Concat(new object[]
					{
						"Request for Offset ",
						offset,
						" doc size is ",
						this._size
					}));
				}
				return null;
			}
			else
			{
				if (this._property.ShouldUseSmallBlocks)
				{
					return SmallDocumentBlock.GetDataInputBlock(this._small_store.Blocks, offset);
				}
				return DocumentBlock.GetDataInputBlock(this._big_store.Blocks, offset);
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06001356 RID: 4950 RVA: 0x00045E43 File Offset: 0x00044043
		public virtual int CountBlocks
		{
			get
			{
				return this._big_store.CountBlocks;
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06001357 RID: 4951 RVA: 0x00045E50 File Offset: 0x00044050
		public virtual DocumentProperty DocumentProperty
		{
			get
			{
				return this._property;
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06001358 RID: 4952 RVA: 0x00045E58 File Offset: 0x00044058
		public virtual bool PreferArray
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06001359 RID: 4953 RVA: 0x00045E5C File Offset: 0x0004405C
		public virtual string ShortDescription
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("Document: \"").Append(this._property.Name).Append("\"");
				stringBuilder.Append(" size = ").Append(this.Size);
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x0600135A RID: 4954 RVA: 0x00045EB2 File Offset: 0x000440B2
		public virtual int Size
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x0600135B RID: 4955 RVA: 0x00045EBA File Offset: 0x000440BA
		public virtual BlockWritable[] SmallBlocks
		{
			get
			{
				return this._small_store.Blocks;
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x0600135C RID: 4956 RVA: 0x00045EC7 File Offset: 0x000440C7
		// (set) Token: 0x0600135D RID: 4957 RVA: 0x00045ED4 File Offset: 0x000440D4
		public virtual int StartBlock
		{
			get
			{
				return this._property.StartBlock;
			}
			set
			{
				this._property.StartBlock = value;
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x0600135E RID: 4958 RVA: 0x00045EE4 File Offset: 0x000440E4
		public Array ViewableArray
		{
			get
			{
				object[] array = new object[1];
				string text;
				try
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						BlockWritable[] array2 = null;
						if (this._big_store.Valid)
						{
							array2 = this._big_store.Blocks;
						}
						else if (this._small_store.Valid)
						{
							array2 = this._small_store.Blocks;
						}
						if (array2 != null)
						{
							for (int i = 0; i < array2.Length; i++)
							{
								array2[i].WriteBlocks(memoryStream);
							}
							byte[] array3 = memoryStream.ToArray();
							if (array3.Length > this._property.Size)
							{
								byte[] array4 = new byte[this._property.Size];
								Array.Copy(array3, 0, array4, 0, array4.Length);
								array3 = array4;
							}
							using (MemoryStream memoryStream2 = new MemoryStream())
							{
								HexDump.Dump(array3, 0L, memoryStream2, 0);
								byte[] buffer = memoryStream2.GetBuffer();
								char[] array5 = new char[(int)memoryStream2.Length];
								Array.Copy(buffer, 0, array5, 0, array5.Length);
								text = new string(array5);
								goto IL_F9;
							}
						}
						text = "<NO DATA>";
						IL_F9:;
					}
				}
				catch (IOException ex)
				{
					text = ex.Message;
				}
				array[0] = text;
				return array;
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x0600135F RID: 4959 RVA: 0x00046058 File Offset: 0x00044258
		public virtual IEnumerator ViewableIterator
		{
			get
			{
				return ArrayList.ReadOnly(new ArrayList()).GetEnumerator();
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06001360 RID: 4960 RVA: 0x0004606C File Offset: 0x0004426C
		// (remove) Token: 0x06001361 RID: 4961 RVA: 0x000460A4 File Offset: 0x000442A4
		public event POIFSWriterEventHandler BeforeWriting;

		// Token: 0x06001362 RID: 4962 RVA: 0x000460D9 File Offset: 0x000442D9
		protected virtual void OnBeforeWriting(POIFSWriterEventArgs e)
		{
			if (this.BeforeWriting != null)
			{
				this.BeforeWriting(this, e);
			}
		}

		// Token: 0x04000AD3 RID: 2771
		private static DocumentBlock[] EMPTY_BIG_BLOCK_ARRAY = new DocumentBlock[0];

		// Token: 0x04000AD4 RID: 2772
		private static SmallDocumentBlock[] EMPTY_SMALL_BLOCK_ARRAY = new SmallDocumentBlock[0];

		// Token: 0x04000AD5 RID: 2773
		private DocumentProperty _property;

		// Token: 0x04000AD6 RID: 2774
		private int _size;

		// Token: 0x04000AD7 RID: 2775
		private POIFSBigBlockSize _bigBigBlockSize;

		// Token: 0x04000AD8 RID: 2776
		private POIFSDocument.SmallBlockStore _small_store;

		// Token: 0x04000AD9 RID: 2777
		private POIFSDocument.BigBlockStore _big_store;

		// Token: 0x0200020A RID: 522
		internal class SmallBlockStore
		{
			// Token: 0x06001364 RID: 4964 RVA: 0x00046108 File Offset: 0x00044308
			internal SmallBlockStore(POIFSBigBlockSize bigBlockSize, SmallDocumentBlock[] blocks)
			{
				this.bigBlockSize = bigBlockSize;
				this.smallBlocks = (SmallDocumentBlock[])blocks.Clone();
				this.path = null;
				this.name = null;
				this.size = -1;
				this.writer = null;
			}

			// Token: 0x06001365 RID: 4965 RVA: 0x00046144 File Offset: 0x00044344
			internal SmallBlockStore(POIFSBigBlockSize bigBlockSize, POIFSDocumentPath path, string name, int size, POIFSWriterListener writer)
			{
				this.bigBlockSize = bigBlockSize;
				this.smallBlocks = new SmallDocumentBlock[0];
				this.path = path;
				this.name = name;
				this.size = size;
				this.writer = writer;
			}

			// Token: 0x1700057C RID: 1404
			// (get) Token: 0x06001366 RID: 4966 RVA: 0x00046180 File Offset: 0x00044380
			internal virtual SmallDocumentBlock[] Blocks
			{
				get
				{
					if (this.Valid && this.writer != null)
					{
						MemoryStream memoryStream = new MemoryStream(this.size);
						DocumentOutputStream stream = new DocumentOutputStream(memoryStream, this.size);
						this.writer.ProcessPOIFSWriterEvent(new POIFSWriterEvent(stream, this.path, this.name, this.size));
						this.smallBlocks = SmallDocumentBlock.Convert(this.bigBlockSize, memoryStream.ToArray(), this.size);
					}
					return this.smallBlocks;
				}
			}

			// Token: 0x1700057D RID: 1405
			// (get) Token: 0x06001367 RID: 4967 RVA: 0x000461FC File Offset: 0x000443FC
			internal virtual bool Valid
			{
				get
				{
					return this.smallBlocks.Length > 0 || this.writer != null;
				}
			}

			// Token: 0x04000ADB RID: 2779
			private SmallDocumentBlock[] smallBlocks;

			// Token: 0x04000ADC RID: 2780
			private POIFSDocumentPath path;

			// Token: 0x04000ADD RID: 2781
			private string name;

			// Token: 0x04000ADE RID: 2782
			private int size;

			// Token: 0x04000ADF RID: 2783
			private POIFSWriterListener writer;

			// Token: 0x04000AE0 RID: 2784
			private POIFSBigBlockSize bigBlockSize;
		}

		// Token: 0x0200020B RID: 523
		internal class BigBlockStore
		{
			// Token: 0x06001368 RID: 4968 RVA: 0x00046217 File Offset: 0x00044417
			internal BigBlockStore(POIFSBigBlockSize bigBlockSize, DocumentBlock[] blocks)
			{
				this.bigBlockSize = bigBlockSize;
				this.bigBlocks = (DocumentBlock[])blocks.Clone();
				this.path = null;
				this.name = null;
				this.size = -1;
				this.writer = null;
			}

			// Token: 0x06001369 RID: 4969 RVA: 0x00046253 File Offset: 0x00044453
			internal BigBlockStore(POIFSBigBlockSize bigBlockSize, POIFSDocumentPath path, string name, int size, POIFSWriterListener writer)
			{
				this.bigBlockSize = bigBlockSize;
				this.bigBlocks = new DocumentBlock[0];
				this.path = path;
				this.name = name;
				this.size = size;
				this.writer = writer;
			}

			// Token: 0x1700057E RID: 1406
			// (get) Token: 0x0600136A RID: 4970 RVA: 0x0004628C File Offset: 0x0004448C
			internal virtual bool Valid
			{
				get
				{
					return this.bigBlocks.Length > 0 || this.writer != null;
				}
			}

			// Token: 0x1700057F RID: 1407
			// (get) Token: 0x0600136B RID: 4971 RVA: 0x000462A8 File Offset: 0x000444A8
			internal virtual DocumentBlock[] Blocks
			{
				get
				{
					if (this.Valid && this.writer != null)
					{
						MemoryStream memoryStream = new MemoryStream(this.size);
						DocumentOutputStream stream = new DocumentOutputStream(memoryStream, this.size);
						this.writer.ProcessPOIFSWriterEvent(new POIFSWriterEvent(stream, this.path, this.name, this.size));
						this.bigBlocks = DocumentBlock.Convert(this.bigBlockSize, memoryStream.ToArray(), this.size);
					}
					return this.bigBlocks;
				}
			}

			// Token: 0x0600136C RID: 4972 RVA: 0x00046324 File Offset: 0x00044524
			internal virtual void WriteBlocks(Stream stream)
			{
				if (this.Valid)
				{
					if (this.writer != null)
					{
						DocumentOutputStream documentOutputStream = new DocumentOutputStream(stream, this.size);
						this.writer.ProcessPOIFSWriterEvent(new POIFSWriterEvent(documentOutputStream, this.path, this.name, this.size));
						documentOutputStream.WriteFiller(this.CountBlocks * 512, DocumentBlock.FillByte);
						return;
					}
					for (int i = 0; i < this.bigBlocks.Length; i++)
					{
						this.bigBlocks[i].WriteBlocks(stream);
					}
				}
			}

			// Token: 0x17000580 RID: 1408
			// (get) Token: 0x0600136D RID: 4973 RVA: 0x000463AC File Offset: 0x000445AC
			internal virtual int CountBlocks
			{
				get
				{
					int result = 0;
					if (!this.Valid)
					{
						return result;
					}
					if (this.writer != null)
					{
						return (this.size + 512 - 1) / 512;
					}
					return this.bigBlocks.Length;
				}
			}

			// Token: 0x04000AE1 RID: 2785
			private DocumentBlock[] bigBlocks;

			// Token: 0x04000AE2 RID: 2786
			private POIFSDocumentPath path;

			// Token: 0x04000AE3 RID: 2787
			private string name;

			// Token: 0x04000AE4 RID: 2788
			private int size;

			// Token: 0x04000AE5 RID: 2789
			private POIFSWriterListener writer;

			// Token: 0x04000AE6 RID: 2790
			private POIFSBigBlockSize bigBlockSize;
		}
	}
}

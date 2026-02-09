using System;
using System.Collections;
using System.IO;
using System.Text;
using NPOI.POIFS.Dev;
using NPOI.POIFS.EventFileSystem;
using NPOI.POIFS.Properties;
using NPOI.POIFS.Storage;
using NPOI.Util;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x020002B9 RID: 697
	public class POIFSDocument : BATManaged, BlockWritable, POIFSViewable, IDisposable
	{
		// Token: 0x06001963 RID: 6499 RVA: 0x0004735C File Offset: 0x0004555C
		public POIFSDocument(string name, Stream stream)
		{
			IList list = new ArrayList();
			this._size = 0;
			DocumentBlock documentBlock;
			do
			{
				documentBlock = new DocumentBlock(stream);
				int size = documentBlock.Size;
				if (size > 0)
				{
					list.Add(documentBlock);
					this._size += size;
				}
			}
			while (!documentBlock.PartiallyRead);
			DocumentBlock[] array = (DocumentBlock[])((ArrayList)list).ToArray(typeof(DocumentBlock));
			this._big_store = new POIFSDocument.BigBlockStore(this, array);
			this._property = new DocumentProperty(name, this._size);
			this._property.Document = this;
			if (this._property.ShouldUseSmallBlocks)
			{
				this._small_store = new POIFSDocument.SmallBlockStore(this, SmallDocumentBlock.Convert(array, this._size));
				this._big_store = new POIFSDocument.BigBlockStore(this, new DocumentBlock[0]);
				return;
			}
			this._small_store = new POIFSDocument.SmallBlockStore(this, new BlockWritable[0]);
		}

		// Token: 0x06001964 RID: 6500 RVA: 0x0004743C File Offset: 0x0004563C
		public void Dispose()
		{
			this._big_store = null;
			this._property = null;
			this._small_store = null;
		}

		// Token: 0x06001965 RID: 6501 RVA: 0x00047454 File Offset: 0x00045654
		public POIFSDocument(string name, ListManagedBlock[] blocks, int length)
		{
			this._size = length;
			this._property = new DocumentProperty(name, this._size);
			this._property.Document = this;
			if (Property.IsSmall(this._size))
			{
				this._big_store = new POIFSDocument.BigBlockStore(this, new RawDataBlock[0]);
				this._small_store = new POIFSDocument.SmallBlockStore(this, blocks);
				return;
			}
			this._big_store = new POIFSDocument.BigBlockStore(this, blocks);
			this._small_store = new POIFSDocument.SmallBlockStore(this, new BlockWritable[0]);
		}

		// Token: 0x06001966 RID: 6502 RVA: 0x000474D8 File Offset: 0x000456D8
		public POIFSDocument(string name, RawDataBlock[] blocks, int length)
		{
			this._size = length;
			this._big_store = new POIFSDocument.BigBlockStore(this, blocks);
			this._property = new DocumentProperty(name, this._size);
			this._small_store = new POIFSDocument.SmallBlockStore(this, new BlockWritable[0]);
			this._property.Document = this;
		}

		// Token: 0x06001967 RID: 6503 RVA: 0x00047530 File Offset: 0x00045730
		public POIFSDocument(string name, SmallDocumentBlock[] blocks, int length)
		{
			this._size = length;
			try
			{
				this._big_store = new POIFSDocument.BigBlockStore(this, new RawDataBlock[0]);
			}
			catch (IOException)
			{
			}
			this._property = new DocumentProperty(name, this._size);
			this._small_store = new POIFSDocument.SmallBlockStore(this, blocks);
			this._property.Document = this;
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06001968 RID: 6504 RVA: 0x0004759C File Offset: 0x0004579C
		// (remove) Token: 0x06001969 RID: 6505 RVA: 0x000475C4 File Offset: 0x000457C4
		public event POIFSWriterEventHandler BeforeWriting
		{
			add
			{
				if (this._property.ShouldUseSmallBlocks)
				{
					this._small_store.BeforeWriting += value;
					return;
				}
				this._big_store.BeforeWriting += value;
			}
			remove
			{
				if (this._property.ShouldUseSmallBlocks)
				{
					this._small_store.BeforeWriting -= value;
					return;
				}
				this._big_store.BeforeWriting -= value;
			}
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x000475EC File Offset: 0x000457EC
		public POIFSDocument(string name, int size, POIFSDocumentPath path)
		{
			this._size = size;
			this._property = new DocumentProperty(name, this._size);
			this._property.Document = this;
			if (this._property.ShouldUseSmallBlocks)
			{
				this._small_store = new POIFSDocument.SmallBlockStore(this, path, name, size);
				this._big_store = new POIFSDocument.BigBlockStore(this, new object[0]);
				return;
			}
			this._small_store = new POIFSDocument.SmallBlockStore(this, new BlockWritable[0]);
			this._big_store = new POIFSDocument.BigBlockStore(this, path, name, size);
		}

		// Token: 0x0600196B RID: 6507 RVA: 0x00047674 File Offset: 0x00045874
		public virtual void Read(byte[] buffer, int offset)
		{
			if (this._property.ShouldUseSmallBlocks)
			{
				SmallDocumentBlock.Read(this._small_store.Blocks, buffer, offset);
				return;
			}
			DocumentBlock.Read(this._big_store.Blocks, buffer, offset);
		}

		// Token: 0x0600196C RID: 6508 RVA: 0x000476A8 File Offset: 0x000458A8
		public virtual void WriteBlocks(Stream stream)
		{
			this._big_store.WriteBlocks(stream);
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x0600196D RID: 6509 RVA: 0x000476B6 File Offset: 0x000458B6
		public virtual int CountBlocks
		{
			get
			{
				return this._big_store.CountBlocks;
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x0600196E RID: 6510 RVA: 0x000476C3 File Offset: 0x000458C3
		public virtual DocumentProperty DocumentProperty
		{
			get
			{
				return this._property;
			}
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x0600196F RID: 6511 RVA: 0x000476CB File Offset: 0x000458CB
		public virtual bool PreferArray
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06001970 RID: 6512 RVA: 0x000476D0 File Offset: 0x000458D0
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

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06001971 RID: 6513 RVA: 0x00047726 File Offset: 0x00045926
		public virtual int Size
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06001972 RID: 6514 RVA: 0x0004772E File Offset: 0x0004592E
		public virtual BlockWritable[] SmallBlocks
		{
			get
			{
				return this._small_store.Blocks;
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06001973 RID: 6515 RVA: 0x0004773B File Offset: 0x0004593B
		// (set) Token: 0x06001974 RID: 6516 RVA: 0x00047748 File Offset: 0x00045948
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

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06001975 RID: 6517 RVA: 0x00047758 File Offset: 0x00045958
		public Array ViewableArray
		{
			get
			{
				object[] array = new object[1];
				string text;
				try
				{
					MemoryStream memoryStream = new MemoryStream();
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
						memoryStream = new MemoryStream();
						HexDump.Dump(array3, 0L, memoryStream, 0);
						byte[] buffer = memoryStream.GetBuffer();
						char[] array5 = new char[(int)memoryStream.Length];
						Array.Copy(buffer, 0, array5, 0, array5.Length);
						text = new string(array5);
					}
					else
					{
						text = "<NO DATA>";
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

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06001976 RID: 6518 RVA: 0x00047874 File Offset: 0x00045A74
		public virtual IEnumerator ViewableIterator
		{
			get
			{
				return ArrayList.ReadOnly(new ArrayList()).GetEnumerator();
			}
		}

		// Token: 0x04000C08 RID: 3080
		private POIFSDocument.BigBlockStore _big_store;

		// Token: 0x04000C09 RID: 3081
		private DocumentProperty _property;

		// Token: 0x04000C0A RID: 3082
		private int _size;

		// Token: 0x04000C0B RID: 3083
		private POIFSDocument.SmallBlockStore _small_store;

		// Token: 0x020002BA RID: 698
		internal class BigBlockStore : IDisposable
		{
			// Token: 0x06001977 RID: 6519 RVA: 0x00047885 File Offset: 0x00045A85
			public void Dispose()
			{
				this.bigBlocks = null;
				this.enclosingInstance = null;
				this.name = null;
				this.path = null;
			}

			// Token: 0x06001978 RID: 6520 RVA: 0x000478A4 File Offset: 0x00045AA4
			internal BigBlockStore(POIFSDocument enclosingInstance, object[] blocks)
			{
				this.InitBlock(enclosingInstance);
				this.bigBlocks = new DocumentBlock[blocks.Length];
				for (int i = 0; i < blocks.Length; i++)
				{
					if (blocks[i] is DocumentBlock)
					{
						this.bigBlocks[i] = (DocumentBlock)blocks[i];
					}
					else
					{
						this.bigBlocks[i] = new DocumentBlock((RawDataBlock)blocks[i]);
					}
				}
				this.path = null;
				this.name = null;
				this.size = -1;
			}

			// Token: 0x06001979 RID: 6521 RVA: 0x00047920 File Offset: 0x00045B20
			internal BigBlockStore(POIFSDocument enclosingInstance, POIFSDocumentPath path, string name, int size)
			{
				this.InitBlock(enclosingInstance);
				this.bigBlocks = new DocumentBlock[0];
				this.path = path;
				this.name = name;
				this.size = size;
			}

			// Token: 0x0600197A RID: 6522 RVA: 0x00047951 File Offset: 0x00045B51
			private void InitBlock(POIFSDocument enclosingInstance)
			{
				this.enclosingInstance = enclosingInstance;
			}

			// Token: 0x14000002 RID: 2
			// (add) Token: 0x0600197B RID: 6523 RVA: 0x0004795A File Offset: 0x00045B5A
			// (remove) Token: 0x0600197C RID: 6524 RVA: 0x00047973 File Offset: 0x00045B73
			public event POIFSWriterEventHandler BeforeWriting;

			// Token: 0x0600197D RID: 6525 RVA: 0x0004798C File Offset: 0x00045B8C
			protected virtual void OnBeforeWriting(POIFSWriterEventArgs e)
			{
				if (this.BeforeWriting != null)
				{
					this.BeforeWriting(this, e);
				}
			}

			// Token: 0x0600197E RID: 6526 RVA: 0x000479A4 File Offset: 0x00045BA4
			internal virtual void WriteBlocks(Stream stream)
			{
				if (this.Valid)
				{
					if (this.BeforeWriting != null)
					{
						POIFSDocumentWriter poifsdocumentWriter = new POIFSDocumentWriter(stream, this.size);
						this.OnBeforeWriting(new POIFSWriterEventArgs(poifsdocumentWriter, this.path, this.name, this.size));
						poifsdocumentWriter.WriteFiller(this.CountBlocks * 512, DocumentBlock.FillByte);
						return;
					}
					for (int i = 0; i < this.bigBlocks.Length; i++)
					{
						this.bigBlocks[i].WriteBlocks(stream);
					}
				}
			}

			// Token: 0x17000745 RID: 1861
			// (get) Token: 0x0600197F RID: 6527 RVA: 0x00047A28 File Offset: 0x00045C28
			internal virtual DocumentBlock[] Blocks
			{
				get
				{
					if (this.Valid && this.BeforeWriting != null)
					{
						MemoryStream memoryStream = new MemoryStream(this.size);
						new POIFSDocumentWriter(memoryStream, this.size);
						this.bigBlocks = DocumentBlock.Convert(memoryStream.ToArray(), this.size);
					}
					return this.bigBlocks;
				}
			}

			// Token: 0x17000746 RID: 1862
			// (get) Token: 0x06001980 RID: 6528 RVA: 0x00047A7C File Offset: 0x00045C7C
			internal virtual int CountBlocks
			{
				get
				{
					int result = 0;
					if (!this.Valid)
					{
						return result;
					}
					if (this.BeforeWriting != null)
					{
						return (this.size + 512 - 1) / 512;
					}
					return this.bigBlocks.Length;
				}
			}

			// Token: 0x17000747 RID: 1863
			// (get) Token: 0x06001981 RID: 6529 RVA: 0x00047ABA File Offset: 0x00045CBA
			public POIFSDocument Enclosing_Instance
			{
				get
				{
					return this.enclosingInstance;
				}
			}

			// Token: 0x17000748 RID: 1864
			// (get) Token: 0x06001982 RID: 6530 RVA: 0x00047AC2 File Offset: 0x00045CC2
			internal virtual bool Valid
			{
				get
				{
					return this.bigBlocks.Length > 0 || this.BeforeWriting != null;
				}
			}

			// Token: 0x04000C0C RID: 3084
			private DocumentBlock[] bigBlocks;

			// Token: 0x04000C0D RID: 3085
			private POIFSDocument enclosingInstance;

			// Token: 0x04000C0E RID: 3086
			private string name;

			// Token: 0x04000C0F RID: 3087
			private POIFSDocumentPath path;

			// Token: 0x04000C10 RID: 3088
			private int size;
		}

		// Token: 0x020002BB RID: 699
		internal class SmallBlockStore : IDisposable
		{
			// Token: 0x06001983 RID: 6531 RVA: 0x00047ADD File Offset: 0x00045CDD
			public void Dispose()
			{
				this.enclosingInstance = null;
				this.path = null;
				this.smallBlocks = null;
				this.name = null;
			}

			// Token: 0x06001984 RID: 6532 RVA: 0x00047AFC File Offset: 0x00045CFC
			internal SmallBlockStore(POIFSDocument enclosingInstance, object[] blocks)
			{
				this.InitBlock(enclosingInstance);
				this.smallBlocks = new SmallDocumentBlock[blocks.Length];
				for (int i = 0; i < blocks.Length; i++)
				{
					this.smallBlocks[i] = (SmallDocumentBlock)blocks[i];
				}
				this.path = null;
				this.name = null;
				this.size = -1;
			}

			// Token: 0x06001985 RID: 6533 RVA: 0x00047B57 File Offset: 0x00045D57
			internal SmallBlockStore(POIFSDocument enclosingInstance, POIFSDocumentPath path, string name, int size)
			{
				this.InitBlock(enclosingInstance);
				this.smallBlocks = new SmallDocumentBlock[0];
				this.path = path;
				this.name = name;
				this.size = size;
			}

			// Token: 0x06001986 RID: 6534 RVA: 0x00047B88 File Offset: 0x00045D88
			private void InitBlock(POIFSDocument enclosingInstance)
			{
				this.enclosingInstance = enclosingInstance;
			}

			// Token: 0x14000003 RID: 3
			// (add) Token: 0x06001987 RID: 6535 RVA: 0x00047B91 File Offset: 0x00045D91
			// (remove) Token: 0x06001988 RID: 6536 RVA: 0x00047BAA File Offset: 0x00045DAA
			public event POIFSWriterEventHandler BeforeWriting;

			// Token: 0x06001989 RID: 6537 RVA: 0x00047BC3 File Offset: 0x00045DC3
			protected virtual void OnBeforeWriting(POIFSWriterEventArgs e)
			{
				if (this.BeforeWriting != null)
				{
					this.BeforeWriting(this, e);
				}
			}

			// Token: 0x17000749 RID: 1865
			// (get) Token: 0x0600198A RID: 6538 RVA: 0x00047BDC File Offset: 0x00045DDC
			internal virtual BlockWritable[] Blocks
			{
				get
				{
					if (this.Valid && this.BeforeWriting != null)
					{
						MemoryStream memoryStream = new MemoryStream(this.size);
						POIFSDocumentWriter stream = new POIFSDocumentWriter(memoryStream, this.size);
						this.OnBeforeWriting(new POIFSWriterEventArgs(stream, this.path, this.name, this.size));
						this.smallBlocks = SmallDocumentBlock.Convert(memoryStream.ToArray(), this.size);
					}
					return this.smallBlocks;
				}
			}

			// Token: 0x1700074A RID: 1866
			// (get) Token: 0x0600198B RID: 6539 RVA: 0x00047C4D File Offset: 0x00045E4D
			public POIFSDocument Enclosing_Instance
			{
				get
				{
					return this.enclosingInstance;
				}
			}

			// Token: 0x1700074B RID: 1867
			// (get) Token: 0x0600198C RID: 6540 RVA: 0x00047C55 File Offset: 0x00045E55
			internal virtual bool Valid
			{
				get
				{
					return this.smallBlocks.Length > 0 || this.BeforeWriting != null;
				}
			}

			// Token: 0x04000C12 RID: 3090
			private POIFSDocument enclosingInstance;

			// Token: 0x04000C13 RID: 3091
			private string name;

			// Token: 0x04000C14 RID: 3092
			private POIFSDocumentPath path;

			// Token: 0x04000C15 RID: 3093
			private int size;

			// Token: 0x04000C16 RID: 3094
			private SmallDocumentBlock[] smallBlocks;
		}
	}
}

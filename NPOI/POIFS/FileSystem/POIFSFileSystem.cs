using System;
using System.Collections;
using System.IO;
using NPOI.POIFS.Common;
using NPOI.POIFS.Dev;
using NPOI.POIFS.EventFileSystem;
using NPOI.POIFS.Properties;
using NPOI.POIFS.Storage;
using NPOI.Util;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000316 RID: 790
	[Serializable]
	public class POIFSFileSystem : POIFSViewable
	{
		// Token: 0x06001DF1 RID: 7665 RVA: 0x00068327 File Offset: 0x00066527
		public static Stream CreateNonClosingInputStream(Stream stream)
		{
			return new CloseIgnoringInputStream(stream);
		}

		// Token: 0x06001DF2 RID: 7666 RVA: 0x00068330 File Offset: 0x00066530
		public POIFSFileSystem()
		{
			HeaderBlock headerBlock = new HeaderBlock(this.bigBlockSize);
			this._property_table = new PropertyTable(headerBlock);
			this._documents = new ArrayList();
			this._root = null;
		}

		// Token: 0x06001DF3 RID: 7667 RVA: 0x00068378 File Offset: 0x00066578
		public POIFSFileSystem(Stream stream) : this()
		{
			bool success = false;
			HeaderBlock headerBlock;
			RawDataBlockList rawDataBlockList;
			try
			{
				headerBlock = new HeaderBlock(stream);
				this.bigBlockSize = headerBlock.BigBlockSize;
				rawDataBlockList = new RawDataBlockList(stream, this.bigBlockSize);
				success = true;
			}
			finally
			{
				this.CloseInputStream(stream, success);
			}
			new BlockAllocationTableReader(headerBlock.BigBlockSize, headerBlock.BATCount, headerBlock.BATArray, headerBlock.XBATCount, headerBlock.XBATIndex, rawDataBlockList);
			PropertyTable propertyTable = new PropertyTable(headerBlock, rawDataBlockList);
			this.ProcessProperties(SmallBlockTableReader.GetSmallDocumentBlocks(this.bigBlockSize, rawDataBlockList, propertyTable.Root, headerBlock.SBATStart), rawDataBlockList, propertyTable.Root.Children, null, headerBlock.PropertyStart);
			this.Root.StorageClsid = propertyTable.Root.StorageClsid;
		}

		// Token: 0x06001DF4 RID: 7668 RVA: 0x00068440 File Offset: 0x00066640
		private void CloseInputStream(Stream stream, bool success)
		{
			if (stream is MemoryStream)
			{
				"POIFS is closing the supplied input stream of type (" + stream.GetType().Name + ") which supports mark/reset.  This will be a problem for the caller if the stream will still be used.  If that is the case the caller should wrap the input stream to avoid this Close logic.  This warning is only temporary and will not be present in future versions of POI.";
			}
			try
			{
				stream.Close();
			}
			catch (IOException)
			{
				if (success)
				{
					throw;
				}
			}
		}

		// Token: 0x06001DF5 RID: 7669 RVA: 0x00068490 File Offset: 0x00066690
		public static bool HasPOIFSHeader(Stream inp)
		{
			byte[] array = new byte[8];
			IOUtils.ReadFully(inp, array);
			LongField longField = new LongField(0, array);
			return longField.Value == -2226271756974174256L;
		}

		// Token: 0x06001DF6 RID: 7670 RVA: 0x000684C5 File Offset: 0x000666C5
		public DocumentEntry CreateDocument(Stream stream, string name)
		{
			return this.Root.CreateDocument(name, stream);
		}

		// Token: 0x06001DF7 RID: 7671 RVA: 0x000684D4 File Offset: 0x000666D4
		public DocumentEntry CreateDocument(string name, int size, POIFSWriterListener writer)
		{
			return this.Root.CreateDocument(name, size, writer);
		}

		// Token: 0x06001DF8 RID: 7672 RVA: 0x000684E4 File Offset: 0x000666E4
		public DirectoryEntry CreateDirectory(string name)
		{
			return this.Root.CreateDirectory(name);
		}

		// Token: 0x06001DF9 RID: 7673 RVA: 0x000684F2 File Offset: 0x000666F2
		public DocumentInputStream CreateDocumentInputStream(string documentName)
		{
			return this.Root.CreateDocumentInputStream(documentName);
		}

		// Token: 0x06001DFA RID: 7674 RVA: 0x00068500 File Offset: 0x00066700
		public void WriteFileSystem(Stream stream)
		{
			this._property_table.PreWrite();
			SmallBlockTableWriter smallBlockTableWriter = new SmallBlockTableWriter(this.bigBlockSize, this._documents, this._property_table.Root);
			BlockAllocationTableWriter blockAllocationTableWriter = new BlockAllocationTableWriter(this.bigBlockSize);
			ArrayList arrayList = new ArrayList();
			arrayList.AddRange(this._documents);
			arrayList.Add(this._property_table);
			arrayList.Add(smallBlockTableWriter);
			arrayList.Add(smallBlockTableWriter.SBAT);
			foreach (object obj in arrayList)
			{
				BATManaged batmanaged = (BATManaged)obj;
				int countBlocks = batmanaged.CountBlocks;
				if (countBlocks != 0)
				{
					batmanaged.StartBlock = blockAllocationTableWriter.AllocateSpace(countBlocks);
				}
			}
			int startBlock = blockAllocationTableWriter.CreateBlocks();
			HeaderBlockWriter headerBlockWriter = new HeaderBlockWriter(this.bigBlockSize);
			BATBlock[] array = headerBlockWriter.SetBATBlocks(blockAllocationTableWriter.CountBlocks, startBlock);
			headerBlockWriter.PropertyStart = this._property_table.StartBlock;
			headerBlockWriter.SBATStart = smallBlockTableWriter.SBAT.StartBlock;
			headerBlockWriter.SBATBlockCount = smallBlockTableWriter.SBATBlockCount;
			ArrayList arrayList2 = new ArrayList();
			arrayList2.Add(headerBlockWriter);
			arrayList2.AddRange(this._documents);
			arrayList2.Add(this._property_table);
			arrayList2.Add(smallBlockTableWriter);
			arrayList2.Add(smallBlockTableWriter.SBAT);
			arrayList2.Add(blockAllocationTableWriter);
			for (int i = 0; i < array.Length; i++)
			{
				arrayList2.Add(array[i]);
			}
			foreach (object obj2 in arrayList2)
			{
				BlockWritable blockWritable = (BlockWritable)obj2;
				blockWritable.WriteBlocks(stream);
			}
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06001DFB RID: 7675 RVA: 0x0006869E File Offset: 0x0006689E
		public DirectoryNode Root
		{
			get
			{
				if (this._root == null)
				{
					this._root = new DirectoryNode(this._property_table.Root, this, null);
				}
				return this._root;
			}
		}

		// Token: 0x06001DFC RID: 7676 RVA: 0x000686C6 File Offset: 0x000668C6
		public void AddDocument(POIFSDocument document)
		{
			this._documents.Add(document);
			this._property_table.AddProperty(document.DocumentProperty);
		}

		// Token: 0x06001DFD RID: 7677 RVA: 0x000686E6 File Offset: 0x000668E6
		public void AddDirectory(DirectoryProperty directory)
		{
			this._property_table.AddProperty(directory);
		}

		// Token: 0x06001DFE RID: 7678 RVA: 0x000686F4 File Offset: 0x000668F4
		public void Remove(EntryNode entry)
		{
			this._property_table.RemoveProperty(entry.Property);
			if (entry.IsDocumentEntry)
			{
				this._documents.Remove(((DocumentNode)entry).Document);
			}
		}

		// Token: 0x06001DFF RID: 7679 RVA: 0x00068728 File Offset: 0x00066928
		private void ProcessProperties(BlockList small_blocks, BlockList big_blocks, IEnumerator properties, DirectoryNode dir, int headerPropertiesStartAt)
		{
			while (properties.MoveNext())
			{
				object obj = properties.Current;
				Property property = (Property)obj;
				string name = property.Name;
				DirectoryNode directoryNode = (dir == null) ? this.Root : dir;
				if (property.IsDirectory)
				{
					DirectoryNode directoryNode2 = (DirectoryNode)directoryNode.CreateDirectory(name);
					directoryNode2.StorageClsid = property.StorageClsid;
					this.ProcessProperties(small_blocks, big_blocks, ((DirectoryProperty)property).Children, directoryNode2, headerPropertiesStartAt);
				}
				else
				{
					int startBlock = property.StartBlock;
					int size = property.Size;
					POIFSDocument document;
					if (property.ShouldUseSmallBlocks)
					{
						document = new POIFSDocument(name, small_blocks.FetchBlocks(startBlock, headerPropertiesStartAt), size);
					}
					else
					{
						document = new POIFSDocument(name, big_blocks.FetchBlocks(startBlock, headerPropertiesStartAt), size);
					}
					directoryNode.CreateDocument(document);
				}
			}
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06001E00 RID: 7680 RVA: 0x000687EE File Offset: 0x000669EE
		public Array ViewableArray
		{
			get
			{
				if (this.PreferArray)
				{
					return ((POIFSViewable)this.Root).ViewableArray;
				}
				return new object[0];
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06001E01 RID: 7681 RVA: 0x0006880A File Offset: 0x00066A0A
		public IEnumerator ViewableIterator
		{
			get
			{
				if (!this.PreferArray)
				{
					return ((POIFSViewable)this.Root).ViewableIterator;
				}
				return ArrayList.ReadOnly(new ArrayList()).GetEnumerator();
			}
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06001E02 RID: 7682 RVA: 0x0006882F File Offset: 0x00066A2F
		public bool PreferArray
		{
			get
			{
				return ((POIFSViewable)this.Root).PreferArray;
			}
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06001E03 RID: 7683 RVA: 0x0006883C File Offset: 0x00066A3C
		public string ShortDescription
		{
			get
			{
				return "POIFS FileSystem";
			}
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06001E04 RID: 7684 RVA: 0x00068843 File Offset: 0x00066A43
		public int BigBlockSize
		{
			get
			{
				return this.bigBlockSize.GetBigBlockSize();
			}
		}

		// Token: 0x040010C5 RID: 4293
		private PropertyTable _property_table;

		// Token: 0x040010C6 RID: 4294
		private IList _documents;

		// Token: 0x040010C7 RID: 4295
		private DirectoryNode _root;

		// Token: 0x040010C8 RID: 4296
		private POIFSBigBlockSize bigBlockSize = POIFSConstants.SMALLER_BIG_BLOCK_SIZE_DETAILS;
	}
}

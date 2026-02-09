using System;
using System.Collections;
using System.IO;
using NPOI.POIFS.Dev;
using NPOI.POIFS.EventFileSystem;
using NPOI.POIFS.Properties;
using NPOI.POIFS.Storage;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000240 RID: 576
	[Serializable]
	public class POIFSFileSystem : POIFSViewable, IDisposable
	{
		// Token: 0x06001506 RID: 5382 RVA: 0x00038CA8 File Offset: 0x00036EA8
		public static Stream CreateNonClosingInputStream(Stream stream)
		{
			return new CloseIgnoringInputStream(stream);
		}

		// Token: 0x06001507 RID: 5383 RVA: 0x00038CB0 File Offset: 0x00036EB0
		public void Dispose()
		{
			if (this._documents != null)
			{
				for (int i = 0; i < this._documents.Count; i++)
				{
					POIFSDocument poifsdocument = (POIFSDocument)this._documents[i];
					if (poifsdocument != null)
					{
						poifsdocument.Dispose();
					}
				}
			}
		}

		// Token: 0x06001508 RID: 5384 RVA: 0x00038CF6 File Offset: 0x00036EF6
		public POIFSFileSystem()
		{
			this._property_table = new PropertyTable();
			this._documents = new ArrayList();
			this._root = null;
		}

		// Token: 0x06001509 RID: 5385 RVA: 0x00038D28 File Offset: 0x00036F28
		public POIFSFileSystem(Stream stream) : this()
		{
			bool success = false;
			HeaderBlockReader headerBlockReader;
			RawDataBlockList rawDataBlockList;
			try
			{
				headerBlockReader = new HeaderBlockReader(stream);
				this.bigBlockSize = headerBlockReader.BigBlockSize;
				rawDataBlockList = new RawDataBlockList(stream, this.bigBlockSize);
				success = true;
			}
			finally
			{
				this.CloseInputStream(stream, success);
			}
			new BlockAllocationTableReader(headerBlockReader.BATCount, headerBlockReader.BATArray, headerBlockReader.XBATCount, headerBlockReader.XBATIndex, rawDataBlockList);
			PropertyTable propertyTable = new PropertyTable(headerBlockReader.PropertyStart, rawDataBlockList);
			this.ProcessProperties(SmallBlockTableReader.GetSmallDocumentBlocks(rawDataBlockList, propertyTable.Root, headerBlockReader.SBATStart), rawDataBlockList, propertyTable.Root.Children, null, headerBlockReader.PropertyStart);
		}

		// Token: 0x0600150A RID: 5386 RVA: 0x00038DD4 File Offset: 0x00036FD4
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

		// Token: 0x0600150B RID: 5387 RVA: 0x00038E24 File Offset: 0x00037024
		public static bool HasPOIFSHeader(Stream inp)
		{
			byte[] array = new byte[8];
			IOUtils.ReadFully(inp, array);
			LongField longField = new LongField(0, array);
			return longField.Value == -2226271756974174256L;
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x00038E59 File Offset: 0x00037059
		public DocumentEntry CreateDocument(Stream stream, string name)
		{
			return this.Root.CreateDocument(name, stream);
		}

		// Token: 0x0600150D RID: 5389 RVA: 0x00038E68 File Offset: 0x00037068
		public DocumentEntry CreateDocument(string name, int size, POIFSWriterEventHandler writer)
		{
			return this.Root.CreateDocument(name, size, writer);
		}

		// Token: 0x0600150E RID: 5390 RVA: 0x00038E78 File Offset: 0x00037078
		public DirectoryEntry CreateDirectory(string name)
		{
			return this.Root.CreateDirectory(name);
		}

		// Token: 0x0600150F RID: 5391 RVA: 0x00038E88 File Offset: 0x00037088
		public void WriteFileSystem(Stream stream)
		{
			this._property_table.PreWrite();
			SmallBlockTableWriter smallBlockTableWriter = new SmallBlockTableWriter(this._documents, this._property_table.Root);
			BlockAllocationTableWriter blockAllocationTableWriter = new BlockAllocationTableWriter();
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
			HeaderBlockWriter headerBlockWriter = new HeaderBlockWriter();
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

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06001510 RID: 5392 RVA: 0x00039014 File Offset: 0x00037214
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

		// Token: 0x06001511 RID: 5393 RVA: 0x0003903C File Offset: 0x0003723C
		public POIFSDocumentReader CreatePOIFSDocumentReader(string documentName)
		{
			return this.Root.CreatePOIFSDocumentReader(documentName);
		}

		// Token: 0x06001512 RID: 5394 RVA: 0x0003904A File Offset: 0x0003724A
		public void AddDocument(POIFSDocument document)
		{
			this._documents.Add(document);
			this._property_table.AddProperty(document.DocumentProperty);
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x0003906A File Offset: 0x0003726A
		public void AddDirectory(DirectoryProperty directory)
		{
			this._property_table.AddProperty(directory);
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x00039078 File Offset: 0x00037278
		public void Remove(EntryNode entry)
		{
			this._property_table.RemoveProperty(entry.Property);
			if (entry.IsDocumentEntry)
			{
				this._documents.Remove(((DocumentNode)entry).Document);
			}
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x000390AC File Offset: 0x000372AC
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

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06001516 RID: 5398 RVA: 0x00039172 File Offset: 0x00037372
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

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06001517 RID: 5399 RVA: 0x0003918E File Offset: 0x0003738E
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

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06001518 RID: 5400 RVA: 0x000391B3 File Offset: 0x000373B3
		public bool PreferArray
		{
			get
			{
				return ((POIFSViewable)this.Root).PreferArray;
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06001519 RID: 5401 RVA: 0x000391C0 File Offset: 0x000373C0
		public string ShortDescription
		{
			get
			{
				return "POIFS FileSystem";
			}
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x0600151A RID: 5402 RVA: 0x000391C7 File Offset: 0x000373C7
		public int BigBlockSize
		{
			get
			{
				return this.bigBlockSize;
			}
		}

		// Token: 0x0400095A RID: 2394
		private PropertyTable _property_table;

		// Token: 0x0400095B RID: 2395
		private IList _documents;

		// Token: 0x0400095C RID: 2396
		private DirectoryNode _root;

		// Token: 0x0400095D RID: 2397
		private int bigBlockSize = 512;
	}
}

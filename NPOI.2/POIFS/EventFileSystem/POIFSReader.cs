using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NPOI.POIFS.FileSystem;
using NPOI.POIFS.Properties;
using NPOI.POIFS.Storage;

namespace NPOI.POIFS.EventFileSystem
{
	// Token: 0x0200034F RID: 847
	public class POIFSReader
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06001FBF RID: 8127 RVA: 0x0005BF57 File Offset: 0x0005A157
		// (remove) Token: 0x06001FC0 RID: 8128 RVA: 0x0005BF70 File Offset: 0x0005A170
		public event POIFSReaderEventHandler StreamReaded;

		// Token: 0x06001FC1 RID: 8129 RVA: 0x0005BF89 File Offset: 0x0005A189
		protected virtual void OnStreamReaded(POIFSReaderEventArgs e)
		{
			if (this.StreamReaded != null)
			{
				this.StreamReaded(this, e);
			}
		}

		// Token: 0x06001FC3 RID: 8131 RVA: 0x0005BFA8 File Offset: 0x0005A1A8
		public List<DocumentDescriptor> Read(Stream stream)
		{
			HeaderBlockReader headerBlockReader = new HeaderBlockReader(stream);
			RawDataBlockList rawDataBlockList = new RawDataBlockList(stream, headerBlockReader.BigBlockSize);
			new BlockAllocationTableReader(headerBlockReader.BATCount, headerBlockReader.BATArray, headerBlockReader.XBATCount, headerBlockReader.XBATIndex, rawDataBlockList);
			PropertyTable propertyTable = new PropertyTable(headerBlockReader.PropertyStart, rawDataBlockList);
			return this.ProcessProperties(SmallBlockTableReader.GetSmallDocumentBlocks(rawDataBlockList, propertyTable.Root, headerBlockReader.SBATStart), rawDataBlockList, propertyTable.Root.Children, new POIFSDocumentPath());
		}

		// Token: 0x06001FC4 RID: 8132 RVA: 0x0005C020 File Offset: 0x0005A220
		private List<DocumentDescriptor> ProcessProperties(BlockList small_blocks, BlockList big_blocks, IEnumerator properties, POIFSDocumentPath path)
		{
			List<DocumentDescriptor> list = new List<DocumentDescriptor>();
			while (properties.MoveNext())
			{
				object obj = properties.Current;
				Property property = (Property)obj;
				string name = property.Name;
				if (property.IsDirectory)
				{
					POIFSDocumentPath path2 = new POIFSDocumentPath(path, new string[]
					{
						name
					});
					this.ProcessProperties(small_blocks, big_blocks, ((DirectoryProperty)property).Children, path2);
				}
				else
				{
					int startBlock = property.StartBlock;
					int size = property.Size;
					POIFSDocument document;
					if (property.ShouldUseSmallBlocks)
					{
						document = new POIFSDocument(name, small_blocks.FetchBlocks(startBlock, -1), size);
					}
					else
					{
						document = new POIFSDocument(name, big_blocks.FetchBlocks(startBlock, -1), size);
					}
					list.Add(new DocumentDescriptor(path, name));
					this.OnStreamReaded(new POIFSReaderEventArgs(name, path, document));
				}
			}
			return list;
		}
	}
}

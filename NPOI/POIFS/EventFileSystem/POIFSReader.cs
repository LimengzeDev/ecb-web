using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NPOI.POIFS.FileSystem;
using NPOI.POIFS.Properties;
using NPOI.POIFS.Storage;

namespace NPOI.POIFS.EventFileSystem
{
	// Token: 0x020002DC RID: 732
	public class POIFSReader
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06001C35 RID: 7221 RVA: 0x0006352C File Offset: 0x0006172C
		// (remove) Token: 0x06001C36 RID: 7222 RVA: 0x00063564 File Offset: 0x00061764
		public event POIFSReaderEventHandler StreamReaded;

		// Token: 0x06001C37 RID: 7223 RVA: 0x00063599 File Offset: 0x00061799
		protected virtual void OnStreamReaded(POIFSReaderEventArgs e)
		{
			if (this.StreamReaded != null)
			{
				this.StreamReaded(this, e);
			}
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x000635B0 File Offset: 0x000617B0
		public POIFSReader()
		{
			this.registry = new POIFSReaderRegistry();
			this.registryClosed = false;
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x000635CC File Offset: 0x000617CC
		public List<DocumentDescriptor> Read(Stream stream)
		{
			this.registryClosed = true;
			HeaderBlock headerBlock = new HeaderBlock(stream);
			RawDataBlockList rawDataBlockList = new RawDataBlockList(stream, headerBlock.BigBlockSize);
			new BlockAllocationTableReader(headerBlock.BigBlockSize, headerBlock.BATCount, headerBlock.BATArray, headerBlock.XBATCount, headerBlock.XBATIndex, rawDataBlockList);
			PropertyTable propertyTable = new PropertyTable(headerBlock, rawDataBlockList);
			return this.ProcessProperties(SmallBlockTableReader.GetSmallDocumentBlocks(headerBlock.BigBlockSize, rawDataBlockList, propertyTable.Root, headerBlock.SBATStart), rawDataBlockList, propertyTable.Root.Children, new POIFSDocumentPath());
		}

		// Token: 0x06001C3A RID: 7226 RVA: 0x00063650 File Offset: 0x00061850
		public void RegisterListener(POIFSReaderListener listener)
		{
			if (listener == null)
			{
				throw new NullReferenceException();
			}
			if (this.registryClosed)
			{
				throw new InvalidOperationException();
			}
			this.registry.RegisterListener(listener);
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x00063675 File Offset: 0x00061875
		public void RegisterListener(POIFSReaderListener listener, string name)
		{
			this.RegisterListener(listener, null, name);
		}

		// Token: 0x06001C3C RID: 7228 RVA: 0x00063680 File Offset: 0x00061880
		public void RegisterListener(POIFSReaderListener listener, POIFSDocumentPath path, string name)
		{
			if (listener == null || name == null || name.Length == 0)
			{
				throw new NullReferenceException();
			}
			if (this.registryClosed)
			{
				throw new InvalidOperationException();
			}
			this.registry.RegisterListener(listener, (path == null) ? new POIFSDocumentPath() : path, name);
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x000636BC File Offset: 0x000618BC
		private List<DocumentDescriptor> ProcessProperties(BlockList small_blocks, BlockList big_blocks, IEnumerator properties, POIFSDocumentPath path)
		{
			List<DocumentDescriptor> result = new List<DocumentDescriptor>();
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
					IEnumerator listeners = this.registry.GetListeners(path, name);
					if (listeners.MoveNext())
					{
						listeners.Reset();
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
						while (listeners.MoveNext())
						{
							object obj2 = listeners.Current;
							POIFSReaderListener poifsreaderListener = (POIFSReaderListener)obj2;
							poifsreaderListener.ProcessPOIFSReaderEvent(new POIFSReaderEvent(new DocumentInputStream(document), path, name));
						}
					}
					else if (property.ShouldUseSmallBlocks)
					{
						small_blocks.FetchBlocks(startBlock, -1);
					}
					else
					{
						big_blocks.FetchBlocks(startBlock, -1);
					}
				}
			}
			return result;
		}

		// Token: 0x04001035 RID: 4149
		private POIFSReaderRegistry registry;

		// Token: 0x04001036 RID: 4150
		private bool registryClosed;
	}
}

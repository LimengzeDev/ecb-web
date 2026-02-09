using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NPOI.POIFS.Common;
using NPOI.POIFS.Dev;
using NPOI.POIFS.EventFileSystem;
using NPOI.POIFS.NIO;
using NPOI.POIFS.Properties;
using NPOI.POIFS.Storage;
using NPOI.Util;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000201 RID: 513
	public class NPOIFSFileSystem : BlockStore, POIFSViewable
	{
		// Token: 0x060012DA RID: 4826 RVA: 0x00043DDD File Offset: 0x00041FDD
		public static Stream CreateNonClosingInputStream(Stream stream)
		{
			return new CloseIgnoringInputStream(stream);
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x060012DB RID: 4827 RVA: 0x00043DE5 File Offset: 0x00041FE5
		// (set) Token: 0x060012DC RID: 4828 RVA: 0x00043DED File Offset: 0x00041FED
		public DataSource Data
		{
			get
			{
				return this._data;
			}
			set
			{
				this._data = value;
			}
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x00043DF8 File Offset: 0x00041FF8
		private NPOIFSFileSystem(bool newFS)
		{
			this._header = new HeaderBlock(this.bigBlockSize);
			this._property_table = new NPropertyTable(this._header);
			this._mini_store = new NPOIFSMiniStore(this, this._property_table.Root, new List<BATBlock>(), this._header);
			this._xbat_blocks = new List<BATBlock>();
			this._bat_blocks = new List<BATBlock>();
			this._root = null;
			if (newFS)
			{
				this._data = new ByteArrayBackedDataSource(new byte[this.bigBlockSize.GetBigBlockSize() * 3]);
			}
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x00043E98 File Offset: 0x00042098
		public NPOIFSFileSystem() : this(true)
		{
			this._header.BATCount = 1;
			HeaderBlock header = this._header;
			int[] batarray = new int[1];
			header.BATArray = batarray;
			BATBlock batblock = BATBlock.CreateEmptyBATBlock(this.bigBlockSize, false);
			batblock.OurBlockIndex = 0;
			this._bat_blocks.Add(batblock);
			this.SetNextBlock(0, -3);
			this.SetNextBlock(1, -2);
			this._property_table.StartBlock = -2;
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x00043F0A File Offset: 0x0004210A
		public NPOIFSFileSystem(FileInfo file, bool readOnly) : this(null, file, readOnly, true)
		{
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x00043F16 File Offset: 0x00042116
		public NPOIFSFileSystem(FileStream channel) : this(channel, true)
		{
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x00043F20 File Offset: 0x00042120
		public NPOIFSFileSystem(FileStream channel, bool readOnly) : this(channel, null, readOnly, false)
		{
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x00043F2C File Offset: 0x0004212C
		public NPOIFSFileSystem(FileStream channel, FileInfo srcFile, bool readOnly, bool closeChannelOnError) : this(false)
		{
			try
			{
				if (srcFile != null)
				{
					channel = new FileStream(srcFile.FullName, FileMode.Open, FileAccess.ReadWrite);
					this._data = new FileBackedDataSource(channel, readOnly);
				}
				else
				{
					this._data = new FileBackedDataSource(channel, readOnly);
				}
				byte[] array = new byte[512];
				IOUtils.ReadFully(channel, array);
				this._header = new HeaderBlock(array);
				this.ReadCoreContents();
				channel.Close();
			}
			catch (IOException ex)
			{
				if (closeChannelOnError && channel != null)
				{
					channel.Close();
				}
				throw ex;
			}
			catch (Exception ex2)
			{
				if (closeChannelOnError && channel != null)
				{
					channel.Close();
				}
				throw ex2;
			}
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x00043FD8 File Offset: 0x000421D8
		public NPOIFSFileSystem(Stream stream) : this(false)
		{
			Stream stream2 = null;
			bool success = false;
			try
			{
				stream2 = stream;
				ByteBuffer byteBuffer = ByteBuffer.CreateBuffer(512);
				IOUtils.ReadFully(stream2, byteBuffer.Buffer);
				this._header = new HeaderBlock(byteBuffer);
				BlockAllocationTableReader.SanityCheckBlockCount(this._header.BATCount);
				long num = BATBlock.CalculateMaximumSize(this._header);
				if (num > 2147483647L)
				{
					throw new ArgumentException("Unable read a >2gb file via an InputStream");
				}
				ByteBuffer byteBuffer2 = ByteBuffer.CreateBuffer((int)num);
				byteBuffer.Position = 0;
				byteBuffer2.Write(byteBuffer.Buffer);
				byteBuffer2.Position = byteBuffer.Length;
				byteBuffer2.Position += IOUtils.ReadFully(stream2, byteBuffer2.Buffer, byteBuffer2.Position, (int)stream2.Length);
				success = true;
				this._data = new ByteArrayBackedDataSource(byteBuffer2.Buffer, byteBuffer2.Position);
			}
			finally
			{
				if (stream2 != null)
				{
					stream2.Close();
				}
				this.CloseInputStream(stream, success);
			}
			this.ReadCoreContents();
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x000440E0 File Offset: 0x000422E0
		private void CloseInputStream(Stream stream, bool success)
		{
			try
			{
				stream.Close();
			}
			catch (IOException ex)
			{
				if (success)
				{
					throw new Exception(ex.Message);
				}
			}
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x00044118 File Offset: 0x00042318
		public static bool HasPOIFSHeader(Stream inp)
		{
			byte[] array = new byte[8];
			IOUtils.ReadFully(inp, array);
			LongField longField = new LongField(0, array);
			inp.Position = 0L;
			return longField.Value == -2226271756974174256L;
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x00044158 File Offset: 0x00042358
		public static bool HasPOIFSHeader(byte[] header8Bytes)
		{
			LongField longField = new LongField(0, header8Bytes);
			return longField.Value == -2226271756974174256L;
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x00044180 File Offset: 0x00042380
		private void ReadCoreContents()
		{
			this.bigBlockSize = this._header.BigBlockSize;
			ChainLoopDetector chainLoopDetector = this.GetChainLoopDetector();
			foreach (int batAt in this._header.BATArray)
			{
				this.ReadBAT(batAt, chainLoopDetector);
			}
			int num = this._header.BATCount - this._header.BATArray.Length;
			int num2 = this._header.XBATIndex;
			for (int j = 0; j < this._header.XBATCount; j++)
			{
				chainLoopDetector.Claim(num2);
				ByteBuffer blockAt = this.GetBlockAt(num2);
				BATBlock batblock = BATBlock.CreateBATBlock(this.bigBlockSize, blockAt);
				batblock.OurBlockIndex = num2;
				num2 = batblock.GetValueAt(this.bigBlockSize.GetXBATEntriesPerBlock());
				this._xbat_blocks.Add(batblock);
				int num3 = Math.Min(num, this.bigBlockSize.GetXBATEntriesPerBlock());
				for (int k = 0; k < num3; k++)
				{
					int valueAt = batblock.GetValueAt(k);
					if (valueAt == -1 || valueAt == -2)
					{
						break;
					}
					this.ReadBAT(valueAt, chainLoopDetector);
				}
				num -= num3;
			}
			this._property_table = new NPropertyTable(this._header, this);
			List<BATBlock> list = new List<BATBlock>();
			this._mini_store = new NPOIFSMiniStore(this, this._property_table.Root, list, this._header);
			num2 = this._header.SBATStart;
			for (int l = 0; l < this._header.SBATCount; l++)
			{
				chainLoopDetector.Claim(num2);
				ByteBuffer blockAt2 = this.GetBlockAt(num2);
				BATBlock batblock2 = BATBlock.CreateBATBlock(this.bigBlockSize, blockAt2);
				batblock2.OurBlockIndex = num2;
				list.Add(batblock2);
				num2 = this.GetNextBlock(num2);
			}
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x00044344 File Offset: 0x00042544
		private void ReadBAT(int batAt, ChainLoopDetector loopDetector)
		{
			loopDetector.Claim(batAt);
			ByteBuffer blockAt = this.GetBlockAt(batAt);
			BATBlock batblock = BATBlock.CreateBATBlock(this.bigBlockSize, blockAt);
			batblock.OurBlockIndex = batAt;
			this._bat_blocks.Add(batblock);
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x00044380 File Offset: 0x00042580
		private BATBlock CreateBAT(int offset, bool isBAT)
		{
			BATBlock batblock = BATBlock.CreateEmptyBATBlock(this.bigBlockSize, !isBAT);
			batblock.OurBlockIndex = offset;
			ByteBuffer src = ByteBuffer.CreateBuffer(this.bigBlockSize.GetBigBlockSize());
			int num = (1 + offset) * this.bigBlockSize.GetBigBlockSize();
			this._data.Write(src, (long)num);
			return batblock;
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x000443D4 File Offset: 0x000425D4
		public override ByteBuffer GetBlockAt(int offset)
		{
			long position = (long)((offset + 1) * this.bigBlockSize.GetBigBlockSize());
			ByteBuffer result;
			try
			{
				result = this._data.Read(this.bigBlockSize.GetBigBlockSize(), position);
			}
			catch (IndexOutOfRangeException ex)
			{
				throw new IndexOutOfRangeException(string.Concat(new object[]
				{
					"Block ",
					offset,
					" not found - ",
					ex
				}));
			}
			return result;
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x00044450 File Offset: 0x00042650
		public override ByteBuffer CreateBlockIfNeeded(int offset)
		{
			ByteBuffer blockAt;
			try
			{
				blockAt = this.GetBlockAt(offset);
			}
			catch (IndexOutOfRangeException)
			{
				long position = (long)((offset + 1) * this.bigBlockSize.GetBigBlockSize());
				ByteBuffer src = ByteBuffer.CreateBuffer(this.GetBigBlockSize());
				this._data.Write(src, position);
				blockAt = this.GetBlockAt(offset);
			}
			return blockAt;
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x000444B0 File Offset: 0x000426B0
		public override BATBlockAndIndex GetBATBlockAndIndex(int offset)
		{
			return BATBlock.GetBATBlockAndIndex(offset, this._header, this._bat_blocks);
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x000444C4 File Offset: 0x000426C4
		public override int GetNextBlock(int offset)
		{
			BATBlockAndIndex batblockAndIndex = this.GetBATBlockAndIndex(offset);
			return batblockAndIndex.Block.GetValueAt(batblockAndIndex.Index);
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x000444EC File Offset: 0x000426EC
		public override void SetNextBlock(int offset, int nextBlock)
		{
			BATBlockAndIndex batblockAndIndex = this.GetBATBlockAndIndex(offset);
			batblockAndIndex.Block.SetValueAt(batblockAndIndex.Index, nextBlock);
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x00044514 File Offset: 0x00042714
		public override int GetFreeBlock()
		{
			int batentriesPerBlock = this.bigBlockSize.GetBATEntriesPerBlock();
			int num = 0;
			foreach (BATBlock batblock in this._bat_blocks)
			{
				if (batblock.HasFreeSectors)
				{
					for (int i = 0; i < batentriesPerBlock; i++)
					{
						int valueAt = batblock.GetValueAt(i);
						if (valueAt == -1)
						{
							return num + i;
						}
					}
				}
				num += batentriesPerBlock;
			}
			BATBlock batblock2 = this.CreateBAT(num, true);
			batblock2.SetValueAt(0, -3);
			this._bat_blocks.Add(batblock2);
			if (this._header.BATCount >= 109)
			{
				BATBlock batblock3 = null;
				foreach (BATBlock batblock4 in this._xbat_blocks)
				{
					if (batblock4.HasFreeSectors)
					{
						batblock3 = batblock4;
						break;
					}
				}
				if (batblock3 == null)
				{
					batblock3 = this.CreateBAT(num + 1, false);
					batblock3.SetValueAt(0, num);
					batblock2.SetValueAt(1, -4);
					num++;
					if (this._xbat_blocks.Count == 0)
					{
						this._header.XBATStart = num;
					}
					else
					{
						this._xbat_blocks[this._xbat_blocks.Count - 1].SetValueAt(this.bigBlockSize.GetXBATEntriesPerBlock(), num);
					}
					this._xbat_blocks.Add(batblock3);
					this._header.XBATCount = this._xbat_blocks.Count;
				}
				else
				{
					for (int j = 0; j < this.bigBlockSize.GetXBATEntriesPerBlock(); j++)
					{
						if (batblock3.GetValueAt(j) == -1)
						{
							batblock3.SetValueAt(j, num);
							break;
						}
					}
				}
			}
			else
			{
				int[] array = new int[this._header.BATCount + 1];
				Array.Copy(this._header.BATArray, 0, array, 0, array.Length - 1);
				array[array.Length - 1] = num;
				this._header.BATArray = array;
			}
			this._header.BATCount = this._bat_blocks.Count;
			return num + 1;
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x060012F0 RID: 4848 RVA: 0x0004474C File Offset: 0x0004294C
		protected internal long Size
		{
			get
			{
				return this._data.Size;
			}
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x00044759 File Offset: 0x00042959
		public override ChainLoopDetector GetChainLoopDetector()
		{
			return new ChainLoopDetector(this._data.Size, this);
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x060012F2 RID: 4850 RVA: 0x0004476C File Offset: 0x0004296C
		public NPropertyTable PropertyTable
		{
			get
			{
				return this._property_table;
			}
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x00044774 File Offset: 0x00042974
		public NPOIFSMiniStore GetMiniStore()
		{
			return this._mini_store;
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x0004477C File Offset: 0x0004297C
		public void AddDocument(NPOIFSDocument document)
		{
			this._property_table.AddProperty(document.DocumentProperty);
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x0004478F File Offset: 0x0004298F
		public void AddDirectory(DirectoryProperty directory)
		{
			this._property_table.AddProperty(directory);
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x0004479D File Offset: 0x0004299D
		public DocumentEntry CreateDocument(Stream stream, string name)
		{
			return this.Root.CreateDocument(name, stream);
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x000447AC File Offset: 0x000429AC
		public DocumentEntry CreateDocument(string name, int size, POIFSWriterListener writer)
		{
			return this.Root.CreateDocument(name, size, writer);
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x000447BC File Offset: 0x000429BC
		public DirectoryEntry CreateDirectory(string name)
		{
			return this.Root.CreateDirectory(name);
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x000447CA File Offset: 0x000429CA
		public void WriteFileSystem()
		{
			if (!(this._data is FileBackedDataSource))
			{
				throw new ArgumentException("POIFS opened from an inputstream, so WriteFilesystem() may not be called. Use WriteFilesystem(OutputStream) instead");
			}
			this.syncWithDataSource();
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x000447EA File Offset: 0x000429EA
		public void WriteFileSystem(Stream stream)
		{
			this.syncWithDataSource();
			this._data.CopyTo(stream);
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x00044800 File Offset: 0x00042A00
		private void syncWithDataSource()
		{
			NPOIFSStream stream = new NPOIFSStream(this, this._header.PropertyStart);
			this._property_table.PreWrite();
			this._property_table.Write(stream);
			HeaderBlockWriter headerBlockWriter = new HeaderBlockWriter(this._header);
			headerBlockWriter.WriteBlock(this.GetBlockAt(-1));
			foreach (BATBlock batblock in this._bat_blocks)
			{
				ByteBuffer blockAt = this.GetBlockAt(batblock.OurBlockIndex);
				BlockAllocationTableWriter.WriteBlock(batblock, blockAt);
			}
			foreach (BATBlock batblock2 in this._xbat_blocks)
			{
				ByteBuffer blockAt2 = this.GetBlockAt(batblock2.OurBlockIndex);
				BlockAllocationTableWriter.WriteBlock(batblock2, blockAt2);
			}
			this._mini_store.SyncWithDataSource();
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x00044904 File Offset: 0x00042B04
		public void Close()
		{
			this._data.Close();
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x060012FD RID: 4861 RVA: 0x00044911 File Offset: 0x00042B11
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

		// Token: 0x060012FE RID: 4862 RVA: 0x00044939 File Offset: 0x00042B39
		public DocumentInputStream CreateDocumentInputStream(string documentName)
		{
			return this.Root.CreateDocumentInputStream(documentName);
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x00044948 File Offset: 0x00042B48
		public void Remove(EntryNode entry)
		{
			if (entry is DocumentEntry)
			{
				NPOIFSDocument npoifsdocument = new NPOIFSDocument((DocumentProperty)entry.Property, this);
				npoifsdocument.Free();
			}
			this._property_table.RemoveProperty(entry.Property);
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x00044988 File Offset: 0x00042B88
		protected object[] GetViewableArray()
		{
			if (this.PreferArray)
			{
				Array viewableArray = ((POIFSViewable)this.Root).ViewableArray;
				object[] array = new object[viewableArray.Length];
				for (int i = 0; i < viewableArray.Length; i++)
				{
					array[i] = viewableArray.GetValue(i);
				}
				return array;
			}
			return new object[0];
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x000449D8 File Offset: 0x00042BD8
		protected IEnumerator GetViewableIterator()
		{
			if (!this.PreferArray)
			{
				return ((POIFSViewable)this.Root).ViewableIterator;
			}
			return null;
		}

		// Token: 0x06001302 RID: 4866 RVA: 0x000449EF File Offset: 0x00042BEF
		protected string GetShortDescription()
		{
			return "POIFS FileSystem";
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x000449F6 File Offset: 0x00042BF6
		public int GetBigBlockSize()
		{
			return this.bigBlockSize.GetBigBlockSize();
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x00044A03 File Offset: 0x00042C03
		public POIFSBigBlockSize GetBigBlockSizeDetails()
		{
			return this.bigBlockSize;
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x00044A0B File Offset: 0x00042C0B
		public override int GetBlockStoreBlockSize()
		{
			return this.GetBigBlockSize();
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06001306 RID: 4870 RVA: 0x00044A13 File Offset: 0x00042C13
		public bool PreferArray
		{
			get
			{
				return ((POIFSViewable)this.Root).PreferArray;
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06001307 RID: 4871 RVA: 0x00044A20 File Offset: 0x00042C20
		public string ShortDescription
		{
			get
			{
				return this.GetShortDescription();
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06001308 RID: 4872 RVA: 0x00044A28 File Offset: 0x00042C28
		public Array ViewableArray
		{
			get
			{
				return this.GetViewableArray();
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06001309 RID: 4873 RVA: 0x00044A30 File Offset: 0x00042C30
		public IEnumerator ViewableIterator
		{
			get
			{
				return this.GetViewableIterator();
			}
		}

		// Token: 0x04000AB2 RID: 2738
		private static POILogger _logger = POILogFactory.GetLogger(typeof(NPOIFSFileSystem));

		// Token: 0x04000AB3 RID: 2739
		private NPOIFSMiniStore _mini_store;

		// Token: 0x04000AB4 RID: 2740
		private NPropertyTable _property_table;

		// Token: 0x04000AB5 RID: 2741
		private List<BATBlock> _xbat_blocks;

		// Token: 0x04000AB6 RID: 2742
		private List<BATBlock> _bat_blocks;

		// Token: 0x04000AB7 RID: 2743
		private HeaderBlock _header;

		// Token: 0x04000AB8 RID: 2744
		private DirectoryNode _root;

		// Token: 0x04000AB9 RID: 2745
		private DataSource _data;

		// Token: 0x04000ABA RID: 2746
		private POIFSBigBlockSize bigBlockSize = POIFSConstants.SMALLER_BIG_BLOCK_SIZE_DETAILS;
	}
}

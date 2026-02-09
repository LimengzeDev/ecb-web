using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using NPOI.POIFS.Dev;
using NPOI.POIFS.EventFileSystem;
using NPOI.POIFS.Properties;
using NPOI.Util;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000200 RID: 512
	public class NPOIFSDocument : POIFSViewable
	{
		// Token: 0x060012C7 RID: 4807 RVA: 0x0004394E File Offset: 0x00041B4E
		public NPOIFSDocument(DocumentNode document) : this((DocumentProperty)document.Property, ((DirectoryNode)document.Parent).NFileSystem)
		{
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x00043974 File Offset: 0x00041B74
		public NPOIFSDocument(DocumentProperty property, NPOIFSFileSystem filesystem)
		{
			this._property = property;
			this._filesystem = filesystem;
			if (property.Size < 4096)
			{
				this._stream = new NPOIFSStream(this._filesystem.GetMiniStore(), property.StartBlock);
				this._block_size = this._filesystem.GetMiniStore().GetBlockStoreBlockSize();
				return;
			}
			this._stream = new NPOIFSStream(this._filesystem, property.StartBlock);
			this._block_size = this._filesystem.GetBlockStoreBlockSize();
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x00043A00 File Offset: 0x00041C00
		public NPOIFSDocument(string name, NPOIFSFileSystem filesystem, Stream stream)
		{
			this._filesystem = filesystem;
			int size = this.Store(stream);
			this._property = new DocumentProperty(name, size);
			this._property.StartBlock = this._stream.GetStartBlock();
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x00043A48 File Offset: 0x00041C48
		private int Store(Stream inStream)
		{
			int num = 4096;
			if (inStream.Length < (long)num)
			{
				this._stream = new NPOIFSStream(this._filesystem.GetMiniStore());
				this._block_size = this._filesystem.GetMiniStore().GetBlockStoreBlockSize();
			}
			else
			{
				this._stream = new NPOIFSStream(this._filesystem);
				this._block_size = this._filesystem.GetBlockStoreBlockSize();
			}
			Stream outputStream = this._stream.GetOutputStream();
			byte[] array = new byte[1024];
			int num2 = 0;
			for (;;)
			{
				int num3 = inStream.Read(array, 0, array.Length);
				if (num3 <= 0)
				{
					break;
				}
				num2 += num3;
				outputStream.Write(array, 0, num3);
			}
			outputStream.Close();
			return num2;
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x00043AFC File Offset: 0x00041CFC
		public NPOIFSDocument(string name, int size, NPOIFSFileSystem filesystem, POIFSWriterListener Writer)
		{
			this._filesystem = filesystem;
			if (size < 4096)
			{
				this._stream = new NPOIFSStream(filesystem.GetMiniStore());
				this._block_size = this._filesystem.GetMiniStore().GetBlockStoreBlockSize();
			}
			else
			{
				this._stream = new NPOIFSStream(filesystem);
				this._block_size = this._filesystem.GetBlockStoreBlockSize();
			}
			Stream outputStream = this._stream.GetOutputStream();
			DocumentOutputStream stream = new DocumentOutputStream(outputStream, size);
			POIFSDocumentPath poifsdocumentPath = new POIFSDocumentPath(name.Split(new string[]
			{
				"\\\\"
			}, StringSplitOptions.RemoveEmptyEntries));
			string component = poifsdocumentPath.GetComponent(poifsdocumentPath.Length - 1);
			POIFSWriterEvent @event = new POIFSWriterEvent(stream, poifsdocumentPath, component, size);
			Writer.ProcessPOIFSWriterEvent(@event);
			outputStream.Close();
			this._property = new DocumentProperty(name, size);
			this._property.StartBlock = this._stream.GetStartBlock();
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x00043BE4 File Offset: 0x00041DE4
		internal void Free()
		{
			this._stream.Free();
			this._property.StartBlock = -2;
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x060012CD RID: 4813 RVA: 0x00043BFE File Offset: 0x00041DFE
		internal NPOIFSFileSystem FileSystem
		{
			get
			{
				return this._filesystem;
			}
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x00043C06 File Offset: 0x00041E06
		public int GetDocumentBlockSize()
		{
			return this._block_size;
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x00043C10 File Offset: 0x00041E10
		public IEnumerator<ByteBuffer> GetBlockIterator()
		{
			if (this.Size > 0)
			{
				return this._stream.GetBlockIterator();
			}
			List<ByteBuffer> list = new List<ByteBuffer>();
			return list.GetEnumerator();
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x060012D0 RID: 4816 RVA: 0x00043C43 File Offset: 0x00041E43
		public int Size
		{
			get
			{
				return this._property.Size;
			}
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x00043C50 File Offset: 0x00041E50
		public void ReplaceContents(Stream stream)
		{
			this.Free();
			int size = this.Store(stream);
			this._property.StartBlock = this._stream.GetStartBlock();
			this._property.UpdateSize(size);
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x060012D2 RID: 4818 RVA: 0x00043C8D File Offset: 0x00041E8D
		public DocumentProperty DocumentProperty
		{
			get
			{
				return this._property;
			}
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x00043C98 File Offset: 0x00041E98
		protected object[] GetViewableArray()
		{
			object[] array = new object[1];
			string text;
			try
			{
				if (this.Size > 0)
				{
					byte[] array2 = new byte[this.Size];
					int num = 0;
					foreach (ByteBuffer byteBuffer in this._stream)
					{
						int num2 = Math.Min(this._block_size, array2.Length - num);
						byteBuffer.Read(array2, num, num2);
						num += num2;
					}
					MemoryStream memoryStream = new MemoryStream();
					HexDump.Dump(array2, 0L, memoryStream, 0);
					text = memoryStream.ToString();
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

		// Token: 0x060012D4 RID: 4820 RVA: 0x00043D68 File Offset: 0x00041F68
		protected IEnumerator GetViewableIterator()
		{
			return null;
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x00043D6C File Offset: 0x00041F6C
		protected string GetShortDescription()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Document: \"").Append(this._property.Name).Append("\"");
			stringBuilder.Append(" size = ").Append(this.Size);
			return stringBuilder.ToString();
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x060012D6 RID: 4822 RVA: 0x00043DC2 File Offset: 0x00041FC2
		public bool PreferArray
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x060012D7 RID: 4823 RVA: 0x00043DC5 File Offset: 0x00041FC5
		public string ShortDescription
		{
			get
			{
				return this.GetShortDescription();
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x060012D8 RID: 4824 RVA: 0x00043DCD File Offset: 0x00041FCD
		public Array ViewableArray
		{
			get
			{
				return this.GetViewableArray();
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x060012D9 RID: 4825 RVA: 0x00043DD5 File Offset: 0x00041FD5
		public IEnumerator ViewableIterator
		{
			get
			{
				return this.GetViewableIterator();
			}
		}

		// Token: 0x04000AAE RID: 2734
		private DocumentProperty _property;

		// Token: 0x04000AAF RID: 2735
		private NPOIFSFileSystem _filesystem;

		// Token: 0x04000AB0 RID: 2736
		private NPOIFSStream _stream;

		// Token: 0x04000AB1 RID: 2737
		private int _block_size;
	}
}

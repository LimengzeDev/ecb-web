using System;
using System.IO;
using NPOI.POIFS.Properties;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000084 RID: 132
	public class NDocumentOutputStream : MemoryStream
	{
		// Token: 0x0600034A RID: 842 RVA: 0x0000CDBC File Offset: 0x0000AFBC
		public NDocumentOutputStream(DocumentEntry document)
		{
			if (!(document is DocumentNode))
			{
				throw new IOException("Cannot open internal document storage, " + document + " not a Document Node");
			}
			this._document_size = 0;
			this._closed = false;
			this._property = (DocumentProperty)((DocumentNode)document).Property;
			this._document = new NPOIFSDocument((DocumentNode)document);
			this._document.Free();
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0000CE40 File Offset: 0x0000B040
		public NDocumentOutputStream(DirectoryEntry parent, string name)
		{
			if (!(parent is DirectoryNode))
			{
				throw new IOException("Cannot open internal directory storage, " + parent + " not a Directory Node");
			}
			this._document_size = 0;
			this._closed = false;
			DocumentEntry documentEntry = parent.CreateDocument(name, new MemoryStream(new byte[0]));
			this._property = (DocumentProperty)((DocumentNode)documentEntry).Property;
			this._document = new NPOIFSDocument((DocumentNode)documentEntry);
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0000CEC9 File Offset: 0x0000B0C9
		private void dieIfClosed()
		{
			if (this._closed)
			{
				throw new IOException("cannot perform requested operation on a closed stream");
			}
		}

		// Token: 0x0600034D RID: 845 RVA: 0x0000CEE0 File Offset: 0x0000B0E0
		private void CheckBufferSize()
		{
			if (this._buffer.Length > 4096L)
			{
				byte[] array = this._buffer.ToArray();
				this._buffer = null;
				this.Write(array, 0, array.Length);
			}
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0000CF20 File Offset: 0x0000B120
		public void Write(int b)
		{
			this.dieIfClosed();
			if (this._buffer != null)
			{
				this._buffer.WriteByte((byte)b);
				this.CheckBufferSize();
				return;
			}
			this.Write(new byte[]
			{
				(byte)b
			});
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0000CF62 File Offset: 0x0000B162
		public void Write(byte[] b)
		{
			this.dieIfClosed();
			if (this._buffer != null)
			{
				this._buffer.Write(b, 0, b.Length);
				this.CheckBufferSize();
				return;
			}
			this.Write(b, 0, b.Length);
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0000CF94 File Offset: 0x0000B194
		public override void Write(byte[] b, int off, int len)
		{
			this.dieIfClosed();
			if (this._buffer != null)
			{
				this._buffer.Write(b, off, len);
				this.CheckBufferSize();
				return;
			}
			if (this._stream == null)
			{
				this._stream = new NPOIFSStream(this._document.FileSystem);
				this._stream_output = this._stream.GetOutputStream();
			}
			this._stream_output.Write(b, off, len);
			this._document_size += len;
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0000D010 File Offset: 0x0000B210
		public new void Close()
		{
			if (this._buffer != null)
			{
				this._document.ReplaceContents(new MemoryStream(this._buffer.ToArray()));
			}
			else
			{
				this._stream_output.Close();
				this._property.UpdateSize(this._document_size);
				this._property.StartBlock = this._stream.GetStartBlock();
			}
			this._closed = true;
		}

		// Token: 0x040002EF RID: 751
		private int _document_size;

		// Token: 0x040002F0 RID: 752
		private bool _closed;

		// Token: 0x040002F1 RID: 753
		private NPOIFSDocument _document;

		// Token: 0x040002F2 RID: 754
		private DocumentProperty _property;

		// Token: 0x040002F3 RID: 755
		private MemoryStream _buffer = new MemoryStream(4096);

		// Token: 0x040002F4 RID: 756
		private NPOIFSStream _stream;

		// Token: 0x040002F5 RID: 757
		private Stream _stream_output;
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using NPOI.POIFS.Properties;
using NPOI.Util;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x020001FE RID: 510
	public class NDocumentInputStream : DocumentInputStream
	{
		// Token: 0x060012AA RID: 4778 RVA: 0x00043304 File Offset: 0x00041504
		public NDocumentInputStream(DocumentEntry document)
		{
			if (!(document is DocumentNode))
			{
				throw new IOException("Cannot open internal document storage, " + document + " not a Document Node");
			}
			this._current_offset = 0;
			this._current_block_count = 0;
			this._marked_offset = 0;
			this._marked_offset_count = 0;
			this._document_size = document.Size;
			this._closed = false;
			DocumentNode documentNode = (DocumentNode)document;
			DocumentProperty property = (DocumentProperty)documentNode.Property;
			this._document = new NPOIFSDocument(property, ((DirectoryNode)documentNode.Parent).NFileSystem);
			this._data = this._document.GetBlockIterator();
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x000433A4 File Offset: 0x000415A4
		public NDocumentInputStream(NPOIFSDocument document)
		{
			this._current_offset = 0;
			this._current_block_count = 0;
			this._marked_offset = 0;
			this._marked_offset_count = 0;
			this._document_size = document.Size;
			this._closed = false;
			this._document = document;
			this._data = this._document.GetBlockIterator();
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x000433FE File Offset: 0x000415FE
		public override int Available()
		{
			if (this._closed)
			{
				throw new InvalidOperationException("cannot perform requested operation on a closed stream");
			}
			return this._document_size - this._current_offset;
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x00043420 File Offset: 0x00041620
		public override void Close()
		{
			this._closed = true;
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x00043429 File Offset: 0x00041629
		public override void Mark(int ignoredReadlimit)
		{
			this._marked_offset = this._current_offset;
			this._marked_offset_count = Math.Max(0, this._current_block_count - 1);
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x0004344C File Offset: 0x0004164C
		public override int Read()
		{
			this.DieIfClosed();
			if (this.atEOD())
			{
				return DocumentInputStream.EOF;
			}
			byte[] array = new byte[1];
			int num = this.Read(array, 0, 1);
			if (num < 0)
			{
				return num;
			}
			if (array[0] < 0)
			{
				return (int)array[0] + 256;
			}
			return (int)array[0];
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x00043498 File Offset: 0x00041698
		public override int Read(byte[] b, int off, int len)
		{
			this.DieIfClosed();
			if (b == null)
			{
				throw new ArgumentException("buffer must not be null");
			}
			if (off < 0 || len < 0 || b.Length < off + len)
			{
				throw new IndexOutOfRangeException("can't read past buffer boundaries");
			}
			if (len == 0)
			{
				return 0;
			}
			if (this.atEOD())
			{
				return DocumentInputStream.EOF;
			}
			int num = Math.Min(this.Available(), len);
			this.ReadFully(b, off, num);
			return num;
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x00043500 File Offset: 0x00041700
		public override void Reset()
		{
			if (this._marked_offset == 0 && this._marked_offset_count == 0)
			{
				this._current_block_count = this._marked_offset_count;
				this._current_offset = this._marked_offset;
				this._data = this._document.GetBlockIterator();
				this._buffer = null;
				return;
			}
			this._data = this._document.GetBlockIterator();
			this._current_offset = 0;
			for (int i = 0; i < this._marked_offset_count; i++)
			{
				this._data.MoveNext();
				this._buffer = this._data.Current;
				this._current_offset += this._buffer.Remain;
			}
			this._current_block_count = this._marked_offset_count;
			if (this._current_offset != this._marked_offset)
			{
				this._data.MoveNext();
				this._buffer = this._data.Current;
				this._current_block_count++;
				int num = this._marked_offset - this._current_offset;
				this._buffer.Position = this._buffer.Position + num;
			}
			this._current_offset = this._marked_offset;
		}

		// Token: 0x060012B2 RID: 4786 RVA: 0x00043624 File Offset: 0x00041824
		public override long Skip(long n)
		{
			this.DieIfClosed();
			if (n < 0L)
			{
				return 0L;
			}
			int num = this._current_offset + (int)n;
			if (num < this._current_offset)
			{
				num = this._document_size;
			}
			else if (num > this._document_size)
			{
				num = this._document_size;
			}
			long num2 = (long)(num - this._current_offset);
			byte[] buf = new byte[(int)num2];
			this.ReadFully(buf);
			return num2;
		}

		// Token: 0x060012B3 RID: 4787 RVA: 0x00043685 File Offset: 0x00041885
		private void DieIfClosed()
		{
			if (this._closed)
			{
				throw new IOException("cannot perform requested operation on a closed stream");
			}
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x0004369A File Offset: 0x0004189A
		private bool atEOD()
		{
			return this._current_offset == this._document_size;
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x000436AC File Offset: 0x000418AC
		private void CheckAvaliable(int requestedSize)
		{
			if (this._closed)
			{
				throw new InvalidOperationException("cannot perform requested operation on a closed stream");
			}
			if (requestedSize > this._document_size - this._current_offset)
			{
				throw new Exception(string.Concat(new object[]
				{
					"Buffer underrun - requested ",
					requestedSize,
					" bytes but ",
					this._document_size - this._current_offset,
					" was available"
				}));
			}
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x00043728 File Offset: 0x00041928
		public override void ReadFully(byte[] buf, int off, int len)
		{
			this.CheckAvaliable(len);
			int num;
			for (int i = 0; i < len; i += num)
			{
				if (this._buffer == null || this._buffer.Remain == 0)
				{
					this._current_block_count++;
					this._data.MoveNext();
					this._buffer = this._data.Current;
				}
				num = Math.Min(len - i, this._buffer.Remain);
				this._buffer.Read(buf, off + i, num);
				this._current_offset += num;
			}
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x000437BB File Offset: 0x000419BB
		public override int ReadByte()
		{
			return this.ReadUByte();
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x000437C3 File Offset: 0x000419C3
		public override double ReadDouble()
		{
			return BitConverter.Int64BitsToDouble(this.ReadLong());
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x000437D0 File Offset: 0x000419D0
		public override long ReadLong()
		{
			this.CheckAvaliable(DocumentInputStream.SIZE_LONG);
			byte[] array = new byte[DocumentInputStream.SIZE_LONG];
			this.ReadFully(array, 0, DocumentInputStream.SIZE_LONG);
			return LittleEndian.GetLong(array, 0);
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x00043807 File Offset: 0x00041A07
		public override void ReadFully(byte[] buf)
		{
			this.ReadFully(buf, 0, buf.Length);
		}

		// Token: 0x060012BB RID: 4795 RVA: 0x00043814 File Offset: 0x00041A14
		public override short ReadShort()
		{
			this.CheckAvaliable(DocumentInputStream.SIZE_SHORT);
			byte[] array = new byte[DocumentInputStream.SIZE_SHORT];
			this.ReadFully(array, 0, DocumentInputStream.SIZE_SHORT);
			return LittleEndian.GetShort(array);
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x0004384C File Offset: 0x00041A4C
		public override int ReadInt()
		{
			this.CheckAvaliable(DocumentInputStream.SIZE_INT);
			byte[] array = new byte[DocumentInputStream.SIZE_INT];
			this.ReadFully(array, 0, DocumentInputStream.SIZE_INT);
			return LittleEndian.GetInt(array);
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x00043884 File Offset: 0x00041A84
		public override int ReadUShort()
		{
			this.CheckAvaliable(DocumentInputStream.SIZE_SHORT);
			byte[] array = new byte[DocumentInputStream.SIZE_SHORT];
			this.ReadFully(array, 0, DocumentInputStream.SIZE_SHORT);
			return LittleEndian.GetUShort(array);
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x000438BC File Offset: 0x00041ABC
		public override int ReadUByte()
		{
			this.CheckAvaliable(1);
			byte[] array = new byte[1];
			this.ReadFully(array, 0, 1);
			if (array[0] >= 0)
			{
				return (int)array[0];
			}
			return (int)array[0] + 256;
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x060012BF RID: 4799 RVA: 0x000438F3 File Offset: 0x00041AF3
		public override long Length
		{
			get
			{
				if (this._closed)
				{
					throw new InvalidOperationException("cannot perform requested operation on a closed stream");
				}
				return (long)this._document_size;
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x060012C0 RID: 4800 RVA: 0x0004390F File Offset: 0x00041B0F
		// (set) Token: 0x060012C1 RID: 4801 RVA: 0x0004392B File Offset: 0x00041B2B
		public override long Position
		{
			get
			{
				if (this._closed)
				{
					throw new InvalidOperationException("cannot perform requested operation on a closed stream");
				}
				return (long)this._current_offset;
			}
			set
			{
				this._current_offset = (int)value;
			}
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x00043935 File Offset: 0x00041B35
		public override long Seek(long offset, SeekOrigin origin)
		{
			if (offset == 0L)
			{
				this.Reset();
			}
			else
			{
				this.Mark((int)offset);
			}
			return 0L;
		}

		// Token: 0x04000AA5 RID: 2725
		private int _current_offset;

		// Token: 0x04000AA6 RID: 2726
		private int _current_block_count;

		// Token: 0x04000AA7 RID: 2727
		private int _marked_offset;

		// Token: 0x04000AA8 RID: 2728
		private int _marked_offset_count;

		// Token: 0x04000AA9 RID: 2729
		private int _document_size;

		// Token: 0x04000AAA RID: 2730
		private bool _closed;

		// Token: 0x04000AAB RID: 2731
		private NPOIFSDocument _document;

		// Token: 0x04000AAC RID: 2732
		private IEnumerator<ByteBuffer> _data;

		// Token: 0x04000AAD RID: 2733
		private ByteBuffer _buffer;
	}
}

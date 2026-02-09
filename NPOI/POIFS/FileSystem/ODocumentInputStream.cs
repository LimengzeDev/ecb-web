using System;
using System.IO;
using NPOI.POIFS.Storage;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000206 RID: 518
	public class ODocumentInputStream : DocumentInputStream
	{
		// Token: 0x0600132D RID: 4909 RVA: 0x000452EC File Offset: 0x000434EC
		public ODocumentInputStream(DocumentEntry document)
		{
			if (!(document is DocumentNode))
			{
				throw new IOException("Cannot open internal document storage");
			}
			DocumentNode documentNode = (DocumentNode)document;
			if (documentNode.Document == null)
			{
				throw new IOException("Cannot open internal document storage");
			}
			this._current_offset = 0L;
			this._marked_offset = 0L;
			this._document_size = document.Size;
			this._closed = false;
			this._document = documentNode.Document;
			this._currentBlock = this.GetDataInputBlock(0L);
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x0600132E RID: 4910 RVA: 0x00045369 File Offset: 0x00043569
		public override long Length
		{
			get
			{
				return (long)this._document_size;
			}
		}

		// Token: 0x0600132F RID: 4911 RVA: 0x00045372 File Offset: 0x00043572
		public ODocumentInputStream(POIFSDocument document)
		{
			this._current_offset = 0L;
			this._marked_offset = 0L;
			this._document_size = document.Size;
			this._closed = false;
			this._document = document;
			this._currentBlock = this.GetDataInputBlock(0L);
		}

		// Token: 0x06001330 RID: 4912 RVA: 0x000453B2 File Offset: 0x000435B2
		public override int Available()
		{
			if (this._closed)
			{
				throw new InvalidOperationException("cannot perform requested operation on a closed stream");
			}
			return this._document_size - (int)this._current_offset;
		}

		// Token: 0x06001331 RID: 4913 RVA: 0x000453D5 File Offset: 0x000435D5
		public override void Close()
		{
			this._closed = true;
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x000453DE File Offset: 0x000435DE
		public override void Mark(int ignoredReadlimit)
		{
			this._marked_offset = this._current_offset;
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x000453EC File Offset: 0x000435EC
		private DataInputBlock GetDataInputBlock(long offset)
		{
			return this._document.GetDataInputBlock((int)offset);
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x000453FC File Offset: 0x000435FC
		public override int Read()
		{
			this.dieIfClosed();
			if (this.atEOD())
			{
				return DocumentInputStream.EOF;
			}
			int result = this._currentBlock.ReadUByte();
			this._current_offset += 1L;
			if (this._currentBlock.Available() < 1)
			{
				this._currentBlock = this.GetDataInputBlock(this._current_offset);
			}
			return result;
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x0004545C File Offset: 0x0004365C
		public override int Read(byte[] b, int off, int len)
		{
			this.dieIfClosed();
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

		// Token: 0x06001336 RID: 4918 RVA: 0x000454C2 File Offset: 0x000436C2
		public override void Reset()
		{
			this._current_offset = this._marked_offset;
			this._currentBlock = this.GetDataInputBlock(this._current_offset);
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x000454E4 File Offset: 0x000436E4
		public override long Skip(long n)
		{
			this.dieIfClosed();
			if (n < 0L)
			{
				return 0L;
			}
			long num = this._current_offset + (long)((int)n);
			if (num < this._current_offset)
			{
				num = (long)this._document_size;
			}
			else if (num > (long)this._document_size)
			{
				num = (long)this._document_size;
			}
			long result = num - this._current_offset;
			this._current_offset = num;
			this._currentBlock = this.GetDataInputBlock(this._current_offset);
			return result;
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x00045552 File Offset: 0x00043752
		private void dieIfClosed()
		{
			if (this._closed)
			{
				throw new IOException("cannot perform requested operation on a closed stream");
			}
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x00045567 File Offset: 0x00043767
		private bool atEOD()
		{
			return this._current_offset == (long)this._document_size;
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x00045578 File Offset: 0x00043778
		private void CheckAvaliable(int requestedSize)
		{
			if (this._closed)
			{
				throw new InvalidOperationException("cannot perform requested operation on a closed stream");
			}
			if ((long)requestedSize > (long)this._document_size - this._current_offset)
			{
				throw new Exception(string.Concat(new object[]
				{
					"Buffer underrun - requested ",
					requestedSize,
					" bytes but ",
					(long)this._document_size - this._current_offset,
					" was available"
				}));
			}
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x000455F4 File Offset: 0x000437F4
		public override int ReadByte()
		{
			return this.ReadUByte();
		}

		// Token: 0x0600133C RID: 4924 RVA: 0x000455FC File Offset: 0x000437FC
		public override double ReadDouble()
		{
			return BitConverter.Int64BitsToDouble(this.ReadLong());
		}

		// Token: 0x0600133D RID: 4925 RVA: 0x00045609 File Offset: 0x00043809
		public override short ReadShort()
		{
			return (short)this.ReadUShort();
		}

		// Token: 0x0600133E RID: 4926 RVA: 0x00045614 File Offset: 0x00043814
		public override void ReadFully(byte[] buf, int off, int len)
		{
			this.CheckAvaliable(len);
			int num = this._currentBlock.Available();
			if (num > len)
			{
				this._currentBlock.ReadFully(buf, off, len);
				this._current_offset += (long)len;
				return;
			}
			int i = len;
			int num2 = off;
			while (i > 0)
			{
				bool flag = i >= num;
				int num3;
				if (flag)
				{
					num3 = num;
				}
				else
				{
					num3 = i;
				}
				this._currentBlock.ReadFully(buf, num2, num3);
				i -= num3;
				num2 += num3;
				this._current_offset += (long)num3;
				if (flag)
				{
					if (this._current_offset == (long)this._document_size)
					{
						if (i > 0)
						{
							throw new InvalidOperationException("reached end of document stream unexpectedly");
						}
						this._currentBlock = null;
						return;
					}
					else
					{
						this._currentBlock = this.GetDataInputBlock(this._current_offset);
						num = this._currentBlock.Available();
					}
				}
			}
		}

		// Token: 0x0600133F RID: 4927 RVA: 0x000456EC File Offset: 0x000438EC
		public override long ReadLong()
		{
			this.CheckAvaliable(DocumentInputStream.SIZE_LONG);
			int num = this._currentBlock.Available();
			long result;
			if (num > DocumentInputStream.SIZE_LONG)
			{
				result = this._currentBlock.ReadLongLE();
			}
			else
			{
				DataInputBlock dataInputBlock = this.GetDataInputBlock(this._current_offset + (long)num);
				if (num == DocumentInputStream.SIZE_LONG)
				{
					result = this._currentBlock.ReadLongLE();
				}
				else
				{
					result = dataInputBlock.ReadLongLE(this._currentBlock, num);
				}
				this._currentBlock = dataInputBlock;
			}
			this._current_offset += (long)DocumentInputStream.SIZE_LONG;
			return result;
		}

		// Token: 0x06001340 RID: 4928 RVA: 0x00045778 File Offset: 0x00043978
		public override int ReadInt()
		{
			this.CheckAvaliable(DocumentInputStream.SIZE_INT);
			int num = this._currentBlock.Available();
			int result;
			if (num > DocumentInputStream.SIZE_INT)
			{
				result = this._currentBlock.ReadIntLE();
			}
			else
			{
				DataInputBlock dataInputBlock = this.GetDataInputBlock(this._current_offset + (long)num);
				if (num == DocumentInputStream.SIZE_INT)
				{
					result = this._currentBlock.ReadIntLE();
				}
				else
				{
					result = dataInputBlock.ReadIntLE(this._currentBlock, num);
				}
				this._currentBlock = dataInputBlock;
			}
			this._current_offset += (long)DocumentInputStream.SIZE_INT;
			return result;
		}

		// Token: 0x06001341 RID: 4929 RVA: 0x00045804 File Offset: 0x00043A04
		public override int ReadUShort()
		{
			this.CheckAvaliable(DocumentInputStream.SIZE_SHORT);
			int num = this._currentBlock.Available();
			int result;
			if (num > DocumentInputStream.SIZE_SHORT)
			{
				result = this._currentBlock.ReadUshortLE();
			}
			else
			{
				DataInputBlock dataInputBlock = this.GetDataInputBlock(this._current_offset + (long)num);
				if (num == DocumentInputStream.SIZE_SHORT)
				{
					result = this._currentBlock.ReadUshortLE();
				}
				else
				{
					result = dataInputBlock.ReadUshortLE(this._currentBlock);
				}
				this._currentBlock = dataInputBlock;
			}
			this._current_offset += (long)DocumentInputStream.SIZE_SHORT;
			return result;
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x0004588C File Offset: 0x00043A8C
		public override int ReadUByte()
		{
			this.CheckAvaliable(1);
			int result = this._currentBlock.ReadUByte();
			this._current_offset += 1L;
			if (this._currentBlock.Available() < 1)
			{
				this._currentBlock = this.GetDataInputBlock(this._current_offset);
			}
			return result;
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x000458DC File Offset: 0x00043ADC
		public override long Seek(long offset, SeekOrigin origin)
		{
			if (origin == SeekOrigin.Current)
			{
				if (this._current_offset + offset >= this.Length || this._current_offset + offset < 0L)
				{
					throw new ArgumentException("invalid offset");
				}
				this._current_offset += (long)((int)offset);
			}
			else if (origin == SeekOrigin.Begin)
			{
				if (offset >= this.Length || offset < 0L)
				{
					throw new ArgumentException("invalid offset");
				}
				this._current_offset = offset;
			}
			else if (origin == SeekOrigin.End)
			{
				if (this.Length + offset >= this.Length || this.Length + offset < 0L)
				{
					throw new ArgumentException("invalid offset");
				}
				this._current_offset = this.Length + offset;
			}
			return this._current_offset;
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06001344 RID: 4932 RVA: 0x0004598A File Offset: 0x00043B8A
		// (set) Token: 0x06001345 RID: 4933 RVA: 0x000459A5 File Offset: 0x00043BA5
		public override long Position
		{
			get
			{
				if (this._closed)
				{
					throw new InvalidOperationException("cannot perform requested operation on a closed stream");
				}
				return this._current_offset;
			}
			set
			{
				this._current_offset = (long)((int)value);
			}
		}

		// Token: 0x04000ACD RID: 2765
		private long _current_offset;

		// Token: 0x04000ACE RID: 2766
		private long _marked_offset;

		// Token: 0x04000ACF RID: 2767
		private int _document_size;

		// Token: 0x04000AD0 RID: 2768
		private bool _closed;

		// Token: 0x04000AD1 RID: 2769
		private POIFSDocument _document;

		// Token: 0x04000AD2 RID: 2770
		private DataInputBlock _currentBlock;
	}
}

using System;
using System.IO;
using NPOI.Util;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x020001FC RID: 508
	public class DocumentInputStream : ByteArrayInputStream, ILittleEndianInput
	{
		// Token: 0x06001287 RID: 4743 RVA: 0x00043049 File Offset: 0x00041249
		protected DocumentInputStream()
		{
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x00043054 File Offset: 0x00041254
		public DocumentInputStream(DocumentEntry document)
		{
			if (!(document is DocumentNode))
			{
				throw new IOException("Cannot open internal document storage");
			}
			DocumentNode documentNode = (DocumentNode)document;
			DirectoryNode directoryNode = (DirectoryNode)document.Parent;
			if (documentNode.Document != null)
			{
				this.delegate1 = new ODocumentInputStream(document);
				return;
			}
			if (directoryNode.FileSystem != null)
			{
				this.delegate1 = new ODocumentInputStream(document);
				return;
			}
			if (directoryNode.NFileSystem != null)
			{
				this.delegate1 = new NDocumentInputStream(document);
				return;
			}
			throw new IOException("No FileSystem bound on the parent, can't read contents");
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x000430D6 File Offset: 0x000412D6
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.delegate1.Seek(offset, origin);
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x0600128A RID: 4746 RVA: 0x000430E5 File Offset: 0x000412E5
		public override long Length
		{
			get
			{
				return this.delegate1.Length;
			}
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x0600128B RID: 4747 RVA: 0x000430F2 File Offset: 0x000412F2
		// (set) Token: 0x0600128C RID: 4748 RVA: 0x000430FF File Offset: 0x000412FF
		public override long Position
		{
			get
			{
				return this.delegate1.Position;
			}
			set
			{
				this.delegate1.Position = value;
			}
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x0004310D File Offset: 0x0004130D
		public DocumentInputStream(POIFSDocument document)
		{
			this.delegate1 = new ODocumentInputStream(document);
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x00043121 File Offset: 0x00041321
		public DocumentInputStream(NPOIFSDocument document)
		{
			this.delegate1 = new NDocumentInputStream(document);
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x00043135 File Offset: 0x00041335
		public override int Available()
		{
			return this.delegate1.Available();
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x00043142 File Offset: 0x00041342
		public override void Close()
		{
			this.delegate1.Close();
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x0004314F File Offset: 0x0004134F
		public override void Mark(int ignoredReadlimit)
		{
			this.delegate1.Mark(ignoredReadlimit);
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x0004315D File Offset: 0x0004135D
		public override bool MarkSupported()
		{
			return true;
		}

		// Token: 0x06001293 RID: 4755 RVA: 0x00043160 File Offset: 0x00041360
		public override int Read()
		{
			return this.delegate1.Read();
		}

		// Token: 0x06001294 RID: 4756 RVA: 0x0004316D File Offset: 0x0004136D
		public virtual int Read(byte[] b)
		{
			return this.Read(b, 0, b.Length);
		}

		// Token: 0x06001295 RID: 4757 RVA: 0x0004317A File Offset: 0x0004137A
		public override int Read(byte[] b, int off, int len)
		{
			return this.delegate1.Read(b, off, len);
		}

		// Token: 0x06001296 RID: 4758 RVA: 0x0004318A File Offset: 0x0004138A
		public override void Reset()
		{
			this.delegate1.Reset();
		}

		// Token: 0x06001297 RID: 4759 RVA: 0x00043197 File Offset: 0x00041397
		public virtual long Skip(long n)
		{
			return this.delegate1.Skip(n);
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x000431A5 File Offset: 0x000413A5
		public override int ReadByte()
		{
			return this.delegate1.ReadByte();
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x000431B2 File Offset: 0x000413B2
		public virtual double ReadDouble()
		{
			return this.delegate1.ReadDouble();
		}

		// Token: 0x0600129A RID: 4762 RVA: 0x000431BF File Offset: 0x000413BF
		public virtual short ReadShort()
		{
			return (short)this.ReadUShort();
		}

		// Token: 0x0600129B RID: 4763 RVA: 0x000431C8 File Offset: 0x000413C8
		public virtual void ReadFully(byte[] buf)
		{
			this.ReadFully(buf, 0, buf.Length);
		}

		// Token: 0x0600129C RID: 4764 RVA: 0x000431D5 File Offset: 0x000413D5
		public virtual void ReadFully(byte[] buf, int off, int len)
		{
			this.delegate1.ReadFully(buf, off, len);
		}

		// Token: 0x0600129D RID: 4765 RVA: 0x000431E5 File Offset: 0x000413E5
		public virtual long ReadLong()
		{
			return this.delegate1.ReadLong();
		}

		// Token: 0x0600129E RID: 4766 RVA: 0x000431F2 File Offset: 0x000413F2
		public virtual int ReadInt()
		{
			return this.delegate1.ReadInt();
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x000431FF File Offset: 0x000413FF
		public virtual int ReadUShort()
		{
			return this.delegate1.ReadUShort();
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x0004320C File Offset: 0x0004140C
		public virtual int ReadUByte()
		{
			return this.delegate1.ReadUByte();
		}

		// Token: 0x04000A9D RID: 2717
		protected static int EOF = -1;

		// Token: 0x04000A9E RID: 2718
		protected static int SIZE_SHORT = 2;

		// Token: 0x04000A9F RID: 2719
		protected static int SIZE_INT = 4;

		// Token: 0x04000AA0 RID: 2720
		protected static int SIZE_LONG = 8;

		// Token: 0x04000AA1 RID: 2721
		private DocumentInputStream delegate1;
	}
}

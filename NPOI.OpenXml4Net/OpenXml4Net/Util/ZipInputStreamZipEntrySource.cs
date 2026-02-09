using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;

namespace NPOI.OpenXml4Net.Util
{
	// Token: 0x0200002F RID: 47
	public class ZipInputStreamZipEntrySource : ZipEntrySource
	{
		// Token: 0x060001FD RID: 509 RVA: 0x00009A20 File Offset: 0x00007C20
		public ZipInputStreamZipEntrySource(ZipInputStream inp)
		{
			this.zipEntries = new List<ZipInputStreamZipEntrySource.FakeZipEntry>();
			bool flag = true;
			while (flag)
			{
				ZipEntry nextEntry = inp.GetNextEntry();
				if (nextEntry == null)
				{
					flag = false;
				}
				else
				{
					ZipInputStreamZipEntrySource.FakeZipEntry item = new ZipInputStreamZipEntrySource.FakeZipEntry(nextEntry, inp);
					this.zipEntries.Add(item);
				}
			}
			inp.Close();
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060001FE RID: 510 RVA: 0x00009A6D File Offset: 0x00007C6D
		public IEnumerator Entries
		{
			get
			{
				return new ZipInputStreamZipEntrySource.EntryEnumerator(this.zipEntries);
			}
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00009A7C File Offset: 0x00007C7C
		public Stream GetInputStream(ZipEntry zipEntry)
		{
			ZipInputStreamZipEntrySource.FakeZipEntry fakeZipEntry = (ZipInputStreamZipEntrySource.FakeZipEntry)zipEntry;
			return fakeZipEntry.GetInputStream();
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00009A96 File Offset: 0x00007C96
		public void Close()
		{
			this.zipEntries = null;
		}

		// Token: 0x040000EA RID: 234
		private List<ZipInputStreamZipEntrySource.FakeZipEntry> zipEntries;

		// Token: 0x02000030 RID: 48
		internal class EntryEnumerator : IEnumerator
		{
			// Token: 0x06000201 RID: 513 RVA: 0x00009A9F File Offset: 0x00007C9F
			internal EntryEnumerator(List<ZipInputStreamZipEntrySource.FakeZipEntry> zipEntries)
			{
				this.iterator = zipEntries.GetEnumerator();
			}

			// Token: 0x06000202 RID: 514 RVA: 0x00009AB3 File Offset: 0x00007CB3
			public bool MoveNext()
			{
				return this.iterator.MoveNext();
			}

			// Token: 0x1700002F RID: 47
			// (get) Token: 0x06000203 RID: 515 RVA: 0x00009AC0 File Offset: 0x00007CC0
			public object Current
			{
				get
				{
					return this.iterator.Current;
				}
			}

			// Token: 0x06000204 RID: 516 RVA: 0x00009ACD File Offset: 0x00007CCD
			public void Reset()
			{
				throw new NotImplementedException();
			}

			// Token: 0x040000EB RID: 235
			private List<ZipInputStreamZipEntrySource.FakeZipEntry>.Enumerator iterator;
		}

		// Token: 0x02000031 RID: 49
		public class FakeZipEntry : ZipEntry
		{
			// Token: 0x06000205 RID: 517 RVA: 0x00009AD4 File Offset: 0x00007CD4
			public FakeZipEntry(ZipEntry entry, ZipInputStream inp) : base(entry.Name)
			{
				MemoryStream memoryStream = new MemoryStream();
				long size = entry.Size;
				if (size != -1L)
				{
					if (size >= 2147483647L)
					{
						throw new IOException("ZIP entry size is too large");
					}
					memoryStream = new MemoryStream((int)size);
				}
				else
				{
					memoryStream = new MemoryStream();
				}
				byte[] array = new byte[4096];
				int count;
				while ((count = inp.Read(array, 0, array.Length)) > 0)
				{
					memoryStream.Write(array, 0, count);
				}
				this.data = memoryStream.ToArray();
			}

			// Token: 0x06000206 RID: 518 RVA: 0x00009B57 File Offset: 0x00007D57
			public Stream GetInputStream()
			{
				return new MemoryStream(this.data);
			}

			// Token: 0x040000EC RID: 236
			private byte[] data;
		}
	}
}

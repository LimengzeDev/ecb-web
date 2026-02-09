using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NPOI.POIFS.EventFileSystem;
using NPOI.Util;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000082 RID: 130
	public class FilteringDirectoryNode : DirectoryEntry, Entry, IEnumerable<Entry>, IEnumerable
	{
		// Token: 0x0600032D RID: 813 RVA: 0x0000CA14 File Offset: 0x0000AC14
		public FilteringDirectoryNode(DirectoryEntry directory, ICollection<string> excludes)
		{
			this.directory = directory;
			this.excludes = new List<string>();
			this.childExcludes = new Dictionary<string, List<string>>();
			foreach (string text in excludes)
			{
				int num = text.IndexOf('/');
				if (num == -1)
				{
					this.excludes.Add(text);
				}
				else
				{
					string key = text.Substring(0, num);
					string item = text.Substring(num + 1);
					if (!this.childExcludes.ContainsKey(key))
					{
						this.childExcludes.Add(key, new List<string>());
					}
					this.childExcludes[key].Add(item);
				}
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600032E RID: 814 RVA: 0x0000CADC File Offset: 0x0000ACDC
		public IEnumerator<Entry> Entries
		{
			get
			{
				return this.GetEntries();
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600032F RID: 815 RVA: 0x0000CAE4 File Offset: 0x0000ACE4
		public List<string> EntryNames
		{
			get
			{
				List<string> list = new List<string>();
				foreach (string item in this.directory.EntryNames)
				{
					if (!this.excludes.Contains(item))
					{
						list.Add(item);
					}
				}
				return list;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000330 RID: 816 RVA: 0x0000CB54 File Offset: 0x0000AD54
		public bool IsEmpty
		{
			get
			{
				return this.EntryCount == 0;
			}
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0000CB5F File Offset: 0x0000AD5F
		public bool HasEntry(string name)
		{
			return !this.excludes.Contains(name) && this.directory.HasEntry(name);
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000332 RID: 818 RVA: 0x0000CB80 File Offset: 0x0000AD80
		public int EntryCount
		{
			get
			{
				int num = this.directory.EntryCount;
				foreach (string name in this.excludes)
				{
					if (this.directory.HasEntry(name))
					{
						num--;
					}
				}
				return num;
			}
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0000CBEC File Offset: 0x0000ADEC
		public IEnumerator<Entry> GetEntries()
		{
			return new FilteringDirectoryNode.FilteringIterator(this);
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000CBF4 File Offset: 0x0000ADF4
		public Entry GetEntry(string name)
		{
			if (this.excludes.Contains(name))
			{
				throw new FileNotFoundException(name);
			}
			Entry entry = this.directory.GetEntry(name);
			return this.WrapEntry(entry);
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0000CC2C File Offset: 0x0000AE2C
		private Entry WrapEntry(Entry entry)
		{
			string name = entry.Name;
			if (this.childExcludes.ContainsKey(name) && entry is DirectoryEntry)
			{
				return new FilteringDirectoryNode((DirectoryEntry)entry, this.childExcludes[name]);
			}
			return entry;
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000CC6F File Offset: 0x0000AE6F
		public DocumentEntry CreateDocument(string name, Stream stream)
		{
			return this.directory.CreateDocument(name, stream);
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000CC7E File Offset: 0x0000AE7E
		public DocumentEntry CreateDocument(string name, int size, POIFSWriterListener writer)
		{
			return this.directory.CreateDocument(name, size, writer);
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0000CC8E File Offset: 0x0000AE8E
		public DirectoryEntry CreateDirectory(string name)
		{
			return this.directory.CreateDirectory(name);
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000339 RID: 825 RVA: 0x0000CC9C File Offset: 0x0000AE9C
		// (set) Token: 0x0600033A RID: 826 RVA: 0x0000CCA9 File Offset: 0x0000AEA9
		public ClassID StorageClsid
		{
			get
			{
				return this.directory.StorageClsid;
			}
			set
			{
				this.directory.StorageClsid = value;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600033B RID: 827 RVA: 0x0000CCB7 File Offset: 0x0000AEB7
		public string Name
		{
			get
			{
				return this.directory.Name;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0000CCC4 File Offset: 0x0000AEC4
		public bool IsDirectoryEntry
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600033D RID: 829 RVA: 0x0000CCC7 File Offset: 0x0000AEC7
		public bool IsDocumentEntry
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600033E RID: 830 RVA: 0x0000CCCA File Offset: 0x0000AECA
		public DirectoryEntry Parent
		{
			get
			{
				return this.directory.Parent;
			}
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000CCD7 File Offset: 0x0000AED7
		public bool Delete()
		{
			return this.directory.Delete();
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000CCE4 File Offset: 0x0000AEE4
		public bool RenameTo(string newName)
		{
			return this.directory.RenameTo(newName);
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000CCF2 File Offset: 0x0000AEF2
		public IEnumerator<Entry> GetEnumerator()
		{
			return new FilteringDirectoryNode.FilteringIterator(this);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0000CCFA File Offset: 0x0000AEFA
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new FilteringDirectoryNode.FilteringIterator(this);
		}

		// Token: 0x040002E8 RID: 744
		private List<string> excludes;

		// Token: 0x040002E9 RID: 745
		private Dictionary<string, List<string>> childExcludes;

		// Token: 0x040002EA RID: 746
		private DirectoryEntry directory;

		// Token: 0x02000083 RID: 131
		private class FilteringIterator : IEnumerator<Entry>, IDisposable, IEnumerator
		{
			// Token: 0x06000343 RID: 835 RVA: 0x0000CD02 File Offset: 0x0000AF02
			public FilteringIterator(FilteringDirectoryNode filtering)
			{
				this.filtering = filtering;
				this.directory = filtering.directory;
				this.parent = this.directory.Entries;
			}

			// Token: 0x06000344 RID: 836 RVA: 0x0000CD2E File Offset: 0x0000AF2E
			public void Remove()
			{
				throw new InvalidOperationException("Remove not supported");
			}

			// Token: 0x17000118 RID: 280
			// (get) Token: 0x06000345 RID: 837 RVA: 0x0000CD3A File Offset: 0x0000AF3A
			public Entry Current
			{
				get
				{
					return this.next;
				}
			}

			// Token: 0x06000346 RID: 838 RVA: 0x0000CD42 File Offset: 0x0000AF42
			public void Dispose()
			{
			}

			// Token: 0x17000119 RID: 281
			// (get) Token: 0x06000347 RID: 839 RVA: 0x0000CD44 File Offset: 0x0000AF44
			object IEnumerator.Current
			{
				get
				{
					return this.next;
				}
			}

			// Token: 0x06000348 RID: 840 RVA: 0x0000CD4C File Offset: 0x0000AF4C
			public bool MoveNext()
			{
				this.next = null;
				while (this.parent.MoveNext())
				{
					Entry entry = this.parent.Current;
					if (!this.filtering.excludes.Contains(entry.Name))
					{
						this.next = this.filtering.WrapEntry(entry);
						break;
					}
				}
				return this.next != null;
			}

			// Token: 0x06000349 RID: 841 RVA: 0x0000CDB3 File Offset: 0x0000AFB3
			public void Reset()
			{
				throw new NotImplementedException();
			}

			// Token: 0x040002EB RID: 747
			private IEnumerator<Entry> parent;

			// Token: 0x040002EC RID: 748
			private Entry next;

			// Token: 0x040002ED RID: 749
			private DirectoryEntry directory;

			// Token: 0x040002EE RID: 750
			private FilteringDirectoryNode filtering;
		}
	}
}

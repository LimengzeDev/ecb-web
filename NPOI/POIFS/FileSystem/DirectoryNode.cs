using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NPOI.POIFS.Dev;
using NPOI.POIFS.EventFileSystem;
using NPOI.POIFS.Properties;
using NPOI.Util;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x0200030B RID: 779
	[Serializable]
	public class DirectoryNode : EntryNode, DirectoryEntry, Entry, POIFSViewable, IEnumerable<Entry>, IEnumerable
	{
		// Token: 0x06001D6B RID: 7531 RVA: 0x00066FB3 File Offset: 0x000651B3
		public DirectoryNode(DirectoryProperty property, POIFSFileSystem fileSystem, DirectoryNode parent) : this(property, parent, fileSystem, null)
		{
		}

		// Token: 0x06001D6C RID: 7532 RVA: 0x00066FBF File Offset: 0x000651BF
		public DirectoryNode(DirectoryProperty property, NPOIFSFileSystem nFileSystem, DirectoryNode parent) : this(property, parent, null, nFileSystem)
		{
		}

		// Token: 0x06001D6D RID: 7533 RVA: 0x00066FCC File Offset: 0x000651CC
		private DirectoryNode(DirectoryProperty property, DirectoryNode parent, POIFSFileSystem oFileSystem, NPOIFSFileSystem nFileSystem) : base(property, parent)
		{
			this._oFilesSystem = oFileSystem;
			this._nFilesSystem = nFileSystem;
			if (parent == null)
			{
				this._path = new POIFSDocumentPath();
			}
			else
			{
				this._path = new POIFSDocumentPath(parent._path, new string[]
				{
					property.Name
				});
			}
			this._byname = new Dictionary<string, Entry>();
			this._entries = new List<Entry>();
			IEnumerator<Property> children = property.Children;
			while (children.MoveNext())
			{
				Property property2 = children.Current;
				Entry entry;
				if (property2.IsDirectory)
				{
					DirectoryProperty property3 = (DirectoryProperty)property2;
					if (this._oFilesSystem != null)
					{
						entry = new DirectoryNode(property3, this._oFilesSystem, this);
					}
					else
					{
						entry = new DirectoryNode(property3, this._nFilesSystem, this);
					}
				}
				else
				{
					entry = new DocumentNode((DocumentProperty)property2, this);
				}
				this._entries.Add(entry);
				this._byname.Add(entry.Name, entry);
			}
		}

		// Token: 0x06001D6E RID: 7534 RVA: 0x000670B8 File Offset: 0x000652B8
		public DocumentInputStream CreatePOIFSDocumentReader(string documentName)
		{
			Entry entry = this.GetEntry(documentName);
			if (!entry.IsDocumentEntry)
			{
				throw new IOException("Entry '" + documentName + "' Is not a DocumentEntry");
			}
			return new DocumentInputStream((DocumentEntry)entry);
		}

		// Token: 0x06001D6F RID: 7535 RVA: 0x000670F8 File Offset: 0x000652F8
		public DocumentEntry CreateDocument(POIFSDocument document)
		{
			DocumentProperty documentProperty = document.DocumentProperty;
			DocumentNode documentNode = new DocumentNode(documentProperty, this);
			((DirectoryProperty)base.Property).AddChild(documentProperty);
			this._oFilesSystem.AddDocument(document);
			this._entries.Add(documentNode);
			this._byname.Add(documentProperty.Name, documentNode);
			return documentNode;
		}

		// Token: 0x06001D70 RID: 7536 RVA: 0x00067150 File Offset: 0x00065350
		public bool ChangeName(string oldName, string newName)
		{
			bool flag = false;
			EntryNode entryNode = (EntryNode)this._byname[oldName];
			if (entryNode != null)
			{
				flag = ((DirectoryProperty)base.Property).ChangeName(entryNode.Property, newName);
				if (flag)
				{
					this._byname.Remove(oldName);
					this._byname[entryNode.Property.Name] = entryNode;
				}
			}
			return flag;
		}

		// Token: 0x06001D71 RID: 7537 RVA: 0x000671B4 File Offset: 0x000653B4
		public bool DeleteEntry(EntryNode entry)
		{
			bool flag = ((DirectoryProperty)base.Property).DeleteChild(entry.Property);
			if (flag)
			{
				this._entries.Remove(entry);
				this._byname.Remove(entry.Name);
				if (this._oFilesSystem != null)
				{
					this._oFilesSystem.Remove(entry);
				}
				else
				{
					try
					{
						this._nFilesSystem.Remove(entry);
					}
					catch (IOException)
					{
					}
				}
			}
			return flag;
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06001D72 RID: 7538 RVA: 0x00067234 File Offset: 0x00065434
		public POIFSDocumentPath Path
		{
			get
			{
				return this._path;
			}
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06001D73 RID: 7539 RVA: 0x0006723C File Offset: 0x0006543C
		public POIFSFileSystem FileSystem
		{
			get
			{
				return this._oFilesSystem;
			}
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06001D74 RID: 7540 RVA: 0x00067244 File Offset: 0x00065444
		public NPOIFSFileSystem NFileSystem
		{
			get
			{
				return this._nFilesSystem;
			}
		}

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06001D75 RID: 7541 RVA: 0x0006724C File Offset: 0x0006544C
		public IEnumerator<Entry> Entries
		{
			get
			{
				return this._entries.GetEnumerator();
			}
		}

		// Token: 0x06001D76 RID: 7542 RVA: 0x0006725E File Offset: 0x0006545E
		internal Entry GetEntry(int index)
		{
			return this._entries[index];
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06001D77 RID: 7543 RVA: 0x0006726C File Offset: 0x0006546C
		public List<string> EntryNames
		{
			get
			{
				return new List<string>(this._byname.Keys);
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06001D78 RID: 7544 RVA: 0x0006727E File Offset: 0x0006547E
		public bool IsEmpty
		{
			get
			{
				return this._entries.Count == 0;
			}
		}

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x06001D79 RID: 7545 RVA: 0x0006728E File Offset: 0x0006548E
		public int EntryCount
		{
			get
			{
				return this._entries.Count;
			}
		}

		// Token: 0x06001D7A RID: 7546 RVA: 0x0006729B File Offset: 0x0006549B
		public bool HasEntry(string name)
		{
			return name != null && this._byname.ContainsKey(name);
		}

		// Token: 0x06001D7B RID: 7547 RVA: 0x000672B0 File Offset: 0x000654B0
		public Entry GetEntry(string name)
		{
			Entry entry = null;
			if (name != null)
			{
				try
				{
					entry = this._byname[name];
				}
				catch (KeyNotFoundException)
				{
					throw new FileNotFoundException("no such entry: \"" + name + "\"");
				}
			}
			if (entry == null)
			{
				throw new FileNotFoundException("no such entry: \"" + name + "\"");
			}
			return entry;
		}

		// Token: 0x06001D7C RID: 7548 RVA: 0x00067314 File Offset: 0x00065514
		public DocumentInputStream CreateDocumentInputStream(Entry document)
		{
			if (!document.IsDocumentEntry)
			{
				throw new IOException("Entry '" + document.Name + "' is not a DocumentEntry");
			}
			DocumentEntry document2 = (DocumentEntry)document;
			return new DocumentInputStream(document2);
		}

		// Token: 0x06001D7D RID: 7549 RVA: 0x00067351 File Offset: 0x00065551
		public DocumentInputStream CreateDocumentInputStream(string documentName)
		{
			return this.CreateDocumentInputStream(this.GetEntry(documentName));
		}

		// Token: 0x06001D7E RID: 7550 RVA: 0x00067360 File Offset: 0x00065560
		public DocumentEntry CreateDocument(NPOIFSDocument document)
		{
			DocumentEntry result;
			try
			{
				DocumentProperty documentProperty = document.DocumentProperty;
				DocumentNode documentNode = new DocumentNode(documentProperty, this);
				((DirectoryProperty)base.Property).AddChild(documentProperty);
				this._nFilesSystem.AddDocument(document);
				this._entries.Add(documentNode);
				this._byname[documentProperty.Name] = documentNode;
				result = documentNode;
			}
			catch (IOException ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x06001D7F RID: 7551 RVA: 0x000673D0 File Offset: 0x000655D0
		public DirectoryEntry CreateDirectory(string name)
		{
			DirectoryProperty directoryProperty = new DirectoryProperty(name);
			DirectoryNode directoryNode;
			if (this._oFilesSystem != null)
			{
				directoryNode = new DirectoryNode(directoryProperty, this._oFilesSystem, this);
				this._oFilesSystem.AddDirectory(directoryProperty);
			}
			else
			{
				directoryNode = new DirectoryNode(directoryProperty, this._nFilesSystem, this);
				this._nFilesSystem.AddDirectory(directoryProperty);
			}
			((DirectoryProperty)base.Property).AddChild(directoryProperty);
			this._entries.Add(directoryNode);
			this._byname[name] = directoryNode;
			return directoryNode;
		}

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06001D81 RID: 7553 RVA: 0x0006745B File Offset: 0x0006565B
		// (set) Token: 0x06001D80 RID: 7552 RVA: 0x0006744D File Offset: 0x0006564D
		public ClassID StorageClsid
		{
			get
			{
				return base.Property.StorageClsid;
			}
			set
			{
				base.Property.StorageClsid = value;
			}
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06001D82 RID: 7554 RVA: 0x00067468 File Offset: 0x00065668
		public override bool IsDirectoryEntry
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06001D83 RID: 7555 RVA: 0x0006746B File Offset: 0x0006566B
		protected override bool IsDeleteOK
		{
			get
			{
				return this.IsEmpty;
			}
		}

		// Token: 0x06001D84 RID: 7556 RVA: 0x00067474 File Offset: 0x00065674
		public DocumentEntry CreateDocument(string name, Stream stream)
		{
			DocumentEntry result;
			try
			{
				if (this._nFilesSystem != null)
				{
					result = this.CreateDocument(new NPOIFSDocument(name, this._nFilesSystem, stream));
				}
				else
				{
					result = this.CreateDocument(new POIFSDocument(name, stream));
				}
			}
			catch (IOException ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x06001D85 RID: 7557 RVA: 0x000674C4 File Offset: 0x000656C4
		public DocumentEntry CreateDocument(string name, int size, POIFSWriterListener writer)
		{
			if (this._nFilesSystem != null)
			{
				return this.CreateDocument(new NPOIFSDocument(name, size, this._nFilesSystem, writer));
			}
			return this.CreateDocument(new POIFSDocument(name, size, this._path, writer));
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06001D86 RID: 7558 RVA: 0x000674F7 File Offset: 0x000656F7
		public Array ViewableArray
		{
			get
			{
				return new object[0];
			}
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06001D87 RID: 7559 RVA: 0x00067500 File Offset: 0x00065700
		public IEnumerator ViewableIterator
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				arrayList.Add(base.Property);
				arrayList.AddRange(this._entries);
				return arrayList.GetEnumerator();
			}
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06001D88 RID: 7560 RVA: 0x00067532 File Offset: 0x00065732
		public bool PreferArray
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06001D89 RID: 7561 RVA: 0x00067535 File Offset: 0x00065735
		public string ShortDescription
		{
			get
			{
				return base.Name;
			}
		}

		// Token: 0x06001D8A RID: 7562 RVA: 0x0006753D File Offset: 0x0006573D
		public IEnumerator<Entry> GetEnumerator()
		{
			return this._entries.GetEnumerator();
		}

		// Token: 0x06001D8B RID: 7563 RVA: 0x0006754F File Offset: 0x0006574F
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._entries.GetEnumerator();
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06001D8C RID: 7564 RVA: 0x00067561 File Offset: 0x00065761
		public bool CanRead
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06001D8D RID: 7565 RVA: 0x00067568 File Offset: 0x00065768
		public bool CanSeek
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06001D8E RID: 7566 RVA: 0x0006756F File Offset: 0x0006576F
		public bool CanWrite
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06001D8F RID: 7567 RVA: 0x00067576 File Offset: 0x00065776
		public void Flush()
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06001D90 RID: 7568 RVA: 0x0006757D File Offset: 0x0006577D
		public long Length
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06001D91 RID: 7569 RVA: 0x00067584 File Offset: 0x00065784
		// (set) Token: 0x06001D92 RID: 7570 RVA: 0x0006758B File Offset: 0x0006578B
		public long Position
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06001D93 RID: 7571 RVA: 0x00067592 File Offset: 0x00065792
		public int Read(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001D94 RID: 7572 RVA: 0x00067599 File Offset: 0x00065799
		public long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001D95 RID: 7573 RVA: 0x000675A0 File Offset: 0x000657A0
		public void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x040010A1 RID: 4257
		private Dictionary<string, Entry> _byname;

		// Token: 0x040010A2 RID: 4258
		private List<Entry> _entries;

		// Token: 0x040010A3 RID: 4259
		private POIFSFileSystem _oFilesSystem;

		// Token: 0x040010A4 RID: 4260
		private NPOIFSFileSystem _nFilesSystem;

		// Token: 0x040010A5 RID: 4261
		private POIFSDocumentPath _path;
	}
}

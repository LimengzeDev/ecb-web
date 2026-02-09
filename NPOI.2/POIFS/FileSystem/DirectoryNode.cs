using System;
using System.Collections;
using System.IO;
using NPOI.POIFS.Dev;
using NPOI.POIFS.EventFileSystem;
using NPOI.POIFS.Properties;
using NPOI.Util;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x020001A0 RID: 416
	[Serializable]
	public class DirectoryNode : EntryNode, DirectoryEntry, Entry, POIFSViewable
	{
		// Token: 0x06000FFB RID: 4091 RVA: 0x0002A430 File Offset: 0x00028630
		public DirectoryNode(DirectoryProperty property, POIFSFileSystem filesystem, DirectoryNode parent) : base(property, parent)
		{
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
			this._filesystem = filesystem;
			this._entries = new Hashtable();
			IEnumerator children = property.Children;
			while (children.MoveNext())
			{
				object obj = children.Current;
				Property property2 = (Property)obj;
				Entry entry;
				if (property2.IsDirectory)
				{
					entry = new DirectoryNode((DirectoryProperty)property2, this._filesystem, this);
				}
				else
				{
					entry = new DocumentNode((DocumentProperty)property2, this);
				}
				this._entries[entry.Name] = entry;
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06000FFC RID: 4092 RVA: 0x0002A4E4 File Offset: 0x000286E4
		public POIFSDocumentPath Path
		{
			get
			{
				return this._path;
			}
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x0002A4EC File Offset: 0x000286EC
		public POIFSDocumentReader CreatePOIFSDocumentReader(string documentName)
		{
			Entry entry = this.GetEntry(documentName);
			if (!entry.IsDocumentEntry)
			{
				throw new IOException("Entry '" + documentName + "' Is not a DocumentEntry");
			}
			return new POIFSDocumentReader((DocumentEntry)entry);
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x0002A52C File Offset: 0x0002872C
		internal DocumentEntry CreateDocument(POIFSDocument document)
		{
			DocumentProperty documentProperty = document.DocumentProperty;
			DocumentNode documentNode = new DocumentNode(documentProperty, this);
			((DirectoryProperty)base.Property).AddChild(documentProperty);
			this._filesystem.AddDocument(document);
			this._entries[documentProperty.Name] = documentNode;
			return documentNode;
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x0002A578 File Offset: 0x00028778
		public bool ChangeName(string oldName, string newName)
		{
			bool flag = false;
			EntryNode entryNode = (EntryNode)this._entries[oldName];
			if (entryNode != null)
			{
				flag = ((DirectoryProperty)base.Property).ChangeName(entryNode.Property, newName);
				if (flag)
				{
					this._entries.Remove(oldName);
					this._entries[entryNode.Property.Name] = entryNode;
				}
			}
			return flag;
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x0002A5DC File Offset: 0x000287DC
		public bool DeleteEntry(EntryNode entry)
		{
			bool flag = ((DirectoryProperty)base.Property).DeleteChild(entry.Property);
			if (flag)
			{
				this._entries.Remove(entry.Name);
				this._filesystem.Remove(entry);
			}
			return flag;
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06001001 RID: 4097 RVA: 0x0002A621 File Offset: 0x00028821
		public IEnumerator Entries
		{
			get
			{
				return this._entries.Values.GetEnumerator();
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06001002 RID: 4098 RVA: 0x0002A633 File Offset: 0x00028833
		public bool IsEmpty
		{
			get
			{
				return this._entries.Count == 0;
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06001003 RID: 4099 RVA: 0x0002A643 File Offset: 0x00028843
		public int EntryCount
		{
			get
			{
				return this._entries.Count;
			}
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x0002A650 File Offset: 0x00028850
		public Entry GetEntry(string name)
		{
			Entry entry = null;
			if (name != null)
			{
				entry = (Entry)this._entries[name];
			}
			if (entry == null)
			{
				throw new FileNotFoundException("no such entry: \"" + name + "\"");
			}
			return entry;
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x0002A68E File Offset: 0x0002888E
		public DocumentEntry CreateDocument(string name, Stream stream)
		{
			return this.CreateDocument(new POIFSDocument(name, stream));
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x0002A69D File Offset: 0x0002889D
		public DocumentEntry CreateDocument(string name, int size)
		{
			return this.CreateDocument(new POIFSDocument(name, size, this._path));
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x0002A6B4 File Offset: 0x000288B4
		public DocumentEntry CreateDocument(string name, int size, POIFSWriterEventHandler beforewriting)
		{
			POIFSDocument poifsdocument = new POIFSDocument(name, size, this._path);
			poifsdocument.BeforeWriting += beforewriting;
			return this.CreateDocument(poifsdocument);
		}

		// Token: 0x06001008 RID: 4104 RVA: 0x0002A6E0 File Offset: 0x000288E0
		public DirectoryEntry CreateDirectory(string name)
		{
			DirectoryProperty directoryProperty = new DirectoryProperty(name);
			DirectoryNode directoryNode = new DirectoryNode(directoryProperty, this._filesystem, this);
			((DirectoryProperty)base.Property).AddChild(directoryProperty);
			this._filesystem.AddDirectory(directoryProperty);
			this._entries[name] = directoryNode;
			return directoryNode;
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x0600100A RID: 4106 RVA: 0x0002A73B File Offset: 0x0002893B
		// (set) Token: 0x06001009 RID: 4105 RVA: 0x0002A72D File Offset: 0x0002892D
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

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x0600100B RID: 4107 RVA: 0x0002A748 File Offset: 0x00028948
		public override bool IsDirectoryEntry
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x0600100C RID: 4108 RVA: 0x0002A74B File Offset: 0x0002894B
		protected override bool IsDeleteOK
		{
			get
			{
				return this.IsEmpty;
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x0600100D RID: 4109 RVA: 0x0002A753 File Offset: 0x00028953
		public Array ViewableArray
		{
			get
			{
				return new object[0];
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x0600100E RID: 4110 RVA: 0x0002A75C File Offset: 0x0002895C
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

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x0600100F RID: 4111 RVA: 0x0002A78E File Offset: 0x0002898E
		public bool PreferArray
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06001010 RID: 4112 RVA: 0x0002A791 File Offset: 0x00028991
		public string ShortDescription
		{
			get
			{
				return base.Name;
			}
		}

		// Token: 0x040006F1 RID: 1777
		private Hashtable _entries;

		// Token: 0x040006F2 RID: 1778
		private POIFSFileSystem _filesystem;

		// Token: 0x040006F3 RID: 1779
		private POIFSDocumentPath _path;
	}
}

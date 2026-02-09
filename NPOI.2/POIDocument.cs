using System;
using System.Collections;
using System.IO;
using NPOI.HPSF;
using NPOI.POIFS.FileSystem;

namespace NPOI
{
	// Token: 0x02000131 RID: 305
	[Serializable]
	public abstract class POIDocument : IDisposable
	{
		// Token: 0x06000A93 RID: 2707 RVA: 0x00018D11 File Offset: 0x00016F11
		public POIDocument(DirectoryNode dir, POIFSFileSystem fs)
		{
			this.filesystem = fs;
			this.directory = dir;
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00018D27 File Offset: 0x00016F27
		public POIDocument(POIFSFileSystem fs) : this(fs.Root, fs)
		{
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00018D36 File Offset: 0x00016F36
		public virtual void Dispose()
		{
			this.directory = null;
			this.dsInf = null;
			this.filesystem = null;
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000A96 RID: 2710 RVA: 0x00018D4D File Offset: 0x00016F4D
		// (set) Token: 0x06000A97 RID: 2711 RVA: 0x00018D63 File Offset: 0x00016F63
		public DocumentSummaryInformation DocumentSummaryInformation
		{
			get
			{
				if (!this.initialized)
				{
					this.ReadProperties();
				}
				return this.dsInf;
			}
			set
			{
				this.dsInf = value;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000A98 RID: 2712 RVA: 0x00018D6C File Offset: 0x00016F6C
		// (set) Token: 0x06000A99 RID: 2713 RVA: 0x00018D82 File Offset: 0x00016F82
		public SummaryInformation SummaryInformation
		{
			get
			{
				if (!this.initialized)
				{
					this.ReadProperties();
				}
				return this.sInf;
			}
			set
			{
				this.sInf = value;
			}
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x00018D8C File Offset: 0x00016F8C
		protected void ReadProperties()
		{
			PropertySet propertySet = this.GetPropertySet(DocumentSummaryInformation.DEFAULT_STREAM_NAME);
			if (propertySet != null && propertySet is DocumentSummaryInformation)
			{
				this.dsInf = (DocumentSummaryInformation)propertySet;
			}
			propertySet = this.GetPropertySet("\u0005SummaryInformation");
			if (propertySet is SummaryInformation)
			{
				this.sInf = (SummaryInformation)propertySet;
			}
			this.initialized = true;
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x00018DEC File Offset: 0x00016FEC
		protected PropertySet GetPropertySet(string SetName)
		{
			POIFSDocumentReader stream;
			try
			{
				stream = this.directory.CreatePOIFSDocumentReader(SetName);
			}
			catch (IOException)
			{
				return null;
			}
			try
			{
				return PropertySetFactory.Create(stream);
			}
			catch (IOException)
			{
			}
			catch (HPSFException)
			{
			}
			return null;
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00018E4C File Offset: 0x0001704C
		protected void WriteProperties(POIFSFileSystem outFS)
		{
			this.WriteProperties(outFS, null);
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x00018E58 File Offset: 0x00017058
		protected void WriteProperties(POIFSFileSystem outFS, IList writtenEntries)
		{
			if (this.sInf != null)
			{
				this.WritePropertySet("\u0005SummaryInformation", this.sInf, outFS);
				if (writtenEntries != null)
				{
					writtenEntries.Add("\u0005SummaryInformation");
				}
			}
			if (this.dsInf != null)
			{
				this.WritePropertySet(DocumentSummaryInformation.DEFAULT_STREAM_NAME, this.dsInf, outFS);
				if (writtenEntries != null)
				{
					writtenEntries.Add(DocumentSummaryInformation.DEFAULT_STREAM_NAME);
				}
			}
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00018EB8 File Offset: 0x000170B8
		protected void WritePropertySet(string name, PropertySet Set, POIFSFileSystem outFS)
		{
			try
			{
				MutablePropertySet mutablePropertySet = new MutablePropertySet(Set);
				MemoryStream memoryStream = new MemoryStream();
				mutablePropertySet.Write(memoryStream);
				byte[] buffer = memoryStream.ToArray();
				MemoryStream stream = new MemoryStream(buffer);
				outFS.CreateDocument(stream, name);
			}
			catch (WritingNotSupportedException)
			{
				Console.Error.WriteLine("Couldn't Write property Set with name " + name + " as not supported by HPSF yet");
			}
		}

		// Token: 0x06000A9F RID: 2719
		public abstract void Write(Stream out1);

		// Token: 0x06000AA0 RID: 2720 RVA: 0x00018F20 File Offset: 0x00017120
		protected void CopyNodes(POIFSFileSystem source, POIFSFileSystem target, IList excepts)
		{
			DirectoryEntry root = source.Root;
			DirectoryEntry root2 = target.Root;
			IEnumerator entries = root.Entries;
			while (entries.MoveNext())
			{
				object obj = entries.Current;
				Entry entry = (Entry)obj;
				if (!this.isInList(entry.Name, excepts))
				{
					this.CopyNodeRecursively(entry, root2);
				}
			}
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x00018F70 File Offset: 0x00017170
		private bool isInList(string entry, IList list)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].Equals(entry))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00018FA0 File Offset: 0x000171A0
		private void CopyNodeRecursively(Entry entry, DirectoryEntry target)
		{
			if (entry.IsDirectoryEntry)
			{
				DirectoryEntry target2 = target.CreateDirectory(entry.Name);
				IEnumerator entries = ((DirectoryEntry)entry).Entries;
				while (entries.MoveNext())
				{
					object obj = entries.Current;
					this.CopyNodeRecursively((Entry)obj, target2);
				}
				return;
			}
			DocumentEntry documentEntry = (DocumentEntry)entry;
			POIFSDocumentReader poifsdocumentReader = new POIFSDocumentReader(documentEntry);
			target.CreateDocument(documentEntry.Name, poifsdocumentReader);
			poifsdocumentReader.Close();
		}

		// Token: 0x0400041F RID: 1055
		protected SummaryInformation sInf;

		// Token: 0x04000420 RID: 1056
		protected DocumentSummaryInformation dsInf;

		// Token: 0x04000421 RID: 1057
		protected POIFSFileSystem filesystem;

		// Token: 0x04000422 RID: 1058
		protected DirectoryNode directory;

		// Token: 0x04000423 RID: 1059
		protected bool initialized;
	}
}

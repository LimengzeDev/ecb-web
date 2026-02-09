using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NPOI.HPSF;
using NPOI.POIFS.FileSystem;

namespace NPOI
{
	// Token: 0x02000015 RID: 21
	[Serializable]
	public abstract class POIDocument
	{
		// Token: 0x0600006D RID: 109 RVA: 0x0000357D File Offset: 0x0000177D
		protected POIDocument(DirectoryNode dir)
		{
			this.directory = dir;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000358C File Offset: 0x0000178C
		[Obsolete]
		public POIDocument(DirectoryNode dir, POIFSFileSystem fs)
		{
			this.directory = dir;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000359B File Offset: 0x0000179B
		public POIDocument(POIFSFileSystem fs) : this(fs.Root)
		{
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000035A9 File Offset: 0x000017A9
		public void CreateInformationProperties()
		{
			if (!this.initialized)
			{
				this.ReadProperties();
			}
			if (this.sInf == null)
			{
				this.sInf = PropertySetFactory.CreateSummaryInformation();
			}
			if (this.dsInf == null)
			{
				this.dsInf = PropertySetFactory.CreateDocumentSummaryInformation();
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000071 RID: 113 RVA: 0x000035DF File Offset: 0x000017DF
		// (set) Token: 0x06000072 RID: 114 RVA: 0x000035F5 File Offset: 0x000017F5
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

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000073 RID: 115 RVA: 0x000035FE File Offset: 0x000017FE
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00003614 File Offset: 0x00001814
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

		// Token: 0x06000075 RID: 117 RVA: 0x00003620 File Offset: 0x00001820
		protected void ReadProperties()
		{
			PropertySet propertySet = this.GetPropertySet("\u0005DocumentSummaryInformation");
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

		// Token: 0x06000076 RID: 118 RVA: 0x00003680 File Offset: 0x00001880
		protected PropertySet GetPropertySet(string setName)
		{
			if (this.directory == null || !this.directory.HasEntry(setName))
			{
				return null;
			}
			DocumentInputStream stream;
			try
			{
				stream = this.directory.CreateDocumentInputStream(setName);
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

		// Token: 0x06000077 RID: 119 RVA: 0x000036F8 File Offset: 0x000018F8
		protected void WriteProperties(POIFSFileSystem outFS)
		{
			this.WriteProperties(outFS, null);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003704 File Offset: 0x00001904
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
				this.WritePropertySet("\u0005DocumentSummaryInformation", this.dsInf, outFS);
				if (writtenEntries != null)
				{
					writtenEntries.Add("\u0005DocumentSummaryInformation");
				}
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003764 File Offset: 0x00001964
		protected void WritePropertySet(string name, PropertySet Set, POIFSFileSystem outFS)
		{
			try
			{
				MutablePropertySet mutablePropertySet = new MutablePropertySet(Set);
				using (MemoryStream memoryStream = new MemoryStream())
				{
					mutablePropertySet.Write(memoryStream);
					byte[] buffer = memoryStream.ToArray();
					using (MemoryStream memoryStream2 = new MemoryStream(buffer))
					{
						outFS.CreateDocument(memoryStream2, name);
					}
				}
			}
			catch (WritingNotSupportedException)
			{
			}
		}

		// Token: 0x0600007A RID: 122
		public abstract void Write(Stream out1);

		// Token: 0x0600007B RID: 123 RVA: 0x000037E4 File Offset: 0x000019E4
		[Obsolete]
		protected void CopyNodes(POIFSFileSystem source, POIFSFileSystem target, List<string> excepts)
		{
			EntryUtils.CopyNodes(source, target, excepts);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000037EE File Offset: 0x000019EE
		[Obsolete]
		protected void CopyNodes(DirectoryNode sourceRoot, DirectoryNode targetRoot, List<string> excepts)
		{
			EntryUtils.CopyNodes(sourceRoot, targetRoot, excepts);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000037F8 File Offset: 0x000019F8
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

		// Token: 0x0600007E RID: 126 RVA: 0x00003828 File Offset: 0x00001A28
		[Obsolete]
		private void CopyNodeRecursively(Entry entry, DirectoryEntry target)
		{
			EntryUtils.CopyNodeRecursively(entry, target);
		}

		// Token: 0x04000043 RID: 67
		protected SummaryInformation sInf;

		// Token: 0x04000044 RID: 68
		protected DocumentSummaryInformation dsInf;

		// Token: 0x04000045 RID: 69
		protected DirectoryNode directory;

		// Token: 0x04000046 RID: 70
		protected bool initialized;
	}
}

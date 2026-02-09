using System;
using System.Collections;
using NPOI.POIFS.Dev;
using NPOI.POIFS.Properties;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x0200030E RID: 782
	public class DocumentNode : EntryNode, POIFSViewable, DocumentEntry, Entry
	{
		// Token: 0x06001D9D RID: 7581 RVA: 0x00067705 File Offset: 0x00065905
		public DocumentNode(DocumentProperty property, DirectoryNode parent) : base(property, parent)
		{
			this._document = property.Document;
		}

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x06001D9E RID: 7582 RVA: 0x0006771B File Offset: 0x0006591B
		public POIFSDocument Document
		{
			get
			{
				return this._document;
			}
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06001D9F RID: 7583 RVA: 0x00067723 File Offset: 0x00065923
		public int Size
		{
			get
			{
				return base.Property.Size;
			}
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06001DA0 RID: 7584 RVA: 0x00067730 File Offset: 0x00065930
		public override bool IsDocumentEntry
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06001DA1 RID: 7585 RVA: 0x00067733 File Offset: 0x00065933
		protected override bool IsDeleteOK
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06001DA2 RID: 7586 RVA: 0x00067736 File Offset: 0x00065936
		public Array ViewableArray
		{
			get
			{
				return new object[0];
			}
		}

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06001DA3 RID: 7587 RVA: 0x00067740 File Offset: 0x00065940
		public IEnumerator ViewableIterator
		{
			get
			{
				return ((IEnumerable)new ArrayList
				{
					base.Property,
					this._document
				}).GetEnumerator();
			}
		}

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06001DA4 RID: 7588 RVA: 0x00067773 File Offset: 0x00065973
		public bool PreferArray
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06001DA5 RID: 7589 RVA: 0x00067776 File Offset: 0x00065976
		public string ShortDescription
		{
			get
			{
				return base.Name;
			}
		}

		// Token: 0x040010A9 RID: 4265
		private POIFSDocument _document;
	}
}

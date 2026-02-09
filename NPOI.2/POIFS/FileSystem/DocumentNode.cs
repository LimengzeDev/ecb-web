using System;
using System.Collections;
using NPOI.POIFS.Dev;
using NPOI.POIFS.Properties;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000243 RID: 579
	public class DocumentNode : EntryNode, POIFSViewable, DocumentEntry, Entry, IDisposable
	{
		// Token: 0x06001540 RID: 5440 RVA: 0x00039629 File Offset: 0x00037829
		public void Dispose()
		{
			this._document = null;
		}

		// Token: 0x06001541 RID: 5441 RVA: 0x00039632 File Offset: 0x00037832
		public DocumentNode(DocumentProperty property, DirectoryNode parent) : base(property, parent)
		{
			this._document = property.Document;
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06001542 RID: 5442 RVA: 0x00039648 File Offset: 0x00037848
		public POIFSDocument Document
		{
			get
			{
				return this._document;
			}
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06001543 RID: 5443 RVA: 0x00039650 File Offset: 0x00037850
		public int Size
		{
			get
			{
				return base.Property.Size;
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06001544 RID: 5444 RVA: 0x0003965D File Offset: 0x0003785D
		public override bool IsDocumentEntry
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06001545 RID: 5445 RVA: 0x00039660 File Offset: 0x00037860
		protected override bool IsDeleteOK
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06001546 RID: 5446 RVA: 0x00039663 File Offset: 0x00037863
		public Array ViewableArray
		{
			get
			{
				return new object[0];
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001547 RID: 5447 RVA: 0x0003966C File Offset: 0x0003786C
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

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06001548 RID: 5448 RVA: 0x0003969F File Offset: 0x0003789F
		public bool PreferArray
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06001549 RID: 5449 RVA: 0x000396A2 File Offset: 0x000378A2
		public string ShortDescription
		{
			get
			{
				return base.Name;
			}
		}

		// Token: 0x04000967 RID: 2407
		private POIFSDocument _document;
	}
}

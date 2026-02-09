using System;
using System.Collections;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200052C RID: 1324
	public sealed class CatalogPartCollection : ReadOnlyCollectionBase
	{
		// Token: 0x06004320 RID: 17184 RVA: 0x000DCD7E File Offset: 0x000DAF7E
		public CatalogPartCollection()
		{
		}

		// Token: 0x06004321 RID: 17185 RVA: 0x000DCD86 File Offset: 0x000DAF86
		public CatalogPartCollection(ICollection catalogParts)
		{
			this.Initialize(null, catalogParts);
		}

		// Token: 0x06004322 RID: 17186 RVA: 0x000DCD96 File Offset: 0x000DAF96
		public CatalogPartCollection(CatalogPartCollection existingCatalogParts, ICollection catalogParts)
		{
			this.Initialize(existingCatalogParts, catalogParts);
		}

		// Token: 0x170013AA RID: 5034
		public CatalogPart this[int index]
		{
			get
			{
				return (CatalogPart)base.InnerList[index];
			}
		}

		// Token: 0x170013AB RID: 5035
		public CatalogPart this[string id]
		{
			get
			{
				foreach (object obj in base.InnerList)
				{
					CatalogPart catalogPart = (CatalogPart)obj;
					if (string.Equals(catalogPart.ID, id, StringComparison.OrdinalIgnoreCase))
					{
						return catalogPart;
					}
				}
				return null;
			}
		}

		// Token: 0x06004325 RID: 17189 RVA: 0x000DCE24 File Offset: 0x000DB024
		internal int Add(CatalogPart value)
		{
			return base.InnerList.Add(value);
		}

		// Token: 0x06004326 RID: 17190 RVA: 0x00043BD8 File Offset: 0x00041DD8
		public bool Contains(CatalogPart catalogPart)
		{
			return base.InnerList.Contains(catalogPart);
		}

		// Token: 0x06004327 RID: 17191 RVA: 0x000DCE32 File Offset: 0x000DB032
		public void CopyTo(CatalogPart[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x06004328 RID: 17192 RVA: 0x00043BCA File Offset: 0x00041DCA
		public int IndexOf(CatalogPart catalogPart)
		{
			return base.InnerList.IndexOf(catalogPart);
		}

		// Token: 0x06004329 RID: 17193 RVA: 0x000DCE44 File Offset: 0x000DB044
		private void Initialize(CatalogPartCollection existingCatalogParts, ICollection catalogParts)
		{
			if (existingCatalogParts != null)
			{
				foreach (object obj in existingCatalogParts)
				{
					CatalogPart value = (CatalogPart)obj;
					base.InnerList.Add(value);
				}
			}
			if (catalogParts != null)
			{
				foreach (object obj2 in catalogParts)
				{
					if (obj2 == null)
					{
						throw new ArgumentException(SR.GetString("Collection_CantAddNull"), "catalogParts");
					}
					if (!(obj2 is CatalogPart))
					{
						throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[]
						{
							"CatalogPart"
						}), "catalogParts");
					}
					base.InnerList.Add(obj2);
				}
			}
		}

		// Token: 0x040025C1 RID: 9665
		public static readonly CatalogPartCollection Empty = new CatalogPartCollection();
	}
}

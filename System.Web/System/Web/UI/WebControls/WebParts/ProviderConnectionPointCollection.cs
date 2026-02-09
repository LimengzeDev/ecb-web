using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000563 RID: 1379
	public sealed class ProviderConnectionPointCollection : ReadOnlyCollectionBase
	{
		// Token: 0x06004608 RID: 17928 RVA: 0x000DCD7E File Offset: 0x000DAF7E
		public ProviderConnectionPointCollection()
		{
		}

		// Token: 0x06004609 RID: 17929 RVA: 0x000E6F60 File Offset: 0x000E5160
		public ProviderConnectionPointCollection(ICollection connectionPoints)
		{
			if (connectionPoints == null)
			{
				throw new ArgumentNullException("connectionPoints");
			}
			this._ids = new HybridDictionary(connectionPoints.Count, true);
			foreach (object obj in connectionPoints)
			{
				if (obj == null)
				{
					throw new ArgumentException(SR.GetString("Collection_CantAddNull"), "connectionPoints");
				}
				ProviderConnectionPoint providerConnectionPoint = obj as ProviderConnectionPoint;
				if (providerConnectionPoint == null)
				{
					throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[]
					{
						"ProviderConnectionPoint"
					}), "connectionPoints");
				}
				string id = providerConnectionPoint.ID;
				if (this._ids.Contains(id))
				{
					throw new ArgumentException(SR.GetString("WebPart_Collection_DuplicateID", new object[]
					{
						"ProviderConnectionPoint",
						id
					}), "connectionPoints");
				}
				base.InnerList.Add(providerConnectionPoint);
				this._ids.Add(id, providerConnectionPoint);
			}
		}

		// Token: 0x1700149F RID: 5279
		// (get) Token: 0x0600460A RID: 17930 RVA: 0x000E7074 File Offset: 0x000E5274
		public ProviderConnectionPoint Default
		{
			get
			{
				return this[ConnectionPoint.DefaultID];
			}
		}

		// Token: 0x170014A0 RID: 5280
		public ProviderConnectionPoint this[int index]
		{
			get
			{
				return (ProviderConnectionPoint)base.InnerList[index];
			}
		}

		// Token: 0x170014A1 RID: 5281
		public ProviderConnectionPoint this[string id]
		{
			get
			{
				if (this._ids == null)
				{
					return null;
				}
				return (ProviderConnectionPoint)this._ids[id];
			}
		}

		// Token: 0x0600460D RID: 17933 RVA: 0x00043BD8 File Offset: 0x00041DD8
		public bool Contains(ProviderConnectionPoint connectionPoint)
		{
			return base.InnerList.Contains(connectionPoint);
		}

		// Token: 0x0600460E RID: 17934 RVA: 0x00043BCA File Offset: 0x00041DCA
		public int IndexOf(ProviderConnectionPoint connectionPoint)
		{
			return base.InnerList.IndexOf(connectionPoint);
		}

		// Token: 0x0600460F RID: 17935 RVA: 0x000DCE32 File Offset: 0x000DB032
		public void CopyTo(ProviderConnectionPoint[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x0400268B RID: 9867
		private HybridDictionary _ids;
	}
}

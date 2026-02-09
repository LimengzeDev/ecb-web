using System;
using System.Collections;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000582 RID: 1410
	public sealed class WebPartCollection : ReadOnlyCollectionBase
	{
		// Token: 0x06004778 RID: 18296 RVA: 0x000DCD7E File Offset: 0x000DAF7E
		public WebPartCollection()
		{
		}

		// Token: 0x06004779 RID: 18297 RVA: 0x000EBAC4 File Offset: 0x000E9CC4
		public WebPartCollection(ICollection webParts)
		{
			if (webParts == null)
			{
				throw new ArgumentNullException("webParts");
			}
			foreach (object obj in webParts)
			{
				if (obj == null)
				{
					throw new ArgumentException(SR.GetString("Collection_CantAddNull"), "webParts");
				}
				if (!(obj is WebPart))
				{
					throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[]
					{
						"WebPart"
					}), "webParts");
				}
				base.InnerList.Add(obj);
			}
		}

		// Token: 0x0600477A RID: 18298 RVA: 0x000DCE24 File Offset: 0x000DB024
		internal int Add(WebPart value)
		{
			return base.InnerList.Add(value);
		}

		// Token: 0x0600477B RID: 18299 RVA: 0x00043BD8 File Offset: 0x00041DD8
		public bool Contains(WebPart value)
		{
			return base.InnerList.Contains(value);
		}

		// Token: 0x0600477C RID: 18300 RVA: 0x00043BCA File Offset: 0x00041DCA
		public int IndexOf(WebPart value)
		{
			return base.InnerList.IndexOf(value);
		}

		// Token: 0x17001510 RID: 5392
		public WebPart this[int index]
		{
			get
			{
				return (WebPart)base.InnerList[index];
			}
		}

		// Token: 0x17001511 RID: 5393
		public WebPart this[string id]
		{
			get
			{
				foreach (object obj in base.InnerList)
				{
					WebPart webPart = (WebPart)obj;
					if (string.Equals(webPart.ID, id, StringComparison.OrdinalIgnoreCase))
					{
						return webPart;
					}
					GenericWebPart genericWebPart = webPart as GenericWebPart;
					if (genericWebPart != null)
					{
						Control childControl = genericWebPart.ChildControl;
						if (childControl != null && string.Equals(childControl.ID, id, StringComparison.OrdinalIgnoreCase))
						{
							return genericWebPart;
						}
					}
					ProxyWebPart proxyWebPart = webPart as ProxyWebPart;
					if (proxyWebPart != null && (string.Equals(proxyWebPart.OriginalID, id, StringComparison.OrdinalIgnoreCase) || string.Equals(proxyWebPart.GenericWebPartID, id, StringComparison.OrdinalIgnoreCase)))
					{
						return proxyWebPart;
					}
				}
				return null;
			}
		}

		// Token: 0x0600477F RID: 18303 RVA: 0x000DCE32 File Offset: 0x000DB032
		public void CopyTo(WebPart[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}
	}
}

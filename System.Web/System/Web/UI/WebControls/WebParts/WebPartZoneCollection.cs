using System;
using System.Collections;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005B9 RID: 1465
	public sealed class WebPartZoneCollection : ReadOnlyCollectionBase
	{
		// Token: 0x06004A5C RID: 19036 RVA: 0x000DCD7E File Offset: 0x000DAF7E
		public WebPartZoneCollection()
		{
		}

		// Token: 0x06004A5D RID: 19037 RVA: 0x000F71D8 File Offset: 0x000F53D8
		public WebPartZoneCollection(ICollection webPartZones)
		{
			if (webPartZones == null)
			{
				throw new ArgumentNullException("webPartZones");
			}
			foreach (object obj in webPartZones)
			{
				if (obj == null)
				{
					throw new ArgumentException(SR.GetString("Collection_CantAddNull"), "webPartZones");
				}
				if (!(obj is WebPartZone))
				{
					throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[]
					{
						"WebPartZone"
					}), "webPartZones");
				}
				base.InnerList.Add(obj);
			}
		}

		// Token: 0x06004A5E RID: 19038 RVA: 0x000DCE24 File Offset: 0x000DB024
		internal int Add(WebPartZoneBase value)
		{
			return base.InnerList.Add(value);
		}

		// Token: 0x06004A5F RID: 19039 RVA: 0x00043BD8 File Offset: 0x00041DD8
		public bool Contains(WebPartZoneBase value)
		{
			return base.InnerList.Contains(value);
		}

		// Token: 0x06004A60 RID: 19040 RVA: 0x00043BCA File Offset: 0x00041DCA
		public int IndexOf(WebPartZoneBase value)
		{
			return base.InnerList.IndexOf(value);
		}

		// Token: 0x170015E5 RID: 5605
		public WebPartZoneBase this[int index]
		{
			get
			{
				return (WebPartZoneBase)base.InnerList[index];
			}
		}

		// Token: 0x170015E6 RID: 5606
		public WebPartZoneBase this[string id]
		{
			get
			{
				WebPartZoneBase result = null;
				foreach (object obj in base.InnerList)
				{
					WebPartZoneBase webPartZoneBase = (WebPartZoneBase)obj;
					if (string.Equals(webPartZoneBase.ID, id, StringComparison.OrdinalIgnoreCase))
					{
						result = webPartZoneBase;
						break;
					}
				}
				return result;
			}
		}

		// Token: 0x06004A63 RID: 19043 RVA: 0x000DCE32 File Offset: 0x000DB032
		public void CopyTo(WebPartZoneBase[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}
	}
}

using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005B3 RID: 1459
	public sealed class WebPartVerbCollection : ReadOnlyCollectionBase
	{
		// Token: 0x060049DD RID: 18909 RVA: 0x000F5189 File Offset: 0x000F3389
		public WebPartVerbCollection()
		{
			this.Initialize(null, null);
		}

		// Token: 0x060049DE RID: 18910 RVA: 0x000F5199 File Offset: 0x000F3399
		public WebPartVerbCollection(ICollection verbs)
		{
			this.Initialize(null, verbs);
		}

		// Token: 0x060049DF RID: 18911 RVA: 0x000F51A9 File Offset: 0x000F33A9
		public WebPartVerbCollection(WebPartVerbCollection existingVerbs, ICollection verbs)
		{
			this.Initialize(existingVerbs, verbs);
		}

		// Token: 0x170015AE RID: 5550
		public WebPartVerb this[int index]
		{
			get
			{
				return (WebPartVerb)base.InnerList[index];
			}
		}

		// Token: 0x170015AF RID: 5551
		internal WebPartVerb this[string id]
		{
			get
			{
				return (WebPartVerb)this._ids[id];
			}
		}

		// Token: 0x060049E2 RID: 18914 RVA: 0x000DCE24 File Offset: 0x000DB024
		internal int Add(WebPartVerb value)
		{
			return base.InnerList.Add(value);
		}

		// Token: 0x060049E3 RID: 18915 RVA: 0x00043BD8 File Offset: 0x00041DD8
		public bool Contains(WebPartVerb value)
		{
			return base.InnerList.Contains(value);
		}

		// Token: 0x060049E4 RID: 18916 RVA: 0x000DCE32 File Offset: 0x000DB032
		public void CopyTo(WebPartVerb[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x060049E5 RID: 18917 RVA: 0x00043BCA File Offset: 0x00041DCA
		public int IndexOf(WebPartVerb value)
		{
			return base.InnerList.IndexOf(value);
		}

		// Token: 0x060049E6 RID: 18918 RVA: 0x000F51E0 File Offset: 0x000F33E0
		private void Initialize(WebPartVerbCollection existingVerbs, ICollection verbs)
		{
			int initialSize = ((existingVerbs != null) ? existingVerbs.Count : 0) + ((verbs != null) ? verbs.Count : 0);
			this._ids = new HybridDictionary(initialSize, true);
			if (existingVerbs != null)
			{
				foreach (object obj in existingVerbs)
				{
					WebPartVerb webPartVerb = (WebPartVerb)obj;
					if (this._ids.Contains(webPartVerb.ID))
					{
						throw new ArgumentException(SR.GetString("WebPart_Collection_DuplicateID", new object[]
						{
							"WebPartVerb",
							webPartVerb.ID
						}), "existingVerbs");
					}
					this._ids.Add(webPartVerb.ID, webPartVerb);
					base.InnerList.Add(webPartVerb);
				}
			}
			if (verbs != null)
			{
				foreach (object obj2 in verbs)
				{
					if (obj2 == null)
					{
						throw new ArgumentException(SR.GetString("Collection_CantAddNull"), "verbs");
					}
					WebPartVerb webPartVerb2 = obj2 as WebPartVerb;
					if (webPartVerb2 == null)
					{
						throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[]
						{
							"WebPartVerb"
						}), "verbs");
					}
					if (this._ids.Contains(webPartVerb2.ID))
					{
						throw new ArgumentException(SR.GetString("WebPart_Collection_DuplicateID", new object[]
						{
							"WebPartVerb",
							webPartVerb2.ID
						}), "verbs");
					}
					this._ids.Add(webPartVerb2.ID, webPartVerb2);
					base.InnerList.Add(webPartVerb2);
				}
			}
		}

		// Token: 0x040027BB RID: 10171
		private HybridDictionary _ids;

		// Token: 0x040027BC RID: 10172
		public static readonly WebPartVerbCollection Empty = new WebPartVerbCollection();
	}
}

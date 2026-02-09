using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000591 RID: 1425
	public sealed class WebPartDescriptionCollection : ReadOnlyCollectionBase
	{
		// Token: 0x060047F7 RID: 18423 RVA: 0x000DCD7E File Offset: 0x000DAF7E
		public WebPartDescriptionCollection()
		{
		}

		// Token: 0x060047F8 RID: 18424 RVA: 0x000EC9D0 File Offset: 0x000EABD0
		public WebPartDescriptionCollection(ICollection webPartDescriptions)
		{
			if (webPartDescriptions == null)
			{
				throw new ArgumentNullException("webPartDescriptions");
			}
			this._ids = new HybridDictionary(webPartDescriptions.Count, true);
			foreach (object obj in webPartDescriptions)
			{
				if (obj == null)
				{
					throw new ArgumentException(SR.GetString("Collection_CantAddNull"), "webPartDescriptions");
				}
				WebPartDescription webPartDescription = obj as WebPartDescription;
				if (webPartDescription == null)
				{
					throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[]
					{
						"WebPartDescription"
					}), "webPartDescriptions");
				}
				string id = webPartDescription.ID;
				if (this._ids.Contains(id))
				{
					throw new ArgumentException(SR.GetString("WebPart_Collection_DuplicateID", new object[]
					{
						"WebPartDescription",
						id
					}), "webPartDescriptions");
				}
				base.InnerList.Add(webPartDescription);
				this._ids.Add(id, webPartDescription);
			}
		}

		// Token: 0x060047F9 RID: 18425 RVA: 0x00043BD8 File Offset: 0x00041DD8
		public bool Contains(WebPartDescription value)
		{
			return base.InnerList.Contains(value);
		}

		// Token: 0x060047FA RID: 18426 RVA: 0x00043BCA File Offset: 0x00041DCA
		public int IndexOf(WebPartDescription value)
		{
			return base.InnerList.IndexOf(value);
		}

		// Token: 0x17001545 RID: 5445
		public WebPartDescription this[int index]
		{
			get
			{
				return (WebPartDescription)base.InnerList[index];
			}
		}

		// Token: 0x17001546 RID: 5446
		public WebPartDescription this[string id]
		{
			get
			{
				if (this._ids == null)
				{
					return null;
				}
				return (WebPartDescription)this._ids[id];
			}
		}

		// Token: 0x060047FD RID: 18429 RVA: 0x000DCE32 File Offset: 0x000DB032
		public void CopyTo(WebPartDescription[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x04002719 RID: 10009
		private HybridDictionary _ids;
	}
}

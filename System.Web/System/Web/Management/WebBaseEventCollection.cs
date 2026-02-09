using System;
using System.Collections;

namespace System.Web.Management
{
	// Token: 0x020001A0 RID: 416
	public sealed class WebBaseEventCollection : ReadOnlyCollectionBase
	{
		// Token: 0x060015F7 RID: 5623 RVA: 0x00043B24 File Offset: 0x00041D24
		public WebBaseEventCollection(ICollection events)
		{
			if (events == null)
			{
				throw new ArgumentNullException("events");
			}
			foreach (object obj in events)
			{
				WebBaseEvent value = (WebBaseEvent)obj;
				base.InnerList.Add(value);
			}
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x00043B94 File Offset: 0x00041D94
		internal WebBaseEventCollection(WebBaseEvent eventRaised)
		{
			if (eventRaised == null)
			{
				throw new ArgumentNullException("eventRaised");
			}
			base.InnerList.Add(eventRaised);
		}

		// Token: 0x1700067F RID: 1663
		public WebBaseEvent this[int index]
		{
			get
			{
				return (WebBaseEvent)base.InnerList[index];
			}
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x00043BCA File Offset: 0x00041DCA
		public int IndexOf(WebBaseEvent value)
		{
			return base.InnerList.IndexOf(value);
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x00043BD8 File Offset: 0x00041DD8
		public bool Contains(WebBaseEvent value)
		{
			return base.InnerList.Contains(value);
		}
	}
}

using System;
using System.Collections;

namespace System.Windows.Forms
{
	// Token: 0x02000253 RID: 595
	public class FormCollection : ReadOnlyCollectionBase
	{
		// Token: 0x170008AF RID: 2223
		public virtual Form this[string name]
		{
			get
			{
				if (name != null)
				{
					object collectionSyncRoot = FormCollection.CollectionSyncRoot;
					lock (collectionSyncRoot)
					{
						foreach (object obj in base.InnerList)
						{
							Form form = (Form)obj;
							if (string.Equals(form.Name, name, StringComparison.OrdinalIgnoreCase))
							{
								return form;
							}
						}
					}
				}
				return null;
			}
		}

		// Token: 0x170008B0 RID: 2224
		public virtual Form this[int index]
		{
			get
			{
				Form result = null;
				object collectionSyncRoot = FormCollection.CollectionSyncRoot;
				lock (collectionSyncRoot)
				{
					result = (Form)base.InnerList[index];
				}
				return result;
			}
		}

		// Token: 0x0600243D RID: 9277 RVA: 0x000B0BC8 File Offset: 0x000AEDC8
		internal void Add(Form form)
		{
			object collectionSyncRoot = FormCollection.CollectionSyncRoot;
			lock (collectionSyncRoot)
			{
				base.InnerList.Add(form);
			}
		}

		// Token: 0x0600243E RID: 9278 RVA: 0x000B0C10 File Offset: 0x000AEE10
		internal bool Contains(Form form)
		{
			bool result = false;
			object collectionSyncRoot = FormCollection.CollectionSyncRoot;
			lock (collectionSyncRoot)
			{
				result = base.InnerList.Contains(form);
			}
			return result;
		}

		// Token: 0x0600243F RID: 9279 RVA: 0x000B0C5C File Offset: 0x000AEE5C
		internal void Remove(Form form)
		{
			object collectionSyncRoot = FormCollection.CollectionSyncRoot;
			lock (collectionSyncRoot)
			{
				base.InnerList.Remove(form);
			}
		}

		// Token: 0x04000F8E RID: 3982
		internal static object CollectionSyncRoot = new object();
	}
}

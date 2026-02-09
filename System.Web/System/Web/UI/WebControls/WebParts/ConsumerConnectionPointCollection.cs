using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000535 RID: 1333
	public sealed class ConsumerConnectionPointCollection : ReadOnlyCollectionBase
	{
		// Token: 0x060043F1 RID: 17393 RVA: 0x000DCD7E File Offset: 0x000DAF7E
		public ConsumerConnectionPointCollection()
		{
		}

		// Token: 0x060043F2 RID: 17394 RVA: 0x000E18AC File Offset: 0x000DFAAC
		public ConsumerConnectionPointCollection(ICollection connectionPoints)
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
				ConsumerConnectionPoint consumerConnectionPoint = obj as ConsumerConnectionPoint;
				if (consumerConnectionPoint == null)
				{
					throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[]
					{
						"ConsumerConnectionPoint"
					}), "connectionPoints");
				}
				string id = consumerConnectionPoint.ID;
				if (this._ids.Contains(id))
				{
					throw new ArgumentException(SR.GetString("WebPart_Collection_DuplicateID", new object[]
					{
						"ConsumerConnectionPoint",
						id
					}), "connectionPoints");
				}
				base.InnerList.Add(consumerConnectionPoint);
				this._ids.Add(id, consumerConnectionPoint);
			}
		}

		// Token: 0x170013ED RID: 5101
		// (get) Token: 0x060043F3 RID: 17395 RVA: 0x000E19C0 File Offset: 0x000DFBC0
		public ConsumerConnectionPoint Default
		{
			get
			{
				return this[ConnectionPoint.DefaultID];
			}
		}

		// Token: 0x170013EE RID: 5102
		public ConsumerConnectionPoint this[int index]
		{
			get
			{
				return (ConsumerConnectionPoint)base.InnerList[index];
			}
		}

		// Token: 0x170013EF RID: 5103
		public ConsumerConnectionPoint this[string id]
		{
			get
			{
				if (this._ids == null)
				{
					return null;
				}
				return (ConsumerConnectionPoint)this._ids[id];
			}
		}

		// Token: 0x060043F6 RID: 17398 RVA: 0x00043BD8 File Offset: 0x00041DD8
		public bool Contains(ConsumerConnectionPoint connectionPoint)
		{
			return base.InnerList.Contains(connectionPoint);
		}

		// Token: 0x060043F7 RID: 17399 RVA: 0x00043BCA File Offset: 0x00041DCA
		public int IndexOf(ConsumerConnectionPoint connectionPoint)
		{
			return base.InnerList.IndexOf(connectionPoint);
		}

		// Token: 0x060043F8 RID: 17400 RVA: 0x000DCE32 File Offset: 0x000DB032
		public void CopyTo(ConsumerConnectionPoint[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x04002619 RID: 9753
		private HybridDictionary _ids;
	}
}

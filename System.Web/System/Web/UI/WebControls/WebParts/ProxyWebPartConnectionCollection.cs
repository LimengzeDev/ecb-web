using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000565 RID: 1381
	[Editor("System.ComponentModel.Design.CollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public sealed class ProxyWebPartConnectionCollection : CollectionBase
	{
		// Token: 0x170014A7 RID: 5287
		// (get) Token: 0x0600461C RID: 17948 RVA: 0x000E7324 File Offset: 0x000E5524
		public bool IsReadOnly
		{
			get
			{
				return this._webPartManager != null && this._webPartManager.StaticConnections.IsReadOnly;
			}
		}

		// Token: 0x170014A8 RID: 5288
		public WebPartConnection this[int index]
		{
			get
			{
				return (WebPartConnection)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x170014A9 RID: 5289
		public WebPartConnection this[string id]
		{
			get
			{
				foreach (object obj in base.List)
				{
					WebPartConnection webPartConnection = (WebPartConnection)obj;
					if (webPartConnection != null && string.Equals(webPartConnection.ID, id, StringComparison.OrdinalIgnoreCase))
					{
						return webPartConnection;
					}
				}
				return null;
			}
		}

		// Token: 0x06004620 RID: 17952 RVA: 0x0001722B File Offset: 0x0001542B
		public int Add(WebPartConnection value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06004621 RID: 17953 RVA: 0x000E73C0 File Offset: 0x000E55C0
		private void CheckReadOnly()
		{
			if (this.IsReadOnly)
			{
				throw new InvalidOperationException(SR.GetString("ProxyWebPartConnectionCollection_ReadOnly"));
			}
		}

		// Token: 0x06004622 RID: 17954 RVA: 0x000172D4 File Offset: 0x000154D4
		public bool Contains(WebPartConnection value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06004623 RID: 17955 RVA: 0x000172E2 File Offset: 0x000154E2
		public void CopyTo(WebPartConnection[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06004624 RID: 17956 RVA: 0x000172F1 File Offset: 0x000154F1
		public int IndexOf(WebPartConnection value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06004625 RID: 17957 RVA: 0x000172FF File Offset: 0x000154FF
		public void Insert(int index, WebPartConnection value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06004626 RID: 17958 RVA: 0x000E73DC File Offset: 0x000E55DC
		protected override void OnClear()
		{
			this.CheckReadOnly();
			if (this._webPartManager != null)
			{
				foreach (object obj in this)
				{
					WebPartConnection value = (WebPartConnection)obj;
					this._webPartManager.StaticConnections.Remove(value);
				}
			}
			base.OnClear();
		}

		// Token: 0x06004627 RID: 17959 RVA: 0x000E7450 File Offset: 0x000E5650
		protected override void OnInsert(int index, object value)
		{
			this.CheckReadOnly();
			if (this._webPartManager != null)
			{
				this._webPartManager.StaticConnections.Insert(index, (WebPartConnection)value);
			}
			base.OnInsert(index, value);
		}

		// Token: 0x06004628 RID: 17960 RVA: 0x000E747F File Offset: 0x000E567F
		protected override void OnRemove(int index, object value)
		{
			this.CheckReadOnly();
			if (this._webPartManager != null)
			{
				this._webPartManager.StaticConnections.Remove((WebPartConnection)value);
			}
			base.OnRemove(index, value);
		}

		// Token: 0x06004629 RID: 17961 RVA: 0x000E74B0 File Offset: 0x000E56B0
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.CheckReadOnly();
			if (this._webPartManager != null)
			{
				int index2 = this._webPartManager.StaticConnections.IndexOf((WebPartConnection)oldValue);
				this._webPartManager.StaticConnections[index2] = (WebPartConnection)newValue;
			}
			base.OnSet(index, oldValue, newValue);
		}

		// Token: 0x0600462A RID: 17962 RVA: 0x000E7504 File Offset: 0x000E5704
		protected override void OnValidate(object value)
		{
			base.OnValidate(value);
			if (value == null)
			{
				throw new ArgumentNullException("value", SR.GetString("Collection_CantAddNull"));
			}
			if (!(value is WebPartConnection))
			{
				throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[]
				{
					"WebPartConnection"
				}));
			}
		}

		// Token: 0x0600462B RID: 17963 RVA: 0x0001730E File Offset: 0x0001550E
		public void Remove(WebPartConnection value)
		{
			base.List.Remove(value);
		}

		// Token: 0x0600462C RID: 17964 RVA: 0x000E7558 File Offset: 0x000E5758
		internal void SetWebPartManager(WebPartManager webPartManager)
		{
			this._webPartManager = webPartManager;
			foreach (object obj in this)
			{
				WebPartConnection value = (WebPartConnection)obj;
				this._webPartManager.StaticConnections.Add(value);
			}
		}

		// Token: 0x04002690 RID: 9872
		private WebPartManager _webPartManager;
	}
}

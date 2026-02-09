using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000584 RID: 1412
	[Editor("System.ComponentModel.Design.CollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public sealed class WebPartConnectionCollection : CollectionBase
	{
		// Token: 0x0600479F RID: 18335 RVA: 0x000EC2BC File Offset: 0x000EA4BC
		internal WebPartConnectionCollection(WebPartManager webPartManager)
		{
			this._webPartManager = webPartManager;
		}

		// Token: 0x17001521 RID: 5409
		// (get) Token: 0x060047A0 RID: 18336 RVA: 0x000EC2CB File Offset: 0x000EA4CB
		public bool IsReadOnly
		{
			get
			{
				return this._readOnly;
			}
		}

		// Token: 0x17001522 RID: 5410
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

		// Token: 0x17001523 RID: 5411
		public WebPartConnection this[string id]
		{
			get
			{
				foreach (object obj in base.List)
				{
					WebPartConnection webPartConnection = (WebPartConnection)obj;
					if (string.Equals(webPartConnection.ID, id, StringComparison.OrdinalIgnoreCase))
					{
						return webPartConnection;
					}
				}
				return null;
			}
		}

		// Token: 0x060047A4 RID: 18340 RVA: 0x0001722B File Offset: 0x0001542B
		public int Add(WebPartConnection value)
		{
			return base.List.Add(value);
		}

		// Token: 0x060047A5 RID: 18341 RVA: 0x000EC33C File Offset: 0x000EA53C
		private void CheckReadOnly()
		{
			if (this._readOnly)
			{
				throw new InvalidOperationException(SR.GetString(this._readOnlyExceptionMessage));
			}
		}

		// Token: 0x060047A6 RID: 18342 RVA: 0x000172D4 File Offset: 0x000154D4
		public bool Contains(WebPartConnection value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x060047A7 RID: 18343 RVA: 0x000EC358 File Offset: 0x000EA558
		internal bool ContainsProvider(WebPart provider)
		{
			foreach (object obj in base.List)
			{
				WebPartConnection webPartConnection = (WebPartConnection)obj;
				if (webPartConnection.Provider == provider)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060047A8 RID: 18344 RVA: 0x000172E2 File Offset: 0x000154E2
		public void CopyTo(WebPartConnection[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x060047A9 RID: 18345 RVA: 0x000172F1 File Offset: 0x000154F1
		public int IndexOf(WebPartConnection value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x060047AA RID: 18346 RVA: 0x000172FF File Offset: 0x000154FF
		public void Insert(int index, WebPartConnection value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x060047AB RID: 18347 RVA: 0x000EC3BC File Offset: 0x000EA5BC
		protected override void OnClear()
		{
			this.CheckReadOnly();
			base.OnClear();
		}

		// Token: 0x060047AC RID: 18348 RVA: 0x000EC3CA File Offset: 0x000EA5CA
		protected override void OnInsert(int index, object value)
		{
			this.CheckReadOnly();
			((WebPartConnection)value).SetWebPartManager(this._webPartManager);
			base.OnInsert(index, value);
		}

		// Token: 0x060047AD RID: 18349 RVA: 0x000EC3EB File Offset: 0x000EA5EB
		protected override void OnRemove(int index, object value)
		{
			this.CheckReadOnly();
			((WebPartConnection)value).SetWebPartManager(null);
			base.OnRemove(index, value);
		}

		// Token: 0x060047AE RID: 18350 RVA: 0x000EC407 File Offset: 0x000EA607
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.CheckReadOnly();
			((WebPartConnection)oldValue).SetWebPartManager(null);
			((WebPartConnection)newValue).SetWebPartManager(this._webPartManager);
			base.OnSet(index, oldValue, newValue);
		}

		// Token: 0x060047AF RID: 18351 RVA: 0x000EC438 File Offset: 0x000EA638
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
				}), "value");
			}
		}

		// Token: 0x060047B0 RID: 18352 RVA: 0x0001730E File Offset: 0x0001550E
		public void Remove(WebPartConnection value)
		{
			base.List.Remove(value);
		}

		// Token: 0x060047B1 RID: 18353 RVA: 0x000EC48F File Offset: 0x000EA68F
		internal void SetReadOnly(string exceptionMessage)
		{
			this._readOnlyExceptionMessage = exceptionMessage;
			this._readOnly = true;
		}

		// Token: 0x04002703 RID: 9987
		private bool _readOnly;

		// Token: 0x04002704 RID: 9988
		private string _readOnlyExceptionMessage;

		// Token: 0x04002705 RID: 9989
		private WebPartManager _webPartManager;
	}
}

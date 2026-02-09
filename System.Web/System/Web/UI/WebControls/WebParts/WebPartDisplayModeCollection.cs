using System;
using System.Collections;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000595 RID: 1429
	public sealed class WebPartDisplayModeCollection : CollectionBase
	{
		// Token: 0x0600480C RID: 18444 RVA: 0x000171F2 File Offset: 0x000153F2
		internal WebPartDisplayModeCollection()
		{
		}

		// Token: 0x1700154D RID: 5453
		// (get) Token: 0x0600480D RID: 18445 RVA: 0x000ECB75 File Offset: 0x000EAD75
		public bool IsReadOnly
		{
			get
			{
				return this._readOnly;
			}
		}

		// Token: 0x1700154E RID: 5454
		public WebPartDisplayMode this[int index]
		{
			get
			{
				return (WebPartDisplayMode)base.List[index];
			}
		}

		// Token: 0x1700154F RID: 5455
		public WebPartDisplayMode this[string modeName]
		{
			get
			{
				foreach (object obj in base.List)
				{
					WebPartDisplayMode webPartDisplayMode = (WebPartDisplayMode)obj;
					if (string.Equals(webPartDisplayMode.Name, modeName, StringComparison.OrdinalIgnoreCase))
					{
						return webPartDisplayMode;
					}
				}
				return null;
			}
		}

		// Token: 0x06004810 RID: 18448 RVA: 0x0001722B File Offset: 0x0001542B
		public int Add(WebPartDisplayMode value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06004811 RID: 18449 RVA: 0x000ECBF8 File Offset: 0x000EADF8
		internal int AddInternal(WebPartDisplayMode value)
		{
			bool readOnly = this._readOnly;
			this._readOnly = false;
			int result;
			try
			{
				try
				{
					result = base.List.Add(value);
				}
				finally
				{
					this._readOnly = readOnly;
				}
			}
			catch
			{
				throw;
			}
			return result;
		}

		// Token: 0x06004812 RID: 18450 RVA: 0x000ECC4C File Offset: 0x000EAE4C
		private void CheckReadOnly()
		{
			if (this._readOnly)
			{
				throw new InvalidOperationException(SR.GetString(this._readOnlyExceptionMessage));
			}
		}

		// Token: 0x06004813 RID: 18451 RVA: 0x000172D4 File Offset: 0x000154D4
		public bool Contains(WebPartDisplayMode value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06004814 RID: 18452 RVA: 0x000172E2 File Offset: 0x000154E2
		public void CopyTo(WebPartDisplayMode[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06004815 RID: 18453 RVA: 0x000172F1 File Offset: 0x000154F1
		public int IndexOf(WebPartDisplayMode value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06004816 RID: 18454 RVA: 0x000172FF File Offset: 0x000154FF
		public void Insert(int index, WebPartDisplayMode value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06004817 RID: 18455 RVA: 0x000ECC67 File Offset: 0x000EAE67
		protected override void OnClear()
		{
			throw new InvalidOperationException(SR.GetString("WebPartDisplayModeCollection_CantRemove"));
		}

		// Token: 0x06004818 RID: 18456 RVA: 0x000ECC78 File Offset: 0x000EAE78
		protected override void OnInsert(int index, object value)
		{
			this.CheckReadOnly();
			WebPartDisplayMode webPartDisplayMode = (WebPartDisplayMode)value;
			foreach (object obj in base.List)
			{
				WebPartDisplayMode webPartDisplayMode2 = (WebPartDisplayMode)obj;
				if (webPartDisplayMode.Name == webPartDisplayMode2.Name)
				{
					throw new ArgumentException(SR.GetString("WebPartDisplayModeCollection_DuplicateName", new object[]
					{
						webPartDisplayMode.Name
					}));
				}
			}
			base.OnInsert(index, value);
		}

		// Token: 0x06004819 RID: 18457 RVA: 0x000ECC67 File Offset: 0x000EAE67
		protected override void OnRemove(int index, object value)
		{
			throw new InvalidOperationException(SR.GetString("WebPartDisplayModeCollection_CantRemove"));
		}

		// Token: 0x0600481A RID: 18458 RVA: 0x000ECD14 File Offset: 0x000EAF14
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			throw new InvalidOperationException(SR.GetString("WebPartDisplayModeCollection_CantSet"));
		}

		// Token: 0x0600481B RID: 18459 RVA: 0x000ECD28 File Offset: 0x000EAF28
		protected override void OnValidate(object value)
		{
			base.OnValidate(value);
			if (value == null)
			{
				throw new ArgumentNullException("value", SR.GetString("Collection_CantAddNull"));
			}
			if (!(value is WebPartDisplayMode))
			{
				throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[]
				{
					"WebPartDisplayMode"
				}), "value");
			}
		}

		// Token: 0x0600481C RID: 18460 RVA: 0x000ECD7F File Offset: 0x000EAF7F
		internal void SetReadOnly(string exceptionMessage)
		{
			this._readOnlyExceptionMessage = exceptionMessage;
			this._readOnly = true;
		}

		// Token: 0x0400271C RID: 10012
		private bool _readOnly;

		// Token: 0x0400271D RID: 10013
		private string _readOnlyExceptionMessage;
	}
}

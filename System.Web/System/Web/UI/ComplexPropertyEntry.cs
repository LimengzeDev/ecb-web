using System;

namespace System.Web.UI
{
	// Token: 0x02000259 RID: 601
	public class ComplexPropertyEntry : BuilderPropertyEntry
	{
		// Token: 0x06001BAB RID: 7083 RVA: 0x00057394 File Offset: 0x00055594
		internal ComplexPropertyEntry()
		{
		}

		// Token: 0x06001BAC RID: 7084 RVA: 0x0005739C File Offset: 0x0005559C
		internal ComplexPropertyEntry(bool isCollectionItem)
		{
			this._isCollectionItem = isCollectionItem;
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06001BAD RID: 7085 RVA: 0x000573AB File Offset: 0x000555AB
		public bool IsCollectionItem
		{
			get
			{
				return this._isCollectionItem;
			}
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06001BAE RID: 7086 RVA: 0x000573B3 File Offset: 0x000555B3
		// (set) Token: 0x06001BAF RID: 7087 RVA: 0x000573BB File Offset: 0x000555BB
		public bool ReadOnly
		{
			get
			{
				return this._readOnly;
			}
			set
			{
				this._readOnly = value;
			}
		}

		// Token: 0x040018CC RID: 6348
		private bool _readOnly;

		// Token: 0x040018CD RID: 6349
		private bool _isCollectionItem;
	}
}

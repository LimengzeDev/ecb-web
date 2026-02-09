using System;

namespace System.Web.UI
{
	// Token: 0x0200031C RID: 796
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class UrlPropertyAttribute : Attribute
	{
		// Token: 0x06002510 RID: 9488 RVA: 0x0007A5A2 File Offset: 0x000787A2
		public UrlPropertyAttribute() : this("*.*")
		{
		}

		// Token: 0x06002511 RID: 9489 RVA: 0x0007A5AF File Offset: 0x000787AF
		public UrlPropertyAttribute(string filter)
		{
			if (filter == null)
			{
				this._filter = "*.*";
				return;
			}
			this._filter = filter;
		}

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x06002512 RID: 9490 RVA: 0x0007A5CD File Offset: 0x000787CD
		public string Filter
		{
			get
			{
				return this._filter;
			}
		}

		// Token: 0x06002513 RID: 9491 RVA: 0x0007A5D5 File Offset: 0x000787D5
		public override int GetHashCode()
		{
			return this.Filter.GetHashCode();
		}

		// Token: 0x06002514 RID: 9492 RVA: 0x0007A5E4 File Offset: 0x000787E4
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			UrlPropertyAttribute urlPropertyAttribute = obj as UrlPropertyAttribute;
			return urlPropertyAttribute != null && this.Filter.Equals(urlPropertyAttribute.Filter);
		}

		// Token: 0x04001D6A RID: 7530
		private string _filter;
	}
}

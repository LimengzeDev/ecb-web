using System;

namespace System.Web.Caching
{
	// Token: 0x02000882 RID: 2178
	[Serializable]
	public sealed class HeaderElement
	{
		// Token: 0x17001CB2 RID: 7346
		// (get) Token: 0x0600669A RID: 26266 RVA: 0x00169592 File Offset: 0x00167792
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17001CB3 RID: 7347
		// (get) Token: 0x0600669B RID: 26267 RVA: 0x0016959A File Offset: 0x0016779A
		public string Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x0600669C RID: 26268 RVA: 0x000031C1 File Offset: 0x000013C1
		private HeaderElement()
		{
		}

		// Token: 0x0600669D RID: 26269 RVA: 0x001695A2 File Offset: 0x001677A2
		public HeaderElement(string name, string value)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this._name = name;
			this._value = value;
		}

		// Token: 0x040034E7 RID: 13543
		private string _name;

		// Token: 0x040034E8 RID: 13544
		private string _value;
	}
}

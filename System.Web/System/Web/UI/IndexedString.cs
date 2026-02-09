using System;

namespace System.Web.UI
{
	// Token: 0x020002AC RID: 684
	[Serializable]
	public sealed class IndexedString
	{
		// Token: 0x06001FA7 RID: 8103 RVA: 0x00065577 File Offset: 0x00063777
		public IndexedString(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				throw new ArgumentNullException("s");
			}
			this._value = s;
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06001FA8 RID: 8104 RVA: 0x00065599 File Offset: 0x00063799
		public string Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x04001AB5 RID: 6837
		private string _value;
	}
}

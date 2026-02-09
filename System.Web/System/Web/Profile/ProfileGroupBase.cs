using System;

namespace System.Web.Profile
{
	// Token: 0x0200015D RID: 349
	public class ProfileGroupBase
	{
		// Token: 0x17000601 RID: 1537
		public object this[string propertyName]
		{
			get
			{
				return this._Parent[this._MyName + propertyName];
			}
			set
			{
				this._Parent[this._MyName + propertyName] = value;
			}
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x0003A686 File Offset: 0x00038886
		public object GetPropertyValue(string propertyName)
		{
			return this._Parent[this._MyName + propertyName];
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x0003A69F File Offset: 0x0003889F
		public void SetPropertyValue(string propertyName, object propertyValue)
		{
			this._Parent[this._MyName + propertyName] = propertyValue;
		}

		// Token: 0x060013E8 RID: 5096 RVA: 0x0003A6B9 File Offset: 0x000388B9
		public ProfileGroupBase()
		{
			this._Parent = null;
			this._MyName = null;
		}

		// Token: 0x060013E9 RID: 5097 RVA: 0x0003A6CF File Offset: 0x000388CF
		public void Init(ProfileBase parent, string myName)
		{
			if (this._Parent == null)
			{
				this._Parent = parent;
				this._MyName = myName + ".";
			}
		}

		// Token: 0x04001501 RID: 5377
		private string _MyName;

		// Token: 0x04001502 RID: 5378
		private ProfileBase _Parent;
	}
}

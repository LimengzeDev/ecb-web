using System;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000572 RID: 1394
	[Serializable]
	public sealed class UserPersonalizationStateInfo : PersonalizationStateInfo
	{
		// Token: 0x060046BD RID: 18109 RVA: 0x000E9DBD File Offset: 0x000E7FBD
		public UserPersonalizationStateInfo(string path, DateTime lastUpdatedDate, int size, string username, DateTime lastActivityDate) : base(path, lastUpdatedDate, size)
		{
			this._username = StringUtil.CheckAndTrimString(username, "username");
			this._lastActivityDate = lastActivityDate.ToUniversalTime();
		}

		// Token: 0x170014CB RID: 5323
		// (get) Token: 0x060046BE RID: 18110 RVA: 0x000E9DE7 File Offset: 0x000E7FE7
		public string Username
		{
			get
			{
				return this._username;
			}
		}

		// Token: 0x170014CC RID: 5324
		// (get) Token: 0x060046BF RID: 18111 RVA: 0x000E9DEF File Offset: 0x000E7FEF
		public DateTime LastActivityDate
		{
			get
			{
				return this._lastActivityDate.ToLocalTime();
			}
		}

		// Token: 0x040026B8 RID: 9912
		private string _username;

		// Token: 0x040026B9 RID: 9913
		private DateTime _lastActivityDate;
	}
}

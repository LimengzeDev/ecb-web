using System;

namespace YunEdu.Model
{
	// Token: 0x02000051 RID: 81
	[Serializable]
	public class JK_UserAuthority
	{
		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x0600093E RID: 2366 RVA: 0x00006EBF File Offset: 0x00005EBF
		// (set) Token: 0x0600093D RID: 2365 RVA: 0x00006EB6 File Offset: 0x00005EB6
		public Guid UserId
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000940 RID: 2368 RVA: 0x00006ED0 File Offset: 0x00005ED0
		// (set) Token: 0x0600093F RID: 2367 RVA: 0x00006EC7 File Offset: 0x00005EC7
		public Guid JK_ID
		{
			get
			{
				return this._jk_id;
			}
			set
			{
				this._jk_id = value;
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000942 RID: 2370 RVA: 0x00006EE1 File Offset: 0x00005EE1
		// (set) Token: 0x06000941 RID: 2369 RVA: 0x00006ED8 File Offset: 0x00005ED8
		public string UserName
		{
			get
			{
				return this._username;
			}
			set
			{
				this._username = value;
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000944 RID: 2372 RVA: 0x00006EF2 File Offset: 0x00005EF2
		// (set) Token: 0x06000943 RID: 2371 RVA: 0x00006EE9 File Offset: 0x00005EE9
		public string UserPwd
		{
			get
			{
				return this._userpwd;
			}
			set
			{
				this._userpwd = value;
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x00006F03 File Offset: 0x00005F03
		// (set) Token: 0x06000945 RID: 2373 RVA: 0x00006EFA File Offset: 0x00005EFA
		public int? ColumnId
		{
			get
			{
				return this._columnid;
			}
			set
			{
				this._columnid = value;
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x00006F14 File Offset: 0x00005F14
		// (set) Token: 0x06000947 RID: 2375 RVA: 0x00006F0B File Offset: 0x00005F0B
		public string ColumnPath
		{
			get
			{
				return this._columnpath;
			}
			set
			{
				this._columnpath = value;
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x00006F25 File Offset: 0x00005F25
		// (set) Token: 0x06000949 RID: 2377 RVA: 0x00006F1C File Offset: 0x00005F1C
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x0600094C RID: 2380 RVA: 0x00006F36 File Offset: 0x00005F36
		// (set) Token: 0x0600094B RID: 2379 RVA: 0x00006F2D File Offset: 0x00005F2D
		public Guid CreateUserId
		{
			get
			{
				return this._createuserid;
			}
			set
			{
				this._createuserid = value;
			}
		}

		// Token: 0x0400048A RID: 1162
		private Guid _userid;

		// Token: 0x0400048B RID: 1163
		private Guid _jk_id;

		// Token: 0x0400048C RID: 1164
		private string _username;

		// Token: 0x0400048D RID: 1165
		private string _userpwd;

		// Token: 0x0400048E RID: 1166
		private int? _columnid;

		// Token: 0x0400048F RID: 1167
		private string _columnpath;

		// Token: 0x04000490 RID: 1168
		private DateTime? _createtime;

		// Token: 0x04000491 RID: 1169
		private Guid _createuserid;
	}
}

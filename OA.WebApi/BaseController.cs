using System;
using System.Data;
using System.Web;
using System.Web.Http;
using System.Web.Security;
using OA.BLL;

namespace OA.WebApi
{
	// Token: 0x02000002 RID: 2
	public class BaseController : ApiController
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public string UserId
		{
			get
			{
				if (base.User.Identity.IsAuthenticated)
				{
					MembershipUser user = Membership.GetUser();
					if (user != null)
					{
						return user.ProviderUserKey.ToString();
					}
					return "00000000-0000-0000-0000-000000000000";
				}
				else
				{
					if (HttpContext.Current.Request.Cookies["UserId"] == null)
					{
						return "";
					}
					if (HttpContext.Current.Request.Cookies["UserId"].Value.ToString().Equals(""))
					{
						return "00000000-0000-0000-0000-000000000000";
					}
					return HttpContext.Current.Request.Cookies["UserId"].Value.ToString();
				}
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002104 File Offset: 0x00000304
		public int ColumnID
		{
			get
			{
				if (this._columnId == 0)
				{
					BM_Areas bm_Areas = new BM_Areas();
					DataSet areaInfo = bm_Areas.GetAreaInfo(new Guid(this.UserId));
					if (areaInfo.Tables[0].Rows.Count > 0)
					{
						this._columnId = int.Parse(areaInfo.Tables[0].Rows[0]["ColumnID"].ToString());
					}
					else
					{
						this._columnId = 0;
					}
				}
				return this._columnId;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000003 RID: 3 RVA: 0x0000218C File Offset: 0x0000038C
		public string ColumnPath
		{
			get
			{
				if (this._columnPath == "")
				{
					BM_Areas bm_Areas = new BM_Areas();
					DataSet areaInfo = bm_Areas.GetAreaInfo(new Guid(this.UserId));
					if (areaInfo.Tables[0].Rows.Count > 0)
					{
						this._columnPath = areaInfo.Tables[0].Rows[0]["ColumnPath"].ToString();
					}
					else
					{
						this._columnPath = "";
					}
				}
				return this._columnPath;
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000221C File Offset: 0x0000041C
		public int GetColumnID(string userId)
		{
			if (this._columnId == 0)
			{
				BM_Areas bm_Areas = new BM_Areas();
				DataSet areaInfo = bm_Areas.GetAreaInfo(new Guid(userId));
				if (areaInfo.Tables[0].Rows.Count > 0)
				{
					this._columnId = int.Parse(areaInfo.Tables[0].Rows[0]["ColumnID"].ToString());
				}
				else
				{
					this._columnId = 0;
				}
			}
			return this._columnId;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000022A0 File Offset: 0x000004A0
		public string GetColumnPath(string userId)
		{
			if (this._columnPath == "")
			{
				BM_Areas bm_Areas = new BM_Areas();
				DataSet areaInfo = bm_Areas.GetAreaInfo(new Guid(userId));
				if (areaInfo.Tables[0].Rows.Count > 0)
				{
					this._columnPath = areaInfo.Tables[0].Rows[0]["ColumnPath"].ToString();
				}
				else
				{
					this._columnPath = "";
				}
			}
			return this._columnPath;
		}

		// Token: 0x04000001 RID: 1
		private int _columnId;

		// Token: 0x04000002 RID: 2
		private string _columnPath = "";

		// Token: 0x02000003 RID: 3
		public class SearchForm
		{
			// Token: 0x17000004 RID: 4
			// (get) Token: 0x06000007 RID: 7 RVA: 0x0000233D File Offset: 0x0000053D
			// (set) Token: 0x06000008 RID: 8 RVA: 0x00002345 File Offset: 0x00000545
			public string KeyWord { get; set; }

			// Token: 0x17000005 RID: 5
			// (get) Token: 0x06000009 RID: 9 RVA: 0x0000234E File Offset: 0x0000054E
			// (set) Token: 0x0600000A RID: 10 RVA: 0x00002356 File Offset: 0x00000556
			public string UserId { get; set; }
		}
	}
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x02000032 RID: 50
	public class GetGroup : IHttpHandler
	{
		// Token: 0x0600010F RID: 271 RVA: 0x0000FDCC File Offset: 0x0000DFCC
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.Request.QueryString["type"] != null)
			{
				string text = context.Request.QueryString["type"];
				string a;
				if ((a = text) != null)
				{
					if (a == "GetGroup")
					{
						this.GetGroupList(context);
						return;
					}
					if (a == "grouplevel")
					{
						this.GetGroupLevel(context);
						return;
					}
					if (a == "grouptree")
					{
						this.GetGoupTreeData(context);
						return;
					}
					if (a == "GetGroupUserList")
					{
						this.GetGroupUserList(context);
						return;
					}
					if (!(a == "GetGroupAllUser"))
					{
						return;
					}
					this.GetGroupAllUser(context);
				}
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000FE88 File Offset: 0x0000E088
		private void GetGroupList(HttpContext context)
		{
			DataTable value = this.bll_group.GetList("Creator='" + this._ac.UserId + "'").Tables[0];
			context.Response.Write(JsonConvert.SerializeObject(value));
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000FED8 File Offset: 0x0000E0D8
		private void GetGroupLevel(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request.QueryString["groupId"]))
			{
				YunEdu.Model.UserGroup model = this.bll_group.GetModel(new Guid(context.Request.QueryString["groupId"]));
				if (model != null)
				{
					context.Response.Write("{\"RoleLevel\":\"" + model.RoleLevel.ToString() + "\"}");
				}
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000FF58 File Offset: 0x0000E158
		private void GetGroupUserList(HttpContext context)
		{
			Guid guid;
			if (!string.IsNullOrEmpty(context.Request.QueryString["groupId"]) && Guid.TryParse(context.Request.QueryString["groupId"], out guid))
			{
				int pageIndex = 1;
				if (!string.IsNullOrEmpty(context.Request.QueryString["currentPage"]))
				{
					pageIndex = int.Parse(context.Request.QueryString["currentPage"]);
				}
				string text = "UserGroup_detail a left join aspnet_users b on a.UserId=b.UserId left join aspnet_Membership c on a.UserId=c.UserId";
				string showField = "a.*,b.UserName,c.MobilePhone";
				string strWhere = "groupId='" + guid + "'";
				int count = GetRecordByPageOrder.GetCount(text, strWhere, DbHelperSQL.CommonConnection);
				DataSet list = GetRecordByPageOrder.GetList(text, this._pageSize, pageIndex, showField, strWhere, "UserCName", DbHelperSQL.CommonConnection);
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					list.Tables[0].Columns.Add("AreaName", typeof(string));
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow["AreaName"] = this.bllArea.GetModel(int.Parse(dataRow["ColumnId"].ToString())).AreaName;
						if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
						{
							dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
						}
					}
				}
				int num = (int)Math.Ceiling((double)count / (double)this._pageSize);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("pages", num);
				dictionary.Add("dt", list.Tables[0]);
				context.Response.Write(JsonConvert.SerializeObject(dictionary));
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000101BC File Offset: 0x0000E3BC
		private void GetGroupAllUser(HttpContext context)
		{
			Guid groupId;
			if (!string.IsNullOrEmpty(context.Request.QueryString["groupId"]) && Guid.TryParse(context.Request.QueryString["groupId"], out groupId))
			{
				DataSet listByGroupId = this.bll_group_detail.GetListByGroupId(groupId);
				if (listByGroupId != null && listByGroupId.Tables.Count > 0 && listByGroupId.Tables[0].Rows.Count > 0)
				{
					listByGroupId.Tables[0].Columns.Add("AreaName", typeof(string));
					foreach (object obj in listByGroupId.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow["AreaName"] = this.bllArea.GetModel(int.Parse(dataRow["ColumnId"].ToString())).AreaName;
						if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
						{
							dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
						}
					}
				}
				context.Response.Write(JsonConvert.SerializeObject(listByGroupId));
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00010350 File Offset: 0x0000E550
		private void GetGoupTreeData(HttpContext context)
		{
			try
			{
				string s = string.Empty;
				string strWhere = string.Empty;
				if (this._ac.RoleLevel.Contains(3.ToString()))
				{
					strWhere = string.Concat(new object[]
					{
						"(ColumnID=",
						this._ac.modelAreaUser.ColumnID,
						" and IsSystem=1) or Creator='",
						this._ac.UserId,
						"'"
					});
				}
				else
				{
					strWhere = "Creator='" + this._ac.UserId + "'";
				}
				DataSet list = this.bll_group.GetList(0, strWhere, "IsSystem desc");
				if (list != null && list.Tables.Count > 0)
				{
					List<object> list2 = this.GetList(list.Tables[0], "Id", "GroupName", "", "");
					s = JsonConvert.SerializeObject(list2);
				}
				context.Response.Write(s);
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x000106A0 File Offset: 0x0000E8A0
		public List<object> GetList(DataTable table, string colId, string colName, string parentId, string curType)
		{
			List<object> result;
			try
			{
				int num = 0;
				List<object> list = new List<object>();
				foreach (object obj in table.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string empty = string.Empty;
					bool isParent = false;
					var item = new
					{
						id = dataRow[colId],
						pId = parentId,
						name = dataRow[colName],
						isParent = isParent,
						curType = curType
					};
					list.Add(item);
					num++;
				}
				result = list;
			}
			catch (Exception)
			{
				throw;
			}
			return result;
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00010748 File Offset: 0x0000E948
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400026F RID: 623
		private YunEdu.BLL.UserGroup bll_group = new YunEdu.BLL.UserGroup();

		// Token: 0x04000270 RID: 624
		private YunEdu.BLL.UserGroup_detail bll_group_detail = new YunEdu.BLL.UserGroup_detail();

		// Token: 0x04000271 RID: 625
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000272 RID: 626
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000273 RID: 627
		private int _pageSize = 6;
	}
}

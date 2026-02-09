using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using OA.Common.DEncrypt;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace OA.Web.oa.Ajax
{
	// Token: 0x020000E2 RID: 226
	public class getUserGroup : IHttpHandler
	{
		// Token: 0x0600053E RID: 1342 RVA: 0x000681A8 File Offset: 0x000663A8
		public void ProcessRequest(HttpContext context)
		{
			string text = string.Empty;
			if (context.Request.QueryString["tp"] != null)
			{
				text = context.Request.QueryString["tp"];
			}
			string key;
			switch (key = text)
			{
			case "GetGroupNodeList":
				this.GetGroupNodeList(context);
				return;
			case "GetGroupList":
				this.GetGroupList(context);
				return;
			case "GetGroupUsers":
				this.GetGroupUsers(context);
				return;
			case "GetTeachers":
				this.GetTeachers(context);
				return;
			case "AddUserGroup":
				this.AddUserGroup(context);
				return;
			case "AddGroupUser":
				this.AddUserGroupDetail(context);
				break;

				return;
			}
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x000682B0 File Offset: 0x000664B0
		private void GetGroupNodeList(HttpContext context)
		{
			DataSet list = this.bll_userGroup.GetList("Creator='" + this._ac.UserId + "'");
			string s = string.Empty;
			if (list != null && list.Tables.Count > 0)
			{
				List<object> list2 = this.GetList(list.Tables[0], "Id", "GroupName", "");
				s = JsonConvert.SerializeObject(list2);
			}
			context.Response.Write(s);
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00068330 File Offset: 0x00066530
		private void GetGroupList(HttpContext context)
		{
			DataSet list = this.bll_userGroup.GetList("Creator='" + this._ac.UserId + "'", "Id,GroupName");
			string s = JsonConvert.SerializeObject(list);
			context.Response.Write(s);
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0006837C File Offset: 0x0006657C
		private void GetGroupUsers(HttpContext context)
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("id", typeof(string));
			dataTable.Columns.Add("pId", typeof(string));
			dataTable.Columns.Add("name", typeof(string));
			DataColumn dataColumn = new DataColumn("nocheck", typeof(bool));
			dataColumn.DefaultValue = true;
			dataTable.Columns.Add(dataColumn);
			dataTable.Columns.Add("UserName", typeof(string));
			dataTable.Columns.Add("columnId", typeof(string));
			dataTable.Columns.Add("columnPath", typeof(string));
			DataSet list = this.bll_userGroup.GetList("Creator='" + this._ac.UserId + "'");
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2["id"] = dataRow["id"].ToString();
					dataRow2["pId"] = "0";
					dataRow2["name"] = dataRow["GroupName"].ToString();
					dataRow2["nocheck"] = false;
					dataRow2["columnId"] = dataRow["columnId"].ToString();
					dataRow2["columnPath"] = dataRow["columnPath"].ToString();
					dataRow2["UserName"] = "";
					dataTable.Rows.Add(dataRow2);
					DataTable dataTable2 = this.bll_userGroup_detail.GetNodeList(new Guid(dataRow["id"].ToString())).Tables[0];
					if (dataTable2 != null && dataTable2.Rows.Count > 0)
					{
						dataTable.Merge(dataTable2, false, MissingSchemaAction.Ignore);
					}
				}
			}
			string s = JsonConvert.SerializeObject(dataTable);
			context.Response.Write(s);
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00068638 File Offset: 0x00066838
		private void AddUserGroup(HttpContext context)
		{
			string text = context.Request.Form["groupname"];
			bool flag = false;
			string s = string.Empty;
			if (!string.IsNullOrEmpty(text))
			{
				YunEdu.Model.UserGroup userGroup = new YunEdu.Model.UserGroup();
				userGroup.ColumnID = new int?(this._ac.modelAreaUser.ColumnID);
				userGroup.ColumnPath = this._ac.modelAreaUser.ColumnPath;
				userGroup.Creator = new Guid(this._ac.UserId);
				userGroup.GroupName = text;
				flag = this.bll_userGroup.Add(userGroup);
			}
			if (flag)
			{
				s = "ok";
			}
			else
			{
				s = "fail";
			}
			context.Response.Write(s);
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x000686EC File Offset: 0x000668EC
		private void AddUserGroupDetail(HttpContext context)
		{
			bool flag = false;
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("code", "");
			dictionary.Add("msg", "");
			Guid guid;
			Guid guid2;
			if (Guid.TryParse(context.Request.Form["userId"], out guid) && Guid.TryParse(context.Request.Form["groupId"], out guid2))
			{
				DataSet areaInfo = this.bllArea.GetAreaInfo(guid);
				if (areaInfo != null && areaInfo.Tables.Count > 0 && areaInfo.Tables[0].Rows.Count > 0)
				{
					this.modelArea = this.bllArea.DataTableToList(areaInfo.Tables[0])[0];
				}
				YunEdu.Model.UserGroup model = this.bll_userGroup.GetModel(guid2);
				if (this.modelArea != null && model != null)
				{
					if (model.Creator.Equals(new Guid(this._ac.UserId)) && this.modelArea.ColumnPath.Contains(this._ac.modelAreaUser.ColumnPath))
					{
						if (this.bll_userGroup_detail.GetRecordCount(string.Concat(new object[]
						{
							"GroupId='",
							guid2,
							"' and UserId='",
							guid,
							"'"
						})) <= 0)
						{
							YunEdu.Model.UserGroup_detail userGroup_detail = new YunEdu.Model.UserGroup_detail();
							userGroup_detail.ColumnID = new int?(this._ac.modelAreaUser.ColumnID);
							userGroup_detail.ColumnPath = this._ac.modelAreaUser.ColumnPath;
							userGroup_detail.GroupId = guid2;
							userGroup_detail.UserCName = this.bll_users.GetCName(guid);
							userGroup_detail.UserId = guid;
							flag = this.bll_userGroup_detail.Add(userGroup_detail);
						}
						else
						{
							dictionary["msg"] = "已存在！";
						}
					}
					else
					{
						dictionary["msg"] = "要添加的用户不在自己的权限范围之内！";
					}
				}
				else
				{
					dictionary["msg"] = "参数错误！";
				}
			}
			else
			{
				dictionary["msg"] = "参数错误！";
			}
			if (flag)
			{
				dictionary["code"] = "ok";
			}
			else
			{
				dictionary["code"] = "fail";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x00068964 File Offset: 0x00066B64
		private void GetTeachers(HttpContext context)
		{
			string text = context.Request.Form["columnId"];
			string text2 = context.Request.Form["keyword"];
			int num = 10;
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			int pageIndex = 1;
			if (!string.IsNullOrEmpty(context.Request.Form["currentPage"]))
			{
				pageIndex = int.Parse(context.Request.Form["currentPage"]);
			}
			StringBuilder stringBuilder = new StringBuilder(" userinfos a ");
			stringBuilder.Append(" left join Site_Dictionary b on b.DictTypeId=2 and a.PoliticalID=b.DictValue ");
			stringBuilder.Append(" left join Site_Dictionary c on c.DictTypeId=4 and a.QualificationID=c.DictValue ");
			stringBuilder.Append(" left join UserInfos_Teacher d on a.UserID=d.UserID left join Site_Dictionary e on e.DictTypeId=9 and d.PinJobTtileId=e.DictValue ");
			stringBuilder.Append(" left join BM_Areas f on a.ColumnId=f.ColumnID ");
			string showField = "a.UserId,a.ColumnId,a.ColumnPath,f.AreaName,a.UserNo,a.TName,a.UserTypeName,a.Sex,a.MobilePhone,b.DictText Political,c.DictText Qualification,e.DictText PinJobTtile";
			StringBuilder stringBuilder2 = new StringBuilder(string.Concat(new string[]
			{
				" (a.ColumnId=",
				this._ac.modelAreaUser.ColumnID.ToString(),
				" or a.ColumnPath like '",
				this._ac.modelAreaUser.ColumnPath,
				"|%') "
			}));
			if (!text.Equals(this._ac.modelAreaUser.ColumnID.ToString()))
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(text));
				if (this.modelArea != null)
				{
					stringBuilder2.Append(string.Concat(new string[]
					{
						" and (a.ColumnId=",
						this.modelArea.ColumnID.ToString(),
						" or a.ColumnPath like '",
						this.modelArea.ColumnPath,
						"|%')"
					}));
				}
			}
			if (!string.IsNullOrEmpty(text2))
			{
				stringBuilder2.AppendFormat("and (b.DictText like '%{0}%' or c.DictText like '%{0}%' or e.DictText like '%{0}%' or a.Sex like '%{0}%' or a.UserTypeName like '%{0}%' or a.TName like '%{0}%')", DataSecurity.FilteSQLStr(text2));
			}
			int count = GetRecordByPageOrder.GetCount(stringBuilder.ToString(), stringBuilder2.ToString(), null);
			DataSet list = GetRecordByPageOrder.GetList(stringBuilder.ToString(), num, pageIndex, showField, stringBuilder2.ToString(), "a.TName", null);
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
					{
						dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
					}
				}
			}
			int num2 = (int)Math.Ceiling((double)count / (double)num);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("pages", num2);
			dictionary.Add("dt", list.Tables[0]);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00068E78 File Offset: 0x00067078
		public List<object> GetList(DataTable table, string colId, string colName, string parentId)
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
						isParent = isParent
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

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x00068F20 File Offset: 0x00067120
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000A5E RID: 2654
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000A5F RID: 2655
		private YunEdu.BLL.UserGroup bll_userGroup = new YunEdu.BLL.UserGroup();

		// Token: 0x04000A60 RID: 2656
		private YunEdu.BLL.UserGroup_detail bll_userGroup_detail = new YunEdu.BLL.UserGroup_detail();

		// Token: 0x04000A61 RID: 2657
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000A62 RID: 2658
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000A63 RID: 2659
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();
	}
}

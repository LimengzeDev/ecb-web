using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace OA.Web.m.oa.ajax
{
	// Token: 0x02000007 RID: 7
	public class gongwen_banli_view : IHttpHandler
	{
		// Token: 0x06000022 RID: 34 RVA: 0x00007328 File Offset: 0x00005528
		public void ProcessRequest(HttpContext context)
		{
			string a;
			if ((a = context.Request.QueryString["action"]) != null)
			{
				if (a == "getAreaList")
				{
					this.GetAreaList(context);
					return;
				}
				if (a == "getlist")
				{
					this.GetList(context);
					return;
				}
				if (!(a == "getbanli"))
				{
					return;
				}
				this.GetBanLi(context);
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00007390 File Offset: 0x00005590
		private void GetBanLi(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid guid;
			Guid guid2;
			if (Guid.TryParse(context.Request.QueryString["id"], out guid) && Guid.TryParse(context.Request.QueryString["userId"], out guid2))
			{
				string tabName = "OA_GongWen_View_Record a left join BM_Areas b on a.ColumnId=b.ColumnID left join aspnet_Membership c on a.Viewer=c.UserId";
				string fileName = "a.*,b.AreaName,c.CName";
				string strWhere = string.Concat(new object[]
				{
					"a.GongWenId='",
					guid,
					"' and ViewerType=",
					9,
					" and Creator='",
					guid2,
					"'"
				});
				DataSet list = this.bll_view_record.GetList(tabName, fileName, strWhere);
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					OA.Model.OA_GongWen_View_Record oa_GongWen_View_Record = this.bll_view_record.DataRowToModel(list.Tables[0].Rows[0]);
					dictionary["code"] = "0";
					dictionary["msg"] = "获取成功";
					dictionary["banli"] = YunEdu.Common.StringHelper.ToHtml(oa_GongWen_View_Record.Mark);
					dictionary["banlitime"] = this.bll_users.GetCName(oa_GongWen_View_Record.Viewer) + "&nbsp;&nbsp;" + ((oa_GongWen_View_Record.UpdateTime != null) ? oa_GongWen_View_Record.UpdateTime.Value.ToString("yyyy年MM月dd日") : "");
				}
				else
				{
					dictionary["code"] = "2";
					dictionary["msg"] = "获取信息失败！";
				}
			}
			else
			{
				dictionary["code"] = "1";
				dictionary["msg"] = "获取信息失败！";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000075A0 File Offset: 0x000057A0
		private void GetAreaList(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(id);
				if (model != null)
				{
					SortedDictionary<int, string> sortedDictionary = new SortedDictionary<int, string>();
					DataSet areaList = this.bll_view_record.GetAreaList(model.Id, CommonEnum.ViewerType.lingdao);
					if (areaList != null && areaList.Tables.Count > 0)
					{
						foreach (object obj in areaList.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							int key = int.Parse(dataRow["ColumnId"].ToString());
							string value = dataRow["AreaName"].ToString();
							sortedDictionary[key] = value;
						}
					}
					dictionary["code"] = "0";
					dictionary["msg"] = "获取成功";
					dictionary["data"] = sortedDictionary;
				}
				else
				{
					dictionary["code"] = "2";
					dictionary["msg"] = "获取信息失败！";
				}
			}
			else
			{
				dictionary["code"] = "1";
				dictionary["msg"] = "获取信息失败！";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00007728 File Offset: 0x00005928
		private void GetList(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(id);
				if (model != null)
				{
					int num = 0;
					int num2 = 1;
					int.TryParse(context.Request.QueryString["pageSize"], out num);
					int.TryParse(context.Request.QueryString["pageIndex"], out num2);
					if (num == 0)
					{
						num = 5;
					}
					if (num2 == 0)
					{
						num2 = 1;
					}
					string text = "OA_GongWen_View_Record a left join BM_Areas b on a.ColumnId=b.ColumnID left join aspnet_Membership c on a.Viewer=c.UserId";
					string showField = "a.*,b.AreaName,c.CName";
					string orderField = "a.UpdateTime desc";
					string where = this.GetWhere(model, context);
					int count = YunEdu.Common.GetRecordByPageOrder.GetCount(text, where, null);
					DataSet list = YunEdu.Common.GetRecordByPageOrder.GetList(text, num, num2, showField, where, orderField, null);
					dictionary["code"] = "0";
					dictionary["data"] = list.Tables[0];
					dictionary["totalPages"] = (int)Math.Ceiling((double)count / (double)num);
				}
				else
				{
					dictionary["code"] = "2";
					dictionary["msg"] = "获取信息失败！";
				}
			}
			else
			{
				dictionary["code"] = "1";
				dictionary["msg"] = "获取信息失败！";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00007894 File Offset: 0x00005A94
		private string GetWhere(OA.Model.OA_GongWen_New model_gongwen, HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				" a.GongWenId='",
				model_gongwen.Id,
				"' and a.ViewerType=",
				7.ToString()
			}));
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.Append(" and a.ColumnId=" + int.Parse(text).ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00007929 File Offset: 0x00005B29
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400002F RID: 47
		private OA.BLL.OA_GongWen_New bll_gongwen = new OA.BLL.OA_GongWen_New();

		// Token: 0x04000030 RID: 48
		private OA.BLL.aspnet_Users bll_users = new OA.BLL.aspnet_Users();

		// Token: 0x04000031 RID: 49
		private OA.BLL.OA_GongWen_View_Record bll_view_record = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x04000032 RID: 50
		private OA.BLL.OA_GongWen_Operations bll_operations = new OA.BLL.OA_GongWen_Operations();

		// Token: 0x04000033 RID: 51
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}

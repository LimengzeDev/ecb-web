using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace OA.Web.m.oa.ajax
{
	// Token: 0x0200001B RID: 27
	public class gongwen_view : IHttpHandler
	{
		// Token: 0x060000CA RID: 202 RVA: 0x00016D40 File Offset: 0x00014F40
		public void ProcessRequest(HttpContext context)
		{
			string a;
			if ((a = context.Request.QueryString["action"]) != null)
			{
				if (!(a == "getmodel"))
				{
					return;
				}
				this.GetGongwenModel(context);
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00016F50 File Offset: 0x00015150
		private void GetGongwenModel(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(id);
				if (model != null)
				{
					dictionary["code"] = "0";
					dictionary["id"] = model.Id.ToString();
					dictionary["no"] = YunEdu.Common.StringHelper.ToHtml(model.GongWenNo);
					dictionary["service_unit"] = YunEdu.Common.StringHelper.ToHtml(model.ServiceUnit);
					dictionary["title"] = YunEdu.Common.StringHelper.ToHtml(model.Title);
					dictionary["nigao"] = this.bll_users.GetCName(model.Creator);
					dictionary["create_time"] = model.CreateTime.ToString("yyyy-MM-dd");
					dictionary["content"] = model.GongWenConent;
					List<object> list = new List<object>();
					DataSet list2 = this.bll_operations.GetList(0, string.Concat(new object[]
					{
						"GongWenId='",
						model.Id,
						"' and Issued = 0 and  OperationCode <> ",
						5
					}), "CreateTime");
					if (list2 != null && list2.Tables.Count > 0)
					{
						foreach (object obj in list2.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							string mark = string.Empty;
							bool hasMark = false;
							OA.Model.OA_GongWen_View_Record model2 = this.bll_view_record.GetModel(new Guid(dataRow["KeyId"].ToString()));
							if (model2 != null)
							{
								mark = model2.Mark;
								hasMark = true;
							}
							list.Add(new
							{
								user = this.bll_users.GetCName(new Guid(dataRow["Creator"].ToString())),
								status = CommonEnum.GetInsideoper_Description(dataRow["OperationCode"].ToString()),
								mark = mark,
								time = DateTime.Parse(dataRow["CreateTime"].ToString()).ToString("yyyy-MM-dd HH:mm"),
								hasMark = hasMark
							});
						}
					}
					dictionary["inside"] = list;
					List<object> list3 = new List<object>();
					DataSet list4 = this.bll_view_record.GetList(1, string.Concat(new object[]
					{
						"GongWenId='",
						model.Id,
						"' and ViewerType=",
						5,
						" and LevelInside = (SELECT ISNULL(max(LevelInside),0) FROM OA_GongWen_View_Record where GongWenId='",
						model.Id,
						"' and ViewerType=",
						5,
						" ) AND IsRead = 1 "
					}), "UpdateTime");
					if (list4 != null && list4.Tables[0].Rows.Count > 0)
					{
						foreach (object obj2 in list4.Tables[0].Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							list3.Add(new
							{
								user = this.bll_users.GetCName(new Guid(dataRow2["Viewer"].ToString())),
								status = CommonEnum.GetInsideoper_Description(5.ToString()),
								mark = dataRow2["Mark"].ToString(),
								time = DateTime.Parse(dataRow2["UpdateTime"].ToString()).ToString("yyyy-MM-dd HH:mm"),
								hasMark = true
							});
						}
					}
					dictionary["insideEnd"] = list3;
					List<object> list5 = new List<object>();
					DataSet list6 = this.bll_operations.GetList(0, string.Concat(new object[]
					{
						"GongWenId='",
						model.Id,
						"' AND Issued = 1 and ( OperationCode = ",
						2,
						" or OperationCode = ",
						1,
						" ) "
					}), "CreateTime");
					if (list6 != null && list6.Tables.Count > 0)
					{
						foreach (object obj3 in list6.Tables[0].Rows)
						{
							DataRow dataRow3 = (DataRow)obj3;
							string mark2 = string.Empty;
							OA.Model.OA_GongWen_View_Record model3 = this.bll_view_record.GetModel(new Guid(dataRow3["KeyId"].ToString()));
							if (model3 != null)
							{
								mark2 = model3.Mark;
							}
							list5.Add(new
							{
								user = this.bll_users.GetCName(new Guid(dataRow3["Creator"].ToString())),
								status = CommonEnum.GetIssuedoper_Description(dataRow3["OperationCode"].ToString()),
								mark = mark2,
								time = DateTime.Parse(dataRow3["CreateTime"].ToString()).ToString("yyyy-MM-dd HH:mm")
							});
						}
					}
					dictionary["issued"] = list5;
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

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00017540 File Offset: 0x00015740
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000091 RID: 145
		private OA.BLL.OA_GongWen_New bll_gongwen = new OA.BLL.OA_GongWen_New();

		// Token: 0x04000092 RID: 146
		private OA.BLL.aspnet_Users bll_users = new OA.BLL.aspnet_Users();

		// Token: 0x04000093 RID: 147
		private OA.BLL.OA_GongWen_View_Record bll_view_record = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x04000094 RID: 148
		private OA.BLL.OA_GongWen_Operations bll_operations = new OA.BLL.OA_GongWen_Operations();

		// Token: 0x04000095 RID: 149
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}

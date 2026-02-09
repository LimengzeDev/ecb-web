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
using YunEdu.BLL;
using YunEdu.Common;

namespace OA.Web.m.oa.ajax
{
	// Token: 0x02000016 RID: 22
	public class gongwen_outer_noaudit_view : IHttpHandler
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x00012B48 File Offset: 0x00010D48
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
				if (a == "getmodel")
				{
					this.GetGongwenOuterModel(context);
					return;
				}
				if (a == "getReceiptList")
				{
					this.GetGongwenReceiptList(context);
					return;
				}
				if (!(a == "getChengBanDetail"))
				{
					return;
				}
				this.GetChengBanDetail(context);
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00012BC2 File Offset: 0x00010DC2
		private void GetChengBanDetail(HttpContext context)
		{
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00012BC4 File Offset: 0x00010DC4
		private void GetAreaList(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				OA.Model.OA_GongWen_Outer_NoAudit model = this.bll_gongwen_out.GetModel(id);
				if (model != null)
				{
					SortedDictionary<int, string> sortedDictionary = new SortedDictionary<int, string>();
					if (model.ColumnId != this._ac.modelAreaUser.ColumnID)
					{
						sortedDictionary[this._ac.modelAreaUser.ColumnID] = this._ac.modelAreaUser.AreaName;
					}
					else
					{
						DataSet areaList = this.bll_gongwen_out_view.GetAreaList(model.Id, CommonEnum.OuterNode.ChengBan);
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

		// Token: 0x060000A4 RID: 164 RVA: 0x00012D90 File Offset: 0x00010F90
		private void GetGongwenOuterModel(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				OA.Model.OA_GongWen_Outer_NoAudit model = this.bll_gongwen_out.GetModel(id);
				if (model != null)
				{
					Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
					dictionary2.Add("id", id.ToString());
					dictionary2.Add("title", YunEdu.Common.StringHelper.ToHtml(model.Title));
					dictionary2.Add("no", YunEdu.Common.StringHelper.ToHtml(model.ReciveNo));
					dictionary2.Add("unit", YunEdu.Common.StringHelper.ToHtml(model.ReciveUnit));
					dictionary2.Add("content", model.Content);
					dictionary2.Add("creator", this.bll_users.GetCName(model.Creator));
					dictionary2.Add("createtime", model.CreateTime.ToString("yyyy年MM月dd日"));
					Guid b = new Guid(this._ac.UserId);
					dictionary2["isCreator"] = "0";
					if (model.Creator == b)
					{
						dictionary2["isCreator"] = "1";
					}
					else
					{
						dictionary2["isReader"] = "0";
						OA.Model.OA_GongWen_Outer_NoAudit_View viewers = this.bll_gongwen_out_view.GetViewers(model.Id, new Guid(this._ac.UserId));
						if (viewers != null)
						{
							dictionary2["isReader"] = "1";
							dictionary2["mark"] = "";
							if (viewers.IsRead == 1)
							{
								dictionary2["mark"] = YunEdu.Common.StringHelper.ToHtml(viewers.Mark);
							}
						}
					}
					List<OA_UploadFile_Info> list = new List<OA_UploadFile_Info>();
					DataSet list2 = this.bll_gongwen_file.GetList("GongWenId='" + model.Id + "'");
					if (list2.Tables[0].Rows.Count > 0)
					{
						foreach (object obj in list2.Tables[0].Rows)
						{
							DataRow row = (DataRow)obj;
							OA.Model.OA_GongWen_Outer_NoAudit_Files oa_GongWen_Outer_NoAudit_Files = this.bll_gongwen_file.DataRowToModel(row);
							list.Add(new OA_UploadFile_Info
							{
								Name = oa_GongWen_Outer_NoAudit_Files.FileName,
								Path = oa_GongWen_Outer_NoAudit_Files.FilePath,
								Format = oa_GongWen_Outer_NoAudit_Files.FilePath.Substring(oa_GongWen_Outer_NoAudit_Files.FilePath.LastIndexOf('.'))
							});
						}
					}
					dictionary["files"] = list;
					dictionary["code"] = "0";
					dictionary["msg"] = dictionary2;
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

		// Token: 0x060000A5 RID: 165 RVA: 0x000130BC File Offset: 0x000112BC
		private void GetGongwenReceiptList(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				OA.Model.OA_GongWen_Outer_NoAudit model = this.bll_gongwen_out.GetModel(id);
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
					string text = "OA_GongWen_Outer_NoAudit_View a left join BM_Areas b on a.ColumnId=b.ColumnID left join aspnet_Membership c on a.Viewer=c.UserId";
					string showField = "a.*,b.AreaName,c.CName";
					string orderField = "a.ReadTime desc";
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

		// Token: 0x060000A6 RID: 166 RVA: 0x00013228 File Offset: 0x00011428
		private string GetWhere(OA.Model.OA_GongWen_Outer_NoAudit model_gongwen, HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" a.GongWenId='" + model_gongwen.Id + "'");
			if (model_gongwen.ColumnId != this._ac.modelAreaUser.ColumnID)
			{
				stringBuilder.Append(" and a.ColumnId=" + this._ac.modelAreaUser.ColumnID.ToString());
			}
			else
			{
				string text = context.Request.QueryString["columnId"];
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder.Append(" and a.ColumnId=" + int.Parse(text).ToString());
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x000132E2 File Offset: 0x000114E2
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000076 RID: 118
		private OA.BLL.OA_GongWen_Outer_NoAudit bll_gongwen_out = new OA.BLL.OA_GongWen_Outer_NoAudit();

		// Token: 0x04000077 RID: 119
		private OA.BLL.OA_GongWen_Outer_NoAudit_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_NoAudit_View();

		// Token: 0x04000078 RID: 120
		private OA.BLL.OA_GongWen_Outer_NoAudit_Files bll_gongwen_file = new OA.BLL.OA_GongWen_Outer_NoAudit_Files();

		// Token: 0x04000079 RID: 121
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400007A RID: 122
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();
	}
}

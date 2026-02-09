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
	// Token: 0x02000018 RID: 24
	public class gongwen_outer_view : IHttpHandler
	{
		// Token: 0x060000B0 RID: 176 RVA: 0x00013E40 File Offset: 0x00012040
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
				if (a == "getChengBanList")
				{
					this.GetGongwenChengBan(context);
					return;
				}
				if (!(a == "getChengBanDetail"))
				{
					return;
				}
				this.GetChengBanDetail(context);
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00013EBC File Offset: 0x000120BC
		private void GetChengBanDetail(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				OA.Model.OA_GongWen_Outer_View model = this.bll_gongwen_out_view.GetModel(id);
				if (model != null)
				{
					dictionary["mark"] = YunEdu.Common.StringHelper.ToHtml(model.Mark);
					dictionary["time"] = this.bll_users.GetCName(model.Viewer) + "&nbsp;&nbsp;" + ((model.UpdateTime != null) ? model.UpdateTime.Value.ToString("yyyy年MM月dd日") : "");
					List<OA_UploadFile_Info> list = new List<OA_UploadFile_Info>();
					DataSet list2 = this.bll_gongwen_file.GetList(string.Concat(new object[]
					{
						"GongWenId='",
						model.GongWenId,
						"' and CreateUser='",
						model.Viewer,
						"'"
					}));
					if (list2.Tables[0].Rows.Count > 0)
					{
						foreach (object obj in list2.Tables[0].Rows)
						{
							DataRow row = (DataRow)obj;
							OA.Model.OA_GongWen_Outer_Files oa_GongWen_Outer_Files = this.bll_gongwen_file.DataRowToModel(row);
							list.Add(new OA_UploadFile_Info
							{
								Name = oa_GongWen_Outer_Files.FileName,
								Path = oa_GongWen_Outer_Files.FilePath,
								Format = oa_GongWen_Outer_Files.FilePath.Substring(oa_GongWen_Outer_Files.FilePath.LastIndexOf('.'))
							});
						}
					}
					dictionary["files"] = list;
					dictionary["code"] = "0";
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

		// Token: 0x060000B2 RID: 178 RVA: 0x00014114 File Offset: 0x00012314
		private void GetAreaList(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				OA.Model.OA_GongWen_Outer model = this.bll_gongwen_out.GetModel(id);
				if (model != null)
				{
					SortedDictionary<int, string> sortedDictionary = new SortedDictionary<int, string>();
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

		// Token: 0x060000B3 RID: 179 RVA: 0x000143B8 File Offset: 0x000125B8
		private void GetGongwenOuterModel(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				OA.Model.OA_GongWen_Outer model = this.bll_gongwen_out.GetModel(id);
				if (model != null)
				{
					Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
					dictionary2.Add("id", id.ToString());
					dictionary2.Add("title", YunEdu.Common.StringHelper.ToHtml(model.Title));
					dictionary2.Add("no", YunEdu.Common.StringHelper.ToHtml(model.ReciveNo));
					dictionary2.Add("unit", YunEdu.Common.StringHelper.ToHtml(model.ReciveUnit));
					dictionary2.Add("mark", YunEdu.Common.StringHelper.ToHtml(model.Mark));
					dictionary2["niban"] = "";
					dictionary2["niban_time"] = "";
					List<OA.Model.OA_GongWen_Outer_View> viewers = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.NiBan);
					if (viewers.Count > 0)
					{
						dictionary2["niban"] = viewers[0].Mark;
						dictionary2["niban_time"] = this.bll_users.GetCName(viewers[0].Viewer) + "&nbsp;&nbsp;" + ((viewers[0].UpdateTime != null) ? viewers[0].UpdateTime.Value.ToString("yyyy年MM月dd日") : "");
					}
					dictionary2["yueshi"] = "";
					dictionary2["piban"] = "";
					List<OA.Model.OA_GongWen_Outer_View> viewers2 = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.YueShi);
					if (viewers2.Count > 0)
					{
						List<object> list = new List<object>();
						foreach (OA.Model.OA_GongWen_Outer_View oa_GongWen_Outer_View in viewers2)
						{
							if (oa_GongWen_Outer_View.JZMark != "")
							{
								list.Add(new
								{
									mark = oa_GongWen_Outer_View.JZMark,
									time = this.bll_users.GetCName(oa_GongWen_Outer_View.Viewer) + "&nbsp;&nbsp;" + ((oa_GongWen_Outer_View.UpdateTime != null) ? oa_GongWen_Outer_View.UpdateTime.Value.ToString("yyyy年MM月dd日") : "")
								});
							}
						}
						dictionary2["yueshi"] = list;
						List<object> list2 = new List<object>();
						List<OA.Model.OA_GongWen_Outer_View> viewers3 = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.PiBan);
						if (viewers3.Count > 0)
						{
							foreach (OA.Model.OA_GongWen_Outer_View oa_GongWen_Outer_View2 in viewers3)
							{
								if (oa_GongWen_Outer_View2.FJZMark != "")
								{
									list2.Add(new
									{
										mark = oa_GongWen_Outer_View2.FJZMark,
										time = this.bll_users.GetCName(oa_GongWen_Outer_View2.Viewer) + "&nbsp;&nbsp;" + ((oa_GongWen_Outer_View2.UpdateTime != null) ? oa_GongWen_Outer_View2.UpdateTime.Value.ToString("yyyy年MM月dd日") : "")
									});
								}
							}
							dictionary2["piban"] = list2;
						}
					}
					else
					{
						List<OA.Model.OA_GongWen_Outer_View> viewers4 = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.PiBan);
						if (viewers4.Count > 0)
						{
							List<object> list3 = new List<object>();
							List<object> list4 = new List<object>();
							foreach (OA.Model.OA_GongWen_Outer_View oa_GongWen_Outer_View3 in viewers4)
							{
								if (oa_GongWen_Outer_View3.JZMark != "")
								{
									list3.Add(new
									{
										mark = oa_GongWen_Outer_View3.JZMark,
										time = this.bll_users.GetCName(oa_GongWen_Outer_View3.Viewer) + "&nbsp;&nbsp;" + ((oa_GongWen_Outer_View3.UpdateTime != null) ? oa_GongWen_Outer_View3.UpdateTime.Value.ToString("yyyy年MM月dd日") : "")
									});
									list4.Add(new
									{
										mark = oa_GongWen_Outer_View3.FJZMark,
										time = this.bll_users.GetCName(oa_GongWen_Outer_View3.Viewer) + "&nbsp;&nbsp;" + ((oa_GongWen_Outer_View3.UpdateTime != null) ? oa_GongWen_Outer_View3.UpdateTime.Value.ToString("yyyy年MM月dd日") : "")
									});
								}
							}
							dictionary2["yueshi"] = list3;
							dictionary2["piban"] = list4;
						}
					}
					List<OA_UploadFile_Info> list5 = new List<OA_UploadFile_Info>();
					DataSet list6 = this.bll_gongwen_file.GetList("GongWenId='" + model.Id + "'");
					if (list6.Tables[0].Rows.Count > 0)
					{
						foreach (object obj in list6.Tables[0].Rows)
						{
							DataRow row = (DataRow)obj;
							OA.Model.OA_GongWen_Outer_Files oa_GongWen_Outer_Files = this.bll_gongwen_file.DataRowToModel(row);
							list5.Add(new OA_UploadFile_Info
							{
								Name = oa_GongWen_Outer_Files.FileName,
								Path = oa_GongWen_Outer_Files.FilePath,
								Format = oa_GongWen_Outer_Files.FilePath.Substring(oa_GongWen_Outer_Files.FilePath.LastIndexOf('.'))
							});
						}
					}
					dictionary["files"] = list5;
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

		// Token: 0x060000B4 RID: 180 RVA: 0x00014A28 File Offset: 0x00012C28
		private void GetGongwenChengBan(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				OA.Model.OA_GongWen_Outer model = this.bll_gongwen_out.GetModel(id);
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
					string text = "OA_GongWen_Outer_View a left join BM_Areas b on a.ColumnId=b.ColumnID left join aspnet_Membership c on a.Viewer=c.UserId";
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

		// Token: 0x060000B5 RID: 181 RVA: 0x00014B94 File Offset: 0x00012D94
		private string GetWhere(OA.Model.OA_GongWen_Outer model_gongwen, HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				" a.GongWenId='",
				model_gongwen.Id,
				"' and a.Node=",
				4.ToString()
			}));
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.Append(" and a.ColumnId=" + int.Parse(text).ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00014C29 File Offset: 0x00012E29
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000081 RID: 129
		private OA.BLL.OA_GongWen_Outer bll_gongwen_out = new OA.BLL.OA_GongWen_Outer();

		// Token: 0x04000082 RID: 130
		private OA.BLL.OA_GongWen_Outer_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_View();

		// Token: 0x04000083 RID: 131
		private OA.BLL.OA_GongWen_Outer_Files bll_gongwen_file = new OA.BLL.OA_GongWen_Outer_Files();

		// Token: 0x04000084 RID: 132
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000085 RID: 133
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();
	}
}

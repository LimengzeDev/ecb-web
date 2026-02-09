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
	// Token: 0x0200000F RID: 15
	public class gongwen_outer_banli : IHttpHandler
	{
		// Token: 0x0600006A RID: 106 RVA: 0x0000ED0C File Offset: 0x0000CF0C
		public void ProcessRequest(HttpContext context)
		{
			string a;
			if ((a = context.Request.QueryString["action"]) != null)
			{
				if (a == "getmodel")
				{
					this.GetGongwenOuterModel(context);
					return;
				}
				if (!(a == "banli"))
				{
					return;
				}
				this.GongwenBanli(context);
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x0000ED5C File Offset: 0x0000CF5C
		private void GetGongwenOuterModel(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				OA.Model.OA_GongWen_Outer model = this.bll_gongwen_out.GetModel(id);
				if (model != null)
				{
					Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
					dictionary2.Add("id", id.ToString());
					dictionary2.Add("title", YunEdu.Common.StringHelper.ToHtml(model.Title));
					dictionary2.Add("no", YunEdu.Common.StringHelper.ToHtml(model.ReciveNo));
					dictionary2.Add("unit", YunEdu.Common.StringHelper.ToHtml(model.ReciveUnit));
					dictionary2.Add("mark", YunEdu.Common.StringHelper.ToHtml(model.Mark));
					dictionary2["niban"] = "";
					List<OA.Model.OA_GongWen_Outer_View> viewers = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.NiBan);
					if (viewers.Count > 0)
					{
						dictionary2["niban"] = viewers[0].Mark;
					}
					dictionary2["yueshi"] = "";
					dictionary2["piban"] = "";
					List<OA.Model.OA_GongWen_Outer_View> viewers2 = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.YueShi);
					if (viewers2.Count > 0)
					{
						dictionary2["yueshi"] = viewers2[0].JZMark;
						List<OA.Model.OA_GongWen_Outer_View> viewers3 = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.PiBan);
						if (viewers3.Count > 0 && viewers3[0].FJZMark != "")
						{
							dictionary2["piban"] = viewers3[0].FJZMark;
						}
					}
					else
					{
						List<OA.Model.OA_GongWen_Outer_View> viewers4 = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.PiBan);
						if (viewers4.Count > 0 && viewers4[0].JZMark != "")
						{
							dictionary2["yueshi"] = viewers4[0].JZMark;
							dictionary2["piban"] = viewers4[0].FJZMark;
						}
					}
					List<OA_UploadFile_Info> list = new List<OA_UploadFile_Info>();
					DataSet list2 = this.bll_gongwen_file.GetList("GongWenId='" + model.Id + "'");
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
					dictionary["msg"] = dictionary2;
					OA.Model.OA_GongWen_Outer_View viewers5 = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.ChengBan, new Guid(this._ac.UserId));
					if (viewers5 != null && viewers5.IsRead == 1)
					{
						dictionary["IsRead"] = "1";
					}
					else
					{
						dictionary["IsRead"] = "0";
					}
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

		// Token: 0x0600006C RID: 108 RVA: 0x0000F148 File Offset: 0x0000D348
		private void GongwenBanli(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			bool flag = false;
			Guid id;
			if (Guid.TryParse(context.Request.Form["id"], out id))
			{
				OA.Model.OA_GongWen_Outer model = this.bll_gongwen_out.GetModel(id);
				if (model != null && model.Node == 4)
				{
					List<OA.Model.OA_GongWen_Outer_Files> files = this.GetFiles(model.Id, context);
					OA.Model.OA_GongWen_Outer_View viewers = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.ChengBan, new Guid(this._ac.UserId));
					viewers.Mark = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtChengBan"].Trim());
					viewers.IsRead = 1;
					viewers.UpdateTime = new DateTime?(DateTime.Now);
					if (this.bll_gongwen_out_view.GetChengBanNotWriteCount(model.Id, new Guid(this._ac.UserId)) == 0)
					{
						model.Node = 5;
					}
					flag = this.bll_gongwen_out.MoveNext(model, viewers, null, files);
				}
				if (flag)
				{
					dictionary["code"] = "0";
					dictionary["msg"] = "保存成功！";
				}
				else
				{
					dictionary["code"] = "2";
					dictionary["msg"] = "保存失败！";
				}
			}
			else
			{
				dictionary["code"] = "1";
				dictionary["msg"] = "提交数据异常！";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000F2C4 File Offset: 0x0000D4C4
		private List<OA.Model.OA_GongWen_Outer_Files> GetFiles(Guid id, HttpContext context)
		{
			List<OA.Model.OA_GongWen_Outer_Files> list = new List<OA.Model.OA_GongWen_Outer_Files>();
			DataSet list2 = this.bll_gongwen_file.GetList("GongWenId='" + id + "'");
			if (list2.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list2.Tables[0].Rows)
				{
					DataRow row = (DataRow)obj;
					OA.Model.OA_GongWen_Outer_Files item = this.bll_gongwen_file.DataRowToModel(row);
					list.Add(item);
				}
			}
			string text = context.Request.Form["hidImgList"];
			if (!string.IsNullOrEmpty(text))
			{
				foreach (string text2 in text.Split(new char[]
				{
					'|'
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					string text3 = text2.Substring(text2.LastIndexOf('/') + 1);
					string fileName = text3.Substring(0, text3.LastIndexOf('.'));
					list.Add(new OA.Model.OA_GongWen_Outer_Files
					{
						FileName = fileName,
						FilePath = text2,
						Node = 4,
						CreateUser = new Guid(this._ac.UserId),
						CreateTime = DateTime.Now,
						ColumnId = this._ac.modelAreaUser.ColumnID,
						ColumnPath = this._ac.modelAreaUser.ColumnPath
					});
				}
			}
			return list;
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600006E RID: 110 RVA: 0x0000F47C File Offset: 0x0000D67C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400005C RID: 92
		private OA.BLL.OA_GongWen_Outer bll_gongwen_out = new OA.BLL.OA_GongWen_Outer();

		// Token: 0x0400005D RID: 93
		private OA.BLL.OA_GongWen_Outer_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_View();

		// Token: 0x0400005E RID: 94
		private OA.BLL.OA_GongWen_Outer_Files bll_gongwen_file = new OA.BLL.OA_GongWen_Outer_Files();

		// Token: 0x0400005F RID: 95
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}

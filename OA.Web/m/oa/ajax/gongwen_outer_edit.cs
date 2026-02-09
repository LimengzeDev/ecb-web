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
	// Token: 0x02000010 RID: 16
	public class gongwen_outer_edit : IHttpHandler
	{
		// Token: 0x06000070 RID: 112 RVA: 0x0000F4B4 File Offset: 0x0000D6B4
		public void ProcessRequest(HttpContext context)
		{
			string a;
			if ((a = context.Request.QueryString["action"]) != null)
			{
				if (a == "save")
				{
					this.SaveGongWenOuter(context);
					return;
				}
				if (!(a == "getmodel"))
				{
					return;
				}
				this.GetGongwenOuterModel(context);
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000F504 File Offset: 0x0000D704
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
					string[] viewersString = this.bll_gongwen_out_view.GetViewersString(model.Id, CommonEnum.OuterNode.NiBan);
					dictionary2.Add("checker", viewersString[1]);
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

		// Token: 0x06000072 RID: 114 RVA: 0x0000F764 File Offset: 0x0000D964
		private void SaveGongWenOuter(HttpContext context)
		{
			string text = context.Request.QueryString["id"];
			if (!string.IsNullOrEmpty(text))
			{
				this.EditGongWen(text, context);
				return;
			}
			this.AddGongWen(context);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000F7A0 File Offset: 0x0000D9A0
		private void AddGongWen(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			OA.Model.OA_GongWen_Outer oa_GongWen_Outer = new OA.Model.OA_GongWen_Outer();
			this.SetData(context, oa_GongWen_Outer);
			if (!string.IsNullOrEmpty(oa_GongWen_Outer.ReciveNo) && this.bll_gongwen_out.Exists(Guid.Empty, oa_GongWen_Outer.ReciveNo, this._ac.modelAreaUser.ColumnID))
			{
				dictionary["code"] = "1";
				dictionary["msg"] = "来文字号已存在！";
			}
			else
			{
				oa_GongWen_Outer.ColumnId = this._ac.modelAreaUser.ColumnID;
				oa_GongWen_Outer.ColumnPath = this._ac.modelAreaUser.ColumnPath;
				oa_GongWen_Outer.Creator = new Guid(this._ac.UserId);
				oa_GongWen_Outer.CreateTime = DateTime.Now;
				oa_GongWen_Outer.Node = 0;
				List<OA.Model.OA_GongWen_Outer_View> viewers = this.GetViewers(context);
				List<OA.Model.OA_GongWen_Outer_Files> files = this.GetFiles(oa_GongWen_Outer.Id, context);
				bool flag = this.bll_gongwen_out.Add(oa_GongWen_Outer, viewers, files);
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
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000F8EC File Offset: 0x0000DAEC
		private void EditGongWen(string gongwenId, HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			bool flag = false;
			OA.Model.OA_GongWen_Outer model = this.bll_gongwen_out.GetModel(new Guid(gongwenId));
			if (model != null)
			{
				this.SetData(context, model);
				if (!string.IsNullOrEmpty(model.ReciveNo) && this.bll_gongwen_out.Exists(model.Id, model.ReciveNo, this._ac.modelAreaUser.ColumnID))
				{
					dictionary["code"] = "1";
					dictionary["msg"] = "来文字号已存在！";
				}
				else
				{
					List<OA.Model.OA_GongWen_Outer_View> viewers = this.GetViewers(context);
					List<OA.Model.OA_GongWen_Outer_Files> files = this.GetFiles(model.Id, context);
					if (model.Node == 0)
					{
						flag = this.bll_gongwen_out.Update(model, viewers, files);
					}
				}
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
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000FA00 File Offset: 0x0000DC00
		private void SetData(HttpContext context, OA.Model.OA_GongWen_Outer model)
		{
			model.Title = YunEdu.Common.StringHelper.ToText(context.Request.QueryString["txtTitle"].Trim().Replace("\n", "").Replace("\r", ""));
			model.ReciveNo = YunEdu.Common.StringHelper.ToText(context.Request.QueryString["txtNo"].Trim().Replace("\n", "").Replace("\r", ""));
			model.ReciveUnit = YunEdu.Common.StringHelper.ToText(context.Request.QueryString["txtUnit"].Trim().Replace("\n", "").Replace("\r", ""));
			model.Mark = YunEdu.Common.StringHelper.ToText(context.Request.QueryString["txtMark"].Trim());
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000FAFC File Offset: 0x0000DCFC
		private List<OA.Model.OA_GongWen_Outer_View> GetViewers(HttpContext context)
		{
			string text = context.Request.QueryString["rUser"];
			List<OA.Model.OA_GongWen_Outer_View> list = new List<OA.Model.OA_GongWen_Outer_View>();
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(new OA.Model.OA_GongWen_Outer_View
				{
					Id = Guid.NewGuid(),
					Viewer = new Guid(text),
					ColumnId = this._ac.modelAreaUser.ColumnID,
					ColumnPath = this._ac.modelAreaUser.ColumnPath,
					ViewerType = 1.ToString(),
					Node = 1,
					IsRead = 0,
					CreatTime = DateTime.Now,
					Creator = new Guid(this._ac.UserId)
				});
			}
			return list;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000FBC0 File Offset: 0x0000DDC0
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
						Node = 0,
						CreateUser = new Guid(this._ac.UserId),
						CreateTime = DateTime.Now,
						ColumnId = this._ac.modelAreaUser.ColumnID,
						ColumnPath = this._ac.modelAreaUser.ColumnPath
					});
				}
			}
			return list;
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000078 RID: 120 RVA: 0x0000FD78 File Offset: 0x0000DF78
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000060 RID: 96
		private OA.BLL.OA_GongWen_Outer bll_gongwen_out = new OA.BLL.OA_GongWen_Outer();

		// Token: 0x04000061 RID: 97
		private OA.BLL.OA_GongWen_Outer_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_View();

		// Token: 0x04000062 RID: 98
		private OA.BLL.OA_GongWen_Outer_Files bll_gongwen_file = new OA.BLL.OA_GongWen_Outer_Files();

		// Token: 0x04000063 RID: 99
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}

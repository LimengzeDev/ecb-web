using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using OA.BLL;
using OA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace OA.Web.m.oa.ajax
{
	// Token: 0x02000015 RID: 21
	public class gongwen_outer_noaudit_receive : IHttpHandler
	{
		// Token: 0x06000099 RID: 153 RVA: 0x00012228 File Offset: 0x00010428
		public void ProcessRequest(HttpContext context)
		{
			string a;
			if ((a = context.Request.QueryString["action"]) != null)
			{
				if (a == "getlist")
				{
					this.GetList(context);
					return;
				}
				if (a == "getmodel")
				{
					this.GetGongwenOuterModel(context);
					return;
				}
				if (!(a == "receive"))
				{
					return;
				}
				this.GongwenReceive(context);
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00012290 File Offset: 0x00010490
		private void GetGongwenOuterModel(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				OA.Model.OA_GongWen_Outer_NoAudit model = this.bll_gongwen_outer.GetModel(id);
				if (model != null)
				{
					Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
					dictionary2.Add("id", id.ToString());
					dictionary2.Add("title", StringHelper.ToHtml(model.Title));
					dictionary2.Add("no", StringHelper.ToHtml(model.ReciveNo));
					dictionary2.Add("unit", StringHelper.ToHtml(model.ReciveUnit));
					dictionary2.Add("content", model.Content);
					dictionary2.Add("isNeedReceipt", model.IsNeedReceipt.ToString());
					dictionary2.Add("isAllowForwarding", model.IsAllowForwarding.ToString());
					dictionary2["isRead"] = "0";
					OA.Model.OA_GongWen_Outer_NoAudit_View viewers = this.bll_gongwen_outer_view.GetViewers(model.Id, new Guid(this._ac.UserId));
					if (viewers != null && viewers.IsRead == 1)
					{
						dictionary2["isRead"] = "1";
						dictionary2["mark"] = StringHelper.ToHtml(viewers.Mark);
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

		// Token: 0x0600009B RID: 155 RVA: 0x00012564 File Offset: 0x00010764
		private void GongwenReceive(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			string mark = string.Empty;
			if (context.Request.Form["txtMark"] != null)
			{
				mark = StringHelper.ToText(context.Request.Form["txtMark"].Trim());
			}
			Guid id;
			if (Guid.TryParse(context.Request.Form["id"], out id))
			{
				OA.Model.OA_GongWen_Outer_NoAudit model = this.bll_gongwen_outer.GetModel(id);
				if (model != null)
				{
					OA.Model.OA_GongWen_Outer_NoAudit_View viewers = this.bll_gongwen_outer_view.GetViewers(model.Id, new Guid(this._ac.UserId));
					if (viewers != null)
					{
						if (viewers.IsRead == 0)
						{
							viewers.Mark = mark;
							viewers.IsRead = 1;
							viewers.ReadTime = new DateTime?(DateTime.Now);
							viewers.UpdateTime = viewers.ReadTime;
							this.bll_gongwen_outer_view.Update(viewers);
							List<OA.Model.OA_GongWen_Outer_NoAudit_View> viewers2 = this.GetViewers(context);
							if (viewers2.Count > 0)
							{
								foreach (OA.Model.OA_GongWen_Outer_NoAudit_View oa_GongWen_Outer_NoAudit_View in viewers2)
								{
									oa_GongWen_Outer_NoAudit_View.GongWenId = viewers.GongWenId;
									this.bll_gongwen_outer_view.Add(oa_GongWen_Outer_NoAudit_View);
								}
							}
							dictionary["code"] = "0";
							dictionary["msg"] = "签收完成！";
						}
						else
						{
							dictionary["code"] = "4";
							dictionary["msg"] = "你已签收此公文！";
						}
					}
					else
					{
						dictionary["code"] = "3";
						dictionary["msg"] = "获取信息失败！";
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

		// Token: 0x0600009C RID: 156 RVA: 0x00012784 File Offset: 0x00010984
		private void GetList(HttpContext context)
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
			string text = "OA_GongWen_Outer_NoAudit a left join aspnet_Membership b on a.Creator=b.UserId";
			string showField = "a.*,b.CName";
			string orderField = "a.CreateTime DESC";
			string where = this.GetWhere(context);
			int count = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, num, num2, showField, where, orderField, null);
			if (list != null && list.Tables[0].Rows.Count > 0)
			{
				list.Tables[0].Columns.AddRange(new DataColumn[]
				{
					new DataColumn("ReceiptState"),
					new DataColumn("IsRead")
				});
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					Guid gongwenId = new Guid(dataRow["Id"].ToString());
					OA.Model.OA_GongWen_Outer_NoAudit_View viewers = this.bll_gongwen_outer_view.GetViewers(gongwenId, new Guid(this._ac.UserId));
					if (viewers != null)
					{
						dataRow["IsRead"] = viewers.IsRead.ToString();
						dataRow["ReceiptState"] = ((viewers.IsRead == 0) ? "未签收" : "已签收");
					}
				}
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["code"] = "0";
			dictionary["data"] = list.Tables[0];
			dictionary["totalPages"] = (int)Math.Ceiling((double)count / (double)num);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000129A8 File Offset: 0x00010BA8
		private string GetWhere(HttpContext context)
		{
			string text = context.Request.QueryString["txtKeyword"];
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("a.Id in (SELECT GongWenId FROM dbo.OA_GongWen_Outer_NoAudit_View WHERE Viewer='{0}')", this._ac.UserId);
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.AppendFormat(" and (a.Title like '%{0}%' or a.ReciveNo like '%{0}%')", DataSecurity.FilteSQLStrAll(text));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00012A08 File Offset: 0x00010C08
		private List<OA.Model.OA_GongWen_Outer_NoAudit_View> GetViewers(HttpContext context)
		{
			List<OA.Model.OA_GongWen_Outer_NoAudit_View> list = new List<OA.Model.OA_GongWen_Outer_NoAudit_View>();
			if (context.Request.Form["rUser"] != null)
			{
				string text = context.Request.Form["rUser"].Trim();
				if (!string.IsNullOrEmpty(text))
				{
					string[] array = text.Split(new char[]
					{
						','
					}, StringSplitOptions.RemoveEmptyEntries);
					YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
					foreach (string g in array)
					{
						YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(g));
						list.Add(new OA.Model.OA_GongWen_Outer_NoAudit_View
						{
							ColumnId = model.ColumnID,
							ColumnPath = model.ColumnPath,
							Viewer = model.UserId,
							IsRead = 0,
							CreatTime = DateTime.Now,
							Creator = new Guid(this._ac.UserId)
						});
					}
				}
			}
			return list;
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00012B10 File Offset: 0x00010D10
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000072 RID: 114
		private OA.BLL.OA_GongWen_Outer_NoAudit bll_gongwen_outer = new OA.BLL.OA_GongWen_Outer_NoAudit();

		// Token: 0x04000073 RID: 115
		private OA.BLL.OA_GongWen_Outer_NoAudit_View bll_gongwen_outer_view = new OA.BLL.OA_GongWen_Outer_NoAudit_View();

		// Token: 0x04000074 RID: 116
		private OA.BLL.OA_GongWen_Outer_NoAudit_Files bll_gongwen_file = new OA.BLL.OA_GongWen_Outer_NoAudit_Files();

		// Token: 0x04000075 RID: 117
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}

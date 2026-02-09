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
	// Token: 0x0200000D RID: 13
	public class gongwen_list : IHttpHandler
	{
		// Token: 0x0600005C RID: 92 RVA: 0x0000D3F8 File Offset: 0x0000B5F8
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
				if (!(a == "delete"))
				{
					return;
				}
				this.DeleteGongwen(context);
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000D448 File Offset: 0x0000B648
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
			string text = "OA_GongWen_New a left join aspnet_Membership b on a.Creator=b.UserId";
			string showField = "a.*,b.CName";
			string orderField = "a.CreateTime DESC";
			string where = this.GetWhere(context);
			int count = YunEdu.Common.GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = YunEdu.Common.GetRecordByPageOrder.GetList(text, num, num2, showField, where, orderField, null);
			if (list != null && list.Tables[0].Rows.Count > 0)
			{
				list.Tables[0].Columns.AddRange(new DataColumn[]
				{
					new DataColumn("HeGao"),
					new DataColumn("InsidenCodeName"),
					new DataColumn("CanEdit"),
					new DataColumn("CanPrint"),
					new DataColumn("CanDelete"),
					new DataColumn("CanIssued")
				});
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					new Guid(dataRow["Id"].ToString());
					string text2 = (dataRow["InsidenCode"] != null) ? dataRow["InsidenCode"].ToString() : "";
					dataRow["InsidenCodeName"] = CommonEnum.GetInsideDescription(text2);
					bool flag = false;
					if (dataRow["Issued"] != null && dataRow["Issued"].ToString() != "")
					{
						flag = (dataRow["Issued"].ToString() == "1" || dataRow["Issued"].ToString().ToLower() == "true");
					}
					dataRow["CanEdit"] = "0";
					dataRow["CanPrint"] = "0";
					dataRow["CanDelete"] = "0";
					dataRow["CanIssued"] = "0";
					if (flag)
					{
						dataRow["CanEdit"] = "0";
						dataRow["CanPrint"] = "1";
					}
					else if (text2 == 1.ToString())
					{
						int num3 = 0;
						if (dataRow["LevelInside"] != null && dataRow["LevelInside"].ToString() != "")
						{
							int.TryParse(dataRow["LevelInside"].ToString(), out num3);
						}
						if (num3 > 1)
						{
							dataRow["CanEdit"] = "0";
						}
						else
						{
							dataRow["CanEdit"] = "1";
							dataRow["CanDelete"] = "1";
						}
					}
					else if (text2 == 2.ToString())
					{
						dataRow["CanEdit"] = "1";
						dataRow["CanDelete"] = "1";
					}
					else
					{
						dataRow["CanEdit"] = "0";
						if (text2 == 5.ToString())
						{
							dataRow["CanIssued"] = "1";
							dataRow["CanPrint"] = "1";
						}
					}
					dataRow["HeGao"] = this.bll_view_record.GetViewerInfoStrLast(new Guid(dataRow["Id"].ToString()), CommonEnum.ViewerType.hegaoren, true)[0];
				}
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["code"] = "0";
			dictionary["data"] = list.Tables[0];
			dictionary["totalPages"] = (int)Math.Ceiling((double)count / (double)num);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0000D8B8 File Offset: 0x0000BAB8
		private string GetWhere(HttpContext context)
		{
			string text = context.Request.QueryString["ddlStatus"];
			string text2 = context.Request.QueryString["txtBegin"];
			string text3 = context.Request.QueryString["txtEnd"];
			string text4 = context.Request.QueryString["txtKeyword"];
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				" a.ColumnId=",
				this._ac.modelAreaUser.ColumnID,
				" and a.Creator='",
				this._ac.UserId,
				"'"
			}));
			if (text != "-1")
			{
				stringBuilder.Append(" and a.InsidenCode=" + YunEdu.Common.DataSecurity.FilteSQLStr(text));
			}
			if (!string.IsNullOrEmpty(text4))
			{
				stringBuilder.AppendFormat(" and (a.Title like '%{0}%' or a.GongWenNo like '%{0}%')", YunEdu.Common.DataSecurity.FilteSQLStrAll(text4.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000D9C0 File Offset: 0x0000BBC0
		private void DeleteGongwen(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(id);
				if (model != null)
				{
					if (!model.Issued)
					{
						if (model.InsidenCode == 1.ToString())
						{
							int num = 0;
							int.TryParse(model.InsidenCode, out num);
							if (num > 1)
							{
								dictionary["code"] = "5";
								dictionary["msg"] = "删除失败，公文正在流转中！";
							}
							else
							{
								this.bll_gongwen.Delete(model.Id);
								dictionary["code"] = "0";
								dictionary["msg"] = "删除成功！";
							}
						}
						else if (model.InsidenCode == 2.ToString())
						{
							this.bll_gongwen.Delete(model.Id);
							dictionary["code"] = "0";
							dictionary["msg"] = "删除成功！";
						}
						else
						{
							dictionary["code"] = "4";
							dictionary["msg"] = "删除失败，公文正在流转中！";
						}
					}
					else
					{
						dictionary["code"] = "3";
						dictionary["msg"] = "公文已经下发不能删除！";
					}
				}
				else
				{
					dictionary["code"] = "2";
					dictionary["msg"] = "删除失败，未获取到信息！";
				}
			}
			else
			{
				dictionary["code"] = "1";
				dictionary["msg"] = "删除失败，未获取到信息！";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000060 RID: 96 RVA: 0x0000DB7E File Offset: 0x0000BD7E
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000054 RID: 84
		private OA.BLL.OA_GongWen_New bll_gongwen = new OA.BLL.OA_GongWen_New();

		// Token: 0x04000055 RID: 85
		private OA.BLL.OA_GongWen_View_Record bll_view_record = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x04000056 RID: 86
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}

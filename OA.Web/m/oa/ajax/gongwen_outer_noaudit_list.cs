using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using OA.BLL;
using OA.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace OA.Web.m.oa.ajax
{
	// Token: 0x02000014 RID: 20
	public class gongwen_outer_noaudit_list : IHttpHandler
	{
		// Token: 0x06000093 RID: 147 RVA: 0x00011E14 File Offset: 0x00010014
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

		// Token: 0x06000094 RID: 148 RVA: 0x00011E64 File Offset: 0x00010064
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
					new DataColumn("ReceiptState")
				});
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					Guid gongwenId = new Guid(dataRow["Id"].ToString());
					DataSet receiptState = this.bll_gongwen_outer_view.GetReceiptState(gongwenId);
					if (receiptState != null && receiptState.Tables.Count > 0 && receiptState.Tables[0].Rows.Count > 0)
					{
						dataRow["ReceiptState"] = receiptState.Tables[0].Rows[0]["readed"] + "/" + receiptState.Tables[0].Rows[0]["total"];
					}
				}
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["code"] = "0";
			dictionary["data"] = list.Tables[0];
			dictionary["totalPages"] = (int)Math.Ceiling((double)count / (double)num);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000120B4 File Offset: 0x000102B4
		private string GetWhere(HttpContext context)
		{
			string text = context.Request.QueryString["txtKeyword"];
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("a.ColumnId={0} and a.Creator='{1}'", this._ac.modelAreaUser.ColumnID, new Guid(this._ac.UserId));
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.AppendFormat(" and (a.Title like '%{0}%' or a.ReciveNo like '%{0}%')", DataSecurity.FilteSQLStrAll(text));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00012134 File Offset: 0x00010334
		private void DeleteGongwen(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				OA.Model.OA_GongWen_Outer_NoAudit model = this.bll_gongwen_outer.GetModel(id);
				if (model != null)
				{
					this.bll_gongwen_outer.Delete(model.Id);
					dictionary["code"] = "0";
					dictionary["msg"] = "删除成功！";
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

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000097 RID: 151 RVA: 0x000121FC File Offset: 0x000103FC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400006F RID: 111
		private OA.BLL.OA_GongWen_Outer_NoAudit bll_gongwen_outer = new OA.BLL.OA_GongWen_Outer_NoAudit();

		// Token: 0x04000070 RID: 112
		private OA.BLL.OA_GongWen_Outer_NoAudit_View bll_gongwen_outer_view = new OA.BLL.OA_GongWen_Outer_NoAudit_View();

		// Token: 0x04000071 RID: 113
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}

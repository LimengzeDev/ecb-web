using System;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace Wechat.Web.InterFace
{
	// Token: 0x02000003 RID: 3
	public class GetCards : IHttpHandler
	{
		// Token: 0x06000004 RID: 4 RVA: 0x00002094 File Offset: 0x00000294
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "javascript/json";
			if (!string.IsNullOrEmpty(context.Request["type"]))
			{
				string text = context.Request["type"];
				if (text != null)
				{
					if (!(text == "getinfos"))
					{
						if (text == "detailinfo")
						{
							context.Response.Write(this.GetDetailInfo(context));
						}
					}
					else
					{
						context.Response.Write(this.GetCardsList(context));
					}
				}
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000212C File Offset: 0x0000032C
		private string GetCardsList(HttpContext context)
		{
			int pageSize = 5;
			string text = this.GetWhere(context);
			DataTable dataTable = new JC_FamilyInfos().GetList("StudentId IS not null and UserId='" + this.ac.UserId + "'").Tables[0];
			DataTable dataTable2;
			if (dataTable.Rows.Count > 0)
			{
				dataTable2 = GetRecordByPageOrder.GetListByVW("(select * from Cards_Personnel WHERE UserId ='" + dataTable.Rows[0]["StudentId"].ToString() + "') b LEFT JOIN  [Cards_Info] a ON a.SalaryNo=b.SalaryNo", 1, "LastMoney", "", "EndCode", null).Tables[0];
				text = text + " and b.UserId='" + dataTable.Rows[0]["StudentId"].ToString() + "' ";
			}
			else
			{
				dataTable2 = GetRecordByPageOrder.GetListByVW("(select * from Cards_Personnel WHERE UserId ='" + this.ac.UserId + "') b LEFT JOIN  [Cards_Info] a ON a.SalaryNo=b.SalaryNo", 1, "LastMoney", "", "EndCode", null).Tables[0];
				text = text + "and b.UserId='" + this.ac.UserId + "' ";
			}
			GetCards.ListInfos listInfos = new GetCards.ListInfos();
			listInfos.totalCount = GetRecordByPageOrder.GetCount("Cards_Deal a left join Cards_Personnel b on a.SalaryNo=b.SalaryNo", text, null);
			listInfos.totalPages = (int)Math.Ceiling((double)listInfos.totalCount / 5.0);
			int pageIndex = 1;
			if (!string.IsNullOrEmpty(context.Request["page"]))
			{
				pageIndex = int.Parse(context.Request["page"]);
			}
			DataTable dataTable3 = GetRecordByPageOrder.GetList("Cards_Deal  a  left join Cards_Personnel b on a.SalaryNo=b.SalaryNo", pageSize, pageIndex, "a.CardId,a.Org_Id,a.PersonName,a.DealCode,a.TransMoney,case WHEN a.DealDatetime is null then '' else Convert(varchar(30),a.DealDatetime,20) END DealDatetime", text, "a.DealDatetime DESC", null).Tables[0];
			dataTable3.Columns.Add("OrgName");
			foreach (object obj in dataTable3.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["OrgName"] = "地点：暂无";
				if (!string.IsNullOrEmpty(dataRow["Org_Id"].ToString()))
				{
					string str = dataRow["Org_Id"].ToString();
					if (dataRow["Org_Id"].ToString().Length > 9)
					{
						str = dataRow["Org_Id"].ToString().Substring(0, 9);
					}
					DataTable dataTable4 = GetRecordByPageOrder.GetListByVW("Cards_Organize", 1, "OrgName", "OrgId='" + str + "'", "OrgName", null).Tables[0];
					if (dataTable4.Rows.Count > 0)
					{
						dataRow["OrgName"] = "地点：" + dataTable4.Rows[0]["OrgName"].ToString();
					}
				}
			}
			listInfos.dt = dataTable3;
			listInfos.LastMoney = -1m;
			if (dataTable2.Rows.Count > 0)
			{
				decimal.TryParse(dataTable2.Rows[0]["LastMoney"].ToString(), out listInfos.LastMoney);
			}
			return JsonConvert.SerializeObject(listInfos);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000024E4 File Offset: 0x000006E4
		private string GetWhere(HttpContext context)
		{
			string text = "a.TransMoney>0 ";
			if (!string.IsNullOrEmpty(context.Request["begintime"]))
			{
				text += string.Format(" and datediff(s,'{0}',a.DealDatetime)>0", Convert.ToDateTime(context.Request["begintime"]).ToString());
			}
			if (!string.IsNullOrEmpty(context.Request["endtime"]))
			{
				text += string.Format(" and datediff(s,a.DealDatetime,'{0}')>0", Convert.ToDateTime(context.Request["endtime"]).AddDays(1.0).ToString());
			}
			return text;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000025AC File Offset: 0x000007AC
		private string GetDetailInfo(HttpContext context)
		{
			string arg = context.Request["id"];
			DataTable value = GetRecordByPageOrder.GetListByVW("Cards_Deal a left join Cards_Personnel b on a.SalaryNo=b.SalaryNo ", 1, "PersonName 姓名,CardId 卡号,INVOICENO 流水号,convert(varchar(50),TRANSMONEY)+'元' 交易金额,case when DealCode='20' then '交易' else '充值' end 交易类型,case WHEN a.DealDatetime is null then '' else Convert(varchar(30),a.DealDatetime,20) END 交易时间", string.Format("a.CardId='{0}'", arg), "a.PersonName", null).Tables[0];
			return JsonConvert.SerializeObject(value);
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002604 File Offset: 0x00000804
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000001 RID: 1
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x02000004 RID: 4
		private class ListInfos
		{
			// Token: 0x04000002 RID: 2
			public DataTable dt;

			// Token: 0x04000003 RID: 3
			public int totalPages;

			// Token: 0x04000004 RID: 4
			public int totalCount;

			// Token: 0x04000005 RID: 5
			public decimal LastMoney;
		}
	}
}

using System;
using System.Data;
using System.Text;
using System.Web;
using NXWRZ.BLL;
using NXWRZ.Model;
using YunEdu.Authority;
using YunEdu.Model;

namespace NXWRZ.Web.nxwrz.ajax
{
	// Token: 0x02000008 RID: 8
	public class GetMonths : IHttpHandler
	{
		// Token: 0x06000023 RID: 35 RVA: 0x00008548 File Offset: 0x00006748
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.Request["type"] != null)
			{
				string text = context.Request["type"];
				string a;
				if ((a = text) != null)
				{
					if (a == "Add")
					{
						this.Add(context);
						return;
					}
					if (a == "GetList")
					{
						this.GetList(context);
						return;
					}
					if (a == "Del")
					{
						this.DelMonth(context);
						return;
					}
					if (!(a == "GetWeekList"))
					{
						return;
					}
					this.GetWeekList(context);
				}
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000085E4 File Offset: 0x000067E4
		private void Add(HttpContext context)
		{
			DateTime dateTime;
			DateTime dateTime2;
			string s;
			if (DateTime.TryParse(context.Request["begin"], out dateTime) && DateTime.TryParse(context.Request["end"], out dateTime2))
			{
				JC_TermInfos jc_TermInfos = this.ac.ModelTermInfos(this.ac.modelAreaUser.ColumnID.ToString());
				if (jc_TermInfos != null)
				{
					if (this.bllMonths.GetRecordCount(string.Format("((DATEDIFF(DAY,'{0}',EndTime)>=0 AND DATEDIFF(DAY,StartTime,'{0}')>=0)OR\r\n                      (DATEDIFF(DAY,'{1} ',EndTime)>=0 AND DATEDIFF(DAY,StartTime,'{1} ')>=0)OR\r\n                      (DATEDIFF(DAY,'{0} ',StartTime)>=0 AND DATEDIFF(DAY,EndTime,'{1} ')>=0)) and ColumnId={2}", dateTime, dateTime2, this.ac.modelAreaUser.ColumnID)) == 0)
					{
						if ((dateTime2 - dateTime).TotalDays < 35.0)
						{
							this.modelMonths.Id = Guid.NewGuid();
							this.modelMonths.StartTime = new DateTime?(dateTime);
							this.modelMonths.EndTime = new DateTime?(dateTime2);
							this.modelMonths.ColumnId = new int?(this.ac.modelAreaUser.ColumnID);
							this.modelMonths.ColumnPath = this.ac.modelAreaUser.ColumnPath;
							this.modelMonths.TermId = jc_TermInfos.ID;
							if (this.bllMonths.Add(this.modelMonths))
							{
								s = "0";
							}
							else
							{
								s = "添加失败";
							}
						}
						else
						{
							s = "选择时间段有误,操作最大跨度";
						}
					}
					else
					{
						s = "当前时间段已存在值周月";
					}
				}
				else
				{
					s = "没有当前学期";
				}
			}
			else
			{
				s = "参数有误";
			}
			context.Response.Write(s);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00008780 File Offset: 0x00006980
		private void GetList(HttpContext context)
		{
			string s = "";
			JC_TermInfos jc_TermInfos = this.ac.ModelTermInfos(this.ac.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos != null)
			{
				DataTable dataTable = this.bllMonths.GetList(0, "TermId='" + jc_TermInfos.ID + "'", "StartTime").Tables[0];
				StringBuilder stringBuilder = new StringBuilder();
				int num = 0;
				foreach (object obj in dataTable.Rows)
				{
					DataRow row = (DataRow)obj;
					num++;
					this.modelMonths = this.bllMonths.DataRowToModel(row);
					stringBuilder.AppendFormat("<li><span class=\"file_delete\" id='{3}' title=\"删除\">&nbsp;</span><span class='No'>值周月{0}</span><span class='starttime'>{1}</span>至<span class='endtime'>{2}</span></li>", new object[]
					{
						num,
						this.modelMonths.StartTime.Value.ToString("yyyy-MM-dd"),
						this.modelMonths.EndTime.Value.ToString("yyyy-MM-dd"),
						this.modelMonths.Id
					});
				}
				if (stringBuilder.Length > 0)
				{
					s = stringBuilder.ToString();
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00008908 File Offset: 0x00006B08
		private void DelMonth(HttpContext context)
		{
			Guid id;
			string s;
			if (Guid.TryParse(context.Request.Form["id"], out id))
			{
				if (this.bllMonths.Delete(id))
				{
					s = "0";
				}
				else
				{
					s = "删除失败";
				}
			}
			else
			{
				s = "参数错误";
			}
			context.Response.Write(s);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00008964 File Offset: 0x00006B64
		private void GetWeekList(HttpContext context)
		{
			JC_TermInfos jc_TermInfos = this.ac.ModelTermInfos(this.ac.modelAreaUser.ColumnID.ToString());
			StringBuilder stringBuilder = new StringBuilder();
			if (jc_TermInfos != null)
			{
				DataTable weekSpan = this.bllDutyWeek.GetWeekSpan(jc_TermInfos.ID);
				int num = 0;
				foreach (object obj in weekSpan.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					DateTime dateTime;
					DateTime dateTime2;
					if (DateTime.TryParse(dataRow["StartTime"].ToString(), out dateTime) && DateTime.TryParse(dataRow["EndTime"].ToString(), out dateTime2))
					{
						num++;
						string arg = string.Concat(new string[]
						{
							"第<span class='num'>",
							(dataRow["WeekNum"].ToString().Length < 2) ? ("0" + dataRow["WeekNum"].ToString()) : dataRow["WeekNum"].ToString(),
							"</span>周：",
							dateTime.ToString("yyyy-MM-dd"),
							"至",
							dateTime2.ToString("yyyy-MM-dd")
						});
						if (this.bllMonths.GetRecordCount(string.Format(" ((DATEDIFF(DAY,'{0}',EndTime)>=0 AND DATEDIFF(DAY,StartTime,'{0}')>=0)OR\r\n                      (DATEDIFF(DAY,'{1} ',EndTime)>=0 AND DATEDIFF(DAY,StartTime,'{1} ')>=0)OR\r\n                      (DATEDIFF(DAY,'{0} ',StartTime)>=0 AND DATEDIFF(DAY,EndTime,'{1} ')>=0)) and ColumnId={2}", dateTime, dateTime2, this.ac.modelAreaUser.ColumnID)) == 0)
						{
							stringBuilder.AppendFormat("<li><span time='{0}'><label id='{2}'>{1}</label></span></li>", dateTime.ToString("yyyy-MM-dd") + "|" + dateTime2.ToString("yyyy-MM-dd"), arg, num);
						}
						else
						{
							stringBuilder.AppendFormat("<li><span time='{0}'><label id='{2}' class='used'>{1}</label></span></li>", dateTime.ToString("yyyy-MM-dd") + "|" + dateTime2.ToString("yyyy-MM-dd"), arg, num);
						}
					}
				}
				if (stringBuilder.Length == 0)
				{
					stringBuilder.Append("<li>暂无值周数据，请先到校务日志管理生成值周列表。</li>");
				}
			}
			else
			{
				stringBuilder.Append("<li>无当前学期。</li>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00008BC8 File Offset: 0x00006DC8
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400002F RID: 47
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000030 RID: 48
		private NXWRZ.BLL.nxwrz_months bllMonths = new NXWRZ.BLL.nxwrz_months();

		// Token: 0x04000031 RID: 49
		private NXWRZ.Model.nxwrz_months modelMonths = new NXWRZ.Model.nxwrz_months();

		// Token: 0x04000032 RID: 50
		private NXWRZ.BLL.nxwrz_dutys bllDutyWeek = new NXWRZ.BLL.nxwrz_dutys();
	}
}

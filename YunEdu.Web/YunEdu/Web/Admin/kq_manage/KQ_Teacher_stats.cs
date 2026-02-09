using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common;

namespace YunEdu.Web.Admin.kq_manage
{
	// Token: 0x02000070 RID: 112
	public class KQ_Teacher_stats : AdminCommonJC
	{
		// Token: 0x060002BD RID: 701 RVA: 0x00033344 File Offset: 0x00031544
		protected void Page_Load(object sender, EventArgs e)
		{
			this.btnUpMonth.Visible = (this.btnDownMonth.Visible = false);
			this.btnUPWeek.Visible = (this.btnDownWeek.Visible = false);
			bool isPostBack = base.IsPostBack;
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0003338C File Offset: 0x0003158C
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00033398 File Offset: 0x00031598
		protected void Button1_Click(object sender, EventArgs e)
		{
			DateTime now = DateTime.Now;
			this.hidDateTime.Value = now.Date.ToString();
			this.AllTeacher(now);
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x000333D4 File Offset: 0x000315D4
		protected void Button2_Click(object sender, EventArgs e)
		{
			DateTime now = DateTime.Now;
			this.hidDateTime.Value = now.Date.ToString();
			this.ClassTeacher(now);
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00033410 File Offset: 0x00031610
		protected void Button3_Click(object sender, EventArgs e)
		{
			DateTime now = DateTime.Now;
			this.hidDateTime.Value = now.Date.ToString();
			this.SubjeTeacher(now);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0003344C File Offset: 0x0003164C
		private void AllTeacher(DateTime now)
		{
			this.btnDownMonth.Visible = (this.btnUpMonth.Visible = true);
			this.lblTitle.Text = string.Concat(new object[]
			{
				now.Year,
				"年",
				now.Month,
				"月",
				this.Button1.Text
			});
			DateTime t = new DateTime(now.Year, now.Month, 1);
			DateTime t2 = t.AddMonths(1).AddDays(-1.0);
			StringBuilder stringBuilder = new StringBuilder("<table class=\"table\">");
			stringBuilder.AppendLine("<thead><tr><th>教师</th>");
			DataTable dataTable = GetRecordByPageOrder.GetModel("UserInfos", "TName,UserID", "UserStatus=0 AND ColumnId=" + base.modelAreaUser.ColumnID, null).Tables[0];
			DataTable dataTable2 = GetRecordByPageOrder.GetModel("KQ_Records  INNER JOIN UserInfos ON UserInfos.ColumnId=KQ_Records.ColumnId AND UserInfos.UserID=KQ_Records.UserId", "KQ_Records.UserId,Convert(DATETIME,KQ_Time)KQ_Time", string.Concat(new object[]
			{
				"KQ_Time>='",
				t.ToString("yyyy-MM-dd"),
				" 00:00:00'AND KQ_Time<='",
				t2.ToString("yyyy-MM-dd"),
				" 23:59:59'AND KQ_Records.ColumnId=",
				base.modelAreaUser.ColumnID
			}), null).Tables[0];
			DataTable dataTable3 = GetRecordByPageOrder.GetModel("JC_HoliDay", "Holiday", string.Concat(new object[]
			{
				"GradeId='",
				Guid.Empty,
				"'AND ColumnId=",
				base.modelAreaUser.ColumnID
			}), null).Tables[0];
			while (t <= t2)
			{
				stringBuilder.Append("<th>" + t.Day + "日</th>");
				t = t.AddDays(1.0);
			}
			stringBuilder.AppendLine("</tr></thead>");
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("<tr><td>" + dataRow["TName"] + "</td>");
				t = new DateTime(now.Year, now.Month, 1);
				t2 = t.AddMonths(1).AddDays(-1.0);
				while (t <= t2)
				{
					dataTable3.DefaultView.RowFilter = "Holiday='" + t.Date.ToString() + "'";
					if (dataTable3.DefaultView.Count > 0 || t.DayOfWeek == DayOfWeek.Saturday || t.DayOfWeek == DayOfWeek.Sunday || t.Date >= DateTime.Now)
					{
						stringBuilder.Append("<td></td>");
					}
					else
					{
						dataTable2.DefaultView.RowFilter = string.Concat(new object[]
						{
							"((KQ_Time>='",
							new DateTime(t.Year, t.Month, t.Day, 6, 30, 0),
							"'AND KQ_Time<='",
							new DateTime(t.Year, t.Month, t.Day, 9, 0, 0),
							"')OR(KQ_Time>='",
							new DateTime(t.Year, t.Month, t.Day, 12, 30, 0),
							"'AND KQ_Time<='",
							new DateTime(t.Year, t.Month, t.Day, 15, 0, 0),
							"'))AND UserId='",
							dataRow["UserID"],
							"'"
						});
						if (dataTable2.DefaultView.Count > 0)
						{
							stringBuilder.Append("<td>正常</td>");
						}
						else
						{
							stringBuilder.Append("<td>旷工</td>");
						}
					}
					t = t.AddDays(1.0);
				}
				stringBuilder.AppendLine("</tr>");
			}
			stringBuilder.Append("</table>");
			this.Literal1.Text = stringBuilder.ToString();
			this.Button1.CommandName = "1";
			this.Button3.CommandName = "";
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00033930 File Offset: 0x00031B30
		private void SubjeTeacher(DateTime now)
		{
			this.btnDownMonth.Visible = (this.btnUpMonth.Visible = true);
			this.lblTitle.Text = string.Concat(new object[]
			{
				now.Year,
				"年",
				now.Month,
				"月",
				this.Button3.Text
			});
			DateTime t = new DateTime(now.Year, now.Month, 1);
			DateTime t2 = t.AddMonths(1).AddDays(-1.0);
			StringBuilder stringBuilder = new StringBuilder("<table class=\"table\">");
			stringBuilder.AppendLine("<thead><tr><th>教师</th>");
			DataTable dataTable = GetRecordByPageOrder.GetModel("UserInfos", "TName,UserID", "UserStatus=0 AND UserNo NOT IN(SELECT TeacherNo FROM JC_ClassInfos WHERE SchoolId=ColumnId AND TeacherNo IS NOT NULL) AND ColumnId=" + base.modelAreaUser.ColumnID, null).Tables[0];
			DataTable dataTable2 = GetRecordByPageOrder.GetModel("KQ_Records INNER JOIN UserInfos ON UserInfos.ColumnId=KQ_Records.ColumnId AND UserInfos.UserID=KQ_Records.UserId", "KQ_Records.UserId,Convert(DATETIME,KQ_Time)KQ_Time", string.Concat(new object[]
			{
				"KQ_Time>='",
				t.ToString("yyyy-MM-dd"),
				" 00:00:00'AND KQ_Time<='",
				t2.ToString("yyyy-MM-dd"),
				" 23:59:59'AND KQ_Records.ColumnId=",
				base.modelAreaUser.ColumnID
			}), null).Tables[0];
			DataTable dataTable3 = GetRecordByPageOrder.GetModel("JC_HoliDay", "Holiday", string.Concat(new object[]
			{
				"GradeId='",
				Guid.Empty,
				"'AND ColumnId=",
				base.modelAreaUser.ColumnID
			}), null).Tables[0];
			while (t <= t2)
			{
				stringBuilder.Append("<th>" + t.Day + "日</th>");
				t = t.AddDays(1.0);
			}
			stringBuilder.AppendLine("</tr></thead>");
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("<tr><td>" + dataRow["TName"] + "</td>");
				t = new DateTime(now.Year, now.Month, 1);
				t2 = t.AddMonths(1).AddDays(-1.0);
				while (t <= t2)
				{
					dataTable3.DefaultView.RowFilter = "Holiday='" + t.ToString("yyyy-MM-dd") + "'";
					if (dataTable3.DefaultView.Count > 0 || t.DayOfWeek == DayOfWeek.Saturday || t.DayOfWeek == DayOfWeek.Sunday || t.Date >= DateTime.Now)
					{
						stringBuilder.Append("<td></td>");
					}
					else
					{
						dataTable2.DefaultView.RowFilter = string.Concat(new object[]
						{
							"((KQ_Time>='",
							new DateTime(t.Year, t.Month, t.Day, 6, 30, 0),
							"'AND KQ_Time<='",
							new DateTime(t.Year, t.Month, t.Day, 9, 0, 0),
							"')OR(KQ_Time>='",
							new DateTime(t.Year, t.Month, t.Day, 12, 30, 0),
							"'AND KQ_Time<='",
							new DateTime(t.Year, t.Month, t.Day, 15, 0, 0),
							"'))AND UserId='",
							dataRow["UserID"],
							"'"
						});
						if (dataTable2.DefaultView.Count > 0)
						{
							stringBuilder.Append("<td>正常</td>");
						}
						else
						{
							stringBuilder.Append("<td>旷工</td>");
						}
					}
					t = t.AddDays(1.0);
				}
				stringBuilder.AppendLine("</tr>");
			}
			stringBuilder.Append("</table>");
			this.Literal1.Text = stringBuilder.ToString();
			this.Button1.CommandName = "";
			this.Button3.CommandName = "1";
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00033E0C File Offset: 0x0003200C
		private void ClassTeacher(DateTime now)
		{
			this.btnDownWeek.Visible = (this.btnUPWeek.Visible = true);
			int weekOfYear = new GregorianCalendar().GetWeekOfYear(now, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
			this.lblTitle.Text = string.Concat(new object[]
			{
				now.Year,
				"年第",
				weekOfYear,
				"周",
				this.Button2.Text
			});
			DateTime t = now.AddDays((double)(DayOfWeek.Monday - now.DayOfWeek));
			DateTime t2 = t.AddDays(6.0);
			StringBuilder stringBuilder = new StringBuilder("<table class=\"table\">");
			stringBuilder.AppendLine("<thead><tr><th>教师</th><th>星期一</th><th>星期二</th><th>星期三</th><th>星期四</th><th>星期五</th><th>星期六</th><th>星期日</th></tr></thead>");
			DataTable dataTable = GetRecordByPageOrder.GetModel("UserInfos INNER JOIN JC_ClassInfos ON TeacherNo=UserNo AND SchoolId=ColumnId", "TName,UserID", "UserStatus=0 AND ColumnId=" + base.modelAreaUser.ColumnID, null).Tables[0];
			DataTable dataTable2 = GetRecordByPageOrder.GetModel("KQ_Records INNER JOIN UserInfos ON UserInfos.ColumnId=KQ_Records.ColumnId AND UserInfos.UserID=KQ_Records.UserId INNER JOIN JC_ClassInfos ON TeacherNo=UserNo AND SchoolId=UserInfos.ColumnId", "KQ_Records.UserId,Convert(DATETIME,KQ_Time)KQ_Time", string.Concat(new object[]
			{
				"KQ_Time>='",
				t.ToString("yyyy-MM-dd"),
				" 00:00:00'AND KQ_Time<='",
				t2.ToString("yyyy-MM-dd"),
				" 23:59:59'AND KQ_Records.ColumnId=",
				base.modelAreaUser.ColumnID
			}), null).Tables[0];
			DataTable dataTable3 = GetRecordByPageOrder.GetModel("JC_HoliDay", "Holiday", string.Concat(new object[]
			{
				"GradeId='",
				Guid.Empty,
				"'AND ColumnId=",
				base.modelAreaUser.ColumnID
			}), null).Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("<tr><td>" + dataRow["TName"] + "</td>");
				while (t <= t2)
				{
					dataTable3.DefaultView.RowFilter = "Holiday='" + t.ToString("yyyy-MM-dd") + "'";
					if (dataTable3.DefaultView.Count > 0 || t.DayOfWeek == DayOfWeek.Saturday || t.DayOfWeek == DayOfWeek.Sunday || t.Date >= DateTime.Now)
					{
						stringBuilder.Append("<td></td>");
					}
					else
					{
						dataTable2.DefaultView.RowFilter = string.Concat(new object[]
						{
							"((KQ_Time>='",
							new DateTime(t.Year, t.Month, t.Day, 6, 30, 0),
							"'AND KQ_Time<='",
							new DateTime(t.Year, t.Month, t.Day, 9, 0, 0),
							"')OR(KQ_Time>='",
							new DateTime(t.Year, t.Month, t.Day, 12, 30, 0),
							"'AND KQ_Time<='",
							new DateTime(t.Year, t.Month, t.Day, 15, 0, 0),
							"'))AND UserId='",
							dataRow["UserID"],
							"'"
						});
						if (dataTable2.DefaultView.Count > 1)
						{
							stringBuilder.Append("<td>正常</td>");
						}
						else if (dataTable2.DefaultView.Count == 1)
						{
							stringBuilder.Append("<td>半天旷工</td>");
						}
						else
						{
							stringBuilder.Append("<td>全天旷工</td>");
						}
					}
					t = t.AddDays(1.0);
				}
				stringBuilder.AppendLine("</tr>");
				t = now.AddDays((double)(DayOfWeek.Monday - now.DayOfWeek));
				t2 = t.AddDays(6.0);
			}
			stringBuilder.Append("</table>");
			this.Literal1.Text = stringBuilder.ToString();
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00034288 File Offset: 0x00032488
		protected void btnUpMonth_Click(object sender, EventArgs e)
		{
			DateTime now = DateTime.Parse(this.hidDateTime.Value).AddMonths(-1);
			if (this.Button1.CommandName != "")
			{
				this.AllTeacher(now);
			}
			else
			{
				this.SubjeTeacher(now);
			}
			this.hidDateTime.Value = now.Date.ToString();
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x000342F8 File Offset: 0x000324F8
		protected void btnDownMonth_Click(object sender, EventArgs e)
		{
			DateTime now = DateTime.Parse(this.hidDateTime.Value).AddMonths(1);
			if (this.Button1.CommandName != "")
			{
				this.AllTeacher(now);
			}
			else
			{
				this.SubjeTeacher(now);
			}
			this.hidDateTime.Value = now.Date.ToString();
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00034368 File Offset: 0x00032568
		protected void btnUPWeek_Click(object sender, EventArgs e)
		{
			DateTime now = DateTime.Parse(this.hidDateTime.Value).AddDays(-7.0);
			this.ClassTeacher(now);
			this.hidDateTime.Value = now.Date.ToString();
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x000343C0 File Offset: 0x000325C0
		protected void btnDownWeek_Click(object sender, EventArgs e)
		{
			DateTime now = DateTime.Parse(this.hidDateTime.Value).AddDays(7.0);
			this.ClassTeacher(now);
			this.hidDateTime.Value = now.Date.ToString();
		}

		// Token: 0x0400058A RID: 1418
		protected HtmlForm form1;

		// Token: 0x0400058B RID: 1419
		protected Button Button1;

		// Token: 0x0400058C RID: 1420
		protected Button Button2;

		// Token: 0x0400058D RID: 1421
		protected Button Button3;

		// Token: 0x0400058E RID: 1422
		protected Panel Panel2;

		// Token: 0x0400058F RID: 1423
		protected Button btnUpMonth;

		// Token: 0x04000590 RID: 1424
		protected Button btnUPWeek;

		// Token: 0x04000591 RID: 1425
		protected Label lblTitle;

		// Token: 0x04000592 RID: 1426
		protected Button btnDownMonth;

		// Token: 0x04000593 RID: 1427
		protected Button btnDownWeek;

		// Token: 0x04000594 RID: 1428
		protected HiddenField hidDateTime;

		// Token: 0x04000595 RID: 1429
		protected Literal Literal1;
	}
}

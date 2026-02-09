using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XWRZ.BLL;
using YunEdu.Authority;
using YunEdu.Common;

namespace XWRZ.Web.xwrz
{
	// Token: 0x02000006 RID: 6
	public class DutyRecords_main : Page
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00002944 File Offset: 0x00000B44
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.User.Identity.IsAuthenticated)
			{
				if (!string.IsNullOrEmpty(base.Request.QueryString["classid"]))
				{
					Guid.TryParse(base.Request.QueryString["classid"], out this.ClassId);
				}
				if (!base.IsPostBack)
				{
					this.Bind();
					return;
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "top.location.reload();");
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000029BC File Offset: 0x00000BBC
		private void Bind()
		{
			DataTable dataTable = new xwrz_items().GetList("ColumnId=" + this._ac.modelAreaUser.ColumnID).Tables[0];
			dataTable.Columns.Add("recordsId1", typeof(int));
			dataTable.Columns.Add("recordsId2", typeof(int));
			dataTable.Columns.Add("recordsId3", typeof(int));
			dataTable.Columns.Add("recordsId4", typeof(int));
			dataTable.Columns.Add("recordsId5", typeof(int));
			this.gvInfo.DataSource = dataTable;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002A9C File Offset: 0x00000C9C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				this.dtRecords = this.bllRecoeds.GetList(string.Concat(new object[]
				{
					"CreateTime between'",
					this._dteBegin,
					"'AND'",
					this._dteEnd,
					"'AND ClassId='",
					this.ClassId,
					"'AND ItemId=",
					dataRowView["Id"]
				})).Tables[0];
				foreach (object obj in this.dtRecords.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					switch ((Common.Week)Enum.Parse(typeof(Common.Week), dataRow["Week"].ToString()))
					{
					case Common.Week.Mon:
						dataRowView["recordsId1"] = dataRow["Id"];
						(e.Row.FindControl("lblScore1") as Label).Text = dataRow["Score"].ToString();
						break;
					case Common.Week.Tues:
						dataRowView["recordsId2"] = dataRow["Id"];
						(e.Row.FindControl("lblScore1") as Label).Text = dataRow["Score"].ToString();
						break;
					case Common.Week.Wed:
						dataRowView["recordsId3"] = dataRow["Id"];
						(e.Row.FindControl("lblScore1") as Label).Text = dataRow["Score"].ToString();
						break;
					case Common.Week.Thur:
						dataRowView["recordsId4"] = dataRow["Id"];
						(e.Row.FindControl("lblScore1") as Label).Text = dataRow["Score"].ToString();
						break;
					case Common.Week.Fri:
						dataRowView["recordsId5"] = dataRow["Id"];
						(e.Row.FindControl("lblScore1") as Label).Text = dataRow["Score"].ToString();
						break;
					}
				}
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002D50 File Offset: 0x00000F50
		protected void imgbtnDel_Command(object sender, CommandEventArgs e)
		{
			if (!string.IsNullOrEmpty(e.CommandName))
			{
				this._dteBegin = DateTime.Parse(Common.GetWeekFirstDayMon(DateTime.Now).AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59"));
				this._dteEnd = DateTime.Parse(Common.GetWeekLastDaySun(DateTime.Now).AddDays(1.0).ToString("yyyy-MM-dd 00:00:00"));
			}
		}

		// Token: 0x04000013 RID: 19
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000014 RID: 20
		private DateTime _dteBegin = DateTime.Parse(Common.GetWeekFirstDayMon(DateTime.Now).AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59"));

		// Token: 0x04000015 RID: 21
		private DateTime _dteEnd = DateTime.Parse(Common.GetWeekLastDaySun(DateTime.Now).AddDays(1.0).ToString("yyyy-MM-dd 00:00:00"));

		// Token: 0x04000016 RID: 22
		private Guid ClassId = Guid.Empty;

		// Token: 0x04000017 RID: 23
		private DataTable dtRecords = new DataTable();

		// Token: 0x04000018 RID: 24
		private xwrz_records bllRecoeds = new xwrz_records();

		// Token: 0x04000019 RID: 25
		protected HtmlForm form1;

		// Token: 0x0400001A RID: 26
		protected GridView gvInfo;
	}
}

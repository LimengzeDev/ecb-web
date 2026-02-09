using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000012 RID: 18
	public class ecb_kq_exam_records : AdminCommonJC
	{
		// Token: 0x06000074 RID: 116 RVA: 0x000086D8 File Offset: 0x000068D8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.InitDropDownList();
				this.BindData();
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00008700 File Offset: 0x00006900
		protected override void OnLoadComplete(EventArgs e)
		{
			base.OnLoadComplete(e);
			base.InitControlAuthority(this);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00008714 File Offset: 0x00006914
		private void InitDropDownList()
		{
			CodeTable.BindDropDownList(this.ddlStauts, typeof(CommonEnum.KQStatus));
			this.ddlStauts.Items.Remove(this.ddlStauts.Items.FindByValue(3.ToString()));
			this.ddlStauts.Items.Remove(this.ddlStauts.Items.FindByValue(4.ToString()));
			this.ddlStauts.Items.Insert(0, new ListItem("==所有状态==", ""));
			PKC_Tests pkc_Tests = new PKC_Tests();
			DataSet list = pkc_Tests.GetList(0, "TermID='" + base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID + "'", "TestAddDate desc");
			GetRecordByPageOrder.BindDropDownList(this.ddlTest, list.Tables[0], "", "TestTitle", "TestId", "请选择", "");
			if (list.Tables[0].Rows.Count > 0)
			{
				this.ddlTest.SelectedIndex = 1;
				this.TestDropDownChange();
			}
			else
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlSubject, null, "", "SubjectName", "SubjectCode", "请选择", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlTestRooms, null, "", "RoomTitle", "RoomId", "请选择", "");
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000088AC File Offset: 0x00006AAC
		private void TestDropDownChange()
		{
			if (!string.IsNullOrEmpty(this.ddlTest.SelectedValue))
			{
				PKC_Subjects pkc_Subjects = new PKC_Subjects();
				PKC_Rooms pkc_Rooms = new PKC_Rooms();
				DataTable dt = pkc_Subjects.GetList(0, "TestId='" + new Guid(this.ddlTest.SelectedValue) + "'", "OrderNum").Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlSubject, dt, "", "SubjectName", "SubjectCode", "请选择", "");
				DataTable dt2 = pkc_Rooms.GetList(0, "TestId='" + new Guid(this.ddlTest.SelectedValue) + "'", "RoomNum").Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlTestRooms, dt2, "", "RoomTitle", "RoomId", "请选择", "");
			}
			else
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlSubject, null, "", "SubjectName", "SubjectCode", "请选择", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlTestRooms, null, "", "RoomTitle", "RoomId", "请选择", "");
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000089F8 File Offset: 0x00006BF8
		private void BindData()
		{
			string where = this.GetWhere();
			string showField = "a.Id,b.CName,c.TestTitle,d.SubjectName,e.RoomTitle,a.SignInTime,a.SignOutTime,a.Status";
			string text = "ecb_kq_exam a LEFT JOIN dbo.aspnet_Membership b ON a.UserId=b.UserId LEFT JOIN dbo.PKC_Tests c ON a.TestId=c.TestId LEFT JOIN dbo.PKC_Subjects d ON a.TestId=d.TestId and a.SubjectCode=d.SubjectCode LEFT JOIN dbo.PKC_Rooms e ON a.PlaceId=e.RoomId";
			string orderField = "a.SignInTime desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvStudentRecords.DataSource = list;
			this.gvStudentRecords.DataBind();
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00008A70 File Offset: 0x00006C70
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("a.ColumnId={0}", base.modelAreaUser.ColumnID);
			if (!string.IsNullOrEmpty(this.ddlTest.SelectedValue))
			{
				stringBuilder.AppendFormat(" and a.TestId='{0}'", this.ddlTest.SelectedValue);
			}
			else
			{
				stringBuilder.AppendFormat(" and 1=2", new object[0]);
			}
			if (!string.IsNullOrEmpty(this.ddlTestRooms.SelectedValue))
			{
				stringBuilder.AppendFormat(" and a.PlaceId='{0}'", this.ddlTestRooms.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.ddlSubject.SelectedValue))
			{
				stringBuilder.AppendFormat(" and a.SubjectCode={0}", this.ddlSubject.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.ddlStauts.SelectedValue))
			{
				stringBuilder.AppendFormat(" and a.Status={0}", this.ddlStauts.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.txtUserCName.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and b.CName like '%{0}%'", DataSecurity.FilteSQLStr(this.txtUserCName.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.txtBegin.Text.Trim()))
			{
				DateTime minValue = DateTime.MinValue;
				if (DateTime.TryParse(this.txtBegin.Text.Trim(), out minValue))
				{
					stringBuilder.AppendFormat(" and a.SignInTime>=cast('{0}' as DateTime)", minValue.AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59"));
				}
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text.Trim()))
			{
				DateTime minValue2 = DateTime.MinValue;
				if (DateTime.TryParse(this.txtEnd.Text.Trim(), out minValue2))
				{
					stringBuilder.AppendFormat(" and a.SignInTime<=cast('{0}' as DateTime)", minValue2.ToString("yyyy-MM-dd 23:59:59"));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00008C86 File Offset: 0x00006E86
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00008C90 File Offset: 0x00006E90
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00008C9C File Offset: 0x00006E9C
		protected void gvStudentRecords_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				Label label = (Label)e.Row.FindControl("lblStatus");
				string value = dataRowView["Status"].ToString();
				label.Text = EnumDescription.GetDescription((CommonEnum.KQStatus)Enum.Parse(typeof(CommonEnum.KQStatus), value));
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00008D1F File Offset: 0x00006F1F
		protected void ddlTest_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.TestDropDownChange();
			this.BindData();
		}

		// Token: 0x040000C5 RID: 197
		protected HtmlForm form1;

		// Token: 0x040000C6 RID: 198
		protected Panel pnlAdmin;

		// Token: 0x040000C7 RID: 199
		protected DropDownList ddlTest;

		// Token: 0x040000C8 RID: 200
		protected DropDownList ddlSubject;

		// Token: 0x040000C9 RID: 201
		protected DropDownList ddlTestRooms;

		// Token: 0x040000CA RID: 202
		protected TextBox txtBegin;

		// Token: 0x040000CB RID: 203
		protected TextBox txtEnd;

		// Token: 0x040000CC RID: 204
		protected DropDownList ddlStauts;

		// Token: 0x040000CD RID: 205
		protected TextBox txtUserCName;

		// Token: 0x040000CE RID: 206
		protected Button btnSearch;

		// Token: 0x040000CF RID: 207
		protected GridView gvStudentRecords;

		// Token: 0x040000D0 RID: 208
		protected Panel pnlPage;

		// Token: 0x040000D1 RID: 209
		protected AspNetPager AspNetPager1;
	}
}

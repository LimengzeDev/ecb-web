using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000031 RID: 49
	public class ecb_kq_exam_records : AdminCommonJC
	{
		// Token: 0x06000115 RID: 277 RVA: 0x00016958 File Offset: 0x00014B58
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.txtBegin.Text = DateTime.Now.ToString("yyyy-MM-dd");
				this.txtEnd.Text = DateTime.Now.ToString("yyyy-MM-dd");
				this.InitDropDownList();
				this.BindData();
			}
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00016037 File Offset: 0x00014237
		protected override void OnLoadComplete(EventArgs e)
		{
			base.OnLoadComplete(e);
			base.InitControlAuthority(this);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x000169C0 File Offset: 0x00014BC0
		private void InitDropDownList()
		{
			PKC_Tests pkc_Tests = new PKC_Tests();
			DataSet list = pkc_Tests.GetList(0, "TermID='" + base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID.ToString() + "'", "TestAddDate desc");
			GetRecordByPageOrder.BindDropDownList(this.ddlTest, list.Tables[0], "", "TestTitle", "TestId", "请选择", "");
			bool flag = list.Tables[0].Rows.Count > 0;
			if (flag)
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

		// Token: 0x06000118 RID: 280 RVA: 0x00016AD4 File Offset: 0x00014CD4
		private void TestDropDownChange()
		{
			bool flag = !string.IsNullOrEmpty(this.ddlTest.SelectedValue);
			if (flag)
			{
				PKC_Subjects pkc_Subjects = new PKC_Subjects();
				PKC_Rooms pkc_Rooms = new PKC_Rooms();
				DataTable dt = pkc_Subjects.GetList(0, "TestId='" + new Guid(this.ddlTest.SelectedValue).ToString() + "'", "OrderNum").Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlSubject, dt, "", "SubjectName", "SubjectCode", "请选择", "");
				DataTable dt2 = pkc_Rooms.GetList(0, "TestId='" + new Guid(this.ddlTest.SelectedValue).ToString() + "'", "RoomNum").Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlTestRooms, dt2, "", "RoomTitle", "RoomId", "请选择", "");
			}
			else
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlSubject, null, "", "SubjectName", "SubjectCode", "请选择", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlTestRooms, null, "", "RoomTitle", "RoomId", "请选择", "");
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00016C34 File Offset: 0x00014E34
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

		// Token: 0x0600011A RID: 282 RVA: 0x00016CAC File Offset: 0x00014EAC
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("a.ColumnId={0}", base.modelAreaUser.ColumnID);
			bool flag = !string.IsNullOrEmpty(this.ddlTest.SelectedValue);
			if (flag)
			{
				stringBuilder.AppendFormat(" and a.TestId='{0}'", this.ddlTest.SelectedValue);
			}
			else
			{
				stringBuilder.AppendFormat(" and 1=2", new object[0]);
			}
			bool flag2 = !string.IsNullOrEmpty(this.ddlTestRooms.SelectedValue);
			if (flag2)
			{
				stringBuilder.AppendFormat(" and a.PlaceId='{0}'", this.ddlTestRooms.SelectedValue);
			}
			bool flag3 = !string.IsNullOrEmpty(this.ddlSubject.SelectedValue);
			if (flag3)
			{
				stringBuilder.AppendFormat(" and a.SubjectCode={0}", this.ddlSubject.SelectedValue);
			}
			bool flag4 = !string.IsNullOrEmpty(this.ddlStauts.SelectedValue);
			if (flag4)
			{
				stringBuilder.AppendFormat(" and a.Status={0}", this.ddlStauts.SelectedValue);
			}
			bool flag5 = !string.IsNullOrEmpty(this.txtUserCName.Text.Trim());
			if (flag5)
			{
				stringBuilder.AppendFormat(" and b.CName like '%{0}%'", DataSecurity.FilteSQLStr(this.txtUserCName.Text.Trim()));
			}
			bool flag6 = !string.IsNullOrEmpty(this.txtBegin.Text.Trim());
			if (flag6)
			{
				DateTime minValue = DateTime.MinValue;
				bool flag7 = DateTime.TryParse(this.txtBegin.Text.Trim(), out minValue);
				if (flag7)
				{
					stringBuilder.AppendFormat(" and a.SignInTime>=cast('{0}' as DateTime)", minValue.AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59"));
				}
			}
			bool flag8 = !string.IsNullOrEmpty(this.txtEnd.Text.Trim());
			if (flag8)
			{
				DateTime minValue2 = DateTime.MinValue;
				bool flag9 = DateTime.TryParse(this.txtEnd.Text.Trim(), out minValue2);
				if (flag9)
				{
					stringBuilder.AppendFormat(" and a.SignInTime<=cast('{0}' as DateTime)", minValue2.ToString("yyyy-MM-dd 23:59:59"));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00016ECF File Offset: 0x000150CF
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00016ECF File Offset: 0x000150CF
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00016EDC File Offset: 0x000150DC
		protected void gvStudentRecords_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				Label label = (Label)e.Row.FindControl("lblStatus");
				bool flag2 = !string.IsNullOrEmpty(dataRowView["Status"].ToString());
				if (flag2)
				{
					string a = dataRowView["Status"].ToString();
					bool flag3 = a == "1";
					if (flag3)
					{
						label.Text = "正常";
						label.ForeColor = Color.Green;
					}
					else
					{
						label.Text = "迟到";
						label.ForeColor = Color.Red;
					}
				}
			}
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00016FA0 File Offset: 0x000151A0
		protected void ddlTest_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.TestDropDownChange();
			this.BindData();
		}

		// Token: 0x040002AC RID: 684
		protected HtmlForm form1;

		// Token: 0x040002AD RID: 685
		protected Panel pnlAdmin;

		// Token: 0x040002AE RID: 686
		protected DropDownList ddlTest;

		// Token: 0x040002AF RID: 687
		protected DropDownList ddlSubject;

		// Token: 0x040002B0 RID: 688
		protected DropDownList ddlTestRooms;

		// Token: 0x040002B1 RID: 689
		protected TextBox txtBegin;

		// Token: 0x040002B2 RID: 690
		protected TextBox txtEnd;

		// Token: 0x040002B3 RID: 691
		protected DropDownList ddlStauts;

		// Token: 0x040002B4 RID: 692
		protected TextBox txtUserCName;

		// Token: 0x040002B5 RID: 693
		protected Button btnSearch;

		// Token: 0x040002B6 RID: 694
		protected GridView gvStudentRecords;

		// Token: 0x040002B7 RID: 695
		protected Panel pnlPage;

		// Token: 0x040002B8 RID: 696
		protected AspNetPager AspNetPager1;
	}
}

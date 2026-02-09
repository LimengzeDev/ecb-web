using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200003E RID: 62
	public class ecb_NoCourseTeacher_list : AdminCommonJC
	{
		// Token: 0x06000174 RID: 372 RVA: 0x0001C4AC File Offset: 0x0001A6AC
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class1.RoleLevel = base.RoleLevel;
				this.Area_Class1.UserName = base.UserName;
				this.Area_Class1.UserId = base.UserId;
				this.Area_Class1.IsTermEnable = true;
				base.CheckIsHistory(this.Area_Class1.IsHistory);
				this.ddlBind();
				this.Bind();
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0001C544 File Offset: 0x0001A744
		public string GetPhone(string telPhone)
		{
			string result = "";
			bool flag = !string.IsNullOrEmpty(telPhone);
			if (flag)
			{
				result = DESEncrypt.Decrypt(telPhone);
			}
			return result;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0001C574 File Offset: 0x0001A774
		public void Bind()
		{
			string where = this.GetWhere();
			string strWhere = this.GetStrWhere();
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(" ( SELECT a.* FROM ");
			stringBuilder2.Append("(SELECT TeacherNo FROM dbo.ecb_TimeTable a LEFT JOIN JC_Subjects b ON a.ClassId=b.ClassID and a.SubjectCode=b.SubjectCode and StatusCode=1 ");
			stringBuilder2.Append(" WHERE b.TeacherNo!='' " + where + " ");
			stringBuilder2.Append("  GROUP BY b.TeacherNo) b LEFT JOIN dbo.UserInfos a ON a.UserNo=b.TeacherNo ) t");
			stringBuilder.Append(stringBuilder2.ToString());
			string showField = " *";
			string orderField = " TName desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(stringBuilder.ToString(), strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList(stringBuilder.ToString(), this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, strWhere, orderField, null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0001C650 File Offset: 0x0001A850
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" and  a.ColumnId=" + base.modelAreaUser.ColumnID.ToString());
			bool flag = !string.IsNullOrEmpty(this.Area_Class1.TermId);
			if (flag)
			{
				stringBuilder.Append(" and a.TermID='" + this.Area_Class1.TermId + "'");
			}
			bool flag2 = !string.IsNullOrEmpty(this.Area_Class1.GradeId);
			if (flag2)
			{
				stringBuilder.Append(" and a.GradeId='" + this.Area_Class1.GradeId + "'");
			}
			bool flag3 = !string.IsNullOrEmpty(this.Area_Class1.ClassId);
			if (flag3)
			{
				stringBuilder.Append(" and a.ClassId='" + this.Area_Class1.ClassId + "'");
			}
			bool flag4 = !string.IsNullOrEmpty(this.ddlWeekDay.SelectedValue);
			if (flag4)
			{
				stringBuilder.Append(" and a.Weekday!='" + this.ddlWeekDay.SelectedValue + "'");
			}
			bool flag5 = !string.IsNullOrEmpty(this.ddlNumber.SelectedValue);
			if (flag5)
			{
				stringBuilder.Append(" and a.Number!='" + this.ddlNumber.SelectedValue + "'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0001C7B8 File Offset: 0x0001A9B8
		public string GetStrWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" ColumnId=" + base.modelAreaUser.ColumnID.ToString());
			bool flag = !string.IsNullOrEmpty(this.txtuser.Text);
			if (flag)
			{
				stringBuilder.AppendFormat(" AND ( CHARINDEX('{0}',UserNo)>0  or CHARINDEX('{0}',TName)>0 )", DataSecurity.FilteSQLStrAll(this.txtuser.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0001C830 File Offset: 0x0001AA30
		public void ddlBind()
		{
			DataTable dt = new Site_Dictionary().GetList("DictTypeId in (28)").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlSubject, dt, 28, "请选择", "");
			DataTable dt2 = new Site_Dictionary().GetList("DictTypeId in (63)").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlWeekDay, dt2, 63, "请选择", "");
			int num = this.bllTimeTable.GetMaxNumber(string.Concat(new string[]
			{
				"a.ColumnId =",
				base.modelAreaUser.ColumnID.ToString(),
				" AND a.TermId = '",
				((new JC_TermInfos().GetCurTerm(Convert.ToInt32(base.modelAreaUser.ColumnID)) != null) ? new JC_TermInfos().GetCurTerm(Convert.ToInt32(base.modelAreaUser.ColumnID)).ID : Guid.Empty).ToString(),
				"' AND StartTime IS NOT NULL"
			}));
			bool flag = num < 8;
			if (flag)
			{
				num = 8;
			}
			this.ddlNumber.Items.Add(new ListItem("==请选择==", ""));
			for (int i = 1; i <= num; i++)
			{
				this.ddlNumber.Items.Add(new ListItem("第" + i.ToString() + "节课", i.ToString()));
			}
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0001C9B9 File Offset: 0x0001ABB9
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0001C9B9 File Offset: 0x0001ABB9
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0001C9C4 File Offset: 0x0001ABC4
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				string empty = string.Empty;
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				DataTable dataTable = this.bllTimeTable.GetTeachingSubject(" TeacherNo='" + dataRowView["UserNo"].ToString() + "' GROUP BY  b.DictText").Tables[0];
				string text = "";
				bool flag2 = dataTable.Rows.Count > 0;
				if (flag2)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						bool flag3 = !string.IsNullOrEmpty(dataRow["DictText"].ToString());
						if (flag3)
						{
							text = text + dataRow["DictText"].ToString() + ",";
						}
					}
					bool flag4 = !string.IsNullOrEmpty(text);
					if (flag4)
					{
						Label label = (Label)e.Row.FindControl("lblCourse");
						label.Text = text.Substring(0, text.Length - 1);
					}
				}
			}
		}

		// Token: 0x0400034E RID: 846
		private ecb_TimeTable bllTimeTable = new ecb_TimeTable();

		// Token: 0x0400034F RID: 847
		protected HtmlForm form1;

		// Token: 0x04000350 RID: 848
		protected Panel pnlSearch;

		// Token: 0x04000351 RID: 849
		protected Area_Class Area_Class1;

		// Token: 0x04000352 RID: 850
		protected Label lblSubject;

		// Token: 0x04000353 RID: 851
		protected DropDownList ddlSubject;

		// Token: 0x04000354 RID: 852
		protected Label lblWeekDay;

		// Token: 0x04000355 RID: 853
		protected DropDownList ddlWeekDay;

		// Token: 0x04000356 RID: 854
		protected Label lblNumber;

		// Token: 0x04000357 RID: 855
		protected DropDownList ddlNumber;

		// Token: 0x04000358 RID: 856
		protected TextBox txtuser;

		// Token: 0x04000359 RID: 857
		protected Button btnSearch;

		// Token: 0x0400035A RID: 858
		protected HiddenField hidId;

		// Token: 0x0400035B RID: 859
		protected GridView gvInfo;

		// Token: 0x0400035C RID: 860
		protected Panel pnlPage;

		// Token: 0x0400035D RID: 861
		protected AspNetPager AspNetPager1;

		// Token: 0x0400035E RID: 862
		protected Label lblMessage;
	}
}

using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000046 RID: 70
	public class ecb_PraiseReport_list : AdminCommonJC
	{
		// Token: 0x060001AC RID: 428 RVA: 0x0001F43C File Offset: 0x0001D63C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.bindDDl();
				this.InitData();
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0001F468 File Offset: 0x0001D668
		private void InitData()
		{
			bool flag = base.RoleLevel.Contains(7.ToString());
			if (flag)
			{
				this.hidType.Value = "false";
				this.containers.Visible = (this.gvInfo.Visible = (this.pnlButtons.Visible = false));
				string strWhere = string.Format(" a.ColumnId={0} and StudentId='{1}'", base.modelAreaUser.ColumnID, base.UserId);
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("ecb_Praise a", strWhere, null);
				DataSet list = GetRecordByPageOrder.GetList(" ecb_Praise a join Ecb_PraiseType b on a.TypeId=b.Id left join UserInfos c on a.CreateUserId=c.UserID left join JC_ClassInfos d on a.ClassId=d.ID LEFT JOIN dbo.JC_StudentInfos e ON a.ClassId=e.ClassID AND a.StudentId=e.ID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.Name as TypeName,c.TName,d.ClassName,e.StudentName", strWhere, " a.CreateTime DESC ", null);
				this.gvStudent.DataSource = list;
				this.gvStudent.DataBind();
			}
			else
			{
				this.gvStudent.Visible = false;
				this.GetWhere();
				bool flag2 = this.selType.SelectedIndex == 1;
				if (flag2)
				{
					this.containers.Visible = (this.gvInfo.Visible = (this.ddlGrade.Visible = false));
					this.gvTeacher.Visible = true;
					string text = " CreateUserId,COUNT(StudentId) PraiseNum,COUNT(DISTINCT StudentId) StudentNum";
					string text2 = " dbo.ecb_Praise a ";
					string text3 = " GROUP BY CreateUserId";
					string orderby = " a.CreateUserId ";
					this.AspNetPager1.RecordCount = this.bllPraise.GetRecordCount(" a.CreateUserId ", text2, this._where + this._timeWhere + text3);
					DataSet listByPage = this.bllPraise.GetListByPage(text, text2, this._where + this._timeWhere + text3, orderby, Convert.ToInt32(Convert.ToInt32(this.AspNetPager1.CurrentPageIndex) - 1) * this.AspNetPager1.PageSize + 1, Convert.ToInt32(Convert.ToInt32(this.AspNetPager1.CurrentPageIndex)) * this.AspNetPager1.PageSize);
					this.gvTeacher.DataSource = listByPage;
					this.gvTeacher.DataBind();
				}
				else
				{
					this.containers.Visible = (this.gvInfo.Visible = (this.ddlGrade.Visible = true));
					this.gvTeacher.Visible = false;
					string text = " a.ID,b.GradeName,a.ClassName,(SELECT COUNT(StudentId) FROM dbo.ecb_Praise WHERE ClassId=a.id " + this._timeWhere + ") AS PraiseNum";
					text = text + " ,(SELECT COUNT(DISTINCT StudentId) FROM dbo.ecb_Praise WHERE ClassId=a.id " + this._timeWhere + ") AS StudentNum ";
					text = text + " ,ISNULL(CAST(((SELECT COUNT(DISTINCT StudentId) FROM dbo.ecb_Praise WHERE ClassId=a.ID " + this._timeWhere + ")*1.0 /NULLIF((SELECT COUNT(ID)  FROM dbo.JC_StudentInfos where  ClassID=a.ID),0))*100 AS decimal(18, 2)),0) as pers";
					string text2 = " dbo.JC_ClassInfos a LEFT JOIN dbo.JC_GradeInfos b ON a.GradeId=b.ID";
					string text3 = " GROUP BY a.ID,b.GradeName,a.ClassName,a.OrderId,b.OrderId  ";
					string orderby = " a.OrderId,b.OrderId ";
					this.AspNetPager1.RecordCount = this.bllPraise.GetRecordCount(" a.ID ", text2, this._where + text3);
					DataSet listByPage2 = this.bllPraise.GetListByPage(text, text2, this._where + text3, orderby, Convert.ToInt32(Convert.ToInt32(this.AspNetPager1.CurrentPageIndex) - 1) * this.AspNetPager1.PageSize + 1, Convert.ToInt32(Convert.ToInt32(this.AspNetPager1.CurrentPageIndex)) * this.AspNetPager1.PageSize);
					this.gvInfo.DataSource = listByPage2;
					this.gvInfo.DataBind();
					ScriptManager.RegisterStartupScript(this.containers, base.GetType(), "myscript", "<script>GetChar();</script>", false);
				}
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0001F81C File Offset: 0x0001DA1C
		private void GetWhere()
		{
			DataTable dataTable = new JC_TermInfos().GetList("SchoolColumnId=" + base.modelAreaUser.ColumnID.ToString() + " and IsCurrentTerm=1").Tables[0];
			bool flag = dataTable.Rows.Count > 0;
			if (flag)
			{
				this._where = string.Concat(new string[]
				{
					this._where,
					" and TermId in (select ID from JC_TermInfos where SchoolColumnId='",
					base.modelAreaUser.ColumnID.ToString(),
					"' and SchoolYear='",
					dataTable.Rows[0]["SchoolYear"].ToString(),
					"') "
				});
			}
			bool flag2 = !string.IsNullOrEmpty(this.ddlGrade.SelectedValue) && this.ddlGrade.SelectedValue != "0";
			if (flag2)
			{
				this._where = this._where + " and a.GradeId='" + this.ddlGrade.SelectedValue + "'";
			}
			bool flag3 = !string.IsNullOrEmpty(this.txtBeginDate.Text);
			if (flag3)
			{
				this._timeWhere = this._timeWhere + " and CreateTime>='" + Convert.ToDateTime(this.txtBeginDate.Text).ToString("yyyy-MM-dd 00:00") + "'";
			}
			bool flag4 = !string.IsNullOrEmpty(this.txtEndDate.Text);
			if (flag4)
			{
				this._timeWhere = this._timeWhere + " and CreateTime<='" + Convert.ToDateTime(this.txtEndDate.Text).ToString("yyyy-MM-dd 23:59") + "'";
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0001F9DC File Offset: 0x0001DBDC
		public string GetCName(string strUserId)
		{
			string result = string.Empty;
			bool flag = !string.IsNullOrEmpty(strUserId);
			if (flag)
			{
				Guid userId = new Guid(strUserId);
				result = this.bllUser.GetCName(userId);
			}
			return result;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0001FA1C File Offset: 0x0001DC1C
		private void bindDDl()
		{
			DataTable dataTable = new JC_TermInfos().GetCurrentTerm(base.modelAreaUser.ColumnID.ToString()).Tables[0];
			bool flag = dataTable.Rows.Count > 0;
			if (flag)
			{
				string tbName = "JC_GradeInfos";
				string fldName = "ID,GradeName";
				string[] array = new string[5];
				array[0] = "SchoolColumnId=";
				array[1] = base.modelAreaUser.ColumnID.ToString();
				array[2] = " and SchoolYear='";
				int num = 3;
				object obj = dataTable.Rows[0]["SchoolYear"];
				array[num] = ((obj != null) ? obj.ToString() : null);
				array[4] = "' order by OrderId";
				DataTable dt = GetRecordByPageOrder.GetModel(tbName, fldName, string.Concat(array), null).Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dt, "", "GradeName", "ID", "全年级", "0");
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0001FB0A File Offset: 0x0001DD0A
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0001FB0A File Offset: 0x0001DD0A
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0001FB14 File Offset: 0x0001DD14
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblTName");
				Label label2 = (Label)e.Row.FindControl("lblPers");
			}
		}

		// Token: 0x040003BB RID: 955
		private string _where = " 1=1 ";

		// Token: 0x040003BC RID: 956
		private string _timeWhere = "";

		// Token: 0x040003BD RID: 957
		private ecb_Praise bllPraise = new ecb_Praise();

		// Token: 0x040003BE RID: 958
		private aspnet_Users bllUser = new aspnet_Users();

		// Token: 0x040003BF RID: 959
		protected HtmlForm form1;

		// Token: 0x040003C0 RID: 960
		protected HiddenField hidType;

		// Token: 0x040003C1 RID: 961
		protected ScriptManager ScriptManager1;

		// Token: 0x040003C2 RID: 962
		protected Panel pnlButtons;

		// Token: 0x040003C3 RID: 963
		protected HtmlSelect selType;

		// Token: 0x040003C4 RID: 964
		protected UpdatePanel UpdatePanel1;

		// Token: 0x040003C5 RID: 965
		protected DropDownList ddlGrade;

		// Token: 0x040003C6 RID: 966
		protected TextBox txtBeginDate;

		// Token: 0x040003C7 RID: 967
		protected TextBox txtEndDate;

		// Token: 0x040003C8 RID: 968
		protected Button btnSearch;

		// Token: 0x040003C9 RID: 969
		protected UpdatePanel UpdatePanel2;

		// Token: 0x040003CA RID: 970
		protected GridView gvInfo;

		// Token: 0x040003CB RID: 971
		protected GridView gvTeacher;

		// Token: 0x040003CC RID: 972
		protected GridView gvStudent;

		// Token: 0x040003CD RID: 973
		protected Panel pnlPage;

		// Token: 0x040003CE RID: 974
		protected AspNetPager AspNetPager1;

		// Token: 0x040003CF RID: 975
		protected HtmlGenericControl containers;
	}
}

using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XSDA.BLL;
using XSDA.Model;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.growrecords
{
	// Token: 0x0200002E RID: 46
	public class studentWorks_list : AdminCommonJC
	{
		// Token: 0x06000132 RID: 306 RVA: 0x00013D94 File Offset: 0x00011F94
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class1.RoleLevel = base.RoleLevel;
			this.Area_Class1.UserName = base.UserName;
			this.Area_Class1.UserId = base.UserId;
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00013DF8 File Offset: 0x00011FF8
		protected void Bind()
		{
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("DA_XS_StudentWorks a left join BM_Areas b on a.SchoolColumnId=b.ColumnID left join JC_TermInfos c on a.TermId=c.ID left join JC_GradeInfos d on a.Gradeid = d.ID left join JC_ClassInfos e on a.ClassId = e.ID left join JC_StudentInfos f on a.StudentId = f.ID", this.GetWhere(), null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("DA_XS_StudentWorks a left join BM_Areas b on a.SchoolColumnId=b.ColumnID left join JC_TermInfos c on a.TermId=c.ID left join JC_GradeInfos d on a.Gradeid = d.ID left join JC_ClassInfos e on a.ClassId = e.ID left join JC_StudentInfos f on a.StudentId = f.ID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "b.AreaName,c.TermName,d.GradeName,e.ClassName,a.*", this.GetWhere(), "CreateTime desc", null);
			this.gvInfo.DataBind();
			if (base.RoleLevel.Contains(7.ToString()) || base.RoleLevel.Contains(8.ToString()))
			{
				this.btnAdd.Visible = true;
			}
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00013EA0 File Offset: 0x000120A0
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			if (base.RoleLevel.Contains(4.ToString()))
			{
				stringBuilder.AppendFormat(" AND (a.SchoolColumnPath='{0}' or a.SchoolColumnPath like '{0}|%')", this.Area_Class1.CurrentColumnPath);
			}
			else if (base.RoleLevel.Contains(6.ToString()))
			{
				stringBuilder.AppendFormat(" and (a.ClassId IN (SELECT  ID FROM dbo.JC_ClassInfos WHERE  TeacherNo='{0}') OR a.ClassId IN (SELECT ClassID FROM dbo.JC_Subjects WHERE  TeacherNo='{0}'))", base.UserName);
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				YunEdu.Model.JC_FamilyInfos modelByUserId = new YunEdu.BLL.JC_FamilyInfos().GetModelByUserId(base.UserId);
				if (modelByUserId != null)
				{
					stringBuilder.Append(" and a.StudentId in (SELECT StudentId FROM dbo.JC_StudentFamily WHERE  FamilyId='" + modelByUserId.ID + "') ");
				}
				this.PnlSchool.Visible = false;
			}
			else if (base.RoleLevel.Contains(7.ToString()))
			{
				stringBuilder.Append(" and a.StudentId = '" + base.UserId + "'");
				this.PnlSchool.Visible = false;
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				stringBuilder.AppendFormat(" and a.ClassId='{0}'", this.Area_Class1.ClassId);
			}
			else if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
			{
				stringBuilder.AppendFormat(" and a.GradeId='{0}'", this.Area_Class1.GradeId);
			}
			else if (this.Area_Class1.CurrentLevel > 3)
			{
				stringBuilder.Append(" and a.SchoolYear='" + this.Area_Class1.SchoolYear + "'");
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and (WorkName like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
				stringBuilder.AppendFormat("or Description like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
				stringBuilder.AppendFormat("or TeacherComment like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
				stringBuilder.AppendFormat("or a.StudentName like '%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000140EE File Offset: 0x000122EE
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000140F8 File Offset: 0x000122F8
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
					if (this._bllStudentWorks.Delete(id))
					{
						num2++;
					}
				}
			}
			if (num <= 0)
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('请选择要删除的配置');</script>");
				return;
			}
			if (num2 > 0)
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('删除成功');</script>");
			}
			else
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('删除失败');</script>");
			}
			this.Bind();
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00014218 File Offset: 0x00012418
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				HyperLink hyperLink = e.Row.FindControl("btnDetail") as HyperLink;
				if ((base.RoleLevel.Contains(7.ToString()) || (base.RoleLevel.Contains(8.ToString()) && new YunEdu.BLL.JC_FamilyInfos().GetRecordCount("ID IN ( SELECT FamilyId FROM dbo.JC_StudentFamily WHERE StudentId='" + new Guid(dataRowView["StudentId"].ToString()) + "')") > 0)) && !Convert.ToBoolean(dataRowView["TeacherCheck"]))
				{
					hyperLink.Visible = true;
				}
				DataTable dataTable = new YunEdu.BLL.JC_ClassInfos().GetList(string.Concat(new string[]
				{
					"TeacherNo='",
					base.UserName,
					"' AND  ID='",
					dataRowView["ClassId"].ToString(),
					"'"
				}), "*", "OrderId").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					LinkButton linkButton = e.Row.FindControl("lbtnShow") as LinkButton;
					linkButton.Visible = true;
					if (Convert.ToBoolean(dataRowView["IsShowInClass"]))
					{
						linkButton.Text = "取消展示";
					}
				}
			}
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0001438A File Offset: 0x0001258A
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00014394 File Offset: 0x00012594
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			GridViewRow gridViewRow = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
			Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex].Value.ToString());
			if (e.CommandName == "ShowClass")
			{
				this._modelStudentWorks = this._bllStudentWorks.GetModel(id);
				if (this._modelStudentWorks != null)
				{
					if (this._modelStudentWorks.IsShowInClass)
					{
						this._modelStudentWorks.IsShowInClass = false;
					}
					else
					{
						this._modelStudentWorks.IsShowInClass = true;
					}
					this._bllStudentWorks.Update(this._modelStudentWorks);
				}
				MessageBox.ResponseScript(this, "layer.msg('操作成功！')");
				this.Bind();
			}
		}

		// Token: 0x04000269 RID: 617
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400026A RID: 618
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400026B RID: 619
		private XSDA.BLL.DA_XS_StudentWorks _bllStudentWorks = new XSDA.BLL.DA_XS_StudentWorks();

		// Token: 0x0400026C RID: 620
		private XSDA.Model.DA_XS_StudentWorks _modelStudentWorks = new XSDA.Model.DA_XS_StudentWorks();

		// Token: 0x0400026D RID: 621
		protected HtmlForm form1;

		// Token: 0x0400026E RID: 622
		protected Panel PnlAdminTop;

		// Token: 0x0400026F RID: 623
		protected Panel PnlSchool;

		// Token: 0x04000270 RID: 624
		protected Area_Class Area_Class1;

		// Token: 0x04000271 RID: 625
		protected CustomValidator CustomValidator2;

		// Token: 0x04000272 RID: 626
		protected TextBox txtKeywords;

		// Token: 0x04000273 RID: 627
		protected Button btnSearch;

		// Token: 0x04000274 RID: 628
		protected GridView gvInfo;

		// Token: 0x04000275 RID: 629
		protected Panel pnlPage;

		// Token: 0x04000276 RID: 630
		protected AspNetPager AspNetPager1;

		// Token: 0x04000277 RID: 631
		protected Panel allBtn;

		// Token: 0x04000278 RID: 632
		protected Button btnDel;

		// Token: 0x04000279 RID: 633
		protected Label btnAdd;
	}
}

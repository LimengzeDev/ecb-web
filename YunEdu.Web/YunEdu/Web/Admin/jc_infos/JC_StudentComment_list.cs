using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000181 RID: 385
	public class JC_StudentComment_list : AdminCommonJC
	{
		// Token: 0x06000AE1 RID: 2785 RVA: 0x000EAA8C File Offset: 0x000E8C8C
		protected void Page_Load(object sender, EventArgs e)
		{
			this._studentId = base.Request.QueryString["studentId"];
			this._preUrl = base.Request.QueryString["preUrl"];
			if (!string.IsNullOrEmpty(this._preUrl))
			{
				this.btnBack.Visible = true;
			}
			if (!base.IsPostBack)
			{
				this.Area_Class1.UserId = base.UserId;
				this.Area_Class1.UserName = base.UserName;
				this.Area_Class1.RoleLevel = base.RoleLevel;
				this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class1.IsTermEnable = true;
				this.InitData();
			}
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x000EAB4C File Offset: 0x000E8D4C
		private void InitData()
		{
			base.CheckIsHistory(this.Area_Class1.IsHistory);
			this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_StudentComment a left join JC_StudentInfos c on a.StudentId=c.ID", this._strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_StudentComment a left join JC_StudentInfos c on a.StudentId=c.ID left join JC_TermInfos d on a.TermId=d.id", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,c.StudentName,'['+ d.SchoolYear + ']' + d.TermName TermName", this._strWhere, " CommentTime DESC ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x000EABD8 File Offset: 0x000E8DD8
		private void GetWhere()
		{
			this._strWhere = string.Format("a.SchoolColumnID='{0}'", this.Area_Class1.CurrentColumnId);
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				this._strWhere = this._strWhere + " and a.ClassID='" + this.Area_Class1.ClassId + "'";
			}
			else if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
			{
				this._strWhere = this._strWhere + " and a.GradeID='" + this.Area_Class1.GradeId + "'";
			}
			if (this.txtBegin.Text != "")
			{
				this._strWhere += string.Format(" and datediff(s,'{0}',a.CommentTime)>0", Convert.ToDateTime(this.txtBegin.Text).ToString());
			}
			if (this.txtEnd.Text != "")
			{
				this._strWhere += string.Format(" and datediff(s,a.CommentTime,'{0}')>0", Convert.ToDateTime(this.txtEnd.Text).AddDays(1.0).ToString());
			}
			if (this.txtStudent.Text.Trim() != "")
			{
				this._strWhere = this._strWhere + " and c.StudentName like '%" + this.txtStudent.Text.Trim() + "%'";
			}
			if (!string.IsNullOrEmpty(this._studentId))
			{
				this._strWhere = this._strWhere + " and a.StudentId ='" + this.modelStudent.ID.ToString() + "'";
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				this._strWhere = this._strWhere + " and a.StudentId ='" + base.StudentId.ToString() + "'";
			}
			else if (base.RoleLevel.Contains(7.ToString()))
			{
				this._strWhere = this._strWhere + " and a.StudentId ='" + base.UserId.ToString() + "'";
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.TermId))
			{
				this._strWhere = this._strWhere + " and TermId='" + this.Area_Class1.TermId + "'";
			}
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x000EAE74 File Offset: 0x000E9074
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked && this.bllStudentComment.GetRecordCount("ID='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "'") != 0)
				{
					this.bllStudentComment.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					new YunEdu.BLL.JC_Message().DeleteMessage(CodeTable.MessageType.xueqi_pingyu, this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString(), new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex]["StudentId"].ToString()));
				}
			}
			this.InitData();
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x000EAFD0 File Offset: 0x000E91D0
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x000EAFD9 File Offset: 0x000E91D9
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x000EAFE4 File Offset: 0x000E91E4
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			if (this.Area_Class1.CurrentLevel < 4)
			{
				MessageBox.ResponseScript(this, "layer.msg('请选择学校')");
				return;
			}
			this.AspNetPager1.CurrentPageIndex = 1;
			this.InitData();
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x000EB034 File Offset: 0x000E9234
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Button button = (Button)e.Row.FindControl("btnEdit");
				button.Attributes.Add("onclick", string.Concat(new object[]
				{
					"javascript:Edit('",
					button.ClientID,
					"','",
					DataBinder.Eval(e.Row.DataItem, "ID"),
					"')"
				}));
				if (DataBinder.Eval(e.Row.DataItem, "Contents").ToString().Length > 20)
				{
					e.Row.Cells[4].Attributes.Add("onmouseover", "Show(this);");
					e.Row.Cells[4].Attributes.Add("onmouseout", "Hide();");
				}
				if (base.RoleLevel.Contains(7.ToString()))
				{
					new YunEdu.BLL.JC_MessageRead().ReadMessage(CodeTable.MessageType.xueqi_pingyu, DataBinder.Eval(e.Row.DataItem, "ID").ToString(), new Guid(base.UserId));
				}
			}
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x000EB174 File Offset: 0x000E9374
		protected void btnBack_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this._preUrl))
			{
				base.Response.Redirect(string.Concat(new string[]
				{
					DESEncrypt.Decrypt(this._preUrl),
					"?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&MenuId=",
					base.Request.QueryString["MenuId"],
					"&ctlId=",
					base.Request.QueryString["pctlId"],
					"&id=",
					base.Request.QueryString["studentId"]
				}));
			}
		}

		// Token: 0x0400164E RID: 5710
		private string _strWhere = "";

		// Token: 0x0400164F RID: 5711
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04001650 RID: 5712
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04001651 RID: 5713
		private YunEdu.Model.JC_GradeInfos modeGradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04001652 RID: 5714
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04001653 RID: 5715
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001654 RID: 5716
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001655 RID: 5717
		private YunEdu.BLL.JC_StudentComment bllStudentComment = new YunEdu.BLL.JC_StudentComment();

		// Token: 0x04001656 RID: 5718
		private YunEdu.Model.JC_StudentComment modeStudentComment = new YunEdu.Model.JC_StudentComment();

		// Token: 0x04001657 RID: 5719
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04001658 RID: 5720
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04001659 RID: 5721
		private YunEdu.BLL.JC_Subjects bll_subjects = new YunEdu.BLL.JC_Subjects();

		// Token: 0x0400165A RID: 5722
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x0400165B RID: 5723
		private Guid _ID;

		// Token: 0x0400165C RID: 5724
		private string _termId = string.Empty;

		// Token: 0x0400165D RID: 5725
		private string _studentId = string.Empty;

		// Token: 0x0400165E RID: 5726
		private string _preUrl = string.Empty;

		// Token: 0x0400165F RID: 5727
		protected HtmlForm form1;

		// Token: 0x04001660 RID: 5728
		protected Panel pnlButtons;

		// Token: 0x04001661 RID: 5729
		protected Button btnOpen;

		// Token: 0x04001662 RID: 5730
		protected Button btnDel;

		// Token: 0x04001663 RID: 5731
		protected Button btnAdd;

		// Token: 0x04001664 RID: 5732
		protected Button btnBack;

		// Token: 0x04001665 RID: 5733
		protected Panel pnlSearch;

		// Token: 0x04001666 RID: 5734
		protected Area_Class Area_Class1;

		// Token: 0x04001667 RID: 5735
		protected TextBox txtStudent;

		// Token: 0x04001668 RID: 5736
		protected TextBox txtBegin;

		// Token: 0x04001669 RID: 5737
		protected TextBox txtEnd;

		// Token: 0x0400166A RID: 5738
		protected Button btnSearch;

		// Token: 0x0400166B RID: 5739
		protected HiddenField hidSchoolId;

		// Token: 0x0400166C RID: 5740
		protected HiddenField hidGradeId;

		// Token: 0x0400166D RID: 5741
		protected HiddenField hidClassId;

		// Token: 0x0400166E RID: 5742
		protected GridView gvInfo;

		// Token: 0x0400166F RID: 5743
		protected Panel pnlPage;

		// Token: 0x04001670 RID: 5744
		protected AspNetPager AspNetPager1;
	}
}

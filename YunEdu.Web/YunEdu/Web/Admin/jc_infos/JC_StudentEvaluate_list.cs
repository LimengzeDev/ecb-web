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
	// Token: 0x02000184 RID: 388
	public class JC_StudentEvaluate_list : AdminCommonJC
	{
		// Token: 0x06000AF3 RID: 2803 RVA: 0x000EBF14 File Offset: 0x000EA114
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
				this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class1.UserId = base.UserId;
				this.Area_Class1.UserName = base.UserName;
				this.Area_Class1.RoleLevel = base.RoleLevel;
				this.Area_Class1.IsTermEnable = true;
				this.InitData();
			}
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x000EBFD4 File Offset: 0x000EA1D4
		private void InitData()
		{
			this.GetWhere();
			base.CheckIsHistory(this.Area_Class1.IsHistory);
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_StudentEvaluate a left join JC_StudentInfos b on a.StudentId=b.ID", this._strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_StudentEvaluate a  left join JC_StudentInfos b on a.StudentId=b.ID left join JC_TermInfos c on a.TermId=c.id", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.StudentName,c.TermName", this._strWhere, " EvaluateTime DESC ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x000EC060 File Offset: 0x000EA260
		private void GetWhere()
		{
			if (this.Area_Class1.CurrentLevel > 3)
			{
				this._strWhere = string.Format("a.SchoolColumnID='{0}'", this.Area_Class1.CurrentColumnId);
			}
			else
			{
				this._strWhere = "1=2";
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				this._strWhere = this._strWhere + " and a.ClassID='" + this.Area_Class1.ClassId + "'";
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
			{
				this._strWhere = this._strWhere + " and a.GradeID='" + this.Area_Class1.GradeId + "'";
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.TermId))
			{
				this._strWhere = this._strWhere + " and a.TermId='" + this.Area_Class1.TermId + "'";
			}
			if (this.txtBegin.Text != "")
			{
				this._strWhere += string.Format(" and datediff(s,'{0}',a.EvaluateTime)>0", Convert.ToDateTime(this.txtBegin.Text).ToString());
			}
			if (this.txtEnd.Text != "")
			{
				this._strWhere += string.Format(" and datediff(s,a.EvaluateTime,'{0}')>0", Convert.ToDateTime(this.txtEnd.Text).AddDays(1.0).ToString());
			}
			if (this.ddlType.SelectedValue != "0")
			{
				this._strWhere = this._strWhere + " and a.TypeCode='" + this.ddlType.SelectedValue + "'";
			}
			if (this.txtStudent.Text.Trim() != "")
			{
				this._strWhere = this._strWhere + " and b.StudentName like '%" + this.txtStudent.Text.Trim() + "%'";
			}
			if (!string.IsNullOrEmpty(this._studentId))
			{
				this._strWhere = this._strWhere + " and a.StudentId ='" + this.modelStudent.ID.ToString() + "'";
				return;
			}
			if (base.RoleLevel.Contains(8.ToString()))
			{
				this._strWhere = this._strWhere + " and a.StudentId ='" + base.StudentId.ToString() + "'";
				return;
			}
			if (base.RoleLevel.Contains(7.ToString()))
			{
				this._strWhere = this._strWhere + " and a.StudentId ='" + base.UserId.ToString() + "'";
			}
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x000EC364 File Offset: 0x000EA564
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked && this.bllStudentEvaluate.GetRecordCount("ID='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "'") != 0)
				{
					this.bllStudentEvaluate.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					new YunEdu.BLL.JC_Message().DeleteMessage(CodeTable.MessageType.xuesheng_pingjia, this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString(), new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex]["StudentId"].ToString()));
				}
			}
			this.InitData();
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x000EC4C0 File Offset: 0x000EA6C0
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x000EC4C9 File Offset: 0x000EA6C9
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x000EC4D1 File Offset: 0x000EA6D1
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.AspNetPager1.CurrentPageIndex = 1;
			this.InitData();
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x000EC4E8 File Offset: 0x000EA6E8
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
					e.Row.Cells[5].Attributes.Add("onmouseover", "Show(this);");
					e.Row.Cells[5].Attributes.Add("onmouseout", "Hide();");
				}
				if (base.RoleLevel.Contains(7.ToString()))
				{
					new YunEdu.BLL.JC_MessageRead().ReadMessage(CodeTable.MessageType.xuesheng_pingjia, DataBinder.Eval(e.Row.DataItem, "ID").ToString(), new Guid(base.UserId));
				}
			}
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x000EC628 File Offset: 0x000EA828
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

		// Token: 0x0400168F RID: 5775
		private string _strWhere = "";

		// Token: 0x04001690 RID: 5776
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04001691 RID: 5777
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04001692 RID: 5778
		private YunEdu.Model.JC_GradeInfos modeGradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04001693 RID: 5779
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04001694 RID: 5780
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001695 RID: 5781
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001696 RID: 5782
		private YunEdu.BLL.JC_StudentEvaluate bllStudentEvaluate = new YunEdu.BLL.JC_StudentEvaluate();

		// Token: 0x04001697 RID: 5783
		private YunEdu.Model.JC_StudentEvaluate modeStudentEvaluate = new YunEdu.Model.JC_StudentEvaluate();

		// Token: 0x04001698 RID: 5784
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04001699 RID: 5785
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x0400169A RID: 5786
		private YunEdu.BLL.JC_Subjects bll_subjects = new YunEdu.BLL.JC_Subjects();

		// Token: 0x0400169B RID: 5787
		private Guid _ID;

		// Token: 0x0400169C RID: 5788
		private string _studentId = string.Empty;

		// Token: 0x0400169D RID: 5789
		private string _preUrl = string.Empty;

		// Token: 0x0400169E RID: 5790
		protected HtmlForm form1;

		// Token: 0x0400169F RID: 5791
		protected Panel pnlButtons;

		// Token: 0x040016A0 RID: 5792
		protected Button btnOpen;

		// Token: 0x040016A1 RID: 5793
		protected Button btnDel;

		// Token: 0x040016A2 RID: 5794
		protected Button btnAdd;

		// Token: 0x040016A3 RID: 5795
		protected Button btnBack;

		// Token: 0x040016A4 RID: 5796
		protected Panel pnlSearch;

		// Token: 0x040016A5 RID: 5797
		protected Area_Class Area_Class1;

		// Token: 0x040016A6 RID: 5798
		protected DropDownList ddlType;

		// Token: 0x040016A7 RID: 5799
		protected TextBox txtStudent;

		// Token: 0x040016A8 RID: 5800
		protected TextBox txtBegin;

		// Token: 0x040016A9 RID: 5801
		protected TextBox txtEnd;

		// Token: 0x040016AA RID: 5802
		protected Button btnSearch;

		// Token: 0x040016AB RID: 5803
		protected GridView gvInfo;

		// Token: 0x040016AC RID: 5804
		protected Panel pnlPage;

		// Token: 0x040016AD RID: 5805
		protected AspNetPager AspNetPager1;
	}
}

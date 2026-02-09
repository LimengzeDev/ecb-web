using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000083 RID: 131
	public class JC_Homeworks_list : AdminCommonJC
	{
		// Token: 0x06000355 RID: 853 RVA: 0x00040C10 File Offset: 0x0003EE10
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class.UserId = base.UserId;
				this.Area_Class.RoleLevel = base.RoleLevel;
				this.Area_Class.IsTermEnable = false;
				bool flag2 = base.RoleLevel.Contains(7.ToString());
				if (flag2)
				{
					this.modeStudent = this.bllStudent.GetModel(new Guid(base.UserId));
					bool flag3 = this.modeStudent != null;
					if (flag3)
					{
						DataTable dt = GetRecordByPageOrder.GetModel(string.Format("JC_Subjects a join Site_Dictionary b on a.ClassID='{0}' and b.DictTypeId=28 and a.SubjectCode=b.DictValue", this.modeStudent.ClassID), "SubjectCode,DictText", "", null).Tables[0];
						GetRecordByPageOrder.BindDropDownList(this.ddlSubject, dt, "", "DictText", "SubjectCode", "请选择科目", "");
					}
				}
				else
				{
					bool flag4 = base.RoleLevel.Contains(8.ToString());
					if (flag4)
					{
						this.modeStudent = this.bllStudent.GetModelByUserName(base.UserName.Substring(0, base.UserName.Length - 1));
						bool flag5 = this.modeStudent != null;
						if (flag5)
						{
							DataTable dt2 = GetRecordByPageOrder.GetModel(string.Format("JC_Subjects a join Site_Dictionary b on a.ClassID='{0}' and b.DictTypeId=28 and a.SubjectCode=b.DictValue", this.modeStudent.ClassID), "SubjectCode,DictText", "", null).Tables[0];
							GetRecordByPageOrder.BindDropDownList(this.ddlSubject, dt2, "", "DictText", "SubjectCode", "请选择科目", "");
						}
					}
				}
				this.InitData();
			}
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00040DE4 File Offset: 0x0003EFE4
		private void InitData()
		{
			this.GetWhere();
			base.CheckIsHistory(this.Area_Class.IsHistory);
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_Homeworks_Check a", this._strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList(" JC_Homeworks_Check a  join Site_Dictionary b on a.SubjectCode=b.DictValue and b.DictTypeId=28 left join UserInfos c on a.UserID=c.UserID left join JC_ClassInfos d on a.ClassID=d.ID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.DictText as Subject,c.TName,d.ClassName", this._strWhere, " a.NoteDate DESC ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00040E73 File Offset: 0x0003F073
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00040E73 File Offset: 0x0003F073
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00040E80 File Offset: 0x0003F080
		private void GetWhere()
		{
			this._strWhere += string.Format(" and  SchoolColumnID={0}", this.Area_Class.CurrentColumnId);
			this._strWhere += string.Format(" and  a.TermID='{0}'", new YunEdu.BLL.JC_TermInfos().GetCurTerm(this.Area_Class.CurrentColumnId.Value).ID);
			string teachClassIds = this.bll_subjects.GetTeachClassIds(base.modelAreaUser.ColumnID, base.UserName, "");
			bool flag = !string.IsNullOrEmpty(teachClassIds);
			if (flag)
			{
				this._strWhere = this._strWhere + " and ClassID in (" + teachClassIds + ")";
			}
			bool flag2 = !string.IsNullOrEmpty(this.Area_Class.ClassId);
			if (flag2)
			{
				this._strWhere += string.Format("and  ClassID='{0}'", this.Area_Class.ClassId);
			}
			bool flag3 = !string.IsNullOrEmpty(this.hidSubjectId.Value);
			if (flag3)
			{
				this._strWhere = this._strWhere + " and SubjectCode='" + this.hidSubjectId.Value + "'";
			}
			bool flag4 = base.RoleLevel.Contains(6.ToString());
			if (flag4)
			{
				this._strWhere = this._strWhere + " and a.UserId='" + base.UserId + "'";
			}
			bool flag5 = base.RoleLevel.Contains(7.ToString());
			if (flag5)
			{
				this.modeStudent = this.bllStudent.GetModel(new Guid(base.UserId));
				this._strWhere = this._strWhere + " AND a.SubjectCode IN ( SELECT SubjectCode FROM dbo.JC_Homework_Config WHERE UserId='" + base.UserId + "' AND Type=2) ";
				this.btnAdd.Visible = false;
			}
			else
			{
				bool flag6 = base.RoleLevel.Contains(8.ToString());
				if (flag6)
				{
					this.modeStudent = this.bllStudent.GetModelByUserName(base.UserName.Substring(0, base.UserName.Length - 1));
				}
			}
			bool flag7 = this.modeStudent != null && this.modeStudent.ClassID != Guid.Empty;
			if (flag7)
			{
				this._strWhere = this._strWhere + " and ClassID ='" + this.modeStudent.ClassID.ToString() + "'";
			}
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00041114 File Offset: 0x0003F314
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null;
				if (flag)
				{
					bool @checked = checkBox.Checked;
					if (@checked)
					{
						num++;
						bool flag2 = this.bllHomeworks.GetRecordCount("ID='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "'") != 0;
						if (flag2)
						{
							this.bllHomeworks.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
							this.bllHomeworkNoPost.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
							new YunEdu.BLL.JC_Message().DeleteMessage(CodeTable.MessageType.zuo_ye, this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
						}
					}
				}
			}
			this.InitData();
		}

		// Token: 0x0600035C RID: 860 RVA: 0x000412A0 File Offset: 0x0003F4A0
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"JC_Homeworks_edit.aspx?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&CtlId=",
				this.btnAdd.ClientID,
				"&MenuId=",
				base.Request.QueryString["MenuId"],
				"&action=",
				CodeTable.ActionType.Add.ToString()
			}));
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0004133C File Offset: 0x0003F53C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				bool flag2 = base.RoleLevel.Contains(7.ToString());
				if (flag2)
				{
					new YunEdu.BLL.JC_MessageRead().ReadMessage(CodeTable.MessageType.zuo_ye, DataBinder.Eval(e.Row.DataItem, "ID").ToString(), new Guid(base.UserId));
				}
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("lnkEdit");
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				bool flag3 = this.bllHomeworkNoPost.GetRecordCount("HomeworkID='" + dataRowView["Id"].ToString() + "'") > 0 || dataRowView["IsFinished"].ToString() == "1";
				if (flag3)
				{
					hyperLink.Text = "查看";
				}
			}
		}

		// Token: 0x04000723 RID: 1827
		private string _strWhere = "1=1 ";

		// Token: 0x04000724 RID: 1828
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000725 RID: 1829
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000726 RID: 1830
		private JC_Homeworks_Check bllHomeworks = new JC_Homeworks_Check();

		// Token: 0x04000727 RID: 1831
		private YunEdu.Model.JC_GradeInfos modeGradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04000728 RID: 1832
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000729 RID: 1833
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400072A RID: 1834
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400072B RID: 1835
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x0400072C RID: 1836
		private YunEdu.Model.JC_StudentInfos modeStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x0400072D RID: 1837
		private YunEdu.BLL.JC_Subjects bll_subjects = new YunEdu.BLL.JC_Subjects();

		// Token: 0x0400072E RID: 1838
		private JC_Homework_NoPost bllHomeworkNoPost = new JC_Homework_NoPost();

		// Token: 0x0400072F RID: 1839
		protected HtmlForm form1;

		// Token: 0x04000730 RID: 1840
		protected Panel pnlButtons;

		// Token: 0x04000731 RID: 1841
		protected Area_Class Area_Class;

		// Token: 0x04000732 RID: 1842
		protected DropDownList ddlSubject;

		// Token: 0x04000733 RID: 1843
		protected Button btnSearch;

		// Token: 0x04000734 RID: 1844
		protected HiddenField hidSubjectId;

		// Token: 0x04000735 RID: 1845
		protected Button btnDel;

		// Token: 0x04000736 RID: 1846
		protected Button btnAdd;

		// Token: 0x04000737 RID: 1847
		protected GridView gvInfo;

		// Token: 0x04000738 RID: 1848
		protected Panel pnlPage;

		// Token: 0x04000739 RID: 1849
		protected AspNetPager AspNetPager1;
	}
}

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
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000085 RID: 133
	public class JC_Homework_Post : AdminCommonJC
	{
		// Token: 0x06000361 RID: 865 RVA: 0x00041534 File Offset: 0x0003F734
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
						DataTable dt = GetRecordByPageOrder.GetModel(string.Format("JC_Subjects a join Site_Dictionary b on a.ClassID='{0}' and b.DictTypeId=28 and a.SubjectCode=b.DictValue", this.modeStudent.ClassID), "distinct SubjectCode,DictText", "", null).Tables[0];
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
							DataTable dt2 = GetRecordByPageOrder.GetModel(string.Format("JC_Subjects a join Site_Dictionary b on a.ClassID='{0}' and b.DictTypeId=28 and a.SubjectCode=b.DictValue", this.modeStudent.ClassID), "distinct SubjectCode,DictText", "", null).Tables[0];
							GetRecordByPageOrder.BindDropDownList(this.ddlSubject, dt2, "", "DictText", "SubjectCode", "请选择科目", "");
						}
					}
				}
				this.InitData();
			}
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00041708 File Offset: 0x0003F908
		private void InitData()
		{
			this.GetWhere();
			base.CheckIsHistory(this.Area_Class.IsHistory);
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_Homeworks a", this._strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList(" JC_Homeworks a  join Site_Dictionary b on a.SubjectCode=b.DictValue and b.DictTypeId=28 left join\r\n                   UserInfos c on a.UserID=c.UserID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.DictText as Subject,c.TName", this._strWhere, " a.NoteDate DESC ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00041797 File Offset: 0x0003F997
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00041797 File Offset: 0x0003F997
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000366 RID: 870 RVA: 0x000417A4 File Offset: 0x0003F9A4
		private void GetWhere()
		{
			this._strWhere += string.Format(" and  SchoolColumnID={0}", this.Area_Class.CurrentColumnId);
			this._strWhere += " and  a.IsFinished IS NULL ";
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
			bool flag4 = this.ddlSubject.SelectedValue != "";
			if (flag4)
			{
				this._strWhere = this._strWhere + " and SubjectCode='" + this.ddlSubject.SelectedValue + "'";
			}
			bool flag5 = base.RoleLevel.Contains(6.ToString());
			if (flag5)
			{
				this._strWhere = this._strWhere + " and a.UserId='" + base.UserId + "'";
			}
			bool flag6 = base.RoleLevel.Contains(7.ToString());
			if (flag6)
			{
				this.modeStudent = this.bllStudent.GetModel(new Guid(base.UserId));
				this._strWhere = this._strWhere + " AND a.SubjectCode IN ( SELECT SubjectCode FROM dbo.JC_Homework_Config WHERE UserId='" + base.UserId + "' AND Type=1) ";
			}
			bool flag7 = this.modeStudent != null && this.modeStudent.ClassID != Guid.Empty;
			if (flag7)
			{
				this._strWhere = this._strWhere + " and ClassID ='" + this.modeStudent.ClassID.ToString() + "'";
			}
		}

		// Token: 0x06000367 RID: 871 RVA: 0x000419F8 File Offset: 0x0003FBF8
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
			}
		}

		// Token: 0x04000740 RID: 1856
		private string _strWhere = "1=1 ";

		// Token: 0x04000741 RID: 1857
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000742 RID: 1858
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000743 RID: 1859
		private YunEdu.BLL.JC_Homeworks bllHomeworks = new YunEdu.BLL.JC_Homeworks();

		// Token: 0x04000744 RID: 1860
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000745 RID: 1861
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000746 RID: 1862
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000747 RID: 1863
		private YunEdu.Model.JC_StudentInfos modeStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000748 RID: 1864
		private YunEdu.BLL.JC_Subjects bll_subjects = new YunEdu.BLL.JC_Subjects();

		// Token: 0x04000749 RID: 1865
		private ECB.PC.BLL.JC_Subjects bllSubjects = new ECB.PC.BLL.JC_Subjects();

		// Token: 0x0400074A RID: 1866
		protected HtmlForm form1;

		// Token: 0x0400074B RID: 1867
		protected Panel pnlButtons;

		// Token: 0x0400074C RID: 1868
		protected Area_Class Area_Class;

		// Token: 0x0400074D RID: 1869
		protected DropDownList ddlSubject;

		// Token: 0x0400074E RID: 1870
		protected Button btnSearch;

		// Token: 0x0400074F RID: 1871
		protected HiddenField hidSubjectId;

		// Token: 0x04000750 RID: 1872
		protected GridView gvInfo;

		// Token: 0x04000751 RID: 1873
		protected Panel pnlPage;

		// Token: 0x04000752 RID: 1874
		protected AspNetPager AspNetPager1;
	}
}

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
	// Token: 0x02000156 RID: 342
	public class JC_Homeworks_list : AdminCommonJC
	{
		// Token: 0x06000993 RID: 2451 RVA: 0x000CF2A0 File Offset: 0x000CD4A0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class.UserId = base.UserId;
				this.Area_Class.RoleLevel = base.RoleLevel;
				this.Area_Class.IsTermEnable = true;
				if (base.RoleLevel.Contains(7.ToString()))
				{
					this.modeStudent = this.bllStudent.GetModel(new Guid(base.UserId));
					if (this.modeStudent != null)
					{
						DataTable dt = GetRecordByPageOrder.GetModel(string.Format("JC_Subjects a join Site_Dictionary b on a.ClassID='{0}' and b.DictTypeId=28 and a.SubjectCode=b.DictValue", this.modeStudent.ClassID), "SubjectCode,DictText", "", null).Tables[0];
						GetRecordByPageOrder.BindDropDownList(this.ddlSubject, dt, "", "DictText", "SubjectCode", "请选择科目", "");
					}
				}
				else if (base.RoleLevel.Contains(8.ToString()))
				{
					this.modeStudent = this.bllStudent.GetModelByUserName(base.UserName.Substring(0, base.UserName.Length - 1));
					if (this.modeStudent != null)
					{
						DataTable dt2 = GetRecordByPageOrder.GetModel(string.Format("JC_Subjects a join Site_Dictionary b on a.ClassID='{0}' and b.DictTypeId=28 and a.SubjectCode=b.DictValue", this.modeStudent.ClassID), "SubjectCode,DictText", "", null).Tables[0];
						GetRecordByPageOrder.BindDropDownList(this.ddlSubject, dt2, "", "DictText", "SubjectCode", "请选择科目", "");
					}
				}
				this.InitData();
			}
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x000CF448 File Offset: 0x000CD648
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x000CF454 File Offset: 0x000CD654
		private void InitData()
		{
			this.GetWhere();
			base.CheckIsHistory(this.Area_Class.IsHistory);
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_Homeworks a", this._strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList(" JC_Homeworks a  join Site_Dictionary b on a.SubjectCode=b.DictValue and b.DictTypeId=28 left join\r\n                   UserInfos c on a.UserID=c.UserID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.DictText as Subject,c.TName", this._strWhere, " a.NoteDate DESC ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x000CF4DD File Offset: 0x000CD6DD
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x000CF4E5 File Offset: 0x000CD6E5
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x000CF4F0 File Offset: 0x000CD6F0
		private void GetWhere()
		{
			this._strWhere += string.Format("and  SchoolColumnID={0}", this.Area_Class.CurrentColumnId);
			string teachClassIds = this.bll_subjects.GetTeachClassIds(base.modelAreaUser.ColumnID, base.UserName, "");
			if (!string.IsNullOrEmpty(teachClassIds))
			{
				this._strWhere = this._strWhere + " and ClassID in (" + teachClassIds + ")";
			}
			if (!string.IsNullOrEmpty(this.Area_Class.ClassId))
			{
				this._strWhere += string.Format("and  ClassID='{0}'", this.Area_Class.ClassId);
			}
			if (!string.IsNullOrEmpty(this.hidSubjectId.Value))
			{
				this._strWhere = this._strWhere + " and SubjectCode='" + this.hidSubjectId.Value + "'";
			}
			if (base.RoleLevel.Contains(6.ToString()))
			{
				this._strWhere = this._strWhere + " and a.UserId='" + base.UserId + "'";
			}
			if (base.RoleLevel.Contains(7.ToString()))
			{
				this.modeStudent = this.bllStudent.GetModel(new Guid(base.UserId));
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				this.modeStudent = this.bllStudent.GetModelByUserName(base.UserName.Substring(0, base.UserName.Length - 1));
			}
			if (this.modeStudent != null && this.modeStudent.ClassID != Guid.Empty)
			{
				object strWhere = this._strWhere;
				this._strWhere = string.Concat(new object[]
				{
					strWhere,
					" and ClassID ='",
					this.modeStudent.ClassID,
					"'"
				});
			}
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x000CF6F4 File Offset: 0x000CD8F4
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					if (this.bllHomeworks.GetRecordCount("ID='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "'") != 0)
					{
						this.bllHomeworks.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
						new YunEdu.BLL.JC_Message().DeleteMessage(CodeTable.MessageType.zuo_ye, this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
					}
				}
			}
			this.InitData();
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x000CF820 File Offset: 0x000CDA20
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new object[]
			{
				"JC_Homeworks_edit.aspx?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&CtlId=",
				this.btnAdd.ClientID,
				"&MenuId=",
				base.Request.QueryString["MenuId"],
				"&action=",
				CodeTable.ActionType.Add
			}));
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x000CF8B4 File Offset: 0x000CDAB4
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow && base.RoleLevel.Contains(7.ToString()))
			{
				new YunEdu.BLL.JC_MessageRead().ReadMessage(CodeTable.MessageType.zuo_ye, DataBinder.Eval(e.Row.DataItem, "ID").ToString(), new Guid(base.UserId));
			}
		}

		// Token: 0x04001263 RID: 4707
		private string _strWhere = "1=1 ";

		// Token: 0x04001264 RID: 4708
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04001265 RID: 4709
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04001266 RID: 4710
		private YunEdu.BLL.JC_Homeworks bllHomeworks = new YunEdu.BLL.JC_Homeworks();

		// Token: 0x04001267 RID: 4711
		private YunEdu.Model.JC_GradeInfos modeGradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04001268 RID: 4712
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04001269 RID: 4713
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400126A RID: 4714
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400126B RID: 4715
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x0400126C RID: 4716
		private YunEdu.Model.JC_StudentInfos modeStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x0400126D RID: 4717
		private YunEdu.BLL.JC_Subjects bll_subjects = new YunEdu.BLL.JC_Subjects();

		// Token: 0x0400126E RID: 4718
		private Guid _ID;

		// Token: 0x0400126F RID: 4719
		protected HtmlForm form1;

		// Token: 0x04001270 RID: 4720
		protected Panel pnlButtons;

		// Token: 0x04001271 RID: 4721
		protected Area_Class Area_Class;

		// Token: 0x04001272 RID: 4722
		protected DropDownList ddlSubject;

		// Token: 0x04001273 RID: 4723
		protected Button btnSearch;

		// Token: 0x04001274 RID: 4724
		protected HiddenField hidSubjectId;

		// Token: 0x04001275 RID: 4725
		protected Button btnDel;

		// Token: 0x04001276 RID: 4726
		protected Button btnAdd;

		// Token: 0x04001277 RID: 4727
		protected GridView gvInfo;

		// Token: 0x04001278 RID: 4728
		protected Panel pnlPage;

		// Token: 0x04001279 RID: 4729
		protected AspNetPager AspNetPager1;
	}
}

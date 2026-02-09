using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000158 RID: 344
	public class JC_Leaves_list : AdminCommonJC
	{
		// Token: 0x060009A2 RID: 2466 RVA: 0x000D0638 File Offset: 0x000CE838
		protected void Page_Load(object sender, EventArgs e)
		{
			this._isStudent = base.RoleLevel.Contains(7.ToString());
			if (!base.IsPostBack)
			{
				this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class.UserId = base.UserId;
				this.Area_Class.RoleLevel = base.RoleLevel;
				this.BindData();
			}
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x000D06A5 File Offset: 0x000CE8A5
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x000D06B0 File Offset: 0x000CE8B0
		private void BindData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_Leaves a", where, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_Leaves a left join\r\n                JC_StudentInfos b on a.UserID=b.ID left join\r\n                Site_Dictionary c on a.UserTypeCode=c.DictValue and c.DictTypeId=8 left join \r\n                Site_Dictionary d on a.LeaveTypeCode=d.DictValue and d.DictTypeId=64", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.StudentName as Name,c.DictText as UserType,d.DictText as LeaveType", where, "ISNULL(IsPassDate,'2099') desc,begintime desc  ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x000D0724 File Offset: 0x000CE924
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("a.UserTypeCode='4'");
			if (base.RoleLevel.Contains(7.ToString()))
			{
				stringBuilder.AppendFormat(" and a.UserID='{0}'", base.UserId);
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				stringBuilder.AppendFormat(" and a.UserID='{0}'", base.StudentId);
			}
			if (!string.IsNullOrEmpty(this.Area_Class.ClassId))
			{
				stringBuilder.AppendFormat(" and a.ClassID='{0}'", this.Area_Class.ClassId);
			}
			else if (!string.IsNullOrEmpty(this.Area_Class.GradeId))
			{
				stringBuilder.AppendFormat(" and a.GradeID='{0}'", this.Area_Class.GradeId);
			}
			else
			{
				if (!string.IsNullOrEmpty(this.Area_Class.CurrentColumnPath))
				{
					stringBuilder.AppendFormat(" and a.SchoolColumnID={0}", this.Area_Class.CurrentColumnId.Value.ToString());
				}
				else
				{
					stringBuilder.AppendFormat(" and a.SchoolColumnID={0}", base.modelAreaUser.ColumnID.ToString());
				}
				if (base.RoleLevel.Contains(6.ToString()) && !base.RoleLevel.Contains(4.ToString()))
				{
					stringBuilder.AppendFormat(" and a.ClassID in ({0})", this.bllSubject.GetTeachClassIds(base.modelAreaUser.ColumnID, base.UserName, ""));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x000D08AC File Offset: 0x000CEAAC
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x000D08B4 File Offset: 0x000CEAB4
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x000D08BC File Offset: 0x000CEABC
		protected void btnDel_Click(object sender, EventArgs e)
		{
			if (this.gvInfo.Rows.Count < 1)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
				return;
			}
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null)
				{
					if (checkBox.Checked && this.gvInfo.DataKeys[gridViewRow.RowIndex].Values["IsPass"].ToString() == "True")
					{
						num2++;
					}
					else if (checkBox.Checked)
					{
						num++;
						if (this.bllLeaves.GetRecordCount("ID='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "'") != 0 && this.bllLeaves.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString())))
						{
							this.bllMsg.DeleteMessage(CodeTable.MessageType.qing_jia, this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
						}
					}
				}
			}
			if (num == 0 && num2 == 0)
			{
				Type type2 = base.GetType();
				base.ClientScript.RegisterStartupScript(type2, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			if (num2 != 0)
			{
				Type type3 = base.GetType();
				base.ClientScript.RegisterStartupScript(type3, "No choose Error", "<script language=JavaScript>alert('审批通过的信息不能删除!');</script>");
			}
			this.BindData();
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x000D0AC0 File Offset: 0x000CECC0
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("lnkPass");
				HyperLink hyperLink2 = (HyperLink)e.Row.FindControl("lnkEdit");
				Label label = (Label)e.Row.FindControl("lblResult");
				hyperLink.Visible = false;
				hyperLink2.Visible = false;
				if (dataRowView["IsPassDate"].ToString() != "")
				{
					if (dataRowView["IsPass"].ToString().ToLower().Equals("true"))
					{
						label.Text = "通过";
					}
					else
					{
						label.Text = "不通过";
					}
				}
				if (base.RoleLevel.Contains(7.ToString()))
				{
					this.bllRead.ReadMessage(CodeTable.MessageType.qing_jia, dataRowView["ID"].ToString(), new Guid(base.UserId));
					if (dataRowView["IsPassDate"].ToString() == "")
					{
						hyperLink2.Visible = true;
						return;
					}
				}
				else if (base.RoleLevel.Contains(6.ToString()) && dataRowView["IsPassDate"].ToString() == "")
				{
					YunEdu.Model.JC_ClassInfos model = this.bllClass.GetModel(new Guid(dataRowView["ClassID"].ToString()));
					if (model != null && model.TeacherNo == base.UserName)
					{
						hyperLink.Visible = true;
						return;
					}
					hyperLink.Visible = false;
				}
			}
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x000D0C76 File Offset: 0x000CEE76
		public string GetCName(object userId)
		{
			if (userId != null && !string.IsNullOrEmpty(userId.ToString()))
			{
				return this.bllUsers.GetCName(new Guid(userId.ToString()));
			}
			return "";
		}

		// Token: 0x04001299 RID: 4761
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x0400129A RID: 4762
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x0400129B RID: 4763
		private YunEdu.BLL.JC_GradeInfos bllGradeInfos = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x0400129C RID: 4764
		private YunEdu.Model.JC_GradeInfos modeGradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x0400129D RID: 4765
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x0400129E RID: 4766
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400129F RID: 4767
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040012A0 RID: 4768
		private YunEdu.BLL.JC_Leaves bllLeaves = new YunEdu.BLL.JC_Leaves();

		// Token: 0x040012A1 RID: 4769
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040012A2 RID: 4770
		private YunEdu.Model.JC_StudentInfos modeStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040012A3 RID: 4771
		private YunEdu.BLL.aspnet_Users bllUsers = new YunEdu.BLL.aspnet_Users();

		// Token: 0x040012A4 RID: 4772
		private YunEdu.BLL.JC_MessageRead bllRead = new YunEdu.BLL.JC_MessageRead();

		// Token: 0x040012A5 RID: 4773
		private YunEdu.BLL.JC_Message bllMsg = new YunEdu.BLL.JC_Message();

		// Token: 0x040012A6 RID: 4774
		private YunEdu.BLL.JC_Subjects bllSubject = new YunEdu.BLL.JC_Subjects();

		// Token: 0x040012A7 RID: 4775
		protected bool _isStudent;

		// Token: 0x040012A8 RID: 4776
		protected HtmlForm form1;

		// Token: 0x040012A9 RID: 4777
		protected Panel pnlButtons;

		// Token: 0x040012AA RID: 4778
		protected Area_Class Area_Class;

		// Token: 0x040012AB RID: 4779
		protected Button btnSearch;

		// Token: 0x040012AC RID: 4780
		protected Button btnDel;

		// Token: 0x040012AD RID: 4781
		protected Button btnAdd;

		// Token: 0x040012AE RID: 4782
		protected GridView gvInfo;

		// Token: 0x040012AF RID: 4783
		protected Panel pnlPage;

		// Token: 0x040012B0 RID: 4784
		protected AspNetPager AspNetPager1;
	}
}

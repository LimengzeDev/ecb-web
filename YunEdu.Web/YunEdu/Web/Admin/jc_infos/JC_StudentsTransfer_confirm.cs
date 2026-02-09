using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000191 RID: 401
	public class JC_StudentsTransfer_confirm : Page
	{
		// Token: 0x06000B7D RID: 2941 RVA: 0x000FC7EC File Offset: 0x000FA9EC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(base.Request.QueryString["id"]) && string.IsNullOrEmpty(base.Request.QueryString["schoolId"]))
			{
				throw new Exception("参数错误！");
			}
			this.strid = base.Request.QueryString["id"];
			this.strSchoolId = base.Request.QueryString["schoolId"];
			this.hidSchoolId.Value = this.strSchoolId;
			if (!base.IsPostBack)
			{
				if (this.bllTerm.GetRecordCount("IsCurrentTerm=1 and SchoolColumnId=" + this.strSchoolId) > 0)
				{
					this.InitData();
					return;
				}
				MessageBox.Show(this, "请先设置当前学期！");
				this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg1", "<script>CloseBox();</script>");
			}
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x000FC8DC File Offset: 0x000FAADC
		private void InitData()
		{
			DataSet dataSet = this.bllGrade.GetGradeBySchoolId(this.strSchoolId);
			GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dataSet.Tables[0], "", "GradeName", "ID", "请选择年级", "");
			this.lblNewSchool.Text = this.bllArea.GetModel(Convert.ToInt32(this.strSchoolId)).AreaName;
			this.strid.Split(new char[]
			{
				','
			});
			StringBuilder stringBuilder = new StringBuilder();
			dataSet = GetRecordByPageOrder.GetModel(" JC_Students_Exchanges a left join JC_StudentInfos b on a.UserId=b.ID", "b.StudentName,b.StudentCode", string.Format("a.ExChangeId in ('{0}')", this.strid), null);
			foreach (object obj in dataSet.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append(dataRow["StudentName"].ToString());
				stringBuilder.Append(string.Format("({0})", dataRow["StudentCode"].ToString()));
			}
			this.lblStudentName.Text = stringBuilder.ToString();
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x000FCA34 File Offset: 0x000FAC34
		protected void btnConfirm_Click(object sender, EventArgs e)
		{
			if (this.ddlClass.SelectedValue == "" && this.ddlGrade.SelectedValue == "")
			{
				MessageBox.Show(this, "请选择班级！");
				return;
			}
			YunEdu.Model.JC_Students_Exchanges jc_Students_Exchanges = new YunEdu.Model.JC_Students_Exchanges();
			string[] array = this.strid.Split(new char[]
			{
				','
			});
			bool flag = false;
			foreach (string value in array)
			{
				jc_Students_Exchanges = this.bllExchanges.GetModel(Convert.ToInt32(value));
				if (jc_Students_Exchanges != null && this.bllExchanges.TransferStudent(Convert.ToInt32(this.strSchoolId), jc_Students_Exchanges.UserId, new Guid(this.hidGradeId.Value), new Guid(this.hidClassId.Value)))
				{
					this.bllUsersInRoles.DeleteSchoolRoles(jc_Students_Exchanges.UserId, jc_Students_Exchanges.ColumnId.Value);
					if (!this.bllUsersInRoles.AddUserToRole("Students", jc_Students_Exchanges.NewColumnId.Value, jc_Students_Exchanges.UserId))
					{
						MessageBox.Show(this, "转移失败,目标学校没有学生角色！");
						return;
					}
					this.modelMembership = this.bllMembership.GetModel(jc_Students_Exchanges.UserId);
					this.modelMembership.ColumnID = jc_Students_Exchanges.NewColumnId.Value;
					this.modelMembership.ColumnPath = jc_Students_Exchanges.NewColumnPath;
					this.bllMembership.Update(this.modelMembership);
					jc_Students_Exchanges = this.bllExchanges.GetModel(Convert.ToInt32(value));
					jc_Students_Exchanges.IsConfirm = true;
					jc_Students_Exchanges.ConfirmDate = new DateTime?(DateTime.Now);
					flag = this.bllExchanges.Update(jc_Students_Exchanges);
				}
			}
			if (flag)
			{
				MessageBox.Show(this, "确认成功！");
				this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg1", "<script>Reload();</script>");
				return;
			}
		}

		// Token: 0x0400182F RID: 6191
		private string strid = "";

		// Token: 0x04001830 RID: 6192
		private int id;

		// Token: 0x04001831 RID: 6193
		private string strSchoolId = "";

		// Token: 0x04001832 RID: 6194
		private string strTermId = "";

		// Token: 0x04001833 RID: 6195
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001834 RID: 6196
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001835 RID: 6197
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04001836 RID: 6198
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04001837 RID: 6199
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04001838 RID: 6200
		private YunEdu.BLL.JC_StudentInfos bllStudentInfos = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04001839 RID: 6201
		private YunEdu.Model.JC_StudentInfos modelStudentInfos = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x0400183A RID: 6202
		private YunEdu.BLL.JC_Students_Exchanges bllExchanges = new YunEdu.BLL.JC_Students_Exchanges();

		// Token: 0x0400183B RID: 6203
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400183C RID: 6204
		private YunEdu.Model.aspnet_Membership modelMembership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x0400183D RID: 6205
		private YunEdu.BLL.aspnet_UsersInRoles bllUsersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();

		// Token: 0x0400183E RID: 6206
		private YunEdu.Model.aspnet_UsersInRoles modelUsersInRoles = new YunEdu.Model.aspnet_UsersInRoles();

		// Token: 0x0400183F RID: 6207
		protected HtmlForm form1;

		// Token: 0x04001840 RID: 6208
		protected Label lblNewSchool;

		// Token: 0x04001841 RID: 6209
		protected HiddenField hidSchoolId;

		// Token: 0x04001842 RID: 6210
		protected Label lblStudentName;

		// Token: 0x04001843 RID: 6211
		protected DropDownList ddlGrade;

		// Token: 0x04001844 RID: 6212
		protected DropDownList ddlClass;

		// Token: 0x04001845 RID: 6213
		protected CustomValidator CustomValidator1;

		// Token: 0x04001846 RID: 6214
		protected Button btnConfirm;

		// Token: 0x04001847 RID: 6215
		protected HiddenField hidGradeId;

		// Token: 0x04001848 RID: 6216
		protected HiddenField hidClassId;
	}
}

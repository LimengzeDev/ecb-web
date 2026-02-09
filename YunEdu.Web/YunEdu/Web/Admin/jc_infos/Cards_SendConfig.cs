using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200005A RID: 90
	public class Cards_SendConfig : AdminCommonJC
	{
		// Token: 0x0600022B RID: 555 RVA: 0x0002A8FB File Offset: 0x00028AFB
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetArea();
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0002A914 File Offset: 0x00028B14
		private void BindData()
		{
			if (this.hidSchoolId.Value == "")
			{
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			DataSet list = this.bllSend.GetList("columnid=" + this.hidSchoolId.Value);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0002A990 File Offset: 0x00028B90
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				if (string.IsNullOrEmpty(this.hidSchoolId.Value))
				{
					return;
				}
				this.modeArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
				if (this.modeArea == null)
				{
					return;
				}
				columnPath = this.modeArea.ColumnPath;
			}
			if (string.IsNullOrEmpty(columnPath))
			{
				return;
			}
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", true);
				break;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", true);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", true);
				break;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", true);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", true);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", true);
				break;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", true);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", true);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", true);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", true);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hidSchoolId.Value;
					}
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", true);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", true);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", true);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				break;
			}
			DataTable dt = this.bllTermInfos.GetList("SchoolColumnId=" + this.hidSchoolId.Value).Tables[0];
			dt = this.bllGrade.GetGradeBySchoolYear(this.hidSchoolId.Value.ToString(), base.ModelTermInfos(this.hidSchoolId.Value).SchoolYear).Tables[0];
			if (base.RoleLevel.Contains(6.ToString()) && !base.RoleLevel.Contains(4.ToString()))
			{
				dt = new YunEdu.BLL.JC_Subjects().GetTeachGrade(int.Parse(this.hidSchoolId.Value), base.UserName).Tables[0];
			}
			GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dt, "", "GradeName", "ID", "全校", "");
			if (!string.IsNullOrEmpty(this.hidGradeId.Value))
			{
				this.ddlGrade.SelectedValue = this.hidGradeId.Value;
			}
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0002AE58 File Offset: 0x00029058
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.hidTeacherNo.Value) || string.IsNullOrEmpty(base.Request.Form["txtTName"]))
			{
				MessageBox.Show(this, "请添加教师信息!");
				return;
			}
			string[] array = this.hidTeacherNo.Value.Split(new string[]
			{
				","
			}, StringSplitOptions.RemoveEmptyEntries);
			foreach (string teacherNo in array)
			{
				this.modelSend.ColumnId = this.modeArea.ColumnID;
				this.modelSend.ColumnPath = this.modeArea.ColumnPath;
				this.modelSend.IsSendDM = this.rbIsDM.Checked;
				this.modelSend.IsSendSS = this.rbIsSS.Checked;
				this.modelSend.ID = Guid.NewGuid();
				if (this.hidGradeId.Value != "")
				{
					this.modelSend.GradeId = new Guid(this.hidGradeId.Value);
				}
				this.modelSend.TeacherNo = teacherNo;
				this.bllSend.Add(this.modelSend);
			}
			MessageBox.Show(this, "添加成功!");
			this.BindData();
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0002AFAC File Offset: 0x000291AC
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			DataTable dataTable = (DataTable)this.ViewState["dtSource"];
			int index = Convert.ToInt32(e.CommandArgument);
			if (e.CommandName == "btnDelete")
			{
				string g = this.gvInfo.DataKeys[index][0].ToString();
				if (this.bllSend.Delete(new Guid(g)))
				{
					this.BindData();
					return;
				}
				MessageBox.Show(this, "删除出错！");
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0002B030 File Offset: 0x00029230
		protected void gvInfo_RowCreated(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lbtnDelete");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.Attributes.Add("onclick", "return confirm('该操作不可恢复！是否删除?');");
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0002B08F File Offset: 0x0002928F
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0002B098 File Offset: 0x00029298
		protected void S3_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.S3.SelectedValue != "")
			{
				this.BindData();
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0002B0B7 File Offset: 0x000292B7
		protected void ddlChildSchool_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.ddlChildSchool.SelectedValue != "")
			{
				this.BindData();
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0002B0D8 File Offset: 0x000292D8
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				if (dataRowView["TeacherNo"] != null)
				{
					Label label = (Label)e.Row.FindControl("lblTname");
					YunEdu.Model.UserInfos modelByUserNo = this.bllUserInfos.GetModelByUserNo(dataRowView["TeacherNo"].ToString());
					if (modelByUserNo != null)
					{
						label.Text = modelByUserNo.TName;
					}
				}
				if (dataRowView["GradeId"] != null)
				{
					Label label2 = (Label)e.Row.FindControl("lblArea");
					if (label2 != null && label2.Text == Guid.Empty.ToString())
					{
						label2.Text = "全校";
						return;
					}
					if (label2 != null && label2.Text != "")
					{
						label2.Text = this.bllGrade.GetModel(new Guid(label2.Text)).GradeName;
					}
				}
			}
		}

		// Token: 0x0400047D RID: 1149
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400047E RID: 1150
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400047F RID: 1151
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000480 RID: 1152
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000481 RID: 1153
		private YunEdu.BLL.Cards_SendConfig bllSend = new YunEdu.BLL.Cards_SendConfig();

		// Token: 0x04000482 RID: 1154
		private YunEdu.Model.Cards_SendConfig modelSend = new YunEdu.Model.Cards_SendConfig();

		// Token: 0x04000483 RID: 1155
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000484 RID: 1156
		protected HtmlForm form1;

		// Token: 0x04000485 RID: 1157
		protected HiddenField hidSchoolId;

		// Token: 0x04000486 RID: 1158
		protected HiddenField hidGradeId;

		// Token: 0x04000487 RID: 1159
		protected DropDownList S1;

		// Token: 0x04000488 RID: 1160
		protected DropDownList S2;

		// Token: 0x04000489 RID: 1161
		protected DropDownList S3;

		// Token: 0x0400048A RID: 1162
		protected DropDownList ddlChildSchool;

		// Token: 0x0400048B RID: 1163
		protected CustomValidator CustomValidator2;

		// Token: 0x0400048C RID: 1164
		protected DropDownList ddlGrade;

		// Token: 0x0400048D RID: 1165
		protected CheckBox rbIsSS;

		// Token: 0x0400048E RID: 1166
		protected CheckBox rbIsDM;

		// Token: 0x0400048F RID: 1167
		protected TextBox txtTName;

		// Token: 0x04000490 RID: 1168
		protected Button btnAdd;

		// Token: 0x04000491 RID: 1169
		protected HiddenField hidTeacherNo;

		// Token: 0x04000492 RID: 1170
		protected GridView gvInfo;
	}
}

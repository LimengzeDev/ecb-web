using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000021 RID: 33
	public class user_search : AdminCommonJC
	{
		// Token: 0x060000BA RID: 186 RVA: 0x0000A8E0 File Offset: 0x00008AE0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class1.UserId = base.UserId;
				this.Area_Class1.RoleLevel = base.RoleLevel;
				this.Area_Class1.UserName = base.UserName;
			}
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000A940 File Offset: 0x00008B40
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			YunEdu.BLL.JC_Subjects jc_Subjects = new YunEdu.BLL.JC_Subjects();
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			YunEdu.BLL.JC_FamilyInfos jc_FamilyInfos = new YunEdu.BLL.JC_FamilyInfos();
			YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
			this.gvTeacher.Visible = false;
			this.gvStudents.Visible = false;
			this.tabTeacher.Style["display"] = "none";
			this.tabStudent.Style["display"] = "none";
			this.tabStudent.Attributes["class"] = "";
			this.tabContentStudent.Style["display"] = "none";
			this.lblStudentTips.Text = "";
			this.lblTeacherTips.Text = "";
			int num = 0;
			int num2 = 0;
			bool flag = false;
			Guid empty = Guid.Empty;
			if (!string.IsNullOrEmpty(this.txtTeacherCount.Text))
			{
				int.TryParse(this.txtTeacherCount.Text, out num);
			}
			if (!string.IsNullOrEmpty(this.txtStudentCount.Text))
			{
				int.TryParse(this.txtStudentCount.Text, out num2);
			}
			empty = new Guid(this.Area_Class1.ClassId);
			YunEdu.Model.JC_ClassInfos model = jc_ClassInfos.GetModel(empty);
			if (model == null)
			{
				return;
			}
			if (num > 0)
			{
				flag = true;
				DataTable dataTable = jc_Subjects.GetSubjects(num, int.Parse(model.SchoolId), model.GradeId, model.ID).Tables[0];
				num = dataTable.Rows.Count;
				this.lblTeacherTips.Text = "共找到" + num + "个账号";
				if (num > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataRow["DPassword"] != null && dataRow["DPassword"].ToString() != "")
						{
							dataRow["DPassword"] = DESEncrypt.Decrypt(dataRow["DPassword"].ToString(), "t@oZh1#888~");
						}
					}
				}
				this.gvTeacher.DataSource = dataTable;
				this.gvTeacher.DataBind();
				this.gvTeacher.Visible = true;
				this.tabTeacher.Style["display"] = "inline-block";
			}
			if (num2 > 0)
			{
				DataTable dataTable2 = jc_StudentInfos.GetListHavingParent(num2, model.ID).Tables[0];
				num2 = dataTable2.Rows.Count;
				if (num2 > 0)
				{
					dataTable2.Columns.AddRange(new DataColumn[]
					{
						new DataColumn("FamilyName"),
						new DataColumn("FamilyUserId"),
						new DataColumn("FamilyUserName"),
						new DataColumn("FamilyDPassword")
					});
					foreach (object obj2 in dataTable2.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						if (dataRow2["DPassword"] != null && dataRow2["DPassword"].ToString() != "")
						{
							dataRow2["DPassword"] = DESEncrypt.Decrypt(dataRow2["DPassword"].ToString(), "t@oZh1#888~");
						}
						DataTable dataTable3 = jc_FamilyInfos.GetListByStudentId(new Guid(dataRow2["UserId"].ToString())).Tables[0];
						if (dataTable3.Rows.Count > 0)
						{
							dataRow2["FamilyName"] = dataTable3.Rows[0]["Name"];
							dataRow2["FamilyUserId"] = dataTable3.Rows[0]["UserId"];
							dataRow2["FamilyUserName"] = dataTable3.Rows[0]["UserName"];
							if (dataTable3.Rows[0]["DPassword"] != null && dataTable3.Rows[0]["DPassword"].ToString() != "")
							{
								dataRow2["FamilyDPassword"] = DESEncrypt.Decrypt(dataTable3.Rows[0]["DPassword"].ToString(), "t@oZh1#888~");
							}
						}
					}
				}
				this.lblStudentTips.Text = "共找到" + num2 + "个账号";
				this.gvStudents.DataSource = dataTable2;
				this.gvStudents.DataBind();
				this.gvStudents.Visible = true;
				this.tabStudent.Style["display"] = "inline-block";
				if (!flag)
				{
					this.tabStudent.Attributes["class"] = "on";
					this.tabContentStudent.Style["display"] = "block";
				}
			}
			this.pnlSearch.Style["display"] = "none";
			this.pnlResult.Style["display"] = "block";
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000AEF4 File Offset: 0x000090F4
		protected void btnResetPwd_Click(object sender, EventArgs e)
		{
			string text = "123456";
			YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			foreach (object obj in this.gvTeacher.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					string g = this.gvTeacher.DataKeys[gridViewRow.RowIndex][0].ToString();
					string username = this.gvTeacher.DataKeys[gridViewRow.RowIndex][1].ToString();
					if (aspnet_Users.ResetPassword(username, text))
					{
						YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(g));
						if (model != null)
						{
							this.gvTeacher.Rows[gridViewRow.RowIndex].Cells[3].Text = text;
							model.DPassword = DESEncrypt.Encrypt(text, "t@oZh1#888~");
							aspnet_Membership.Update(model);
						}
					}
				}
			}
			foreach (object obj2 in this.gvStudents.Rows)
			{
				GridViewRow gridViewRow2 = (GridViewRow)obj2;
				CheckBox checkBox2 = (CheckBox)gridViewRow2.FindControl("chkItem2");
				if (checkBox2 != null && checkBox2.Checked)
				{
					string g2 = this.gvStudents.DataKeys[gridViewRow2.RowIndex][0].ToString();
					string username2 = this.gvStudents.DataKeys[gridViewRow2.RowIndex][1].ToString();
					string g3 = this.gvStudents.DataKeys[gridViewRow2.RowIndex][2].ToString();
					string username3 = this.gvStudents.DataKeys[gridViewRow2.RowIndex][3].ToString();
					if (aspnet_Users.ResetPassword(username2, text))
					{
						YunEdu.Model.aspnet_Membership model2 = aspnet_Membership.GetModel(new Guid(g2));
						if (model2 != null)
						{
							this.gvStudents.Rows[gridViewRow2.RowIndex].Cells[3].Text = text;
							model2.DPassword = DESEncrypt.Encrypt(text, "t@oZh1#888~");
							aspnet_Membership.Update(model2);
						}
					}
					if (aspnet_Users.ResetPassword(username3, text))
					{
						YunEdu.Model.aspnet_Membership model3 = aspnet_Membership.GetModel(new Guid(g3));
						if (model3 != null)
						{
							this.gvStudents.Rows[gridViewRow2.RowIndex].Cells[6].Text = text;
							model3.DPassword = DESEncrypt.Encrypt(text, "t@oZh1#888~");
							aspnet_Membership.Update(model3);
						}
					}
				}
			}
			MessageBox.ResponseScript(this, "layer.msg('重置成功！')");
		}

		// Token: 0x040001FD RID: 509
		protected HtmlForm form1;

		// Token: 0x040001FE RID: 510
		protected Panel pnlSearch;

		// Token: 0x040001FF RID: 511
		protected Area_Class Area_Class1;

		// Token: 0x04000200 RID: 512
		protected TextBox txtTeacherCount;

		// Token: 0x04000201 RID: 513
		protected TextBox txtStudentCount;

		// Token: 0x04000202 RID: 514
		protected Button btnSubmit;

		// Token: 0x04000203 RID: 515
		protected Panel pnlResult;

		// Token: 0x04000204 RID: 516
		protected HtmlGenericControl tabTeacher;

		// Token: 0x04000205 RID: 517
		protected HtmlGenericControl tabStudent;

		// Token: 0x04000206 RID: 518
		protected HtmlGenericControl tabContentTeacher;

		// Token: 0x04000207 RID: 519
		protected Label lblTeacherTips;

		// Token: 0x04000208 RID: 520
		protected GridView gvTeacher;

		// Token: 0x04000209 RID: 521
		protected HtmlGenericControl tabContentStudent;

		// Token: 0x0400020A RID: 522
		protected Label lblStudentTips;

		// Token: 0x0400020B RID: 523
		protected GridView gvStudents;

		// Token: 0x0400020C RID: 524
		protected Button btnResetPwd;
	}
}

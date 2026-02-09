using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000065 RID: 101
	public class ecb_student_introduce_edit : AdminCommonJC
	{
		// Token: 0x06000285 RID: 645 RVA: 0x0002FD80 File Offset: 0x0002DF80
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				bool flag2 = base.RoleLevel.Contains(7.ToString());
				if (flag2)
				{
					this._studentId = new Guid(base.UserId);
				}
				else
				{
					bool flag3 = base.RoleLevel.Contains(8.ToString());
					if (flag3)
					{
						YunEdu.Model.JC_FamilyInfos modelByUserId = new YunEdu.BLL.JC_FamilyInfos().GetModelByUserId(base.UserId);
						bool flag4 = modelByUserId != null;
						if (flag4)
						{
							DataTable dataTable = new YunEdu.BLL.JC_StudentInfos().GetList(string.Concat(new string[]
							{
								"ID IN (SELECT StudentId FROM dbo.JC_StudentFamily WHERE  FamilyId='",
								modelByUserId.ID.ToString(),
								"') and ColumnId=",
								base.modelAreaUser.ColumnID.ToString(),
								" ORDER BY StudentName"
							})).Tables[0];
							bool flag5 = dataTable.Rows.Count > 0;
							if (flag5)
							{
								this.ddlChilden.Style.Add("display", "inline-block");
								foreach (object obj in dataTable.Rows)
								{
									DataRow dataRow = (DataRow)obj;
									this.ddlChilden.Items.Add(new ListItem(dataRow["StudentName"].ToString(), dataRow["ID"].ToString()));
								}
								this._studentId = new Guid(this.ddlChilden.SelectedValue);
								this.show();
							}
						}
						this.trChilden.Style.Add("display", "table-row;");
					}
					else
					{
						this.container1.Style.Add("display", "block");
						this.container.Style.Add("display", "none");
					}
				}
				this.show();
			}
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0002FFB0 File Offset: 0x0002E1B0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			bool flag = base.RoleLevel.Contains(7.ToString());
			if (flag)
			{
				this._studentId = new Guid(base.UserId);
			}
			else
			{
				bool flag2 = base.RoleLevel.Contains(8.ToString()) && this.ddlChilden.Items.Count > 0;
				if (flag2)
				{
					this._studentId = new Guid(this.ddlChilden.SelectedValue);
				}
			}
			this.model_jc_student = this.bll_jc_student.GetModel(this._studentId);
			bool flag3 = this.model_jc_student != null;
			if (flag3)
			{
				this.model_jc_student.SelfIntroduction = StringHelper.FilterIllegalWords(this.txtIntroduction.InnerText);
				this.model_jc_student.Hobby = StringHelper.FilterIllegalWords(this.hidHobbyGroup.Value);
				this.model_jc_student.Motto = StringHelper.FilterIllegalWords(this.txtMotto.InnerText);
				bool flag4 = this.bll_jc_student.Update(this.model_jc_student);
				if (flag4)
				{
					MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "showMessage('false','添加失败！没有学生信息',0)");
			}
		}

		// Token: 0x06000287 RID: 647 RVA: 0x000300F8 File Offset: 0x0002E2F8
		private void show()
		{
			this.model_jc_student = this.bll_jc_student.GetModel(this._studentId);
			bool flag = this.model_jc_student != null && (!string.IsNullOrEmpty(this.model_jc_student.Motto) || !string.IsNullOrEmpty(this.model_jc_student.SelfIntroduction) || !string.IsNullOrEmpty(this.model_jc_student.Hobby));
			if (flag)
			{
				this.txtIntroduction.InnerText = this.model_jc_student.SelfIntroduction;
				this.hidHobbyGroup.Value = this.model_jc_student.Hobby;
				this.txtMotto.InnerText = this.model_jc_student.Motto;
			}
		}

		// Token: 0x04000543 RID: 1347
		private YunEdu.Model.JC_StudentInfos model_jc_student = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000544 RID: 1348
		private YunEdu.BLL.JC_StudentInfos bll_jc_student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000545 RID: 1349
		private Guid _studentId = Guid.Empty;

		// Token: 0x04000546 RID: 1350
		protected HtmlForm form1;

		// Token: 0x04000547 RID: 1351
		protected HtmlGenericControl container;

		// Token: 0x04000548 RID: 1352
		protected HtmlTableRow trChilden;

		// Token: 0x04000549 RID: 1353
		protected DropDownList ddlChilden;

		// Token: 0x0400054A RID: 1354
		protected HtmlTextArea txtIntroduction;

		// Token: 0x0400054B RID: 1355
		protected TextBox txtHobby;

		// Token: 0x0400054C RID: 1356
		protected HiddenField hidHobbyGroup;

		// Token: 0x0400054D RID: 1357
		protected HtmlTextArea txtMotto;

		// Token: 0x0400054E RID: 1358
		protected Button btnSubmit;

		// Token: 0x0400054F RID: 1359
		protected HtmlGenericControl container1;
	}
}

using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WJDC.BLL;
using WJDC.Common;
using WJDC.Model;
using YunEdu.Authority;
using YunEdu.Model;

namespace WJDC.Web.WJDC
{
	// Token: 0x0200000D RID: 13
	public class WJDC_Surveys_Edit : AdminCommonJC
	{
		// Token: 0x0600005F RID: 95 RVA: 0x00009910 File Offset: 0x00007B10
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.ID);
			}
			if (!base.IsPostBack)
			{
				CommonEnum.RadioButtonList(this.rbtnListViewType, typeof(CommonEnum.ViewType));
				CommonEnum.CheckBoxList(this.chklRoelObjects, typeof(CommonEnum.RoelObjects));
				if (base.modelAreaUser.ColumnDepth > 3)
				{
					this.trAnonymity.Visible = true;
				}
				this.Show();
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000099C0 File Offset: 0x00007BC0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (this.RadioButtonList1.SelectedValue == "false")
			{
				if (string.IsNullOrEmpty(this.chklRoelObjects.SelectedValue.Trim()))
				{
					MessageBox.Show(this, "请选择参与角色");
					return;
				}
			}
			if (string.IsNullOrEmpty(this.txtTitle.Text.Trim()))
			{
				MessageBox.Show(this, "问卷名称不能为空");
			}
			else
			{
				if (this.ID != Guid.Empty)
				{
					StringBuilder stringBuilder = new StringBuilder();
					this.model_Surveys.Id = this.ID;
					this.model_Surveys.Title = this.txtTitle.Text.Trim();
					this.model_Surveys.Memo = this.txtMemo.Text.Trim();
					this.model_Surveys.ViewType = new int?(Convert.ToInt32(this.rbtnListViewType.SelectedValue));
					foreach (object obj in this.chklRoelObjects.Items)
					{
						ListItem listItem = (ListItem)obj;
						if (listItem.Selected)
						{
							if (string.IsNullOrEmpty(stringBuilder.ToString()))
							{
								stringBuilder.Append(listItem.Value);
							}
							else
							{
								stringBuilder.Append("," + listItem.Value);
							}
						}
					}
					this.model_Surveys.RoelObjects = stringBuilder.ToString();
					this.model_Surveys.StartDate = Convert.ToDateTime(this.txtStartIndate.Text.Trim());
					this.model_Surveys.EndDate = Convert.ToDateTime(this.txtEndIndate.Text.Trim());
					if (this.RadioButtonList1.SelectedValue == "true")
					{
						this.model_Surveys.IsAnonymity = true;
					}
					else
					{
						this.model_Surveys.IsAnonymity = false;
					}
					this.model_Surveys.CreateDate = new DateTime?(DateTime.Now);
					this.model_Surveys.CreateUserId = new Guid(base.UserId);
					this.model_Surveys.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.model_Surveys.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_Surveys.AnswerNum = int.Parse(this.txtNum.Text);
					JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
					this.model_Surveys.TermId = jc_TermInfos.ID;
					this.model_Surveys.SchoolYear = jc_TermInfos.SchoolYear;
					if (this.bll_Surveys.Update(this.model_Surveys))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('修改成功！');CloseBox(1);</script>");
					}
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					this.model_Surveys.Title = this.txtTitle.Text.Trim();
					this.model_Surveys.Memo = this.txtMemo.Text.Trim();
					this.model_Surveys.ViewType = new int?(Convert.ToInt32(this.rbtnListViewType.SelectedValue));
					foreach (object obj2 in this.chklRoelObjects.Items)
					{
						ListItem listItem = (ListItem)obj2;
						if (listItem.Selected)
						{
							if (string.IsNullOrEmpty(stringBuilder.ToString()))
							{
								stringBuilder.Append(listItem.Value);
							}
							else
							{
								stringBuilder.Append("," + listItem.Value);
							}
						}
					}
					this.model_Surveys.RoelObjects = stringBuilder.ToString();
					this.model_Surveys.StartDate = Convert.ToDateTime(this.txtStartIndate.Text.Trim());
					this.model_Surveys.EndDate = Convert.ToDateTime(this.txtEndIndate.Text.Trim());
					if (this.RadioButtonList1.SelectedValue == "true")
					{
						this.model_Surveys.IsAnonymity = true;
					}
					else
					{
						this.model_Surveys.IsAnonymity = false;
					}
					this.model_Surveys.CreateDate = new DateTime?(DateTime.Now);
					this.model_Surveys.CreateUserId = new Guid(base.UserId);
					this.model_Surveys.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.model_Surveys.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_Surveys.AnswerNum = int.Parse(this.txtNum.Text);
					JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
					this.model_Surveys.TermId = jc_TermInfos.ID;
					this.model_Surveys.SchoolYear = jc_TermInfos.SchoolYear;
					if (this.bll_Surveys.Add(this.model_Surveys))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('添加成功！');CloseBox(1);</script>");
					}
				}
				this.Delete();
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00009F9C File Offset: 0x0000819C
		private void Show()
		{
			this.model_Surveys = this.bll_Surveys.GetModel(this.ID);
			if (this.model_Surveys != null)
			{
				this.txtTitle.Text = this.model_Surveys.Title;
				this.txtMemo.Text = this.model_Surveys.Memo;
				this.rbtnListViewType.SelectedValue = this.model_Surveys.ViewType.ToString();
				this.chklRoelObjects.Enabled = false;
				this.RadioButtonList1.Enabled = false;
				string text = this.model_Surveys.RoelObjects.ToString();
				string[] array = null;
				array = text.Split(new char[]
				{
					','
				});
				for (int i = 0; i < array.Length; i++)
				{
					foreach (object obj in this.chklRoelObjects.Items)
					{
						ListItem listItem = (ListItem)obj;
						if (listItem.Value == array[i])
						{
							listItem.Selected = true;
						}
					}
				}
				this.txtStartIndate.Text = this.model_Surveys.StartDate.ToString();
				this.txtEndIndate.Text = this.model_Surveys.EndDate.ToString();
				this.txtNum.Text = this.model_Surveys.AnswerNum.ToString();
				if (this.model_Surveys.IsAnonymity)
				{
					this.RadioButtonList1.SelectedValue = "true";
				}
				else
				{
					this.RadioButtonList1.SelectedValue = "false";
					this.trNum.Visible = true;
					this.trRole.Visible = true;
				}
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000A1CC File Offset: 0x000083CC
		private void Delete()
		{
			WJDC.BLL.WJDC_RangeUsers wjdc_RangeUsers = new WJDC.BLL.WJDC_RangeUsers();
			foreach (object obj in this.chklRoelObjects.Items)
			{
				ListItem listItem = (ListItem)obj;
				if (!listItem.Selected)
				{
					if (listItem.Value == "7")
					{
						StringBuilder stringBuilder = new StringBuilder();
						DataTable dataTable = GetRecordByPageOrder.GetModel("WJDC_RangeUsers inner join JC_StudentInfos on JC_StudentInfos.ID=WJDC_RangeUsers.UserId", " WJDC_RangeUsers.Id ", "SuerveryId='" + this.ID + "'", null).Tables[0];
						foreach (object obj2 in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							if (string.IsNullOrEmpty(stringBuilder.ToString()))
							{
								stringBuilder.Append("'" + dataRow["Id"] + "'");
							}
							else
							{
								stringBuilder.Append(",'" + dataRow["Id"] + "'");
							}
						}
						if (!string.IsNullOrEmpty(stringBuilder.ToString()))
						{
							wjdc_RangeUsers.DeleteList(stringBuilder.ToString());
						}
					}
					else if (listItem.Value == "6")
					{
						StringBuilder stringBuilder = new StringBuilder();
						DataTable dataTable = GetRecordByPageOrder.GetModel("WJDC_RangeUsers inner join UserInfos on UserInfos.UserID=WJDC_RangeUsers.UserId", " Id ", "SuerveryId='" + this.ID + "'", null).Tables[0];
						foreach (object obj3 in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj3;
							if (string.IsNullOrEmpty(stringBuilder.ToString()))
							{
								stringBuilder.Append("'" + dataRow["Id"] + "'");
							}
							else
							{
								stringBuilder.Append(",'" + dataRow["Id"] + "'");
							}
						}
						if (!string.IsNullOrEmpty(stringBuilder.ToString()))
						{
							wjdc_RangeUsers.DeleteList(stringBuilder.ToString());
						}
					}
				}
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000A4E4 File Offset: 0x000086E4
		protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.RadioButtonList1.SelectedValue == "false")
			{
				this.trRole.Visible = (this.trNum.Visible = true);
			}
			else
			{
				this.trRole.Visible = (this.trNum.Visible = false);
				this.txtNum.Text = "1";
			}
		}

		// Token: 0x04000088 RID: 136
		private WJDC.BLL.WJDC_Surveys bll_Surveys = new WJDC.BLL.WJDC_Surveys();

		// Token: 0x04000089 RID: 137
		private WJDC.Model.WJDC_Surveys model_Surveys = new WJDC.Model.WJDC_Surveys();

		// Token: 0x0400008A RID: 138
		private new Guid ID = Guid.Empty;

		// Token: 0x0400008B RID: 139
		protected HtmlForm form1;

		// Token: 0x0400008C RID: 140
		protected TextBox txtTitle;

		// Token: 0x0400008D RID: 141
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x0400008E RID: 142
		protected TextBox txtMemo;

		// Token: 0x0400008F RID: 143
		protected RadioButtonList rbtnListViewType;

		// Token: 0x04000090 RID: 144
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04000091 RID: 145
		protected TextBox txtStartIndate;

		// Token: 0x04000092 RID: 146
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000093 RID: 147
		protected TextBox txtEndIndate;

		// Token: 0x04000094 RID: 148
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000095 RID: 149
		protected HtmlTableRow trAnonymity;

		// Token: 0x04000096 RID: 150
		protected RadioButtonList RadioButtonList1;

		// Token: 0x04000097 RID: 151
		protected RequiredFieldValidator RequiredFieldValidator5;

		// Token: 0x04000098 RID: 152
		protected HtmlTableRow trRole;

		// Token: 0x04000099 RID: 153
		protected CheckBoxList chklRoelObjects;

		// Token: 0x0400009A RID: 154
		protected HtmlTableRow trNum;

		// Token: 0x0400009B RID: 155
		protected TextBox txtNum;

		// Token: 0x0400009C RID: 156
		protected CustomValidator CustomValidator1;

		// Token: 0x0400009D RID: 157
		protected Button btnSubmit;
	}
}

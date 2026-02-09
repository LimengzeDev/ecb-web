using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.kq_manage
{
	// Token: 0x020001BF RID: 447
	public class KQ_Configs_edit : AdminCommonJC
	{
		// Token: 0x06000CFA RID: 3322 RVA: 0x0011A968 File Offset: 0x00118B68
		protected void Page_Load(object sender, EventArgs e)
		{
			this._act = base.Request.QueryString["act"];
			this._id = base.Request.QueryString["id"];
			if (!base.IsPostBack)
			{
				this.BindTimeSection();
				this.BindDepts();
				if (!string.IsNullOrEmpty(this._id))
				{
					this.ShowInfo(this._id);
				}
			}
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x0011A9D8 File Offset: 0x00118BD8
		private void ShowInfo(string id)
		{
			YunEdu.Model.KQ_Configs model = this.bllKQ_Config.GetModel(new Guid(id));
			YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
			if (model != null)
			{
				this.txtConfigName.Text = model.ConfigName;
				this.txtStartTime.Text = model.StartTime.Value.ToShortTimeString();
				this.txtEndTime.Text = model.EndTime.Value.ToShortTimeString();
				this.ddlTimeSection.SelectedValue = model.TimeSection.ToString();
				this.lblWeek.Text = this.GetWeekName(model.WeekId.ToString());
				this.lblWeek.Visible = true;
				this.cblWeeks.Visible = false;
				if (model.DeptId != null && !string.IsNullOrEmpty(model.DeptId.ToString()))
				{
					this.ddlDepts.SelectedValue = model.DeptId.ToString();
					this.ddlDepts.Enabled = false;
				}
				else
				{
					this.tr_depts.Visible = false;
				}
				if (!string.IsNullOrEmpty(model.UserId.ToString()) && model.UserId != Guid.Empty)
				{
					this.lblName.Text = aspnet_Users.GetCName(model.UserId);
					this.lblName.Visible = true;
					this.cblUsers.Visible = false;
				}
				else
				{
					this.SelectUsers.Visible = false;
				}
				if (!this.SelectUsers.Visible && this.tr_depts.Visible)
				{
					this.td_Buttons.Attributes["class"] = "left_title_1";
				}
			}
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x0011ABBC File Offset: 0x00118DBC
		private string GetWeekName(string weekId)
		{
			string result = string.Empty;
			switch (weekId)
			{
			case "1":
				result = "星期一";
				break;
			case "2":
				result = "星期二";
				break;
			case "3":
				result = "星期三";
				break;
			case "4":
				result = "星期四";
				break;
			case "5":
				result = "星期五";
				break;
			case "6":
				result = "星期六";
				break;
			case "7":
				result = "星期日";
				break;
			}
			return result;
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x0011ACB0 File Offset: 0x00118EB0
		private void BindTimeSection()
		{
			DataSet list = this.bllDicts.GetList("DictTypeId=70");
			this.ddlTimeSection.DataTextField = "DictText";
			this.ddlTimeSection.DataValueField = "DictValue";
			this.ddlTimeSection.DataSource = list.Tables[0];
			this.ddlTimeSection.DataBind();
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x0011AD10 File Offset: 0x00118F10
		private void BindDepts()
		{
			GetRecordByPageOrder.BindDropDownList(this.ddlDepts, null, "", "DeptName", "ID", "请选择", "");
			string str;
			if (base.modelAreaUser.IsSub != null && base.modelAreaUser.IsSub.Value == 1)
			{
				str = base.modelAreaUser.ParentID.ToString();
			}
			else
			{
				str = base.modelAreaUser.ColumnID.ToString();
			}
			string strWhere = "ColumnId=" + str;
			DataSet list = this.bllDept.GetList(0, strWhere, "OrderId");
			if (list != null && list.Tables.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlDepts, list.Tables[0], "", "DeptName", "ID", "请选择", "");
			}
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x0011AE00 File Offset: 0x00119000
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x0011AE0C File Offset: 0x0011900C
		protected void btnSave_Click(object sender, EventArgs e)
		{
			YunEdu.Model.KQ_Configs kq_Configs = new YunEdu.Model.KQ_Configs();
			if (this._act == CodeTable.ActionType.Edit.ToString())
			{
				kq_Configs = this.bllKQ_Config.GetModel(new Guid(this._id));
			}
			else
			{
				kq_Configs.ColumnId = new int?(base.modelAreaUser.ColumnID);
				kq_Configs.ColumnPath = base.modelAreaUser.ColumnPath;
			}
			kq_Configs.ConfigName = this.txtConfigName.Text;
			kq_Configs.StartTime = new DateTime?(DateTime.Parse(this.txtStartTime.Text));
			kq_Configs.EndTime = new DateTime?(DateTime.Parse(this.txtEndTime.Text));
			kq_Configs.TimeSection = new int?(int.Parse(this.ddlTimeSection.SelectedValue));
			DateTime now = DateTime.Now;
			if (!string.IsNullOrEmpty(this.ddlDepts.SelectedValue))
			{
				int num = int.Parse(this.ddlDepts.SelectedValue);
				YunEdu.Model.JC_Department model = this.bllDept.GetModel(num);
				string deptPath = string.Empty;
				if (model != null)
				{
					deptPath = model.DeptPath;
				}
				kq_Configs.DeptId = new int?(num);
				kq_Configs.DeptPath = deptPath;
			}
			int num2 = 0;
			if (this._act == CodeTable.ActionType.Add.ToString())
			{
				kq_Configs.CreateUserId = new Guid(base.UserId);
				kq_Configs.CreateTime = new DateTime?(now);
				int num3 = 0;
				for (int i = 0; i < this.cblUsers.Items.Count; i++)
				{
					if (this.cblUsers.Items[i].Selected)
					{
						num3++;
						kq_Configs.UserId = new Guid(this.cblUsers.Items[i].Value);
						for (int j = 0; j < this.cblWeeks.Items.Count; j++)
						{
							if (this.cblWeeks.Items[j].Selected)
							{
								kq_Configs.WeekId = new int?(int.Parse(this.cblWeeks.Items[j].Value));
								if (!this.bllKQ_Config.Add(kq_Configs))
								{
									num2++;
								}
							}
						}
					}
				}
				if (num3 == 0)
				{
					kq_Configs.UserId = Guid.Empty;
					for (int k = 0; k < this.cblWeeks.Items.Count; k++)
					{
						if (this.cblWeeks.Items[k].Selected)
						{
							kq_Configs.WeekId = new int?(int.Parse(this.cblWeeks.Items[k].Value));
							if (!this.bllKQ_Config.Add(kq_Configs))
							{
								num2++;
							}
						}
					}
				}
			}
			else if (this._act == CodeTable.ActionType.Edit.ToString() && !this.bllKQ_Config.Update(kq_Configs))
			{
				num2++;
			}
			if (num2 > 0)
			{
				MessageBox.Show(this, "保存失败！");
				return;
			}
			MessageBox.Show(this, "保存成功！");
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>closeEdit('1');</script>");
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x0011B13C File Offset: 0x0011933C
		protected void ddlDepts_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.ddlDepts.SelectedValue))
			{
				DataSet usersByDeptId = this.bllKQ_Config.GetUsersByDeptId(this.ddlDepts.SelectedValue);
				if (usersByDeptId != null && usersByDeptId.Tables.Count > 0 && usersByDeptId.Tables[0].Rows.Count > 0)
				{
					GetRecordByPageOrder.BindCheckBoxList(this.cblUsers, usersByDeptId.Tables[0], "", "CName", "UserId", "请选择", "");
					this.lblTips.Text = "";
					this.lblTips.Visible = false;
					return;
				}
				GetRecordByPageOrder.BindCheckBoxList(this.cblUsers, null, "", "CName", "UserId", "请选择", "");
				this.lblTips.Text = "该部门没有用户！";
				this.lblTips.Visible = true;
			}
		}

		// Token: 0x04001C00 RID: 7168
		private YunEdu.BLL.KQ_Configs bllKQ_Config = new YunEdu.BLL.KQ_Configs();

		// Token: 0x04001C01 RID: 7169
		private YunEdu.BLL.JC_Department bllDept = new YunEdu.BLL.JC_Department();

		// Token: 0x04001C02 RID: 7170
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001C03 RID: 7171
		private YunEdu.BLL.Site_Dictionary bllDicts = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04001C04 RID: 7172
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x04001C05 RID: 7173
		private string _id = string.Empty;

		// Token: 0x04001C06 RID: 7174
		protected HtmlForm form1;

		// Token: 0x04001C07 RID: 7175
		protected TextBox txtConfigName;

		// Token: 0x04001C08 RID: 7176
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04001C09 RID: 7177
		protected TextBox txtStartTime;

		// Token: 0x04001C0A RID: 7178
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04001C0B RID: 7179
		protected TextBox txtEndTime;

		// Token: 0x04001C0C RID: 7180
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04001C0D RID: 7181
		protected DropDownList ddlTimeSection;

		// Token: 0x04001C0E RID: 7182
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04001C0F RID: 7183
		protected CheckBoxList cblWeeks;

		// Token: 0x04001C10 RID: 7184
		protected Label lblWeek;

		// Token: 0x04001C11 RID: 7185
		protected HtmlTableRow tr_depts;

		// Token: 0x04001C12 RID: 7186
		protected DropDownList ddlDepts;

		// Token: 0x04001C13 RID: 7187
		protected HtmlTableRow SelectUsers;

		// Token: 0x04001C14 RID: 7188
		protected Label lblInfo;

		// Token: 0x04001C15 RID: 7189
		protected CheckBoxList cblUsers;

		// Token: 0x04001C16 RID: 7190
		protected Label lblName;

		// Token: 0x04001C17 RID: 7191
		protected Label lblTips;

		// Token: 0x04001C18 RID: 7192
		protected HtmlTableCell td_Buttons;

		// Token: 0x04001C19 RID: 7193
		protected Button btnSave;

		// Token: 0x04001C1A RID: 7194
		protected Button btnCancel;
	}
}

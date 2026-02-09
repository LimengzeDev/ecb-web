using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Leave.BLL;
using Leave.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace Leave.Web.TeacherLeave
{
	// Token: 0x02000009 RID: 9
	public class Leave_Flow_edit : AdminCommonJC
	{
		// Token: 0x06000022 RID: 34 RVA: 0x00005854 File Offset: 0x00003A54
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid.TryParse(base.Request.QueryString["flowId"], out this.FlowId);
			this.FlowlistId = base.Request.QueryString["flowcode"];
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000058B4 File Offset: 0x00003AB4
		private void Bind()
		{
			Leave.Model.Leave_Flow model = this.bllFlow.GetModel(this.FlowId);
			if (model != null)
			{
				this.txtName.Text = model.Name;
			}
			if (this.FlowlistId == "0")
			{
				this.trFlowGorup.Visible = (this.trRange.Visible = true);
				this.chklistRange.DataSource = this.bllDept.GetList(0, string.Concat(new object[]
				{
					"ColumnId=",
					base.modelAreaUser.ColumnID,
					" AND ParentId=0 AND ID NOT IN(SELECT DeptId FROM Leave_check_range WHERE ColumnId=JC_Department.ColumnId AND FlowGroupId!='",
					this.FlowId,
					"')"
				}), "ISNULL(OrderId,9999),OrderId");
				this.chklistRange.DataTextField = "DeptName";
				this.chklistRange.DataValueField = "ID";
				this.chklistRange.DataBind();
				foreach (object obj in this.bllCheck_range.GetList("FlowGroupId='" + this.FlowId + "'").Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					ListItem listItem = this.chklistRange.Items.FindByValue(dataRow["DeptId"].ToString());
					if (listItem != null)
					{
						listItem.Selected = true;
					}
					else
					{
						this.bllCheck_range.Delete(new Guid(dataRow["Id"].ToString()));
					}
				}
			}
			else if (this.FlowlistId != "")
			{
				if (this.FlowlistId == "26")
				{
					this.trFlowType.Visible = true;
				}
				this.trFlow.Visible = (this.trApproved.Visible = true);
				Guid empty = Guid.Empty;
				Guid.TryParse(this.FlowlistId, out empty);
				Leave.Model.Leave_Flow_list model2 = this.bllFlow_list.GetModel(empty);
				if (model2 != null)
				{
					this.txtFlowName.Text = model2.FlowName;
					StringBuilder stringBuilder = new StringBuilder();
					DataTable dataTable = new Leave.BLL.Leave_check_user().GetList(string.Concat(new object[]
					{
						"FlowGroupId='",
						model2.FlowGroupId,
						"'AND FlowCode='",
						model2.FlowCode,
						"'"
					})).Tables[0];
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						YunEdu.Model.UserInfos modelByUserId = this.bllUserInfos.GetModelByUserId(new Guid(dataRow["CheckUserId"].ToString()));
						if (modelByUserId != null)
						{
							stringBuilder.Append(string.Concat(new string[]
							{
								"{\"name\":\"",
								modelByUserId.TName,
								"\",\"userno\":\"",
								modelByUserId.UserNo,
								"\"},"
							}));
						}
					}
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Remove(stringBuilder.Length - 1, 1);
					}
					MessageBox.ResponseScript(this, "check_user=[" + stringBuilder.ToString() + "];");
				}
			}
			else
			{
				this.btnSubmit.Visible = false;
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00005CE8 File Offset: 0x00003EE8
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			Leave.Model.Leave_Flow leave_Flow = this.bllFlow.GetModel(this.FlowId);
			if (this.FlowlistId == "0")
			{
				if (leave_Flow != null)
				{
					leave_Flow.Name = this.txtName.Text.Trim();
					leave_Flow.LastEditor = new Guid(base.UserId);
					leave_Flow.LastEditTime = new DateTime?(DateTime.Now);
					this.bllFlow.Update(leave_Flow);
					this.bllCheck_range.DeleteByFlow(leave_Flow.Id);
				}
				else
				{
					leave_Flow = new Leave.Model.Leave_Flow();
					leave_Flow.ColumnId = new int?(base.modelAreaUser.ColumnID);
					leave_Flow.ColumnPath = base.modelAreaUser.ColumnPath;
					leave_Flow.Name = this.txtName.Text.Trim();
					leave_Flow.CreateTime = new DateTime?(DateTime.Now);
					leave_Flow.LastEditor = new Guid(base.UserId);
					leave_Flow.Id = Guid.NewGuid();
					this.bllFlow.Add(leave_Flow);
				}
				foreach (object obj in this.chklistRange.Items)
				{
					ListItem listItem = (ListItem)obj;
					if (listItem.Selected)
					{
						YunEdu.Model.JC_Department model = this.bllDept.GetModel(int.Parse(listItem.Value));
						if (model != null)
						{
							Leave.Model.Leave_check_range leave_check_range = new Leave.Model.Leave_check_range();
							leave_check_range.ColumnId = new int?(base.modelAreaUser.ColumnID);
							leave_check_range.ColumnPath = base.modelAreaUser.ColumnPath;
							leave_check_range.FlowGroupId = leave_Flow.Id;
							leave_check_range.DeptId = listItem.Value;
							leave_check_range.DeptPath = model.DeptPath;
							leave_check_range.LastEditor = new Guid(base.UserId);
							leave_check_range.LastEditTime = new DateTime?(DateTime.Now);
							this.bllCheck_range.Add(leave_check_range);
						}
					}
				}
			}
			else
			{
				if (this.hidUserno.Value == "")
				{
					MessageBox.ResponseScript(this, "layer.msg('保存失败!请选择审核人');");
					return;
				}
				if (this.FlowlistId == "26")
				{
					if (this.rbtnlistType.SelectedValue == "2")
					{
						this.FlowlistId = "2";
					}
					else if (this.rbtnlistType.SelectedValue == "6")
					{
						if (this.bllFlow_list.GetRecordCount("FlowGroupId='" + leave_Flow.Id + "'AND FlowCode='601'") == 0)
						{
							Leave.Model.Leave_Flow_list leave_Flow_list = new Leave.Model.Leave_Flow_list();
							leave_Flow_list.ColumnId = leave_Flow.ColumnId;
							leave_Flow_list.ColumnPath = leave_Flow.ColumnPath;
							leave_Flow_list.FlowGroupId = leave_Flow.Id;
							leave_Flow_list.FlowName = this.txtFlowName.Text.Trim();
							leave_Flow_list.FlowCode = "601";
							leave_Flow_list.LastEditor = new Guid(base.UserId);
							leave_Flow_list.LastEditTime = new DateTime?(DateTime.Now);
							leave_Flow_list.Id = Guid.NewGuid();
							this.bllFlow_list.Add(leave_Flow_list);
							this.FlowlistId = leave_Flow_list.Id.ToString();
						}
					}
				}
				if (this.FlowlistId == "2")
				{
					this.FlowlistId = (this.bllFlow_list.GetMaxFlowCode(leave_Flow.Id) + 1).ToString();
					Leave.Model.Leave_Flow_list leave_Flow_list = new Leave.Model.Leave_Flow_list();
					leave_Flow_list.ColumnId = leave_Flow.ColumnId;
					leave_Flow_list.ColumnPath = leave_Flow.ColumnPath;
					leave_Flow_list.FlowGroupId = leave_Flow.Id;
					leave_Flow_list.FlowName = this.txtFlowName.Text.Trim();
					leave_Flow_list.FlowCode = this.FlowlistId;
					leave_Flow_list.LastEditor = new Guid(base.UserId);
					leave_Flow_list.LastEditTime = new DateTime?(DateTime.Now);
					leave_Flow_list.Id = Guid.NewGuid();
					this.bllFlow_list.Add(leave_Flow_list);
					this.FlowlistId = leave_Flow_list.Id.ToString();
				}
				if (!string.IsNullOrEmpty(this.FlowlistId))
				{
					Leave.Model.Leave_Flow_list leave_Flow_list = this.bllFlow_list.GetModel(new Guid(this.FlowlistId));
					if (leave_Flow_list != null)
					{
						if (leave_Flow_list.FlowName != this.txtFlowName.Text.Trim())
						{
							leave_Flow_list.FlowName = this.txtFlowName.Text.Trim();
							this.bllFlow_list.Update(leave_Flow_list);
						}
						this.bllCheck_user.Delete(leave_Flow_list.FlowGroupId, leave_Flow_list.FlowCode);
						Leave.Model.Leave_check_user leave_check_user = new Leave.Model.Leave_check_user();
						leave_check_user.ColumnId = leave_Flow.ColumnId;
						leave_check_user.ColumnPath = leave_Flow.ColumnPath;
						leave_check_user.FlowGroupId = leave_Flow.Id;
						leave_check_user.FlowCode = leave_Flow_list.FlowCode;
						leave_check_user.LastEditor = new Guid(base.UserId);
						leave_check_user.LastEditTime = new DateTime?(DateTime.Now);
						foreach (string userNo in this.hidUserno.Value.Split(new char[]
						{
							'|'
						}))
						{
							YunEdu.Model.UserInfos modelByUserNo = this.bllUserInfos.GetModelByUserNo(userNo);
							if (modelByUserNo != null)
							{
								leave_check_user.CheckUserId = modelByUserNo.UserID;
								this.bllCheck_user.Add(leave_check_user);
							}
						}
					}
				}
			}
			MessageBox.ResponseScript(this, "layer.alert('保存成功!',{title:'提示',closeBtn:0},function(index){Close(1);});");
		}

		// Token: 0x04000029 RID: 41
		private string FlowlistId = "";

		// Token: 0x0400002A RID: 42
		private Guid FlowId = Guid.Empty;

		// Token: 0x0400002B RID: 43
		private Leave.BLL.Leave_Flow bllFlow = new Leave.BLL.Leave_Flow();

		// Token: 0x0400002C RID: 44
		private Leave.BLL.Leave_check_range bllCheck_range = new Leave.BLL.Leave_check_range();

		// Token: 0x0400002D RID: 45
		private Leave.BLL.Leave_check_user bllCheck_user = new Leave.BLL.Leave_check_user();

		// Token: 0x0400002E RID: 46
		private Leave.BLL.Leave_Flow_list bllFlow_list = new Leave.BLL.Leave_Flow_list();

		// Token: 0x0400002F RID: 47
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000030 RID: 48
		private YunEdu.BLL.JC_Department bllDept = new YunEdu.BLL.JC_Department();

		// Token: 0x04000031 RID: 49
		protected HtmlForm form1;

		// Token: 0x04000032 RID: 50
		protected HtmlTableRow trFlowGorup;

		// Token: 0x04000033 RID: 51
		protected TextBox txtName;

		// Token: 0x04000034 RID: 52
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000035 RID: 53
		protected HtmlTableRow trRange;

		// Token: 0x04000036 RID: 54
		protected CheckBoxList chklistRange;

		// Token: 0x04000037 RID: 55
		protected CustomValidator CustomValidator1;

		// Token: 0x04000038 RID: 56
		protected HtmlTableRow trFlowType;

		// Token: 0x04000039 RID: 57
		protected RadioButtonList rbtnlistType;

		// Token: 0x0400003A RID: 58
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x0400003B RID: 59
		protected HtmlTableRow trFlow;

		// Token: 0x0400003C RID: 60
		protected TextBox txtFlowName;

		// Token: 0x0400003D RID: 61
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x0400003E RID: 62
		protected HtmlTableRow trApproved;

		// Token: 0x0400003F RID: 63
		protected CustomValidator CustomValidator2;

		// Token: 0x04000040 RID: 64
		protected HiddenField hidUserno;

		// Token: 0x04000041 RID: 65
		protected Button btnSubmit;
	}
}

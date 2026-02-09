using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Trip.BLL;
using Trip.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace Trip.Web.TeacherTrip
{
	// Token: 0x0200000A RID: 10
	public class Trip_Flow_edit : AdminCommonJC
	{
		// Token: 0x06000026 RID: 38 RVA: 0x00005C88 File Offset: 0x00003E88
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid.TryParse(base.Request.QueryString["flowId"], out this.FlowId);
			this.FlowlistId = base.Request.QueryString["flowcode"];
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00005CE8 File Offset: 0x00003EE8
		private void Bind()
		{
			Trip.Model.Trip_Flow model = this.bllFlow.GetModel(this.FlowId);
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
					" AND ParentId=0 AND ID NOT IN(SELECT DeptId FROM Trip_check_range WHERE ColumnId=JC_Department.ColumnId AND FlowGroupId!='",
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
				Trip.Model.Trip_Flow_list model2 = this.bllFlow_list.GetModel(empty);
				if (model2 != null)
				{
					this.txtFlowName.Text = model2.FlowName;
					StringBuilder stringBuilder = new StringBuilder();
					DataTable dataTable = new Trip.BLL.Trip_check_user().GetList(string.Concat(new object[]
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

		// Token: 0x06000028 RID: 40 RVA: 0x0000611C File Offset: 0x0000431C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			Trip.Model.Trip_Flow trip_Flow = this.bllFlow.GetModel(this.FlowId);
			if (this.FlowlistId == "0")
			{
				if (trip_Flow != null)
				{
					trip_Flow.Name = this.txtName.Text.Trim();
					trip_Flow.LastEditor = new Guid(base.UserId);
					trip_Flow.LastEditTime = new DateTime?(DateTime.Now);
					this.bllFlow.Update(trip_Flow);
					this.bllCheck_range.DeleteByFlow(trip_Flow.Id);
				}
				else
				{
					trip_Flow = new Trip.Model.Trip_Flow();
					trip_Flow.ColumnId = new int?(base.modelAreaUser.ColumnID);
					trip_Flow.ColumnPath = base.modelAreaUser.ColumnPath;
					trip_Flow.Name = this.txtName.Text.Trim();
					trip_Flow.CreateTime = new DateTime?(DateTime.Now);
					trip_Flow.LastEditor = new Guid(base.UserId);
					trip_Flow.Id = Guid.NewGuid();
					this.bllFlow.Add(trip_Flow);
				}
				foreach (object obj in this.chklistRange.Items)
				{
					ListItem listItem = (ListItem)obj;
					if (listItem.Selected)
					{
						YunEdu.Model.JC_Department model = this.bllDept.GetModel(int.Parse(listItem.Value));
						if (model != null)
						{
							Trip.Model.Trip_check_range trip_check_range = new Trip.Model.Trip_check_range();
							trip_check_range.ColumnId = new int?(base.modelAreaUser.ColumnID);
							trip_check_range.ColumnPath = base.modelAreaUser.ColumnPath;
							trip_check_range.FlowGroupId = trip_Flow.Id;
							trip_check_range.DeptId = listItem.Value;
							trip_check_range.DeptPath = model.DeptPath;
							trip_check_range.LastEditor = new Guid(base.UserId);
							trip_check_range.LastEditTime = new DateTime?(DateTime.Now);
							this.bllCheck_range.Add(trip_check_range);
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
						if (this.bllFlow_list.GetRecordCount("FlowGroupId='" + trip_Flow.Id + "'AND FlowCode='601'") == 0)
						{
							Trip.Model.Trip_Flow_list trip_Flow_list = new Trip.Model.Trip_Flow_list();
							trip_Flow_list.ColumnId = trip_Flow.ColumnId;
							trip_Flow_list.ColumnPath = trip_Flow.ColumnPath;
							trip_Flow_list.FlowGroupId = trip_Flow.Id;
							trip_Flow_list.FlowName = this.txtFlowName.Text.Trim();
							trip_Flow_list.FlowCode = "601";
							trip_Flow_list.LastEditor = new Guid(base.UserId);
							trip_Flow_list.LastEditTime = new DateTime?(DateTime.Now);
							trip_Flow_list.Id = Guid.NewGuid();
							this.bllFlow_list.Add(trip_Flow_list);
							this.FlowlistId = trip_Flow_list.Id.ToString();
						}
					}
				}
				if (this.FlowlistId == "2")
				{
					this.FlowlistId = (this.bllFlow_list.GetMaxFlowCode(trip_Flow.Id) + 1).ToString();
					Trip.Model.Trip_Flow_list trip_Flow_list = new Trip.Model.Trip_Flow_list();
					trip_Flow_list.ColumnId = trip_Flow.ColumnId;
					trip_Flow_list.ColumnPath = trip_Flow.ColumnPath;
					trip_Flow_list.FlowGroupId = trip_Flow.Id;
					trip_Flow_list.FlowName = this.txtFlowName.Text.Trim();
					trip_Flow_list.FlowCode = this.FlowlistId;
					trip_Flow_list.LastEditor = new Guid(base.UserId);
					trip_Flow_list.LastEditTime = new DateTime?(DateTime.Now);
					trip_Flow_list.Id = Guid.NewGuid();
					this.bllFlow_list.Add(trip_Flow_list);
					this.FlowlistId = trip_Flow_list.Id.ToString();
				}
				if (!string.IsNullOrEmpty(this.FlowlistId))
				{
					Trip.Model.Trip_Flow_list trip_Flow_list = this.bllFlow_list.GetModel(new Guid(this.FlowlistId));
					if (trip_Flow_list != null)
					{
						if (trip_Flow_list.FlowName != this.txtFlowName.Text.Trim())
						{
							trip_Flow_list.FlowName = this.txtFlowName.Text.Trim();
							this.bllFlow_list.Update(trip_Flow_list);
						}
						this.bllCheck_user.Delete(trip_Flow_list.FlowGroupId, trip_Flow_list.FlowCode);
						Trip.Model.Trip_check_user trip_check_user = new Trip.Model.Trip_check_user();
						trip_check_user.ColumnId = trip_Flow.ColumnId;
						trip_check_user.ColumnPath = trip_Flow.ColumnPath;
						trip_check_user.FlowGroupId = trip_Flow.Id;
						trip_check_user.FlowCode = trip_Flow_list.FlowCode;
						trip_check_user.LastEditor = new Guid(base.UserId);
						trip_check_user.LastEditTime = new DateTime?(DateTime.Now);
						foreach (string userNo in this.hidUserno.Value.Split(new char[]
						{
							'|'
						}))
						{
							YunEdu.Model.UserInfos modelByUserNo = this.bllUserInfos.GetModelByUserNo(userNo);
							if (modelByUserNo != null)
							{
								trip_check_user.CheckUserId = modelByUserNo.UserID;
								this.bllCheck_user.Add(trip_check_user);
							}
						}
					}
				}
			}
			MessageBox.ResponseScript(this, "layer.alert('保存成功!',{title:'提示',closeBtn:0},function(index){Close(1);});");
		}

		// Token: 0x0400003D RID: 61
		private string FlowlistId = "";

		// Token: 0x0400003E RID: 62
		private Guid FlowId = Guid.Empty;

		// Token: 0x0400003F RID: 63
		private Trip.BLL.Trip_Flow bllFlow = new Trip.BLL.Trip_Flow();

		// Token: 0x04000040 RID: 64
		private Trip.BLL.Trip_check_range bllCheck_range = new Trip.BLL.Trip_check_range();

		// Token: 0x04000041 RID: 65
		private Trip.BLL.Trip_check_user bllCheck_user = new Trip.BLL.Trip_check_user();

		// Token: 0x04000042 RID: 66
		private Trip.BLL.Trip_Flow_list bllFlow_list = new Trip.BLL.Trip_Flow_list();

		// Token: 0x04000043 RID: 67
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000044 RID: 68
		private YunEdu.BLL.JC_Department bllDept = new YunEdu.BLL.JC_Department();

		// Token: 0x04000045 RID: 69
		protected HtmlForm form1;

		// Token: 0x04000046 RID: 70
		protected HtmlTableRow trFlowGorup;

		// Token: 0x04000047 RID: 71
		protected TextBox txtName;

		// Token: 0x04000048 RID: 72
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000049 RID: 73
		protected HtmlTableRow trRange;

		// Token: 0x0400004A RID: 74
		protected CheckBoxList chklistRange;

		// Token: 0x0400004B RID: 75
		protected CustomValidator CustomValidator1;

		// Token: 0x0400004C RID: 76
		protected HtmlTableRow trFlowType;

		// Token: 0x0400004D RID: 77
		protected RadioButtonList rbtnlistType;

		// Token: 0x0400004E RID: 78
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x0400004F RID: 79
		protected HtmlTableRow trFlow;

		// Token: 0x04000050 RID: 80
		protected TextBox txtFlowName;

		// Token: 0x04000051 RID: 81
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000052 RID: 82
		protected HtmlTableRow trApproved;

		// Token: 0x04000053 RID: 83
		protected CustomValidator CustomValidator2;

		// Token: 0x04000054 RID: 84
		protected HiddenField hidUserno;

		// Token: 0x04000055 RID: 85
		protected Button btnSubmit;
	}
}

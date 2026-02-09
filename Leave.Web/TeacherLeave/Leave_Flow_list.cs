using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Leave.BLL;
using Leave.Model;
using YunEdu.Authority;

namespace Leave.Web.TeacherLeave
{
	// Token: 0x0200000A RID: 10
	public class Leave_Flow_list : AdminCommonJC
	{
		// Token: 0x06000026 RID: 38 RVA: 0x000063C0 File Offset: 0x000045C0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.InitData();
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000063E1 File Offset: 0x000045E1
		protected override void OnInitComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.btnEnable.Visible = this.btnEdit.Visible;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00006403 File Offset: 0x00004603
		private void InitData()
		{
			this.Repeater1.DataSource = this.bllFlow.GetList(0, this.GetWhere().ToString(), "CreateTime");
			this.Repeater1.DataBind();
		}

		// Token: 0x06000029 RID: 41 RVA: 0x0000643C File Offset: 0x0000463C
		private StringBuilder GetWhere()
		{
			base.CheckIsHistory(false);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ColumnId=" + base.modelAreaUser.ColumnID);
			return stringBuilder;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00006480 File Offset: 0x00004680
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.Repeater1.Items)
			{
				RepeaterItem repeaterItem = (RepeaterItem)obj;
				if (repeaterItem.FindControl("pnlFlow") != null)
				{
					CheckBox checkBox = repeaterItem.FindControl("pnlFlow").FindControl("chkItem1") as CheckBox;
					if (checkBox != null && checkBox.Checked)
					{
						this.bllFlow.DeleteAllByFlowGroup(new Guid(checkBox.CssClass));
						break;
					}
				}
			}
			this.InitData();
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000654C File Offset: 0x0000474C
		protected void Repeater1_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
			{
				Panel panel = e.Item.FindControl("pnlFlow") as Panel;
				if (panel != null)
				{
					if (!this.btnEdit.Visible && !this.btnDel.Visible)
					{
						panel.FindControl("chkItem1").Visible = false;
					}
					DataRowView dataRowView = e.Item.DataItem as DataRowView;
					Panel panel2 = new Panel();
					panel2.CssClass = "fl";
					Label label = new Label();
					label.CssClass = "btn-default";
					label.Text = dataRowView["Name"].ToString();
					panel2.Controls.Add(label);
					Panel panel3 = new Panel();
					panel3.CssClass = "fl-act";
					panel3.ToolTip = "流程组设置";
					label = new Label();
					label.CssClass = "fl-act-li";
					if (this.btnEdit.Visible)
					{
						label.Text = "编辑";
						label.Attributes.Add("onclick", "Edit('编辑流程组设置',0,'" + dataRowView["Id"] + "')");
					}
					else
					{
						label.Text = "查看";
						label.Attributes.Add("onclick", "Show('查看流程组设置',0,'" + dataRowView["Id"] + "')");
					}
					panel3.Controls.Add(label);
					panel2.Controls.Add(panel3);
					panel.Controls.Add(panel2);
					DataTable dataTable = this.bllFlow_list.GetList(0, "FlowGroupId='" + dataRowView["Id"].ToString() + "'AND SUBSTRING(FlowCode,1,1)=2", "cast(FlowCode as int)").Tables[0];
					DataTable dataTable2 = this.bllFlow_list.GetList("FlowGroupId='" + dataRowView["Id"].ToString() + "'AND FlowCode='601'").Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						Image image = new Image();
						image.ImageUrl = "images/u300p000.png";
						panel.Controls.Add(image);
						panel2 = new Panel();
						panel2.CssClass = "fl";
						label = new Label();
						label.CssClass = "btn-default";
						label.Text = dataRow["FlowName"].ToString();
						panel2.Controls.Add(label);
						panel3 = new Panel();
						panel3.CssClass = "fl-act";
						panel3.ToolTip = "请假审批";
						label = new Label();
						label.CssClass = "fl-act-li";
						if (this.btnEdit.Visible)
						{
							label.Text = "编辑";
							label.Attributes.Add("onclick", string.Concat(new object[]
							{
								"Edit('编辑",
								int.Parse(dataRow["FlowCode"].ToString().Substring(1)),
								"级请假审批','",
								dataRow["Id"],
								"','",
								dataRow["FlowGroupId"],
								"')"
							}));
							panel3.Controls.Add(label);
							if (dataRow == dataTable.Rows[dataTable.Rows.Count - 1] && dataTable2.Rows.Count == 0)
							{
								label = new Label();
								label.ID = "btnFlow_listDel";
								label.Text = "删除";
								label.CssClass = "fl-act-li btnFlow_listDel";
								label.Attributes.Add("flowlistId", dataRow["Id"].ToString());
								panel3.Controls.Add(label);
							}
						}
						else
						{
							label.Text = "查看";
							label.Attributes.Add("onclick", string.Concat(new object[]
							{
								"Show('查看",
								int.Parse(dataRow["FlowCode"].ToString().Substring(1)),
								"级请假审批','",
								dataRow["Id"],
								"','",
								dataRow["FlowGroupId"],
								"')"
							}));
							panel3.Controls.Add(label);
						}
						panel2.Controls.Add(panel3);
						panel.Controls.Add(panel2);
					}
					Image image2 = new Image();
					image2.ImageUrl = "images/u300p000.png";
					panel.Controls.Add(image2);
					if (dataTable2.Rows.Count > 0)
					{
						panel2 = new Panel();
						panel2.CssClass = "fl";
						label = new Label();
						label.CssClass = "btn-default";
						label.Text = dataTable2.Rows[0]["FlowName"].ToString();
						panel2.Controls.Add(label);
						panel3 = new Panel();
						panel3.CssClass = "fl-act";
						panel3.ToolTip = "销假审批";
						label = new Label();
						label.CssClass = "fl-act-li";
						if (this.btnEdit.Visible)
						{
							label.Text = "编辑";
							label.Attributes.Add("onclick", string.Concat(new object[]
							{
								"Edit('编辑销假审批','",
								dataTable2.Rows[0]["Id"],
								"','",
								dataRowView["Id"],
								"')"
							}));
							panel3.Controls.Add(label);
							label = new Label();
							label.ID = "btnFlow_listDel";
							label.Text = "删除";
							label.CssClass = "fl-act-li btnFlow_listDel";
							label.Attributes.Add("flowlistId", dataTable2.Rows[0]["Id"].ToString());
							panel3.Controls.Add(label);
						}
						else
						{
							label.Text = "查看";
							label.Attributes.Add("onclick", string.Concat(new object[]
							{
								"Show('查看销假审批','",
								dataTable2.Rows[0]["Id"],
								"','",
								dataRowView["Id"],
								"')"
							}));
							panel3.Controls.Add(label);
						}
						panel2.Controls.Add(panel3);
						panel.Controls.Add(panel2);
					}
					else if (this.btnEdit.Visible)
					{
						label = new Label();
						label.CssClass = "btn-add";
						label.Text = "+";
						label.ToolTip = "点击添加请假审批人";
						if (dataTable.Rows.Count == 0)
						{
							label.Attributes.Add("onclick", "Edit('添加请假审批',2,'" + dataRowView["Id"] + "')");
						}
						else
						{
							label.Attributes.Add("onclick", "Edit('添加审批',26,'" + dataRowView["Id"] + "')");
						}
						panel.Controls.Add(label);
					}
				}
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00006DE8 File Offset: 0x00004FE8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00006DF4 File Offset: 0x00004FF4
		protected void btnEnable_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.Repeater1.Items)
			{
				RepeaterItem repeaterItem = (RepeaterItem)obj;
				if (repeaterItem.FindControl("pnlFlow") != null)
				{
					CheckBox checkBox = repeaterItem.FindControl("pnlFlow").FindControl("chkItem1") as CheckBox;
					if (checkBox != null && checkBox.Checked)
					{
						Leave.Model.Leave_Flow model = this.bllFlow.GetModel(new Guid(checkBox.CssClass));
						if (model != null)
						{
							model.IsEnable = !model.IsEnable;
							this.bllFlow.Update(model);
						}
						break;
					}
				}
			}
			this.InitData();
		}

		// Token: 0x04000042 RID: 66
		private Leave.BLL.Leave_Flow bllFlow = new Leave.BLL.Leave_Flow();

		// Token: 0x04000043 RID: 67
		private Leave.BLL.Leave_Flow_list bllFlow_list = new Leave.BLL.Leave_Flow_list();

		// Token: 0x04000044 RID: 68
		private Leave.BLL.Leave_check_user bllCheck_user = new Leave.BLL.Leave_check_user();

		// Token: 0x04000045 RID: 69
		protected HtmlForm form1;

		// Token: 0x04000046 RID: 70
		protected Panel pnlButtons;

		// Token: 0x04000047 RID: 71
		protected DropDownList ddlFlow;

		// Token: 0x04000048 RID: 72
		protected Button btnSearch;

		// Token: 0x04000049 RID: 73
		protected Button btnEdit;

		// Token: 0x0400004A RID: 74
		protected Button btnEnable;

		// Token: 0x0400004B RID: 75
		protected Button btnDel;

		// Token: 0x0400004C RID: 76
		protected Repeater Repeater1;

		// Token: 0x0400004D RID: 77
		protected HiddenField hidTeacherName;

		// Token: 0x0400004E RID: 78
		protected HiddenField hidTeacherUserno;
	}
}

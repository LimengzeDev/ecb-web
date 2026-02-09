using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Trip.BLL;
using Trip.Model;
using YunEdu.Authority;

namespace Trip.Web.TeacherTrip
{
	// Token: 0x0200000B RID: 11
	public class Trip_Flow_list : AdminCommonJC
	{
		// Token: 0x0600002A RID: 42 RVA: 0x000067F4 File Offset: 0x000049F4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.InitData();
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00006815 File Offset: 0x00004A15
		protected override void OnInitComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.btnEnable.Visible = this.btnEdit.Visible;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00006837 File Offset: 0x00004A37
		private void InitData()
		{
			this.Repeater1.DataSource = this.bllFlow.GetList(0, this.GetWhere().ToString(), "CreateTime");
			this.Repeater1.DataBind();
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00006870 File Offset: 0x00004A70
		private StringBuilder GetWhere()
		{
			base.CheckIsHistory(false);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ColumnId=" + base.modelAreaUser.ColumnID);
			return stringBuilder;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000068B4 File Offset: 0x00004AB4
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

		// Token: 0x0600002F RID: 47 RVA: 0x00006980 File Offset: 0x00004B80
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
					DataTable dataTable = this.bllFlow_list.GetList(0, "FlowGroupId='" + dataRowView["Id"].ToString() + "'AND SUBSTRING(FlowCode,1,1)=2", "FlowCode").Tables[0];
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
						panel3.ToolTip = "出差审批";
						label = new Label();
						label.CssClass = "fl-act-li";
						if (this.btnEdit.Visible)
						{
							label.Text = "编辑";
							label.Attributes.Add("onclick", string.Concat(new object[]
							{
								"Edit('编辑",
								int.Parse(dataRow["FlowCode"].ToString().Substring(1)),
								"级出差审批','",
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
								"级出差审批','",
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
						label.ToolTip = "点击添加出差审批人";
						if (dataTable.Rows.Count == 0)
						{
							label.Attributes.Add("onclick", "Edit('添加出差审批',2,'" + dataRowView["Id"] + "')");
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

		// Token: 0x06000030 RID: 48 RVA: 0x0000721C File Offset: 0x0000541C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00007228 File Offset: 0x00005428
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
						Trip.Model.Trip_Flow model = this.bllFlow.GetModel(new Guid(checkBox.CssClass));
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

		// Token: 0x04000056 RID: 86
		private Trip.BLL.Trip_Flow bllFlow = new Trip.BLL.Trip_Flow();

		// Token: 0x04000057 RID: 87
		private Trip.BLL.Trip_Flow_list bllFlow_list = new Trip.BLL.Trip_Flow_list();

		// Token: 0x04000058 RID: 88
		private Trip.BLL.Trip_check_user bllCheck_user = new Trip.BLL.Trip_check_user();

		// Token: 0x04000059 RID: 89
		protected HtmlForm form1;

		// Token: 0x0400005A RID: 90
		protected Panel pnlButtons;

		// Token: 0x0400005B RID: 91
		protected DropDownList ddlFlow;

		// Token: 0x0400005C RID: 92
		protected Button btnSearch;

		// Token: 0x0400005D RID: 93
		protected Button btnEdit;

		// Token: 0x0400005E RID: 94
		protected Button btnEnable;

		// Token: 0x0400005F RID: 95
		protected Button btnDel;

		// Token: 0x04000060 RID: 96
		protected Repeater Repeater1;

		// Token: 0x04000061 RID: 97
		protected HiddenField hidTeacherName;

		// Token: 0x04000062 RID: 98
		protected HiddenField hidTeacherUserno;
	}
}

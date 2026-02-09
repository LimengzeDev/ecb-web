using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using WPSL.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace WPSL.Web.wpsl
{
	// Token: 0x0200001C RID: 28
	public class wpsl_flows_list : AdminCommonJC
	{
		// Token: 0x060000D3 RID: 211 RVA: 0x00014770 File Offset: 0x00012970
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.InitData();
			}
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00014791 File Offset: 0x00012991
		protected override void OnInitComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.btnEnable.Visible = this.btnEdit.Visible;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000147B4 File Offset: 0x000129B4
		private void InitData()
		{
			this.rptApply.DataSource = this.bllFlow.GetList(0, string.Concat(new object[]
			{
				"TypeCode=",
				1,
				" AND ColumnId=",
				base.modelAreaUser.ColumnID
			}), "CreateTime");
			this.rptApply.DataBind();
			this.rptPurchase.DataSource = this.bllFlow.GetList(0, string.Concat(new object[]
			{
				"TypeCode=",
				2,
				" AND ColumnId=",
				base.modelAreaUser.ColumnID
			}), "CreateTime");
			this.rptPurchase.DataBind();
			this.rptProcurement.DataSource = this.bllFlow.GetList(0, string.Concat(new object[]
			{
				"TypeCode=",
				3,
				" AND ColumnId=",
				base.modelAreaUser.ColumnID
			}), "CreateTime");
			this.rptProcurement.DataBind();
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000148E8 File Offset: 0x00012AE8
		protected void Repeater1_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
			{
				Panel panel = e.Item.FindControl("pnlList") as Panel;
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
					panel3.ToolTip = "编辑流程";
					label = new Label();
					label.CssClass = "fl-act-li";
					if (this.btnEdit.Visible)
					{
						label.Text = "编辑";
						label.Attributes.Add("onclick", "Edit('编辑流程',0,'" + dataRowView["Id"] + "',400,200)");
					}
					panel3.Controls.Add(label);
					panel2.Controls.Add(panel3);
					panel.Controls.Add(panel2);
					DataTable dataTable = this.bllFlow_detail.GetList(0, "FlowId='" + dataRowView["Id"].ToString() + "'AND SUBSTRING(FlowCode,1,1)=2", "cast(FlowCode as int)").Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						Panel panel4 = new Panel();
						panel4.CssClass = "right-arrow";
						panel.Controls.Add(panel4);
						panel2 = new Panel();
						panel2.CssClass = "fl";
						label = new Label();
						label.CssClass = "btn-default";
						label.Text = dataRow["FlowName"].ToString();
						panel2.Controls.Add(label);
						panel3 = new Panel();
						panel3.CssClass = "fl-act";
						panel3.ToolTip = "编辑流程审批";
						label = new Label();
						label.CssClass = "fl-act-li";
						if (this.btnEdit.Visible)
						{
							label.Text = "编辑";
							label.Attributes.Add("onclick", string.Concat(new object[]
							{
								"Edit('编辑",
								int.Parse(dataRow["FlowCode"].ToString().Substring(1)),
								"级流程审批','",
								dataRow["Id"],
								"','",
								dataRow["FlowId"],
								"')"
							}));
							panel3.Controls.Add(label);
							if (dataRow == dataTable.Rows[dataTable.Rows.Count - 1])
							{
								label = new Label();
								label.ID = "btnFlow_listDel";
								label.Text = "删除";
								label.CssClass = "fl-act-li btnFlow_listDel";
								label.Attributes.Add("flowlistId", dataRow["Id"].ToString());
								panel3.Controls.Add(label);
							}
						}
						panel2.Controls.Add(panel3);
						panel.Controls.Add(panel2);
					}
					Panel panel5 = new Panel();
					panel5.CssClass = "right-arrow";
					panel.Controls.Add(panel5);
					if (this.btnEdit.Visible)
					{
						label = new Label();
						label.CssClass = "btn-add";
						label.Text = "+";
						label.ToolTip = "点击添加流程审批";
						label.Attributes.Add("onclick", "Edit('添加流程审批',2,'" + dataRowView["Id"] + "')");
						panel.Controls.Add(label);
					}
				}
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00014DC8 File Offset: 0x00012FC8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00014DD4 File Offset: 0x00012FD4
		protected void btnEnable_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.rptApply.Items)
			{
				RepeaterItem item = (RepeaterItem)obj;
				if (this.UpdateEnable(item))
				{
					return;
				}
			}
			foreach (object obj2 in this.rptPurchase.Items)
			{
				RepeaterItem item = (RepeaterItem)obj2;
				if (this.UpdateEnable(item))
				{
					return;
				}
			}
			foreach (object obj3 in this.rptProcurement.Items)
			{
				RepeaterItem item = (RepeaterItem)obj3;
				if (this.UpdateEnable(item))
				{
					break;
				}
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00014F14 File Offset: 0x00013114
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.rptApply.Items)
			{
				RepeaterItem item = (RepeaterItem)obj;
				if (this.DeleteFlow(item, "申领流程"))
				{
					return;
				}
			}
			foreach (object obj2 in this.rptPurchase.Items)
			{
				RepeaterItem item = (RepeaterItem)obj2;
				if (this.DeleteFlow(item, "申购流程"))
				{
					return;
				}
			}
			foreach (object obj3 in this.rptProcurement.Items)
			{
				RepeaterItem item = (RepeaterItem)obj3;
				if (this.DeleteFlow(item, "采购流程"))
				{
					break;
				}
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00015068 File Offset: 0x00013268
		private bool UpdateEnable(RepeaterItem item)
		{
			bool result = false;
			CheckBox checkBox = item.FindControl("chkItem1") as CheckBox;
			if (checkBox != null && checkBox.Checked)
			{
				WPSL.Model.wpsl_flows model = this.bllFlow.GetModel(new Guid(checkBox.CssClass));
				if (model != null)
				{
					model.IsEnable = !model.IsEnable;
					if (model.IsEnable)
					{
						this.bllFlow.StopFlows(model.ColumnId, model.TypeCode.Value);
					}
					this.bllFlow.Update(model);
				}
				this.InitData();
				result = true;
			}
			return result;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00015124 File Offset: 0x00013324
		private bool DeleteFlow(RepeaterItem item, string TypeName)
		{
			bool result = false;
			CheckBox checkBox = item.FindControl("chkItem1") as CheckBox;
			if (checkBox != null && checkBox.Checked)
			{
				WPSL.Model.wpsl_flows model = this.bllFlow.GetModel(new Guid(checkBox.CssClass));
				if (model != null && model.IsEnable)
				{
					MessageBox.ResponseScript(this, string.Concat(new string[]
					{
						"layer.alert('",
						TypeName,
						"，删除失败：“",
						model.Name,
						"”启用中不可删除！');"
					}));
				}
				else
				{
					this.bllFlow.DeleteAllByFlowId(new Guid(checkBox.CssClass));
					MessageBox.ResponseScript(this, "layer.msg('" + TypeName + "删除成功！');");
				}
				this.InitData();
				result = true;
			}
			return result;
		}

		// Token: 0x0400010F RID: 271
		private WPSL.BLL.wpsl_flows bllFlow = new WPSL.BLL.wpsl_flows();

		// Token: 0x04000110 RID: 272
		private WPSL.BLL.wpsl_flow_detail bllFlow_detail = new WPSL.BLL.wpsl_flow_detail();

		// Token: 0x04000111 RID: 273
		private WPSL.BLL.wpsl_flow_checker bllFlow_checker = new WPSL.BLL.wpsl_flow_checker();

		// Token: 0x04000112 RID: 274
		protected HtmlForm form1;

		// Token: 0x04000113 RID: 275
		protected Panel pnlButtons;

		// Token: 0x04000114 RID: 276
		protected DropDownList ddlFlow;

		// Token: 0x04000115 RID: 277
		protected Button btnSearch;

		// Token: 0x04000116 RID: 278
		protected Button btnEdit;

		// Token: 0x04000117 RID: 279
		protected Button btnEnable;

		// Token: 0x04000118 RID: 280
		protected Button btnDel;

		// Token: 0x04000119 RID: 281
		protected Repeater rptApply;

		// Token: 0x0400011A RID: 282
		protected Repeater rptPurchase;

		// Token: 0x0400011B RID: 283
		protected Repeater rptProcurement;

		// Token: 0x0400011C RID: 284
		protected HiddenField hidTeacherName;

		// Token: 0x0400011D RID: 285
		protected HiddenField hidTeacherUserno;
	}
}

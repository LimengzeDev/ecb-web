using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x020001ED RID: 493
	public class admin_cms_columns : AdminCommonJC
	{
		// Token: 0x06000E43 RID: 3651 RVA: 0x0012C98A File Offset: 0x0012AB8A
		protected void Page_Load(object sender, EventArgs e)
		{
			this._MenuId = base.Request.QueryString["MenuId"].ToString();
			this.GetArea();
			if (!base.IsPostBack)
			{
				this.BindGridView();
			}
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x0012C9C0 File Offset: 0x0012ABC0
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x0012C9CC File Offset: 0x0012ABCC
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else if (string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
				if (this.modelArea == null)
				{
					return;
				}
				columnPath = this.modelArea.ColumnPath;
			}
			if (string.IsNullOrEmpty(columnPath))
			{
				return;
			}
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindAreaDropDown(this.S1, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S3, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", base.IsPostBack, "", "请选择市", "", false);
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", false);
				return;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", false);
				return;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", false);
				return;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hidChildSchool.Value;
						return;
					}
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				break;
			default:
				return;
			}
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x0012CE4C File Offset: 0x0012B04C
		private void BindGridView()
		{
			this._strWhere = this.GetWhere();
			if (string.IsNullOrEmpty(this._strWhere))
			{
				this.gvColumns.DataSource = null;
			}
			else
			{
				this.gvColumns.DataSource = GetRecordByPageOrder.GetListByVW("cms_columns", 0, "columnid,columnName,ColumnSpace,ColumnOrder,ColumnDock,CountNum,ColumnPath,childNum,ColumnDepth,IsRelated,applicationId", this._strWhere, "columnorder asc", null);
			}
			this.gvColumns.DataBind();
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x0012CEB4 File Offset: 0x0012B0B4
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
			{
				int.TryParse(this.hidChildSchool.Value, out num);
			}
			else if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				int.TryParse(this.hidSchoolId.Value, out num);
			}
			if (num != 0)
			{
				Guid siteId = this.bllColumn.GetSiteId(num);
				if (siteId != Guid.Empty)
				{
					stringBuilder.Append("ApplicationId='" + siteId + "'");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x0012CF54 File Offset: 0x0012B154
		private void ShowNodes(int pid, Guid siteId)
		{
			DataTable dataTable = GetRecordByPageOrder.GetListByVW("cms_columns", 0, "*", string.Concat(new object[]
			{
				"ParentId=",
				pid.ToString(),
				" and applicationid='",
				siteId,
				"'"
			}), "columnorder asc", null).Tables[0];
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				this.j++;
				GetRecordByPageOrder.ExeSql("update cms_columns set ColumnOrder=" + this.j.ToString() + " where columnId=" + dataTable.Rows[i]["ColumnId"].ToString(), null);
				this.ShowNodes(Convert.ToInt32(dataTable.Rows[i]["ColumnId"].ToString()), siteId);
			}
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x0012D048 File Offset: 0x0012B248
		public string ChangClass(string str1, string str2, int Myint, int columnId)
		{
			string[] array = str1.Split(new char[]
			{
				'|'
			});
			if (array.Length == 1 & Myint == 0)
			{
				return string.Concat(new object[]
				{
					"<img align=\"absmiddle\" src=\"/admin/images/admin_tree_minusmiddle.gif\"/><img align=\"absmiddle\" src=\"/admin/images/folder_thumb.gif\"/><span>",
					str2,
					"</span> <font color=\"#0066FF\">(",
					Myint,
					")</font>"
				});
			}
			if (array.Length == 1 & Myint != 0)
			{
				return string.Concat(new object[]
				{
					"<img align=\"absmiddle\" src=\"/admin/images/admin_tree_plusmiddle.gif\"/><img align=\"absmiddle\" src=\"/admin/images/folder_thumb.gif\"/><span>",
					str2,
					"</span> <font color=\"#0066FF\">(",
					Myint,
					")</font>"
				});
			}
			if (array.Length < 2)
			{
				return str2 + Myint;
			}
			string text = null;
			for (int i = 0; i < array.Length - 2; i++)
			{
				text += "&nbsp;&nbsp;&nbsp;&nbsp;";
			}
			if (Myint == 0)
			{
				return string.Concat(new object[]
				{
					"<img align=\"absmiddle\" src=\"/admin/images/admin_tree_line.gif\"/>",
					text,
					"<img align=\"absmiddle\" src=\"/admin/images/admin_tree_minusmiddle.gif\"/><img align=\"absmiddle\" src=\"/admin/images/folder_thumb.gif\"/><span>",
					str2,
					"</span> <font color=\"#0066FF\">(",
					Myint,
					")</font>"
				});
			}
			return string.Concat(new object[]
			{
				"<img align=\"absmiddle\" src=\"/admin/images/admin_tree_line.gif\"/>",
				text,
				"<img align=\"absmiddle\" src=\"/admin/images/admin_tree_plusmiddle.gif\"/><img align=\"absmiddle\" src=\"/admin/images/folder_thumb.gif\"/><span>",
				str2,
				"</span> <font color=\"#0066FF\">(",
				Myint,
				")</font>"
			});
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x0012D1C4 File Offset: 0x0012B3C4
		protected void gvColumns_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			int index = Convert.ToInt32(e.CommandArgument);
			int columnID = int.Parse(this.gvColumns.DataKeys[index].Value.ToString());
			if (e.CommandName == "Down")
			{
				this.bllColumn.MoveDown(columnID);
				this.BindGridView();
			}
			if (e.CommandName == "Up")
			{
				this.bllColumn.MoveUp(columnID);
				this.BindGridView();
			}
			if (e.CommandName == "Delete")
			{
				YunEdu.BLL.Cms_Contents cms_Contents = new YunEdu.BLL.Cms_Contents();
				if (cms_Contents.GetRecordCount("columnId=" + columnID.ToString()) == 0)
				{
					if (this.bllColumn.GetRecordCount("ParentID=" + columnID.ToString()) > 0)
					{
						MessageBox.Show(this, "栏目存在子类！");
					}
					else if (this.bllColumn.Delete(columnID))
					{
						MessageBox.Show(this, "删除栏目成功！");
					}
					else
					{
						MessageBox.Show(this, "删除失败！");
					}
				}
				else
				{
					MessageBox.Show(this, "该栏目下存在文章或没有彻底清除的文章!建议直接修改栏目名称或设置为栏目不可见！");
				}
				this.BindGridView();
			}
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x0012D2E4 File Offset: 0x0012B4E4
		protected void gvColumns_RowCreated(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDelete");
				LinkButton linkButton2 = (LinkButton)e.Row.FindControl("btnUp");
				LinkButton linkButton3 = (LinkButton)e.Row.FindControl("btnDown");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton2.CommandArgument = e.Row.RowIndex.ToString();
				linkButton3.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.Attributes.Add("onclick", "javascript:return confirm('只有该栏目下没有任何文章了，才可以删除该栏目!建议直接修改栏目名称或设置为栏目不可见!是否真的要删除该栏目！');");
			}
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x0012D3A6 File Offset: 0x0012B5A6
		protected void gvColumns_RowDeleting(object sender, GridViewDeleteEventArgs e)
		{
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x0012D3A8 File Offset: 0x0012B5A8
		protected void gvColumns_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = (Label)e.Row.FindControl("lblLocation");
				label.Text = label.Text.Replace("0,", "<font color=\"red\">不显示</font> ");
				label.Text = label.Text.Replace("1,", "<font color=\"blue\">导航</font> ");
				label.Text = label.Text.Replace("2,", "<font color=\"#006600\">左侧</font> ");
				label.Text = label.Text.Replace("3,", "<font color=\"#660066\">中间</font> ");
				label.Text = label.Text.Replace("4,", "<font color=\"#666600\">右侧</font> ");
				label.Text = label.Text.Replace("5,", "<font color=\"grey\">底部</font> ");
				label.Text = label.Text.Replace("6,", "<font color=\"#003300\">友情连接</font> ");
				label.Text = label.Text.Replace("7,", "<font color=\"#003366\">左侧上部</font> ");
				label.Text = label.Text.Replace("8,", "<font color=\"#003399\">中间上部</font> ");
				label.Text = label.Text.Replace("9,", "<font color=\"#0033CC\">右侧上部</font> ");
				label.Text = label.Text.Replace("a,", "<font color=\"#993333\">二级右侧</font> ");
				label.Text = label.Text.Replace("b,", "<font color=\"#990000\">三级右侧</font> ");
			}
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x0012D520 File Offset: 0x0012B720
		protected void btnReCount_Click(object sender, EventArgs e)
		{
			int num = 0;
			if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
			{
				int.TryParse(this.hidChildSchool.Value, out num);
			}
			else if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				int.TryParse(this.hidSchoolId.Value, out num);
			}
			if (num == 0)
			{
				MessageBox.Show(this, "请选择学校！");
				return;
			}
			Guid siteId = this.bllColumn.GetSiteId(num);
			if (siteId != Guid.Empty)
			{
				this.bllColumn.ReCountColumn("applicationId='" + siteId + "'");
				this.BindGridView();
				return;
			}
			MessageBox.Show(this, "当前选择学校没有站点！");
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x0012D5D8 File Offset: 0x0012B7D8
		protected void btnReset_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvColumns.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					this.modelColumn = this.bllColumn.GetModel(int.Parse(this.gvColumns.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelColumn != null)
					{
						if (this.ddlColumnDock.SelectedValue.Equals("100"))
						{
							this.modelColumn.ColumnDock = "";
						}
						else
						{
							this.modelColumn.ColumnDock = this.modelColumn.ColumnDock + this.ddlColumnDock.SelectedValue + ",";
						}
						this.modelColumn.ColumnOrderId = this.modelColumn.ColumnID;
						this.bllColumn.Update(this.modelColumn);
					}
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.BindGridView();
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x0012D754 File Offset: 0x0012B954
		protected void btnReOrder_Click(object sender, EventArgs e)
		{
			int num = 0;
			if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
			{
				int.TryParse(this.hidChildSchool.Value, out num);
			}
			else if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				int.TryParse(this.hidSchoolId.Value, out num);
			}
			if (num == 0)
			{
				MessageBox.Show(this, "请选择学校！");
				return;
			}
			Guid siteId = this.bllColumn.GetSiteId(num);
			if (siteId != Guid.Empty)
			{
				this.ShowNodes(0, siteId);
				this.BindGridView();
				return;
			}
			MessageBox.Show(this, "当前选择学校没有站点！");
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x0012D7F2 File Offset: 0x0012B9F2
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridView();
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x0012D7FA File Offset: 0x0012B9FA
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("/Cms/admin_cms_columns_cu.aspx?MenuId=" + this._MenuId);
		}

		// Token: 0x04001E3C RID: 7740
		public string _MenuId = string.Empty;

		// Token: 0x04001E3D RID: 7741
		private YunEdu.BLL.Cms_Columns bllColumn = new YunEdu.BLL.Cms_Columns();

		// Token: 0x04001E3E RID: 7742
		private YunEdu.Model.Cms_Columns modelColumn = new YunEdu.Model.Cms_Columns();

		// Token: 0x04001E3F RID: 7743
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001E40 RID: 7744
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001E41 RID: 7745
		private string _strWhere = "";

		// Token: 0x04001E42 RID: 7746
		private int j;

		// Token: 0x04001E43 RID: 7747
		protected HtmlForm form1;

		// Token: 0x04001E44 RID: 7748
		protected Panel pnlAdminTop;

		// Token: 0x04001E45 RID: 7749
		protected Panel pnlSchool;

		// Token: 0x04001E46 RID: 7750
		protected DropDownList S1;

		// Token: 0x04001E47 RID: 7751
		protected DropDownList S2;

		// Token: 0x04001E48 RID: 7752
		protected DropDownList S3;

		// Token: 0x04001E49 RID: 7753
		protected DropDownList ddlChildSchool;

		// Token: 0x04001E4A RID: 7754
		protected Button btnSearch;

		// Token: 0x04001E4B RID: 7755
		protected HiddenField hidSchoolId;

		// Token: 0x04001E4C RID: 7756
		protected HiddenField hidChildSchool;

		// Token: 0x04001E4D RID: 7757
		protected GridView gvColumns;

		// Token: 0x04001E4E RID: 7758
		protected Panel pnlColumnControl1;

		// Token: 0x04001E4F RID: 7759
		protected Button btnAdd;

		// Token: 0x04001E50 RID: 7760
		protected LinkButton btnReCount;

		// Token: 0x04001E51 RID: 7761
		protected LinkButton btnReOrder;

		// Token: 0x04001E52 RID: 7762
		protected Panel pnlColumnControl2;

		// Token: 0x04001E53 RID: 7763
		protected DropDownList ddlColumnDock;

		// Token: 0x04001E54 RID: 7764
		protected Button btnReset;
	}
}

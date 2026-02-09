using System;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;

namespace YunEdu.Web.SysAdmin
{
	// Token: 0x020001DC RID: 476
	public class admin_Train_XueDuanColumns : Page
	{
		// Token: 0x06000DB4 RID: 3508 RVA: 0x00127808 File Offset: 0x00125A08
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.User.Identity.IsAuthenticated)
			{
				FormsAuthentication.RedirectToLoginPage();
				return;
			}
			if (!base.IsPostBack)
			{
				this.BindGridView();
			}
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x00127830 File Offset: 0x00125A30
		private void BindGridView()
		{
			this.GvColumns.DataSource = this.bllColumn.GetList("");
			this.GvColumns.DataBind();
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x00127858 File Offset: 0x00125A58
		public string ChangClass(string str1, string str2, int Myint)
		{
			string[] array = str1.Split(new char[]
			{
				'|'
			});
			if (array.Length == 1 & Myint == 0)
			{
				return string.Concat(new object[]
				{
					"<img align=\"absmiddle\" src=\"images/admin_tree_minusmiddle.gif\"/><img align=\"absmiddle\" src=\"images/admin_tree_folder.gif\"/>",
					str2,
					"  <font color=\"#0066FF\">(",
					Myint,
					")</font>"
				});
			}
			if (array.Length == 1 & Myint != 0)
			{
				return string.Concat(new object[]
				{
					"<img align=\"absmiddle\" src=\"images/admin_tree_plusmiddle.gif\"/><img align=\"absmiddle\" src=\"images/admin_tree_folder.gif\"/>",
					str2,
					"  <font color=\"#0066FF\">(",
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
					"<img align=\"absmiddle\" src=\"images/admin_tree_line.gif\"/>",
					text,
					"<img align=\"absmiddle\" src=\"images/admin_tree_minusmiddle.gif\"/><img align=\"absmiddle\" src=\"images/admin_tree_folder.gif\"/>",
					str2,
					" <font color=\"#0066FF\">(",
					Myint,
					")</font>"
				});
			}
			return string.Concat(new object[]
			{
				"<img align=\"absmiddle\" src=\"images/admin_tree_line.gif\"/>",
				text,
				"<img align=\"absmiddle\" src=\"images/admin_tree_plusmiddle.gif\"/><img align=\"absmiddle\" src=\"images/admin_tree_folder.gif\"/>",
				str2,
				" <font color=\"#0066FF\">(",
				Myint,
				")</font>"
			});
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x001279D4 File Offset: 0x00125BD4
		protected void GvColumns_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			Train_XueDuanColumns train_XueDuanColumns = new Train_XueDuanColumns();
			int index = Convert.ToInt32(e.CommandArgument);
			int num = int.Parse(this.GvColumns.DataKeys[index].Value.ToString());
			if (e.CommandName == "Down")
			{
				train_XueDuanColumns.MoveUpOrDown(num, true);
				this.BindGridView();
			}
			if (e.CommandName == "Up")
			{
				train_XueDuanColumns.MoveUpOrDown(num, false);
				this.BindGridView();
			}
			if (e.CommandName == "DeleteAll")
			{
				if (train_XueDuanColumns.DeleteAll(num) == 1)
				{
					MessageBox.Show(this, "该栏目下还有子栏目,不能清空栏目的文章");
				}
				else
				{
					this.BindGridView();
					MessageBox.Show(this, "已经把该栏目的文章彻底删除！");
				}
			}
			if (e.CommandName == "Delete")
			{
				int num2 = train_XueDuanColumns.Delete(num);
				if (num2 == 0)
				{
					MessageBox.Show(this, "删除栏目成功！");
				}
				else if (num2 == 1)
				{
					MessageBox.Show(this, "栏目存在子类！");
				}
				else
				{
					MessageBox.Show(this, "未知错误,请与管理员联系！");
				}
				this.BindGridView();
			}
			if (e.CommandName == "AddClass")
			{
				base.Response.Redirect("admin_Train_XueDuanColumns_add.aspx?ColumnID=" + num);
			}
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x00127B0C File Offset: 0x00125D0C
		protected void GvColumns_RowCreated(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDelete");
				LinkButton linkButton2 = (LinkButton)e.Row.FindControl("btnUp");
				LinkButton linkButton3 = (LinkButton)e.Row.FindControl("btnDown");
				LinkButton linkButton4 = (LinkButton)e.Row.FindControl("btnDeleteAll");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton2.CommandArgument = e.Row.RowIndex.ToString();
				linkButton3.CommandArgument = e.Row.RowIndex.ToString();
				linkButton4.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.Attributes.Add("onclick", "javascript:return confirm('该操作不可恢复!建议直接修改栏目名称或设置为栏目不可见!是否真的要删除该栏目！');");
			}
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x00127BFF File Offset: 0x00125DFF
		protected void GvColumns_RowDeleting(object sender, GridViewDeleteEventArgs e)
		{
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x00127C04 File Offset: 0x00125E04
		protected void GvColumns_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=\"\"");
				e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor=\"#eeeeee\"");
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000DBB RID: 3515 RVA: 0x00127C54 File Offset: 0x00125E54
		private string UserId
		{
			get
			{
				MembershipUser user = Membership.GetUser();
				if (user != null)
				{
					return user.ProviderUserKey.ToString();
				}
				return "00000000-0000-0000-0000-000000000000";
			}
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x00127C7B File Offset: 0x00125E7B
		protected void btnReCount_Click(object sender, EventArgs e)
		{
			this.bllColumn.ReCountColumn("", "columnOrder asc");
			this.BindGridView();
		}

		// Token: 0x04001DB4 RID: 7604
		private Train_XueDuanColumns bllColumn = new Train_XueDuanColumns();

		// Token: 0x04001DB5 RID: 7605
		protected Label lbInfo;

		// Token: 0x04001DB6 RID: 7606
		protected Panel Panel1;

		// Token: 0x04001DB7 RID: 7607
		protected GridView GvColumns;

		// Token: 0x04001DB8 RID: 7608
		protected LinkButton btnReCount;
	}
}

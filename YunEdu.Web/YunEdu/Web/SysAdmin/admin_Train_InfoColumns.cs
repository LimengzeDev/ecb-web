using System;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;

namespace YunEdu.Web.SysAdmin
{
	// Token: 0x020001CD RID: 461
	public class admin_Train_InfoColumns : Page
	{
		// Token: 0x06000D5F RID: 3423 RVA: 0x0012242D File Offset: 0x0012062D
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

		// Token: 0x06000D60 RID: 3424 RVA: 0x00122455 File Offset: 0x00120655
		private void BindGridView()
		{
			this.GvColumns.DataSource = this.bllColumn.GetList("");
			this.GvColumns.DataBind();
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x00122480 File Offset: 0x00120680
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

		// Token: 0x06000D62 RID: 3426 RVA: 0x001225FC File Offset: 0x001207FC
		protected void GvColumns_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			Train_InfoColumns train_InfoColumns = new Train_InfoColumns();
			int index = Convert.ToInt32(e.CommandArgument);
			int num = int.Parse(this.GvColumns.DataKeys[index].Value.ToString());
			if (e.CommandName == "Down")
			{
				train_InfoColumns.MoveUpOrDown(num, true);
				this.BindGridView();
			}
			if (e.CommandName == "Up")
			{
				train_InfoColumns.MoveUpOrDown(num, false);
				this.BindGridView();
			}
			if (e.CommandName == "DeleteAll")
			{
				if (train_InfoColumns.DeleteAll(num) == 1)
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
				int num2 = train_InfoColumns.Delete(num);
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
				base.Response.Redirect("admin_Train_InfoColumns_add.aspx?ColumnID=" + num);
			}
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x00122734 File Offset: 0x00120934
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

		// Token: 0x06000D64 RID: 3428 RVA: 0x00122827 File Offset: 0x00120A27
		protected void GvColumns_RowDeleting(object sender, GridViewDeleteEventArgs e)
		{
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x0012282C File Offset: 0x00120A2C
		protected void GvColumns_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=\"\"");
				e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor=\"#eeeeee\"");
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000D66 RID: 3430 RVA: 0x0012287C File Offset: 0x00120A7C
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

		// Token: 0x06000D67 RID: 3431 RVA: 0x001228A3 File Offset: 0x00120AA3
		protected void btnReCount_Click(object sender, EventArgs e)
		{
			this.bllColumn.ReCountColumn("", "columnOrder asc");
			this.BindGridView();
		}

		// Token: 0x04001CCC RID: 7372
		private Train_InfoColumns bllColumn = new Train_InfoColumns();

		// Token: 0x04001CCD RID: 7373
		protected Label lbInfo;

		// Token: 0x04001CCE RID: 7374
		protected Panel Panel1;

		// Token: 0x04001CCF RID: 7375
		protected GridView GvColumns;

		// Token: 0x04001CD0 RID: 7376
		protected LinkButton btnReCount;
	}
}

using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200009E RID: 158
	public class xy_app_msg_cate : Page
	{
		// Token: 0x06000411 RID: 1041 RVA: 0x00053728 File Offset: 0x00051928
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Bind();
			}
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0005374C File Offset: 0x0005194C
		private void Bind()
		{
			this.gvData.DataSource = this.bll_msgcate.GetList(0, "1=1", "orderId");
			this.gvData.DataBind();
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00053780 File Offset: 0x00051980
		public string Catename(string name, int depth)
		{
			string result = null;
			bool flag = depth == 1;
			if (flag)
			{
				result = name;
			}
			else
			{
				bool flag2 = depth >= 2;
				if (flag2)
				{
					string str = null;
					for (int i = 0; i < depth - 1; i++)
					{
						str += "&nbsp;&nbsp;&nbsp;";
					}
					result = str + name;
				}
			}
			return result;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x000537E4 File Offset: 0x000519E4
		protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			string text = e.CommandArgument.ToString();
			bool flag = e.CommandName == "Up";
			if (flag)
			{
				this.bll_msgcate.MoveUp(text);
				this.Bind();
			}
			bool flag2 = e.CommandName == "Down";
			if (flag2)
			{
				this.bll_msgcate.MoveDown(text);
				this.Bind();
			}
			bool flag3 = e.CommandName == "Del";
			if (flag3)
			{
				bool flag4 = this.bll_msgcate.GetRecordCount(string.Format("pId={0}", text)) > 0;
				if (flag4)
				{
					MessageBox.Show(this, "存在子节点，请先清空子节点！");
				}
				else
				{
					bool flag5 = this.bll_msgcate.Del(text);
					if (flag5)
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('删除成功！');ParentLoad();</script>");
						this.Bind();
					}
					else
					{
						MessageBox.Show(this, "删除失败！");
					}
				}
			}
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x000538E0 File Offset: 0x00051AE0
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				LinkButton linkButton = e.Row.FindControl("lbDel") as LinkButton;
				linkButton.Attributes.Add("onclick", "javascript:return confirm('该操作不可恢复!是否真的要删除该类型！');");
				Label label = (Label)e.Row.FindControl("lbl_isshow");
				string text = dataRowView["isShow"].ToString();
				string a = text;
				if (!(a == "0"))
				{
					if (!(a == "1"))
					{
						if (a == "2")
						{
							label.Text = "有信息才显示";
						}
					}
					else
					{
						label.Text = "总是显示";
					}
				}
				else
				{
					label.Text = "不显示";
				}
			}
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x000539C6 File Offset: 0x00051BC6
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000918 RID: 2328
		private xy_app_msg_cate bll_msgcate = new xy_app_msg_cate();

		// Token: 0x04000919 RID: 2329
		protected HtmlForm form1;

		// Token: 0x0400091A RID: 2330
		protected Panel pnlAdminTop;

		// Token: 0x0400091B RID: 2331
		protected Button btnSearch;

		// Token: 0x0400091C RID: 2332
		protected GridView gvData;
	}
}

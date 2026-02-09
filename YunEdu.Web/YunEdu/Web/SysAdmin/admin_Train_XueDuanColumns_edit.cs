using System;
using System.Data;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.SysAdmin
{
	// Token: 0x020001DE RID: 478
	public class admin_Train_XueDuanColumns_edit : Page
	{
		// Token: 0x06000DC6 RID: 3526 RVA: 0x00128358 File Offset: 0x00126558
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["ColumnId"] != null)
			{
				this._columnId = base.Request.QueryString["ColumnId"].ToString();
			}
			else
			{
				this._columnId = "0";
			}
			if (!base.IsPostBack)
			{
				this.bllColumn.BindColumnList("", this.ddlParentId, "");
				this.ddlParentId.Items[0].Text = "作为一级栏目";
				this.BindColumnElseList(this._columnId);
				this.ShowInfo(int.Parse(this._columnId));
			}
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x00128404 File Offset: 0x00126604
		private void ShowInfo(int ColumnID)
		{
			this.modelColumn = this.bllColumn.GetModel(ColumnID);
			this.txtSummary.Text = this.modelColumn.ColumnIntro;
			this._siteId = this.modelColumn.ApplicationId.ToString();
			this.txtColumnName.Text = this.modelColumn.ColumnName;
			this.txtColumnPic.Text = this.modelColumn.ColumnPic;
			this.txtColumnUrl.Text = this.modelColumn.ColumnUrl;
			this.txtContentNum.Text = this.modelColumn.ContentNum.ToString();
			ListItem listItem = this.ddlContentStyle.Items.FindByText(this.modelColumn.ColumnStyle);
			YunEdu.Common.Controls.SetChecked(this.cblColumnDock, this.modelColumn.ColumnDock.ToString(), ",");
			if (listItem != null)
			{
				listItem.Selected = true;
			}
			listItem = this.ddlColumnUrlTarget.Items.FindByValue(this.modelColumn.ColumnUrlTarget);
			if (listItem != null)
			{
				listItem.Selected = true;
			}
			listItem = this.ddlParentId.Items.FindByValue(this.modelColumn.ParentID.ToString());
			if (listItem != null)
			{
				listItem.Selected = true;
			}
			listItem = this.ddlAppList.Items.FindByValue(this.modelColumn.ApplicationId.ToString());
			if (listItem != null)
			{
				listItem.Selected = true;
			}
			this.BindThemes(this.modelColumn.ColumnStyle);
			listItem = this.ddlListStyle.Items.FindByValue(this.modelColumn.ListStyle.ToString());
			if (listItem != null)
			{
				listItem.Selected = true;
			}
			listItem = this.ddlColumnType.Items.FindByValue(this.modelColumn.ColumnType.ToString());
			if (listItem != null)
			{
				listItem.Selected = true;
			}
			this._siteName = "";
			this._siteColumnName = "";
			this.txtSiteColumnName.Value = this._siteColumnName;
			this.txtSiteName.Value = this._siteName;
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x00128630 File Offset: 0x00126830
		private void BindThemes(string siteTheme)
		{
			string path = base.Server.MapPath("~/App_Themes/");
			string modelSearchPattern = "Site*";
			this.ddlContentStyle.DataSource = StringPlus.GetDirectoryName(path, modelSearchPattern, false);
			this.ddlContentStyle.DataBind();
			ListItem listItem = this.ddlContentStyle.Items.FindByText(siteTheme);
			if (listItem != null)
			{
				listItem.Selected = true;
			}
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x00128690 File Offset: 0x00126890
		private void BindColumnElseList(string columnId)
		{
			this.ddlColumnElse.Items.Clear();
			YunEdu.BLL.Train_XueDuanColumns train_XueDuanColumns = new YunEdu.BLL.Train_XueDuanColumns();
			YunEdu.Model.Train_XueDuanColumns model = train_XueDuanColumns.GetModel(int.Parse(columnId));
			foreach (object obj in train_XueDuanColumns.GetList("ParentId=" + model.ParentID.ToString()).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string text = dataRow["ColumnName"].ToString();
				if (dataRow["ColumnId"].ToString().Equals(columnId))
				{
					text += "[不改变位置]";
				}
				ListItem item = new ListItem(text, dataRow["ColumnId"].ToString());
				this.ddlColumnElse.Items.Add(item);
			}
			this.ddlColumnElse.Items.Insert(0, new ListItem("放在最前", "0"));
			this.ddlColumnElse.SelectedIndex = this.ddlColumnElse.Items.IndexOf(this.ddlColumnElse.Items.FindByValue(columnId));
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x001287E0 File Offset: 0x001269E0
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			string text = "";
			if (this.txtColumnName.Text == "")
			{
				text += "类别名称不能为空！\\n";
			}
			if (text != "")
			{
				MessageBox.Show(this, text);
				return;
			}
			string text2 = this.txtColumnName.Text;
			int parentID = int.Parse(this.ddlParentId.SelectedValue);
			string text3 = this.txtSummary.Text;
			this.ddlAppList.SelectedValue.ToString();
			string text4 = this.txtColumnPic.Text;
			string text5 = this.txtColumnUrl.Text;
			string columnUrlTarget = this.ddlColumnUrlTarget.SelectedValue.ToString();
			string columnStyle = this.ddlContentStyle.SelectedValue.ToString();
			string @checked = YunEdu.Common.Controls.GetChecked(this.cblColumnDock, ",");
			string text6 = this.txtContentNum.Text;
			string s = this.ddlListStyle.SelectedValue.ToString();
			int columnOrderId = int.Parse(this.ddlColumnElse.SelectedValue);
			string selectedValue = this.ddlColumnType.SelectedValue;
			string value = this.txtSiteColumnName.Value;
			string value2 = this.txtSiteName.Value;
			string g = "00000000-0000-0000-0000-000000000000";
			string s2;
			if (value == null || value.Equals(""))
			{
				s2 = "0";
			}
			else
			{
				this.modelColumn = this.bllColumn.GetModelByColumnName(new Guid(g), value);
				if (this.modelColumn != null)
				{
					s2 = this.modelColumn.ColumnID.ToString();
				}
				else
				{
					s2 = "0";
				}
			}
			YunEdu.Model.Train_XueDuanColumns model = this.bllColumn.GetModel(int.Parse(this._columnId));
			if (model != null)
			{
				model.ColumnName = text2;
				model.ParentID = parentID;
				model.ColumnIntro = text3;
				model.ApplicationId = new Guid("00000000-0000-0000-0000-000000000000");
				model.ColumnPic = text4;
				model.ColumnUrl = text5;
				model.ColumnUrlTarget = columnUrlTarget;
				model.ColumnStyle = columnStyle;
				model.ColumnDock = @checked;
				model.ContentNum = int.Parse(text6);
				model.ListStyle = int.Parse(s);
				model.ColumnOrderId = columnOrderId;
				model.ColumnType = int.Parse(selectedValue);
				model.SubColumnId = int.Parse(s2);
				model.SubAppId = new Guid(g);
				model.IsRelated = false;
				this.bllColumn.Update(model);
			}
			base.Response.Redirect("admin_Train_XueDuanColumns.aspx");
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000DCB RID: 3531 RVA: 0x00128A60 File Offset: 0x00126C60
		public string UserId
		{
			get
			{
				if (base.User.Identity.IsAuthenticated)
				{
					MembershipUser user = Membership.GetUser();
					if (user != null)
					{
						return user.ProviderUserKey.ToString();
					}
					return "00000000-0000-0000-0000-000000000000";
				}
				else if (this.Session["UserId"] != null)
				{
					if (this.Session["UserId"].ToString().Equals(""))
					{
						return "00000000-0000-0000-0000-000000000000";
					}
					return this.Session["UserId"].ToString();
				}
				else
				{
					if (base.Request.Cookies["UserId"] == null)
					{
						return "00000000-0000-0000-0000-000000000000";
					}
					if (base.Request.Cookies["UserId"].Value.ToString().Equals(""))
					{
						return "00000000-0000-0000-0000-000000000000";
					}
					return base.Request.Cookies["UserId"].Value.ToString();
				}
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x00128B58 File Offset: 0x00126D58
		public string UserName
		{
			get
			{
				if (base.User.Identity.IsAuthenticated)
				{
					MembershipUser user = Membership.GetUser();
					if (user != null)
					{
						return user.UserName;
					}
					return "";
				}
				else if (this.Session["UserName"] != null)
				{
					if (this.Session["UserName"].ToString().Equals(""))
					{
						return "";
					}
					return this.Session["UserName"].ToString();
				}
				else
				{
					if (base.Request.Cookies["UserName"] == null)
					{
						return "";
					}
					if (base.Request.Cookies["UserName"].Value.ToString().Equals(""))
					{
						return "";
					}
					return base.Request.Cookies["UserName"].Value.ToString();
				}
			}
		}

		// Token: 0x04001DCF RID: 7631
		public string _siteId = "";

		// Token: 0x04001DD0 RID: 7632
		private string _columnId = "";

		// Token: 0x04001DD1 RID: 7633
		public string _siteColumnId;

		// Token: 0x04001DD2 RID: 7634
		public string _siteName;

		// Token: 0x04001DD3 RID: 7635
		public string _siteColumnName;

		// Token: 0x04001DD4 RID: 7636
		private YunEdu.Model.Train_XueDuanColumns modelColumn = new YunEdu.Model.Train_XueDuanColumns();

		// Token: 0x04001DD5 RID: 7637
		private YunEdu.BLL.Train_XueDuanColumns bllColumn = new YunEdu.BLL.Train_XueDuanColumns();

		// Token: 0x04001DD6 RID: 7638
		protected DropDownList ddlParentId;

		// Token: 0x04001DD7 RID: 7639
		protected TextBox txtColumnName;

		// Token: 0x04001DD8 RID: 7640
		protected TextBox txtSummary;

		// Token: 0x04001DD9 RID: 7641
		protected DropDownList ddlAppList;

		// Token: 0x04001DDA RID: 7642
		protected TextBox txtColumnPic;

		// Token: 0x04001DDB RID: 7643
		protected TextBox txtColumnUrl;

		// Token: 0x04001DDC RID: 7644
		protected HtmlSelect ddlSiteName;

		// Token: 0x04001DDD RID: 7645
		protected HtmlSelect ddlSiteColumnId;

		// Token: 0x04001DDE RID: 7646
		protected HtmlInputHidden txtSiteName;

		// Token: 0x04001DDF RID: 7647
		protected HtmlInputHidden txtSiteColumnName;

		// Token: 0x04001DE0 RID: 7648
		protected DropDownList ddlColumnUrlTarget;

		// Token: 0x04001DE1 RID: 7649
		protected DropDownList ddlContentStyle;

		// Token: 0x04001DE2 RID: 7650
		protected TextBox txtContentNum;

		// Token: 0x04001DE3 RID: 7651
		protected DropDownList ddlListStyle;

		// Token: 0x04001DE4 RID: 7652
		protected DropDownList ddlColumnElse;

		// Token: 0x04001DE5 RID: 7653
		protected CheckBoxList cblColumnDock;

		// Token: 0x04001DE6 RID: 7654
		protected DropDownList ddlColumnType;

		// Token: 0x04001DE7 RID: 7655
		protected Button btnAdd;
	}
}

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
	// Token: 0x020001CF RID: 463
	public class admin_Train_InfoColumns_edit : Page
	{
		// Token: 0x06000D70 RID: 3440 RVA: 0x00122F34 File Offset: 0x00121134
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

		// Token: 0x06000D71 RID: 3441 RVA: 0x00122FE0 File Offset: 0x001211E0
		private void ShowInfo(int ColumnID)
		{
			this.modelColumn = this.bllColumn.GetModel(ColumnID);
			this.txtSummary.Text = this.modelColumn.ColumnIntro;
			this._siteId = this.modelColumn.ApplicationId.ToString();
			this.txtColumnName.Text = this.modelColumn.ColumnName;
			this.txtColumnPic.Text = this.modelColumn.ColumnPic;
			this.txtColumnUrl.Text = this.modelColumn.ColumnUrl;
			this.txtContentNum.Text = this.modelColumn.ContentNum.ToString();
			this.txtColumnStyle.Text = this.modelColumn.ColumnStyle;
			ListItem listItem = null;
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

		// Token: 0x06000D72 RID: 3442 RVA: 0x001231F8 File Offset: 0x001213F8
		private void BindColumnElseList(string columnId)
		{
			this.ddlColumnElse.Items.Clear();
			YunEdu.BLL.Train_InfoColumns train_InfoColumns = new YunEdu.BLL.Train_InfoColumns();
			YunEdu.Model.Train_InfoColumns model = train_InfoColumns.GetModel(int.Parse(columnId));
			foreach (object obj in train_InfoColumns.GetList("ParentId=" + model.ParentID.ToString()).Tables[0].Rows)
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

		// Token: 0x06000D73 RID: 3443 RVA: 0x00123348 File Offset: 0x00121548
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
			string columnStyle = this.txtColumnStyle.Text.Trim();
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
			YunEdu.Model.Train_InfoColumns model = this.bllColumn.GetModel(int.Parse(this._columnId));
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
			base.Response.Redirect("admin_Train_InfoColumns.aspx");
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000D74 RID: 3444 RVA: 0x001235C8 File Offset: 0x001217C8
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

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000D75 RID: 3445 RVA: 0x001236C0 File Offset: 0x001218C0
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

		// Token: 0x04001CE7 RID: 7399
		public string _siteId = "";

		// Token: 0x04001CE8 RID: 7400
		private string _columnId = "";

		// Token: 0x04001CE9 RID: 7401
		public string _siteColumnId;

		// Token: 0x04001CEA RID: 7402
		public string _siteName;

		// Token: 0x04001CEB RID: 7403
		public string _siteColumnName;

		// Token: 0x04001CEC RID: 7404
		private YunEdu.Model.Train_InfoColumns modelColumn = new YunEdu.Model.Train_InfoColumns();

		// Token: 0x04001CED RID: 7405
		private YunEdu.BLL.Train_InfoColumns bllColumn = new YunEdu.BLL.Train_InfoColumns();

		// Token: 0x04001CEE RID: 7406
		protected DropDownList ddlParentId;

		// Token: 0x04001CEF RID: 7407
		protected TextBox txtColumnName;

		// Token: 0x04001CF0 RID: 7408
		protected TextBox txtSummary;

		// Token: 0x04001CF1 RID: 7409
		protected DropDownList ddlAppList;

		// Token: 0x04001CF2 RID: 7410
		protected TextBox txtColumnPic;

		// Token: 0x04001CF3 RID: 7411
		protected TextBox txtColumnUrl;

		// Token: 0x04001CF4 RID: 7412
		protected HtmlSelect ddlSiteName;

		// Token: 0x04001CF5 RID: 7413
		protected HtmlSelect ddlSiteColumnId;

		// Token: 0x04001CF6 RID: 7414
		protected HtmlInputHidden txtSiteName;

		// Token: 0x04001CF7 RID: 7415
		protected HtmlInputHidden txtSiteColumnName;

		// Token: 0x04001CF8 RID: 7416
		protected DropDownList ddlColumnUrlTarget;

		// Token: 0x04001CF9 RID: 7417
		protected TextBox txtColumnStyle;

		// Token: 0x04001CFA RID: 7418
		protected TextBox txtContentNum;

		// Token: 0x04001CFB RID: 7419
		protected DropDownList ddlListStyle;

		// Token: 0x04001CFC RID: 7420
		protected DropDownList ddlColumnElse;

		// Token: 0x04001CFD RID: 7421
		protected CheckBoxList cblColumnDock;

		// Token: 0x04001CFE RID: 7422
		protected DropDownList ddlColumnType;

		// Token: 0x04001CFF RID: 7423
		protected Button btnAdd;
	}
}

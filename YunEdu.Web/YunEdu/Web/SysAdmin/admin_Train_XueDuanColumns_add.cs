using System;
using System.Configuration;
using System.IO;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.SysAdmin
{
	// Token: 0x020001DD RID: 477
	public class admin_Train_XueDuanColumns_add : Page
	{
		// Token: 0x06000DBE RID: 3518 RVA: 0x00127CAC File Offset: 0x00125EAC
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
				this.bllColumn.BindColumnList("", this.ddlParentId, this._columnId);
				ListItem listItem = this.ddlAppList.Items.FindByValue("");
				if (listItem != null)
				{
					listItem.Selected = true;
				}
				this.ddlParentId.Items[0].Text = "作为一级栏目";
				this.BindThemes();
			}
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x00127D62 File Offset: 0x00125F62
		protected override void OnInit(EventArgs e)
		{
			this.SetUserUploadFilesPath();
			base.OnInit(e);
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x00127D74 File Offset: 0x00125F74
		private void SetUserUploadFilesPath()
		{
			string text = ConfigurationManager.AppSettings["FCKeditor:UserFilesPath"];
			string str = base.Server.MapPath(text);
			string path = str + this.UserName;
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			string value = text + base.Request.Cookies["UserName"].Value.ToString() + "/";
			if (this.Session["FCKeditor:UserFilesPath"] == null)
			{
				this.Session.Add("FCKeditor:UserFilesPath", value);
				return;
			}
			this.Session["FCKeditor:UserFilesPath"] = value;
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x00127E24 File Offset: 0x00126024
		private void BindThemes()
		{
			string path = base.Server.MapPath("~/App_Themes/");
			string modelSearchPattern = "Site*";
			this.ddlContentStyle.DataSource = StringPlus.GetDirectoryName(path, modelSearchPattern, false);
			this.ddlContentStyle.DataBind();
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x00127E68 File Offset: 0x00126068
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			string text = "";
			if (this.txtColumnName.Text == "")
			{
				text += "ColumnName不能为空！\\n";
			}
			if (text != "")
			{
				MessageBox.Show(this, text);
				return;
			}
			string text2 = this.txtColumnName.Text;
			string text3 = this.txtSummary.Text;
			this.ddlAppList.SelectedValue.ToString();
			string text4 = this.txtColumnPic.Text;
			string text5 = this.txtColumnUrl.Text;
			string columnUrlTarget = this.ddlColumnUrlTarget.SelectedValue.ToString();
			string columnStyle = this.ddlContentStyle.SelectedValue.ToString();
			string @checked = YunEdu.Common.Controls.GetChecked(this.cblColumnDock, ",");
			string text6 = this.txtContentNum.Text;
			string s = this.ddlListStyle.SelectedValue.ToString();
			string selectedValue = this.ddlColumnType.SelectedValue;
			string value = this.txtSiteColumnName.Value;
			string value2 = this.txtSiteName.Value;
			string g;
			if (value2 == null || value2.Equals(""))
			{
				g = "00000000-0000-0000-0000-000000000000";
			}
			else
			{
				g = "00000000-0000-0000-0000-000000000000";
			}
			string s2;
			if (value == null || value.Equals(""))
			{
				s2 = "0";
			}
			else
			{
				YunEdu.Model.Train_XueDuanColumns train_XueDuanColumns = new YunEdu.Model.Train_XueDuanColumns();
				train_XueDuanColumns = this.bllColumn.GetModelByColumnName(new Guid(g), value);
				if (train_XueDuanColumns != null)
				{
					s2 = train_XueDuanColumns.ColumnID.ToString();
				}
				else
				{
					s2 = "0";
				}
			}
			YunEdu.Model.Train_XueDuanColumns train_XueDuanColumns2 = new YunEdu.Model.Train_XueDuanColumns();
			train_XueDuanColumns2.ParentID = Convert.ToInt32(this.ddlParentId.SelectedValue);
			train_XueDuanColumns2.ColumnName = text2;
			train_XueDuanColumns2.ColumnIntro = text3;
			train_XueDuanColumns2.ApplicationId = new Guid("00000000-0000-0000-0000-000000000000");
			train_XueDuanColumns2.ColumnPic = text4;
			train_XueDuanColumns2.ColumnUrl = text5;
			train_XueDuanColumns2.ColumnUrlTarget = columnUrlTarget;
			train_XueDuanColumns2.ColumnStyle = columnStyle;
			train_XueDuanColumns2.ColumnDock = @checked;
			train_XueDuanColumns2.ContentNum = int.Parse(text6);
			train_XueDuanColumns2.ListStyle = int.Parse(s);
			train_XueDuanColumns2.ColumnType = int.Parse(selectedValue);
			train_XueDuanColumns2.SubColumnId = int.Parse(s2);
			train_XueDuanColumns2.SubAppId = new Guid(g);
			train_XueDuanColumns2.IsRelated = this.chkIsRelated.Checked;
			YunEdu.BLL.Train_XueDuanColumns train_XueDuanColumns3 = new YunEdu.BLL.Train_XueDuanColumns();
			text2 = text2.Replace("，", ",");
			foreach (string text7 in text2.Split(new char[]
			{
				','
			}))
			{
				train_XueDuanColumns2.ColumnName = text7.Trim();
				if (train_XueDuanColumns2.ColumnIntro.Equals(""))
				{
					train_XueDuanColumns2.ColumnIntro = text7;
				}
				train_XueDuanColumns3.Add(train_XueDuanColumns2);
				train_XueDuanColumns2.ColumnIntro = "";
			}
			base.Response.Redirect("admin_Train_XueDuanColumns.aspx");
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000DC3 RID: 3523 RVA: 0x00128150 File Offset: 0x00126350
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

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000DC4 RID: 3524 RVA: 0x00128248 File Offset: 0x00126448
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

		// Token: 0x04001DB9 RID: 7609
		private string _columnId = "";

		// Token: 0x04001DBA RID: 7610
		private YunEdu.BLL.Train_XueDuanColumns bllColumn = new YunEdu.BLL.Train_XueDuanColumns();

		// Token: 0x04001DBB RID: 7611
		public string _siteColumnId;

		// Token: 0x04001DBC RID: 7612
		protected DropDownList ddlParentId;

		// Token: 0x04001DBD RID: 7613
		protected TextBox txtColumnName;

		// Token: 0x04001DBE RID: 7614
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04001DBF RID: 7615
		protected TextBox txtSummary;

		// Token: 0x04001DC0 RID: 7616
		protected DropDownList ddlAppList;

		// Token: 0x04001DC1 RID: 7617
		protected TextBox txtColumnPic;

		// Token: 0x04001DC2 RID: 7618
		protected TextBox txtColumnUrl;

		// Token: 0x04001DC3 RID: 7619
		protected CheckBox chkIsRelated;

		// Token: 0x04001DC4 RID: 7620
		protected HtmlSelect ddlSiteName;

		// Token: 0x04001DC5 RID: 7621
		protected HtmlSelect ddlSiteColumnId;

		// Token: 0x04001DC6 RID: 7622
		protected HtmlInputHidden txtSiteName;

		// Token: 0x04001DC7 RID: 7623
		protected HtmlInputHidden txtSiteColumnName;

		// Token: 0x04001DC8 RID: 7624
		protected DropDownList ddlColumnUrlTarget;

		// Token: 0x04001DC9 RID: 7625
		protected DropDownList ddlContentStyle;

		// Token: 0x04001DCA RID: 7626
		protected TextBox txtContentNum;

		// Token: 0x04001DCB RID: 7627
		protected DropDownList ddlListStyle;

		// Token: 0x04001DCC RID: 7628
		protected CheckBoxList cblColumnDock;

		// Token: 0x04001DCD RID: 7629
		protected DropDownList ddlColumnType;

		// Token: 0x04001DCE RID: 7630
		protected Button btnAdd;
	}
}

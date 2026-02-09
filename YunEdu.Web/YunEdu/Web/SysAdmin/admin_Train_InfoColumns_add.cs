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
	// Token: 0x020001CE RID: 462
	public class admin_Train_InfoColumns_add : Page
	{
		// Token: 0x06000D69 RID: 3433 RVA: 0x001228D4 File Offset: 0x00120AD4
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
			}
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x00122984 File Offset: 0x00120B84
		protected override void OnInit(EventArgs e)
		{
			this.SetUserUploadFilesPath();
			base.OnInit(e);
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x00122994 File Offset: 0x00120B94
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

		// Token: 0x06000D6C RID: 3436 RVA: 0x00122A44 File Offset: 0x00120C44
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
			string columnStyle = this.txtColumnStyle.Text.Trim();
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
				YunEdu.Model.Train_InfoColumns train_InfoColumns = new YunEdu.Model.Train_InfoColumns();
				train_InfoColumns = this.bllColumn.GetModelByColumnName(new Guid(g), value);
				if (train_InfoColumns != null)
				{
					s2 = train_InfoColumns.ColumnID.ToString();
				}
				else
				{
					s2 = "0";
				}
			}
			YunEdu.Model.Train_InfoColumns train_InfoColumns2 = new YunEdu.Model.Train_InfoColumns();
			train_InfoColumns2.ParentID = Convert.ToInt32(this.ddlParentId.SelectedValue);
			train_InfoColumns2.ColumnName = text2;
			train_InfoColumns2.ColumnIntro = text3;
			train_InfoColumns2.ApplicationId = new Guid("00000000-0000-0000-0000-000000000000");
			train_InfoColumns2.ColumnPic = text4;
			train_InfoColumns2.ColumnUrl = text5;
			train_InfoColumns2.ColumnUrlTarget = columnUrlTarget;
			train_InfoColumns2.ColumnStyle = columnStyle;
			train_InfoColumns2.ColumnDock = @checked;
			train_InfoColumns2.ContentNum = int.Parse(text6);
			train_InfoColumns2.ListStyle = int.Parse(s);
			train_InfoColumns2.ColumnType = int.Parse(selectedValue);
			train_InfoColumns2.SubColumnId = int.Parse(s2);
			train_InfoColumns2.SubAppId = new Guid(g);
			train_InfoColumns2.IsRelated = this.chkIsRelated.Checked;
			YunEdu.BLL.Train_InfoColumns train_InfoColumns3 = new YunEdu.BLL.Train_InfoColumns();
			text2 = text2.Replace("，", ",");
			foreach (string text7 in text2.Split(new char[]
			{
				','
			}))
			{
				train_InfoColumns2.ColumnName = text7.Trim();
				if (train_InfoColumns2.ColumnIntro.Equals(""))
				{
					train_InfoColumns2.ColumnIntro = text7;
				}
				train_InfoColumns3.Add(train_InfoColumns2);
				train_InfoColumns2.ColumnIntro = "";
			}
			base.Response.Redirect("admin_Train_InfoColumns.aspx");
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000D6D RID: 3437 RVA: 0x00122D2C File Offset: 0x00120F2C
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

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000D6E RID: 3438 RVA: 0x00122E24 File Offset: 0x00121024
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

		// Token: 0x04001CD1 RID: 7377
		private string _columnId = "";

		// Token: 0x04001CD2 RID: 7378
		private YunEdu.BLL.Train_InfoColumns bllColumn = new YunEdu.BLL.Train_InfoColumns();

		// Token: 0x04001CD3 RID: 7379
		public string _siteColumnId;

		// Token: 0x04001CD4 RID: 7380
		protected DropDownList ddlParentId;

		// Token: 0x04001CD5 RID: 7381
		protected TextBox txtColumnName;

		// Token: 0x04001CD6 RID: 7382
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04001CD7 RID: 7383
		protected TextBox txtSummary;

		// Token: 0x04001CD8 RID: 7384
		protected DropDownList ddlAppList;

		// Token: 0x04001CD9 RID: 7385
		protected TextBox txtColumnPic;

		// Token: 0x04001CDA RID: 7386
		protected TextBox txtColumnUrl;

		// Token: 0x04001CDB RID: 7387
		protected CheckBox chkIsRelated;

		// Token: 0x04001CDC RID: 7388
		protected HtmlSelect ddlSiteName;

		// Token: 0x04001CDD RID: 7389
		protected HtmlSelect ddlSiteColumnId;

		// Token: 0x04001CDE RID: 7390
		protected HtmlInputHidden txtSiteName;

		// Token: 0x04001CDF RID: 7391
		protected HtmlInputHidden txtSiteColumnName;

		// Token: 0x04001CE0 RID: 7392
		protected DropDownList ddlColumnUrlTarget;

		// Token: 0x04001CE1 RID: 7393
		protected TextBox txtColumnStyle;

		// Token: 0x04001CE2 RID: 7394
		protected TextBox txtContentNum;

		// Token: 0x04001CE3 RID: 7395
		protected DropDownList ddlListStyle;

		// Token: 0x04001CE4 RID: 7396
		protected CheckBoxList cblColumnDock;

		// Token: 0x04001CE5 RID: 7397
		protected DropDownList ddlColumnType;

		// Token: 0x04001CE6 RID: 7398
		protected Button btnAdd;
	}
}

using System;
using System.Configuration;
using System.IO;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x020001F0 RID: 496
	public class admin_cms_content_cu : AdminCommonJC
	{
		// Token: 0x06000E7E RID: 3710 RVA: 0x00131270 File Offset: 0x0012F470
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["act"] != null)
			{
				this._act = base.Request.QueryString["act"].ToString();
			}
			if (base.Request.QueryString["id"] != null)
			{
				this._columnId = base.Request.QueryString["id"].ToString();
			}
			if (base.Request.QueryString["ContentId"] != null)
			{
				this._contentId = base.Request.QueryString["ContentId"].ToString();
			}
			if (base.User.IsInRole("SchoolAdmin") || base.User.IsInRole("admin"))
			{
				if (!base.User.IsInRole("Site"))
				{
					this.pnlAdmin.Visible = true;
				}
				else
				{
					this.pnlAdmin.Visible = false;
				}
			}
			else
			{
				this.pnlAdmin.Visible = false;
			}
			this.myCkeditor.Attributes.Add("style", "display:block");
			this.myUpload.Attributes.Add("style", "display:none");
			GetRecordByPageOrder.BindDropDownList(this.ddlParentId, null, "", "", "", "请选择", "");
			this.GetArea();
			if (!this.Page.IsPostBack)
			{
				this.BindThemes();
				if (this._act.Equals("edit"))
				{
					if (base.Request.UrlReferrer != null)
					{
						HttpCookie httpCookie = new HttpCookie("UrlRef_admin_cms_content_edit", base.Request.UrlReferrer.ToString());
						httpCookie.Expires = DateTime.Now.AddMinutes(20.0);
						base.Response.Cookies.Add(httpCookie);
					}
					this.ShowInfo(new Guid(this._contentId));
					this.InitAreaInfos();
					return;
				}
				this.txtAddDate.Text = DateTime.Now.ToString();
			}
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x00131498 File Offset: 0x0012F698
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x001314A4 File Offset: 0x0012F6A4
		private void InitAreaInfos()
		{
			if (!string.IsNullOrEmpty(this._siteId))
			{
				int schoolId = this.bllColumn.GetSchoolId(new Guid(this._siteId));
				if (schoolId != 0)
				{
					this.modelArea = this.bllArea.GetModel(schoolId);
					if (this.modelArea != null)
					{
						this.bllArea.BindAreaDropDown(this.S1, "", true, "", "请选择市", "", false);
						this.bllArea.BindAreaDropDown(this.S2, "", true, "", "请选择市", "", false);
						this.bllArea.BindAreaDropDown(this.S3, "", true, "", "请选择市", "", false);
						this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", true, "", "请选择市", "", false);
						string[] array = this.modelArea.ColumnPath.Split(new char[]
						{
							'|'
						});
						this.bllArea.BindAreaDropDown(this.S1, array[0], true, array[1], "请选择市", "", false);
						this.S1.Enabled = false;
						this.bllArea.BindAreaDropDown(this.S2, array[1], true, array[2], "请选择县区", "", false);
						this.S2.Enabled = false;
						this.bllArea.BindAreaDropDown(this.S3, array[2], true, array[3], "请选择学校", "", false);
						this.S3.Enabled = false;
						this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], true, "", "请选择附属学校", "", false);
						if (array.Length > 4)
						{
							this.ddlChildSchool.SelectedValue = array[4];
							this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
							this.ddlChildSchool.Enabled = false;
						}
						this.hidSchoolId.Value = this.modelArea.ColumnID.ToString();
					}
				}
			}
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x001316D0 File Offset: 0x0012F8D0
		private void BindColumns(string schoolId)
		{
			if (!string.IsNullOrEmpty(schoolId))
			{
				Guid siteId = this.bllColumn.GetSiteId(int.Parse(schoolId));
				if (siteId != Guid.Empty)
				{
					string strWhere = "ApplicationId='" + siteId + "'";
					this.bllColumn.BindColumnList(strWhere, this.ddlParentId, this.hidParentId.Value, true);
				}
			}
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x00131738 File Offset: 0x0012F938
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
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择附属学校", "", false);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hidChildSchool.Value;
					}
				}
				else if (!base.IsPostBack)
				{
					this.areaInfos.Visible = false;
				}
				this.BindColumns(array[3]);
				return;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				this.BindColumns(array[4]);
				if (!base.IsPostBack)
				{
					this.areaInfos.Visible = false;
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x00131BEC File Offset: 0x0012FDEC
		private void ShowInfo(Guid ContentId)
		{
			this.modelContent = this.bllContent.GetModel(ContentId);
			this._siteId = this.modelContent.ApplicationId.ToString();
			this._columnId = this.modelContent.ColumnID.ToString();
			this.txtContentTitle.Text = this.modelContent.ContentTitle;
			if (this.modelContent.IsFlexPaper)
			{
				this.txtFilePath.Text = this.modelContent.ContentText;
				this.txtContentText1.Text = this.modelContent.ContentText;
			}
			else
			{
				this.txtContentText1.Text = this.modelContent.ContentText;
			}
			this.txtContentFrom.Text = this.modelContent.ContentFrom;
			this.ddlParentId.SelectedIndex = this.ddlParentId.Items.IndexOf(this.ddlParentId.Items.FindByValue(this.modelContent.ColumnID.ToString()));
			this.chkIsPublished.Checked = this.modelContent.IsPublished;
			this.chkIsPrivate.Checked = this.modelContent.IsPrivate;
			this.chkIsTop.Checked = this.modelContent.IsTop;
			this.ddlContentType.SelectedIndex = this.ddlContentType.Items.IndexOf(this.ddlContentType.Items.FindByText(this.modelContent.ContentType));
			this.chkIsEliste.Checked = this.modelContent.IsElite;
			this.txtPicUrl.Value = this.modelContent.PictureUrl;
			this.txtPicShow.Src = this.modelContent.PictureUrl;
			this.chkLink.Checked = this.modelContent.IsLink;
			this.txtContentText2.Text = this.modelContent.Summary;
			this.txtAddDate.Text = this.modelContent.ContentPostDate.ToString();
			this.chkIsNews.Checked = this.modelContent.IsNews;
			this.chkIsShowVote.Checked = this.modelContent.IsShowVote;
			this.ddlColorIndex.SelectedValue = this.modelContent.ColorIndex.ToString();
			this.bllColumn.BindColumnList(" applicationId='" + this._siteId + "'", this.ddlParentId, this.modelContent.ColumnID.ToString(), true);
			this.hidParentId.Value = this.modelContent.ColumnID.ToString();
			this.ddlParentId.Enabled = false;
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x00131EC0 File Offset: 0x001300C0
		protected override void OnInit(EventArgs e)
		{
			if (base.User.Identity.Name == "")
			{
				this.Session["IsAuthorized"] = false;
			}
			else if (base.User.IsInRole("Site") || base.User.IsInRole("Admin"))
			{
				this.Session["IsAuthorized"] = true;
			}
			else
			{
				this.Session["IsAuthorized"] = false;
			}
			this.SetUserUploadFilesPath();
			base.OnInit(e);
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x00131F60 File Offset: 0x00130160
		private void SetUserUploadFilesPath()
		{
			if (base.UserName.Equals(""))
			{
				base.Response.Write("<script>alert('登录超时，请重新登录！');</script>");
				base.Response.Write("<script>window.location='/login.aspx';</script>");
				return;
			}
			string text = ConfigurationManager.AppSettings["FCKeditor:UserFilesPath"];
			string str = base.Server.MapPath(text);
			string path = str + base.UserName;
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			string value = text + base.UserName + "/";
			if (this.Session["FCKeditor:UserFilesPath"] == null)
			{
				this.Session.Add("FCKeditor:UserFilesPath", value);
				return;
			}
			this.Session["FCKeditor:UserFilesPath"] = value;
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x0013202C File Offset: 0x0013022C
		private void BindThemes()
		{
			string path = base.Server.MapPath("~/App_Themes/");
			string modelSearchPattern = "Site*";
			this.ddlTemplate.DataSource = StringPlus.GetDirectoryName(path, modelSearchPattern, false);
			this.ddlTemplate.DataBind();
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x00132070 File Offset: 0x00130270
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			if (!base.UserName.Equals(""))
			{
				string text = "";
				if (this.txtContentTitle.Text == "")
				{
					text += "标题不能为空！\\n";
				}
				if (this.txtContentText1.Text == "" && this.txtFilePath.Text == "")
				{
					text += "内容不能为空！\\n";
				}
				if (!PageValidate.IsNumber(this.ddlParentId.SelectedValue))
				{
					text += "所属栏目ID不是数字！\\n";
				}
				int columnID = 0;
				if (!int.TryParse(this.hidParentId.Value, out columnID))
				{
					text += "请选择所属栏目！\\n";
				}
				TimeSpan timeSpan = DateTime.Now.Subtract(DateTime.Parse(this.txtAddDate.Text));
				if (timeSpan.Days <= 0 && timeSpan.Hours <= 0 && timeSpan.Minutes <= 0 && timeSpan.Seconds <= 0)
				{
					text += "所选时间不能超过当天时间\\n";
				}
				if (text != "")
				{
					MessageBox.Show(this, text);
					return;
				}
				string text2 = this.txtContentTitle.Text;
				string text3 = this.txtContentText1.Text;
				string text4 = this.txtContentText2.Text;
				string text5 = this.txtContentFrom.Text;
				string selectedValue = this.ddlContentType.SelectedValue;
				bool @checked = this.chkIsPublished.Checked;
				bool checked2 = this.chkIsPrivate.Checked;
				bool checked3 = this.chkIsTop.Checked;
				string selectedValue2 = this.ddlTemplate.SelectedValue;
				bool checked4 = this.chkIsEliste.Checked;
				bool isPicture = !this.txtPicUrl.Value.Trim().Equals("");
				string value = this.txtPicUrl.Value;
				bool checked5 = this.chkLink.Checked;
				if (this._act.Equals("edit"))
				{
					this.modelContent = this.bllContent.GetModel(new Guid(this._contentId));
					if (this.modelContent.IsFlexPaper)
					{
						string contentText = this.modelContent.ContentText;
						string contentFrom = this.modelContent.ContentFrom;
					}
				}
				else
				{
					this.modelContent.ContentId = Guid.NewGuid();
					this.modelContent.ContentAgainsts = 0;
					this.modelContent.ContentAgrees = 0;
					this.modelContent.ForumId = new int?(0);
					this.modelContent.TopicId = new int?(0);
					this.modelContent.IsDeleted = false;
				}
				this.modelContent.ContentTitle = text2.Trim();
				this.modelContent.ColorIndex = new int?(int.Parse(this.ddlColorIndex.SelectedValue));
				this.modelContent.ColumnID = columnID;
				this.modelContent.IsPublished = @checked;
				this.modelContent.IsPrivate = checked2;
				this.modelContent.ContentStyle = selectedValue2;
				this.modelContent.ContentType = selectedValue;
				this.modelContent.IsTop = checked3;
				this.modelContent.IsElite = checked4;
				this.modelContent.IsPicture = isPicture;
				this.modelContent.PictureUrl = value;
				this.modelContent.IsLink = checked5;
				this.modelContent.Summary = text4;
				this.modelContent.ContentPostDate = DateTime.Parse(this.txtAddDate.Text);
				this.modelContent.IsNews = this.chkIsNews.Checked;
				this.modelContent.IsComment = this.chkIsComment.Checked;
				this.modelContent.IsShowVote = this.chkIsShowVote.Checked;
				this.modelContent.IsFlexPaper = false;
				this.modelContent.contentUpdateDate = DateTime.Now;
				this.modelContent.ContentText = text3;
				this.modelContent.ContentFrom = text5;
				bool flag;
				if (this._act.Equals("edit"))
				{
					flag = this.bllContent.Update(this.modelContent);
				}
				else
				{
					this.modelContent.TagIds = "";
					if (this.modelContent.Summary.Trim().Equals("") && this.modelContent.ContentText != null)
					{
						Random random = new Random();
						string firstString = StringPlus.GetFirstString(StringPlus.DelHTML(this.modelContent.ContentText.Trim()), random.Next(150, 200));
						this.modelContent.Summary = firstString;
					}
					YunEdu.Model.Cms_Columns model = this.bllColumn.GetModel(columnID);
					if (model != null)
					{
						this.modelContent.ApplicationId = model.ApplicationId;
						this.modelContent.ColumnPath = model.ColumnPath;
					}
					this.modelContent.UserId = new Guid(base.UserId);
					flag = this.bllContent.Add(this.modelContent);
				}
				if (flag)
				{
					MessageBox.ShowAndRedirect(this, "保存成功！", "admin_cms_contents.aspx?SiteId=" + this._siteId + "&MenuId=" + base.Request.QueryString["MenuId"].ToString());
					return;
				}
				MessageBox.Show(this, "保存失败！");
			}
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x001325AA File Offset: 0x001307AA
		protected void btnBack_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("admin_cms_contents.aspx?SiteId=" + this._siteId + "&MenuId=" + base.Request.QueryString["MenuId"].ToString());
		}

		// Token: 0x04001EB9 RID: 7865
		private string _siteId = string.Empty;

		// Token: 0x04001EBA RID: 7866
		public string _columnId;

		// Token: 0x04001EBB RID: 7867
		public string _contentId = "";

		// Token: 0x04001EBC RID: 7868
		public string _flexpaper = "false";

		// Token: 0x04001EBD RID: 7869
		private YunEdu.Model.Cms_Contents modelContent = new YunEdu.Model.Cms_Contents();

		// Token: 0x04001EBE RID: 7870
		private YunEdu.BLL.Cms_Contents bllContent = new YunEdu.BLL.Cms_Contents();

		// Token: 0x04001EBF RID: 7871
		private YunEdu.BLL.Cms_Columns bllColumn = new YunEdu.BLL.Cms_Columns();

		// Token: 0x04001EC0 RID: 7872
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001EC1 RID: 7873
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001EC2 RID: 7874
		private string _act = "add";

		// Token: 0x04001EC3 RID: 7875
		protected HtmlForm form1;

		// Token: 0x04001EC4 RID: 7876
		protected HtmlTableRow areaInfos;

		// Token: 0x04001EC5 RID: 7877
		protected DropDownList S1;

		// Token: 0x04001EC6 RID: 7878
		protected DropDownList S2;

		// Token: 0x04001EC7 RID: 7879
		protected DropDownList S3;

		// Token: 0x04001EC8 RID: 7880
		protected DropDownList ddlChildSchool;

		// Token: 0x04001EC9 RID: 7881
		protected DropDownList ddlParentId;

		// Token: 0x04001ECA RID: 7882
		protected HiddenField hidParentId;

		// Token: 0x04001ECB RID: 7883
		protected TextBox txtContentTitle;

		// Token: 0x04001ECC RID: 7884
		protected DropDownList ddlColorIndex;

		// Token: 0x04001ECD RID: 7885
		protected DropDownList ddlContentType;

		// Token: 0x04001ECE RID: 7886
		protected HtmlInputText txtPicUrl;

		// Token: 0x04001ECF RID: 7887
		protected HtmlImage txtPicShow;

		// Token: 0x04001ED0 RID: 7888
		protected TextBox txtContentFrom;

		// Token: 0x04001ED1 RID: 7889
		protected Panel myCkeditor;

		// Token: 0x04001ED2 RID: 7890
		protected TextBox txtContentText1;

		// Token: 0x04001ED3 RID: 7891
		protected Panel myUpload;

		// Token: 0x04001ED4 RID: 7892
		protected TextBox txtFilePath;

		// Token: 0x04001ED5 RID: 7893
		protected TextBox txtContentText2;

		// Token: 0x04001ED6 RID: 7894
		protected TextBox txtAddDate;

		// Token: 0x04001ED7 RID: 7895
		protected CheckBox chkIsPublished;

		// Token: 0x04001ED8 RID: 7896
		protected CheckBox chkIsNews;

		// Token: 0x04001ED9 RID: 7897
		protected CheckBox chkIsPrivate;

		// Token: 0x04001EDA RID: 7898
		protected CheckBox chkIsTop;

		// Token: 0x04001EDB RID: 7899
		protected CheckBox chkIsEliste;

		// Token: 0x04001EDC RID: 7900
		protected CheckBox chkLink;

		// Token: 0x04001EDD RID: 7901
		protected CheckBox chkIsComment;

		// Token: 0x04001EDE RID: 7902
		protected DropDownList ddlTemplate;

		// Token: 0x04001EDF RID: 7903
		protected Panel pnlAdmin;

		// Token: 0x04001EE0 RID: 7904
		protected CheckBox chkIsShowVote;

		// Token: 0x04001EE1 RID: 7905
		protected CheckBox chkDownLoadFile;

		// Token: 0x04001EE2 RID: 7906
		protected CheckBox chkTorrent;

		// Token: 0x04001EE3 RID: 7907
		protected CheckBox chkRar;

		// Token: 0x04001EE4 RID: 7908
		protected DropDownList ddlFilterTypeId;

		// Token: 0x04001EE5 RID: 7909
		protected Button btnAdd;

		// Token: 0x04001EE6 RID: 7910
		protected Button btnBack;

		// Token: 0x04001EE7 RID: 7911
		protected HiddenField hidSchoolId;

		// Token: 0x04001EE8 RID: 7912
		protected HiddenField hidChildSchool;
	}
}

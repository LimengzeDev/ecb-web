using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x020001EE RID: 494
	public class admin_cms_columns_cu : AdminCommonJC
	{
		// Token: 0x06000E54 RID: 3668 RVA: 0x0012D870 File Offset: 0x0012BA70
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["SiteId"] != null)
			{
				this._siteId = base.Request.QueryString["SiteId"].ToString();
			}
			if (base.Request.QueryString["act"] != null)
			{
				this._act = base.Request.QueryString["act"].ToString();
			}
			GetRecordByPageOrder.BindDropDownList(this.ddlParentId, null, "", "", "", "请选择", "");
			this.GetArea();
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
				if (base.User.IsInRole("SchoolAdmin"))
				{
					this.chkIsRelated.Visible = true;
					this.IsShowContentNum.Visible = true;
					this.ColumnTheme.Visible = true;
				}
				else
				{
					this.IsShowContentNum.Visible = false;
					this.ColumnTheme.Visible = false;
					int count = this.ddlListStyle.Items.Count;
					for (int i = 0; i < count - 39; i++)
					{
						this.ddlListStyle.Items.RemoveAt(39);
					}
					this.cblColumnDock.Items.RemoveAt(11);
					this.cblColumnDock.Items.RemoveAt(10);
					this.cblColumnDock.Items.RemoveAt(9);
				}
				if (this._act.Equals("edit"))
				{
					this.ShowInfo(int.Parse(this._columnId));
					this.ddlParentId.Enabled = false;
					this.BindColumnElseList(this._columnId, 2);
					this.isRelated.Visible = true;
					if (!string.IsNullOrEmpty(this.hidParentId.Value))
					{
						this.ddlParentId.SelectedValue = this.hidParentId.Value;
					}
					this.ddlParentId.Enabled = false;
				}
				else
				{
					this.BindThemes("");
					this.BindColumnElseList(this._columnId, 1);
					this.isRelated.Visible = false;
					if (!string.IsNullOrEmpty(this._columnId))
					{
						this.ddlParentId.SelectedValue = this._columnId;
						this.hidParentId.Value = this._columnId;
					}
				}
				this.InitAreaInfos();
			}
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x0012DAF7 File Offset: 0x0012BCF7
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x0012DB00 File Offset: 0x0012BD00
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

		// Token: 0x06000E57 RID: 3671 RVA: 0x0012DB68 File Offset: 0x0012BD68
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

		// Token: 0x06000E58 RID: 3672 RVA: 0x0012E01C File Offset: 0x0012C21C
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
						this.BindColumns(this.modelArea.ColumnID.ToString());
					}
				}
			}
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x0012E260 File Offset: 0x0012C460
		private void ShowInfo(int ColumnID)
		{
			this.modelColumn = this.bllColumn.GetModel(ColumnID);
			this.txtColumnIntro.Text = this.modelColumn.ColumnIntro;
			this._siteId = this.modelColumn.ApplicationId.ToString();
			this.txtColumnName.Text = this.modelColumn.ColumnName;
			this.txtColumnPic.Text = this.modelColumn.ColumnPic;
			this.txtColumnPicShow.Src = this.modelColumn.ColumnPic;
			this.txtColumnUrl.Text = this.modelColumn.ColumnUrl;
			this.txtContentNum.Text = this.modelColumn.ContentNum.ToString();
			this.ddlContentStyle.SelectedValue = this.modelColumn.ColumnStyle.ToString();
			YunEdu.Common.Controls.SetChecked(this.cblColumnDock, this.modelColumn.ColumnDock.ToString(), ",");
			this.ddlColumnUrlTarget.SelectedValue = this.modelColumn.ColumnUrlTarget;
			this.ddlParentId.SelectedValue = this.modelColumn.ParentID.ToString();
			this.hidParentId.Value = this.modelColumn.ParentID.ToString();
			this.BindThemes(this.modelColumn.ColumnStyle);
			this.ddlListStyle.SelectedValue = this.modelColumn.ListStyle.ToString();
			this.ddlColumnType.SelectedValue = this.modelColumn.ColumnType.ToString();
			this.chkIsShowDatetime.Checked = this.modelColumn.IsShowDatetime;
			this.chkIsRelated.Checked = this.modelColumn.IsRelated;
			this.ddlColumnSpace.SelectedValue = this.modelColumn.ColumnSpace.ToString();
			this.ddlAdLoc.SelectedValue = this.modelColumn.ColumnAdLoc.ToString();
			this.chkAd.Checked = this.modelColumn.ColumnAd;
			this.txtAdCode.Text = this.modelColumn.ColumnAdCode;
			if (this.modelColumn.ColumnDepth == 0)
			{
				this.isRelated.Visible = true;
				return;
			}
			this.isRelated.Visible = false;
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x0012E4F8 File Offset: 0x0012C6F8
		private void BindThemes(string siteTheme)
		{
			string path = base.Server.MapPath("~/App_Themes/");
			string modelSearchPattern = "Column_Home*";
			ListItem item = new ListItem("继承网站主题", "Home_Default");
			this.ddlContentStyle.Items.Add(item);
			foreach (object obj in StringPlus.GetDirectoryName(path, modelSearchPattern, false))
			{
				string text = (string)obj;
				ListItem item2 = new ListItem(text, text);
				this.ddlContentStyle.Items.Add(item2);
			}
			this.ddlContentStyle.SelectedValue = siteTheme;
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x0012E5B4 File Offset: 0x0012C7B4
		private void BindColumnElseList(string columnId, int style)
		{
			this.ddlColumnElse.Items.Clear();
			if (style == 2)
			{
				YunEdu.BLL.Cms_Columns cms_Columns = new YunEdu.BLL.Cms_Columns();
				YunEdu.Model.Cms_Columns model = cms_Columns.GetModel(int.Parse(columnId));
				foreach (object obj in GetRecordByPageOrder.GetListByVW("cms_columns", 0, "columnName,columnId", string.Concat(new string[]
				{
					"ParentId=",
					model.ParentID.ToString(),
					" and ApplicationId='",
					this._siteId,
					"'"
				}), "columnOrder asc", null).Tables[0].Rows)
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
				this.ddlColumnElse.SelectedValue = columnId;
				return;
			}
			this.ddlColumnElse.Items.Insert(0, new ListItem("放在最后", "-1"));
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x0012E74C File Offset: 0x0012C94C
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
			string text2 = string.Empty;
			if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
			{
				text2 = this.hidChildSchool.Value;
			}
			else if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				text2 = this.hidSchoolId.Value;
			}
			if (string.IsNullOrEmpty(text2))
			{
				MessageBox.Show(this, "请选择学校！");
				return;
			}
			int schoolId = int.Parse(text2);
			string text3 = this.txtColumnName.Text;
			int parentID;
			int.TryParse(this.hidParentId.Value, out parentID);
			string text4 = this.txtColumnIntro.Text;
			string text5 = this.txtColumnPic.Text;
			string text6 = this.txtColumnUrl.Text;
			string columnUrlTarget = this.ddlColumnUrlTarget.SelectedValue.ToString();
			string columnStyle = this.ddlContentStyle.SelectedValue.ToString();
			string @checked = YunEdu.Common.Controls.GetChecked(this.cblColumnDock, ",");
			string text7 = this.txtContentNum.Text;
			string s = this.ddlListStyle.SelectedValue.ToString();
			int columnOrderId = int.Parse(this.ddlColumnElse.SelectedValue);
			string selectedValue = this.ddlColumnType.SelectedValue;
			if (this._act.Equals("edit"))
			{
				this.modelColumn = this.bllColumn.GetModel(int.Parse(this._columnId));
			}
			this.modelColumn.ColumnName = text3;
			this.modelColumn.ParentID = parentID;
			this.modelColumn.ColumnIntro = text4;
			this.modelColumn.ColumnPic = text5;
			this.modelColumn.ColumnUrl = text6;
			this.modelColumn.ColumnUrlTarget = columnUrlTarget;
			this.modelColumn.ColumnStyle = columnStyle;
			this.modelColumn.ColumnDock = @checked;
			this.modelColumn.ContentNum = new int?(int.Parse(text7));
			this.modelColumn.ListStyle = new int?(int.Parse(s));
			this.modelColumn.ColumnOrderId = columnOrderId;
			this.modelColumn.ColumnType = new int?(int.Parse(selectedValue));
			this.modelColumn.SubColumnId = new int?(0);
			this.modelColumn.IsRelated = this.chkIsRelated.Checked;
			this.modelColumn.IsShowDatetime = this.chkIsShowDatetime.Checked;
			this.modelColumn.ColumnSpace = new int?(int.Parse(this.ddlColumnSpace.SelectedValue));
			this.modelColumn.ColumnAd = this.chkAd.Checked;
			this.modelColumn.ColumnAdCode = this.txtAdCode.Text;
			this.modelColumn.ColumnAdLoc = new int?(int.Parse(this.ddlAdLoc.SelectedValue));
			int num = 0;
			if (this._act.Equals("edit"))
			{
				this.modelColumn.ColumnUpdateTime = new DateTime?(DateTime.Now);
				if (!this.bllColumn.Update(this.modelColumn))
				{
					num++;
				}
			}
			else
			{
				foreach (string text8 in text3.Split(new char[]
				{
					','
				}))
				{
					this.modelColumn.ColumnName = text8;
					if (this.modelColumn.ColumnIntro.Equals(""))
					{
						this.modelColumn.ColumnIntro = text8;
					}
					if (!this.bllColumn.Add(this.modelColumn, schoolId))
					{
						num++;
					}
					this.modelColumn.ColumnIntro = "";
				}
			}
			if (num == 0)
			{
				MessageBox.ShowAndRedirect(this, "保存成功！", "admin_cms_columns.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				return;
			}
			MessageBox.Show(this, "保存失败！");
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x0012EB52 File Offset: 0x0012CD52
		protected void btnBack_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("admin_cms_columns.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x04001E55 RID: 7765
		private string _columnId = "";

		// Token: 0x04001E56 RID: 7766
		private string _siteId = "";

		// Token: 0x04001E57 RID: 7767
		public string _siteColumnId;

		// Token: 0x04001E58 RID: 7768
		public string _siteName;

		// Token: 0x04001E59 RID: 7769
		public string _siteColumnName;

		// Token: 0x04001E5A RID: 7770
		private string _act = "add";

		// Token: 0x04001E5B RID: 7771
		private YunEdu.Model.Cms_Columns modelColumn = new YunEdu.Model.Cms_Columns();

		// Token: 0x04001E5C RID: 7772
		private YunEdu.BLL.Cms_Columns bllColumn = new YunEdu.BLL.Cms_Columns();

		// Token: 0x04001E5D RID: 7773
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001E5E RID: 7774
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001E5F RID: 7775
		protected HtmlForm form1;

		// Token: 0x04001E60 RID: 7776
		protected HtmlTableRow areaInfos;

		// Token: 0x04001E61 RID: 7777
		protected DropDownList S1;

		// Token: 0x04001E62 RID: 7778
		protected DropDownList S2;

		// Token: 0x04001E63 RID: 7779
		protected DropDownList S3;

		// Token: 0x04001E64 RID: 7780
		protected DropDownList ddlChildSchool;

		// Token: 0x04001E65 RID: 7781
		protected DropDownList ddlParentId;

		// Token: 0x04001E66 RID: 7782
		protected HiddenField hidParentId;

		// Token: 0x04001E67 RID: 7783
		protected TextBox txtColumnName;

		// Token: 0x04001E68 RID: 7784
		protected TextBox txtColumnIntro;

		// Token: 0x04001E69 RID: 7785
		protected TextBox txtColumnPic;

		// Token: 0x04001E6A RID: 7786
		protected HtmlImage txtColumnPicShow;

		// Token: 0x04001E6B RID: 7787
		protected TextBox txtColumnUrl;

		// Token: 0x04001E6C RID: 7788
		protected DropDownList ddlColumnUrlTarget;

		// Token: 0x04001E6D RID: 7789
		protected HtmlTableRow ColumnTheme;

		// Token: 0x04001E6E RID: 7790
		protected DropDownList ddlContentStyle;

		// Token: 0x04001E6F RID: 7791
		protected HtmlTableRow IsShowContentNum;

		// Token: 0x04001E70 RID: 7792
		protected TextBox txtContentNum;

		// Token: 0x04001E71 RID: 7793
		protected DropDownList ddlListStyle;

		// Token: 0x04001E72 RID: 7794
		protected DropDownList ddlColumnElse;

		// Token: 0x04001E73 RID: 7795
		protected CheckBoxList cblColumnDock;

		// Token: 0x04001E74 RID: 7796
		protected DropDownList ddlColumnType;

		// Token: 0x04001E75 RID: 7797
		protected DropDownList ddlColumnSpace;

		// Token: 0x04001E76 RID: 7798
		protected CheckBox chkIsShowDatetime;

		// Token: 0x04001E77 RID: 7799
		protected CheckBox chkAd;

		// Token: 0x04001E78 RID: 7800
		protected TextBox txtAdCode;

		// Token: 0x04001E79 RID: 7801
		protected DropDownList ddlAdLoc;

		// Token: 0x04001E7A RID: 7802
		protected HtmlTableRow isRelated;

		// Token: 0x04001E7B RID: 7803
		protected CheckBox chkIsRelated;

		// Token: 0x04001E7C RID: 7804
		protected Button btnAdd;

		// Token: 0x04001E7D RID: 7805
		protected Button btnBack;

		// Token: 0x04001E7E RID: 7806
		protected HiddenField hidSchoolId;

		// Token: 0x04001E7F RID: 7807
		protected HiddenField hidChildSchool;
	}
}

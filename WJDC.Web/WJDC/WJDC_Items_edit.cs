using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JsonHelper;
using WJDC.BLL;
using WJDC.Common;
using WJDC.Model;
using YunEdu.Authority;
using YunEdu.Common;
using YunEdu.Model;

namespace WJDC.Web.WJDC
{
	// Token: 0x02000008 RID: 8
	public class WJDC_Items_edit : AdminCommonJC
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00005730 File Offset: 0x00003930
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.id);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["SuerveryId"]))
			{
				Guid.TryParse(base.Request.QueryString["SuerveryId"], out this.SuerveryId);
			}
			if (!base.IsPostBack)
			{
				CodeTable.BindDropDownList(this.ddlItemType, typeof(CommonEnum.ItemType));
				this.ddlItemType.SelectedValue = 1.ToString();
				if (this.id != Guid.Empty)
				{
					this.Show();
				}
				else
				{
					this.txtSort.Text = (this.bllWJDC_Items.GetRecordCount("SuerveryId='" + this.SuerveryId + "'") + 1).ToString();
				}
				this.txtName.Focus();
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00005864 File Offset: 0x00003A64
		private void Show()
		{
			base.CheckIsHistory(false);
			this.ddlItemType.Enabled = false;
			this.modelWJDC_Items = this.bllWJDC_Items.GetModel(this.id);
			this.ddlItemType.SelectedValue = this.modelWJDC_Items.ItemType.ToString();
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = this.bllOptions.GetList("ItemId='" + this.modelWJDC_Items.Id + "' order by SortId").Tables[0];
			StringBuilder stringBuilder2 = new StringBuilder();
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				stringBuilder.Append(string.Concat(new object[]
				{
					"<div id=\"items_option_",
					i + 1,
					"\" class=\"_divoptions\" style=\"display:block;\"><a id=\"upload",
					i + 1,
					"\" class=\"upload\"></a><a id=\"upload_file",
					i + 1,
					"\" class=\"upload-file\"></a><div><input type=\"text\" placeholder=\"选项",
					i + 1,
					"\" value=\"",
					dataTable.Rows[i]["OptionTitle"],
					"\"/><a href=\"#\" class=\"up\">上移↑</a><a href=\"#\" class=\"down\">下移↓</a><a href=\"#\" class=\"add\">添加选项</a><a href=\"#\" class=\"del\">删除</a></div></div>"
				}));
				if (!string.IsNullOrEmpty(dataTable.Rows[i]["OptionImg"].ToString()))
				{
					stringBuilder2.Append(string.Concat(new object[]
					{
						"_uploadFile_List[\"upload",
						i + 1,
						"\"]=\"",
						dataTable.Rows[i]["OptionImg"],
						"\";"
					}));
				}
				else
				{
					stringBuilder2.Append(string.Concat(new object[]
					{
						"_uploadFile_List[\"upload",
						i + 1,
						"\"]=\"",
						dataTable.Rows[i]["OptionFile"],
						"\";"
					}));
				}
				stringBuilder2.Append(string.Concat(new object[]
				{
					"_uploadFileName[\"upload",
					i + 1,
					"\"]=\"",
					dataTable.Rows[i]["OptionFileName"],
					"\";"
				}));
			}
			if (this.ddlItemType.SelectedValue != 1.ToString())
			{
				this.trOption.Visible = true;
				if (dataTable.Rows.Count == 0)
				{
					stringBuilder.Append("<div id=\"items_option_1\" class=\"_divoptions\" style=\"display:block;\"><a id=\"upload1\" class=\"upload\"></a><a id=\"upload_file1\" class=\"upload-file\"></a><div><input type=\"text\" placeholder=\"选项1\" /><a href=\"#\" class=\"up\">上移↑</a><a href=\"#\" class=\"down\">下移↓</a><a href=\"#\" class=\"add\">添加选项</a><a href=\"#\" class=\"del\">删除</a></div></div>");
					stringBuilder.Append("<div id=\"items_option_2\" class=\"_divoptions\" style=\"display:block;\"><a id=\"upload2\" class=\"upload\"></a><a id=\"upload_file2\" class=\"upload-file\"></a><div><input type=\"text\" placeholder=\"选项2\" /><a href=\"#\" class=\"up\">上移↑</a><a href=\"#\" class=\"down\">下移↓</a><a href=\"#\" class=\"add\">添加选项</a><a href=\"#\" class=\"del\">删除</a></div></div>");
				}
				if (this.ddlItemType.SelectedValue == 3.ToString() || this.ddlItemType.SelectedValue == 5.ToString())
				{
					this.trMax.Visible = (this.trMin.Visible = true);
					if (dataTable.Rows.Count == 0)
					{
						stringBuilder.Append("<div id=\"items_option_3\" class=\"_divoptions\" style=\"display:block;\"><a id=\"upload3\" class=\"upload\"></a><a id=\"upload_file3\" class=\"upload-file\"></a><div><input type=\"text\" placeholder=\"选项3\" /><a href=\"#\" class=\"up\">上移↑</a><a href=\"#\" class=\"down\">下移↓</a><a href=\"#\" class=\"add\">添加选项</a><a href=\"#\" class=\"del\">删除</a></div></div>");
					}
				}
			}
			this.liOption.Text = stringBuilder.ToString();
			this.txtName.Text = this.modelWJDC_Items.ItemTitle;
			this.txtMax.Text = this.modelWJDC_Items.MaxSelect.ToString();
			this.txtMin.Text = this.modelWJDC_Items.MinSelect.ToString();
			this.rblRequired.SelectedValue = this.modelWJDC_Items.IsRequired.ToString();
			this.txtSort.Text = this.modelWJDC_Items.SortId.ToString();
			WJDC.Common.MessageBox.ResponseScript(this, stringBuilder2.ToString());
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00005CAC File Offset: 0x00003EAC
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (new WJDC.BLL.WJDC_ResponseUsers().GetRecordCount("SuerveryId='" + this.SuerveryId + "'") > 0)
			{
				WJDC.Common.MessageBox.ResponseScript(this, "parent.layer.alert('已有用户答卷！请删除用户答卷再编辑题干。',{closeBtn:0,icon:5,title:'提示' });");
			}
			else
			{
				if (this.id != Guid.Empty)
				{
					this.modelWJDC_Items = this.bllWJDC_Items.GetModel(this.id);
					this.modelWJDC_Items.ItemTitle = this.txtName.Text;
					this.modelWJDC_Items.IsRequired = bool.Parse(this.rblRequired.SelectedValue);
					this.modelWJDC_Items.MaxSelect = new int?(int.Parse(this.txtMax.Text));
					this.modelWJDC_Items.MinSelect = new int?(int.Parse(this.txtMin.Text));
					this.modelWJDC_Items.SortId = new int?(int.Parse(this.txtSort.Text));
					this.bllWJDC_Items.Update(this.modelWJDC_Items);
				}
				else if (this.SuerveryId != Guid.Empty)
				{
					this.modelWJDC_Items.Id = Guid.NewGuid();
					this.modelWJDC_Items.SuerveryId = this.SuerveryId;
					this.modelWJDC_Items.ItemType = new int?(int.Parse(this.ddlItemType.SelectedValue));
					this.modelWJDC_Items.ItemTitle = this.txtName.Text;
					this.modelWJDC_Items.IsRequired = bool.Parse(this.rblRequired.SelectedValue);
					this.modelWJDC_Items.MaxSelect = new int?(int.Parse(this.txtMax.Text));
					this.modelWJDC_Items.MinSelect = new int?(int.Parse(this.txtMin.Text));
					this.modelWJDC_Items.SortId = new int?(int.Parse(this.txtSort.Text));
					this.modelWJDC_Items.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.modelWJDC_Items.ColumnPath = base.modelAreaUser.ColumnPath;
					JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
					if (jc_TermInfos != null)
					{
						this.modelWJDC_Items.TermId = jc_TermInfos.ID;
						this.modelWJDC_Items.SchoolYear = jc_TermInfos.SchoolYear;
					}
					this.bllWJDC_Items.Add(this.modelWJDC_Items);
				}
				if (!string.IsNullOrEmpty(this.hidOption.Value.Trim()) && this.ddlItemType.SelectedValue != 1.ToString())
				{
					this.bllOptions.DeleteByItemId(this.modelWJDC_Items.Id, base.Server.MapPath("~/"));
					DataTable dataTable = Json.JsonToDataTable(this.hidOption.Value);
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (!string.IsNullOrEmpty(dataRow["Title"].ToString().Trim()) || !string.IsNullOrEmpty(dataRow["File"].ToString()))
						{
							this.modelOptions = new WJDC.Model.WJDC_Options();
							this.modelOptions.ItemId = this.modelWJDC_Items.Id;
							this.modelOptions.SuerveryId = this.modelWJDC_Items.SuerveryId;
							this.modelOptions.ColumnId = this.modelWJDC_Items.ColumnId;
							this.modelOptions.ColumnPath = this.modelWJDC_Items.ColumnPath;
							this.modelOptions.OptionTitle = dataRow["Title"].ToString();
							this.modelOptions.SortId = new int?(int.Parse(dataRow["sort"].ToString()));
							this.modelOptions.TermId = this.modelWJDC_Items.TermId;
							this.modelOptions.SchoolYear = this.modelWJDC_Items.SchoolYear;
							this.modelOptions.SelectedNum = new int?(0);
							string fileName = base.Server.MapPath(dataRow["File"].ToString());
							FileInfo fileInfo = new FileInfo(fileName);
							if (fileInfo.Exists)
							{
								if (!string.IsNullOrEmpty(dataRow["FileName"].ToString()))
								{
									string directory = CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
									string text = base.Server.MapPath(directory);
									if (!Directory.Exists(text))
									{
										Directory.CreateDirectory(text);
									}
									fileInfo.MoveTo(text + fileInfo.Name);
									this.modelOptions.OptionFile = directory + fileInfo.Name;
									this.modelOptions.OptionFileName = dataRow["FileName"].ToString();
								}
								else
								{
									string directory = CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images);
									string text = base.Server.MapPath(directory);
									if (!Directory.Exists(text))
									{
										Directory.CreateDirectory(text);
									}
									fileInfo.MoveTo(text + fileInfo.Name);
									this.modelOptions.OptionImg = directory + fileInfo.Name;
								}
							}
							this.bllOptions.Add(this.modelOptions);
						}
					}
				}
				WJDC.Common.MessageBox.ResponseScript(this, "parent.layer.alert('保存成功!', { closeBtn: 0, icon: 1, title: '提示' },function(){ CloseBox(1); });");
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000062F8 File Offset: 0x000044F8
		protected void ddlItemType_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.trMax.Visible = (this.trMin.Visible = (this.trOption.Visible = false));
			if (this.ddlItemType.SelectedValue != 1.ToString())
			{
				this.trOption.Visible = true;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<div id=\"items_option_1\" class=\"_divoptions\" style=\"display:block;\"><a id=\"upload1\" class=\"upload\"></a><a id=\"upload_file1\" class=\"upload-file\"></a><div><input type=\"text\" placeholder=\"选项1\" /><a href=\"#\" class=\"up\">上移↑</a><a href=\"#\" class=\"down\">下移↓</a><a href=\"#\" class=\"add\">添加选项</a><a href=\"#\" class=\"del\">删除</a></div></div>");
				stringBuilder.Append("<div id=\"items_option_2\" class=\"_divoptions\" style=\"display:block;\"><a id=\"upload2\" class=\"upload\"></a><a id=\"upload_file2\" class=\"upload-file\"></a><div><input type=\"text\" placeholder=\"选项2\" /><a href=\"#\" class=\"up\">上移↑</a><a href=\"#\" class=\"down\">下移↓</a><a href=\"#\" class=\"add\">添加选项</a><a href=\"#\" class=\"del\">删除</a></div></div>");
				if (this.ddlItemType.SelectedValue == 3.ToString() || this.ddlItemType.SelectedValue == 5.ToString())
				{
					this.trMax.Visible = (this.trMin.Visible = true);
					stringBuilder.Append("<div id=\"items_option_3\" class=\"_divoptions\" style=\"display:block;\"><a id=\"upload3\" class=\"upload\"></a><a id=\"upload_file3\" class=\"upload-file\"></a><div><input type=\"text\" placeholder=\"选项3\" /><a href=\"#\" class=\"up\">上移↑</a><a href=\"#\" class=\"down\">下移↓</a><a href=\"#\" class=\"add\">添加选项</a><a href=\"#\" class=\"del\">删除</a></div></div>");
				}
				this.liOption.Text = stringBuilder.ToString();
			}
		}

		// Token: 0x04000038 RID: 56
		private WJDC.Model.WJDC_Items modelWJDC_Items = new WJDC.Model.WJDC_Items();

		// Token: 0x04000039 RID: 57
		private WJDC.BLL.WJDC_Items bllWJDC_Items = new WJDC.BLL.WJDC_Items();

		// Token: 0x0400003A RID: 58
		private WJDC.Model.WJDC_Options modelOptions = new WJDC.Model.WJDC_Options();

		// Token: 0x0400003B RID: 59
		private WJDC.BLL.WJDC_Options bllOptions = new WJDC.BLL.WJDC_Options();

		// Token: 0x0400003C RID: 60
		private Guid id = Guid.Empty;

		// Token: 0x0400003D RID: 61
		private Guid SuerveryId = Guid.Empty;

		// Token: 0x0400003E RID: 62
		protected HtmlForm form1;

		// Token: 0x0400003F RID: 63
		protected DropDownList ddlItemType;

		// Token: 0x04000040 RID: 64
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000041 RID: 65
		protected TextBox txtName;

		// Token: 0x04000042 RID: 66
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000043 RID: 67
		protected HtmlTableRow trMin;

		// Token: 0x04000044 RID: 68
		protected TextBox txtMin;

		// Token: 0x04000045 RID: 69
		protected RequiredFieldValidator RequiredFieldValidator6;

		// Token: 0x04000046 RID: 70
		protected RegularExpressionValidator RegularExpressionValidator2;

		// Token: 0x04000047 RID: 71
		protected HtmlTableRow trMax;

		// Token: 0x04000048 RID: 72
		protected TextBox txtMax;

		// Token: 0x04000049 RID: 73
		protected RequiredFieldValidator RequiredFieldValidator5;

		// Token: 0x0400004A RID: 74
		protected CustomValidator CustomValidator2;

		// Token: 0x0400004B RID: 75
		protected RadioButtonList rblRequired;

		// Token: 0x0400004C RID: 76
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x0400004D RID: 77
		protected TextBox txtSort;

		// Token: 0x0400004E RID: 78
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x0400004F RID: 79
		protected HtmlTableRow trOption;

		// Token: 0x04000050 RID: 80
		protected Literal liOption;

		// Token: 0x04000051 RID: 81
		protected CustomValidator CustomValidator1;

		// Token: 0x04000052 RID: 82
		protected HiddenField hidOption;

		// Token: 0x04000053 RID: 83
		protected Button btnSubmit;
	}
}

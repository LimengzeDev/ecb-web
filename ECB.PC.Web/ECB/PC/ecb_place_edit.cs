using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000044 RID: 68
	public class ecb_place_edit : AdminCommonJC
	{
		// Token: 0x0600019F RID: 415 RVA: 0x0001E63C File Offset: 0x0001C83C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["id"]);
			if (flag)
			{
				this.Id = Guid.Parse(base.Request.QueryString["Id"]);
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.showEdit();
				this.bindDrop();
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0001E6A8 File Offset: 0x0001C8A8
		private void showEdit()
		{
			this.model_place = this.bll_place.GetModel(this.Id);
			bool flag = this.model_place != null;
			if (flag)
			{
				this.txtName.Text = this.model_place.Name;
				this.txtShortName.Text = this.model_place.ShortName;
				this.txtLocation.Text = this.model_place.Location;
				this.dropType.SelectedValue = this.model_place.CategoryCode;
				this.txtPlaceDesc.Text = this.model_place.PlaceDesc;
				bool flag2 = !string.IsNullOrEmpty(this.model_place.ManageUserId.ToString());
				if (flag2)
				{
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_place.ManageUserId);
					bool flag3 = model != null;
					if (flag3)
					{
						this.txtUser.Text = model.CName;
						this.hidUser.Value = model.UserId.ToString();
					}
				}
				this.hidUploadFile.Value = this.model_place.ImgUrls.ToString();
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0001E7EC File Offset: 0x0001C9EC
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			bool flag = this.Id != Guid.Empty;
			if (flag)
			{
				this.model_place = this.bll_place.GetModel(this.Id);
				bool flag2 = this.model_place != null;
				if (flag2)
				{
					bool flag3 = this.bll_place.GetRecordCount(string.Concat(new string[]
					{
						"Id!='",
						this.model_place.Id.ToString(),
						"' and Name='",
						this.txtName.Text.Trim(),
						"' AND ColumnId='",
						base.modelAreaUser.ColumnID.ToString(),
						"'"
					})) > 0;
					if (flag3)
					{
						MessageBox.Show(this, "当前场地名称已经存在，请勿重复创建！");
					}
					else
					{
						string text = "[";
						List<FileName> list = new JavaScriptSerializer().Deserialize<List<FileName>>(this.hidUploadFile.Value);
						bool flag4 = list != null && list.Count > 0;
						if (flag4)
						{
							foreach (FileName fileName in list)
							{
								text = string.Concat(new string[]
								{
									text,
									"{\"Path\":\"",
									fileName.Path,
									"\",\"thumb\":\"",
									fileName.Path,
									"\",\"size\":\"0\",\"ext\":\"",
									fileName.Path.Substring(fileName.Path.LastIndexOf('.') + 1),
									"\",\"name\":\"",
									fileName.Name,
									"\",\"Title\":\"\"},"
								});
							}
						}
						bool flag5 = text.Length > 1;
						if (flag5)
						{
							text = text.Substring(0, text.Length - 1) + "]";
						}
						else
						{
							text = "";
						}
						this.model_place.ColumnId = new int?(base.modelAreaUser.ColumnID);
						this.model_place.ColumnPath = base.modelAreaUser.ColumnPath;
						this.model_place.Code = "";
						this.model_place.Name = StringHelper.FilterIllegalWords(this.txtName.Text.Trim());
						this.model_place.ShortName = StringHelper.FilterIllegalWords(this.txtShortName.Text.Trim());
						this.model_place.CategoryCode = this.dropType.SelectedValue;
						this.model_place.Location = StringHelper.FilterIllegalWords(this.txtLocation.Text.Trim());
						this.model_place.MaxNum = new int?(0);
						this.model_place.PlaceDesc = StringHelper.FilterIllegalWords(this.txtPlaceDesc.Text);
						this.model_place.ImgUrls = text;
						Guid empty = Guid.Empty;
						bool flag6 = !string.IsNullOrEmpty(this.hidUser.Value) && Guid.TryParse(this.hidUser.Value, out empty);
						if (flag6)
						{
							this.model_place.ManageUserId = empty;
						}
						else
						{
							this.model_place.ManageUserId = empty;
						}
						bool flag7 = this.bll_place.Update(this.model_place);
						if (flag7)
						{
							MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
						}
						else
						{
							MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
						}
					}
				}
			}
			else
			{
				bool flag8 = this.bll_place.GetRecordCount(string.Concat(new string[]
				{
					"Name='",
					this.txtName.Text.Trim(),
					"' AND ColumnId='",
					base.modelAreaUser.ColumnID.ToString(),
					"'"
				})) > 0;
				if (flag8)
				{
					MessageBox.Show(this, "当前场地名称已经存在，请勿重复创建！");
				}
				else
				{
					string text2 = "[";
					List<FileName> list2 = new JavaScriptSerializer().Deserialize<List<FileName>>(this.hidUploadFile.Value);
					bool flag9 = list2 != null && list2.Count > 0;
					if (flag9)
					{
						foreach (FileName fileName2 in list2)
						{
							text2 = string.Concat(new string[]
							{
								text2,
								"{\"Path\":\"",
								fileName2.Path,
								"\",\"thumb\":\"",
								fileName2.Path,
								"\",\"size\":\"0\",\"ext\":\"",
								fileName2.Path.Substring(fileName2.Path.LastIndexOf('.') + 1),
								"\",\"name\":\"",
								fileName2.Name,
								"\",\"Title\":\"\"},"
							});
						}
					}
					bool flag10 = text2.Length > 1;
					if (flag10)
					{
						text2 = text2.Substring(0, text2.Length - 1) + "]";
					}
					else
					{
						text2 = "";
					}
					this.model_place = new ECB.PC.Model.ecb_place();
					this.model_place.Id = Guid.NewGuid();
					this.model_place.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.model_place.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_place.Code = "";
					this.model_place.Name = StringHelper.FilterIllegalWords(this.txtName.Text.Trim());
					this.model_place.ShortName = StringHelper.FilterIllegalWords(this.txtShortName.Text.Trim());
					this.model_place.Location = StringHelper.FilterIllegalWords(this.txtLocation.Text.Trim());
					this.model_place.CategoryCode = this.dropType.SelectedValue;
					this.model_place.MaxNum = new int?(0);
					this.model_place.PlaceDesc = StringHelper.FilterIllegalWords(this.txtPlaceDesc.Text);
					this.model_place.ImgUrls = text2;
					Guid empty2 = Guid.Empty;
					bool flag11 = !string.IsNullOrEmpty(this.hidUser.Value) && Guid.TryParse(this.hidUser.Value, out empty2);
					if (flag11)
					{
						this.model_place.ManageUserId = empty2;
					}
					else
					{
						this.model_place.ManageUserId = empty2;
					}
					bool flag12 = this.bll_place.Add(this.model_place);
					if (flag12)
					{
						MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
					}
				}
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0001EECC File Offset: 0x0001D0CC
		private void bindDrop()
		{
			DataTable dataSource = this.bll_place_category.GetAllList().Tables[0];
			this.dropType.DataSource = dataSource;
			this.dropType.DataValueField = "CategoryCode";
			this.dropType.DataTextField = "CategoryName";
			this.dropType.DataBind();
			this.dropType.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x04000399 RID: 921
		private ECB.PC.Model.ecb_place model_place = new ECB.PC.Model.ecb_place();

		// Token: 0x0400039A RID: 922
		private ECB.PC.BLL.ecb_place bll_place = new ECB.PC.BLL.ecb_place();

		// Token: 0x0400039B RID: 923
		private ECB.PC.Model.ecb_place_category model_place_category = new ECB.PC.Model.ecb_place_category();

		// Token: 0x0400039C RID: 924
		private ECB.PC.BLL.ecb_place_category bll_place_category = new ECB.PC.BLL.ecb_place_category();

		// Token: 0x0400039D RID: 925
		public string ImgName = "";

		// Token: 0x0400039E RID: 926
		private Guid Id = Guid.Empty;

		// Token: 0x0400039F RID: 927
		protected HtmlForm form1;

		// Token: 0x040003A0 RID: 928
		protected TextBox txtName;

		// Token: 0x040003A1 RID: 929
		protected DropDownList dropType;

		// Token: 0x040003A2 RID: 930
		protected TextBox txtShortName;

		// Token: 0x040003A3 RID: 931
		protected TextBox txtLocation;

		// Token: 0x040003A4 RID: 932
		protected TextBox txtPlaceDesc;

		// Token: 0x040003A5 RID: 933
		protected TextBox txtUser;

		// Token: 0x040003A6 RID: 934
		protected HiddenField hidUser;

		// Token: 0x040003A7 RID: 935
		protected HtmlInputHidden hidUploadFile;

		// Token: 0x040003A8 RID: 936
		protected Button btnsubmit;

		// Token: 0x040003A9 RID: 937
		protected Button btncancel;
	}
}

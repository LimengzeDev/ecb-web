using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000034 RID: 52
	public class ecb_loupai_edit : AdminCommonJC
	{
		// Token: 0x06000128 RID: 296 RVA: 0x00017360 File Offset: 0x00015560
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["id"]);
			if (flag)
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.Id);
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.Bind();
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x000173C8 File Offset: 0x000155C8
		public void Bind()
		{
			this.modelLouPai = this.bllLouPai.GetModel(this.Id);
			bool flag = this.modelLouPai != null;
			if (flag)
			{
				this.txtName.Text = this.modelLouPai.Name;
				this.txtAddress.Text = this.modelLouPai.Address;
				this.trlx.Style.Add("display", "none");
			}
			else
			{
				DataTable dataSource = new ECB.PC.BLL.ecb_place().GetList(" ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "' and CategoryCode='02' order by Name").Tables[0];
				this.ddlPlace.DataSource = dataSource;
				this.ddlPlace.DataValueField = "Id";
				this.ddlPlace.DataTextField = "Name";
				this.ddlPlace.DataBind();
				this.ddlPlace.Items.Insert(0, new ListItem("自定义", "-1"));
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000174E0 File Offset: 0x000156E0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			ECB.PC.BLL.ecb_loupai_info ecb_loupai_info = this.bllLouPai;
			string[] array = new string[7];
			array[0] = "ID !='";
			int num = 1;
			Guid id = this.Id;
			array[num] = id.ToString();
			array[2] = "' AND Name='";
			array[3] = this.txtName.Text;
			array[4] = "' AND ColumnId='";
			array[5] = base.modelAreaUser.ColumnID.ToString();
			array[6] = "'";
			bool flag = ecb_loupai_info.GetRecordCount(string.Concat(array)) <= 0;
			if (flag)
			{
				this.modelLouPai = this.bllLouPai.GetModel(this.Id);
				bool flag2 = this.modelLouPai != null;
				if (flag2)
				{
					this.modelLouPai.Name = StringHelper.FilterIllegalWords(this.txtName.Text);
					this.modelLouPai.Address = StringHelper.FilterIllegalWords(this.txtAddress.Text);
					bool flag3 = this.bllLouPai.Update(this.modelLouPai);
					if (flag3)
					{
						MessageBox.ResponseScript(this, "showMessage('true','编辑成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','编辑失败！',0)");
					}
				}
				else
				{
					bool isAddPlace = false;
					this.modelLouPai = new ECB.PC.Model.ecb_loupai_info();
					bool flag4 = this.ddlPlace.SelectedValue != "-1";
					if (flag4)
					{
						ECB.PC.Model.ecb_place model = new ECB.PC.BLL.ecb_place().GetModel(new Guid(this.ddlPlace.SelectedValue));
						bool flag5 = model != null;
						if (flag5)
						{
							this.modelLouPai.Name = model.Name;
							this.modelLouPai.Address = model.Location;
							this.modelLouPai.PlaceId = model.Id;
						}
					}
					else
					{
						this.modelLouPai.Name = StringHelper.FilterIllegalWords(this.txtName.Text);
						this.modelLouPai.Address = StringHelper.FilterIllegalWords(this.txtAddress.Text);
						this.modelLouPai.PlaceId = Guid.NewGuid();
						isAddPlace = true;
					}
					this.modelLouPai.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.modelLouPai.ColumnPath = base.modelAreaUser.ColumnPath;
					bool flag6 = this.bllLouPai.Add(this.modelLouPai, isAddPlace);
					if (flag6)
					{
						MessageBox.ResponseScript(this, "showMessage('true','新增成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','新增失败！',0)");
					}
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "showMessage('false','" + this.txtName.Text + "已经存在！',0)");
			}
		}

		// Token: 0x040002CF RID: 719
		private ECB.PC.BLL.ecb_loupai_info bllLouPai = new ECB.PC.BLL.ecb_loupai_info();

		// Token: 0x040002D0 RID: 720
		private ECB.PC.Model.ecb_loupai_info modelLouPai = new ECB.PC.Model.ecb_loupai_info();

		// Token: 0x040002D1 RID: 721
		public Guid Id = Guid.Empty;

		// Token: 0x040002D2 RID: 722
		protected HtmlForm form1;

		// Token: 0x040002D3 RID: 723
		protected HtmlTableRow trlx;

		// Token: 0x040002D4 RID: 724
		protected DropDownList ddlPlace;

		// Token: 0x040002D5 RID: 725
		protected TextBox txtName;

		// Token: 0x040002D6 RID: 726
		protected TextBox txtAddress;

		// Token: 0x040002D7 RID: 727
		protected Button btnSubmit;
	}
}

using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000043 RID: 67
	public class ecb_place_detail : AdminCommonJC
	{
		// Token: 0x0600019B RID: 411 RVA: 0x0001E36C File Offset: 0x0001C56C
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
				bool flag3 = this.Id != Guid.Empty;
				if (flag3)
				{
					this.show();
				}
				this.bindDrop();
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0001E3F0 File Offset: 0x0001C5F0
		private void show()
		{
			this.model_place = this.bll_place.GetModel(this.Id);
			bool flag = this.model_place != null;
			if (flag)
			{
				this.lblCode.Text = this.model_place.Code;
				this.lblName.Text = this.model_place.Name;
				this.lblShortName.Text = this.model_place.ShortName;
				this.lblLocation.Text = this.model_place.Location;
				this.lblMaxNum.Text = this.model_place.MaxNum.ToString();
				this.dropType.SelectedValue = this.model_place.CategoryCode;
				this.dropType.Enabled = false;
				this.txtPlaceDesc.Text = this.model_place.PlaceDesc;
				bool flag2 = !string.IsNullOrEmpty(this.model_place.ManageUserId.ToString());
				if (flag2)
				{
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_place.ManageUserId);
					bool flag3 = model != null;
					if (flag3)
					{
						this.txtUser.Text = model.CName;
					}
				}
				base.ClientScript.RegisterStartupScript(base.GetType(), "uploadFile_List", "<script>$.uploadFile_List=JSON.parse('" + this.model_place.ImgUrls.ToString() + "');</script>");
			}
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0001E578 File Offset: 0x0001C778
		private void bindDrop()
		{
			DataTable dataSource = this.bll_place_category.GetAllList().Tables[0];
			this.dropType.DataSource = dataSource;
			this.dropType.DataValueField = "CategoryCode";
			this.dropType.DataTextField = "CategoryName";
			this.dropType.DataBind();
			this.dropType.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x0400038A RID: 906
		private ECB.PC.Model.ecb_place model_place = new ECB.PC.Model.ecb_place();

		// Token: 0x0400038B RID: 907
		private ECB.PC.BLL.ecb_place bll_place = new ECB.PC.BLL.ecb_place();

		// Token: 0x0400038C RID: 908
		private ECB.PC.BLL.ecb_place_category bll_place_category = new ECB.PC.BLL.ecb_place_category();

		// Token: 0x0400038D RID: 909
		private Guid Id = Guid.Empty;

		// Token: 0x0400038E RID: 910
		public string ImgName = "";

		// Token: 0x0400038F RID: 911
		protected HtmlForm form1;

		// Token: 0x04000390 RID: 912
		protected Label lblCode;

		// Token: 0x04000391 RID: 913
		protected Label lblName;

		// Token: 0x04000392 RID: 914
		protected Label lblShortName;

		// Token: 0x04000393 RID: 915
		protected Label lblLocation;

		// Token: 0x04000394 RID: 916
		protected DropDownList dropType;

		// Token: 0x04000395 RID: 917
		protected Label lblMaxNum;

		// Token: 0x04000396 RID: 918
		protected TextBox txtPlaceDesc;

		// Token: 0x04000397 RID: 919
		protected TextBox txtUser;

		// Token: 0x04000398 RID: 920
		protected HiddenField hidUploadFile;
	}
}

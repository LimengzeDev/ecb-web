using System;
using System.Collections.Generic;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.Modules.Page;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x02000069 RID: 105
	public class Goods_User_Config_cu : AdminCommonJC
	{
		// Token: 0x06000264 RID: 612 RVA: 0x000307D8 File Offset: 0x0002E9D8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.Id);
			}
			if (!base.IsPostBack)
			{
				Common.DropDownList(this.dropStyle, typeof(Common.UserType));
				this.show();
			}
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00030848 File Offset: 0x0002EA48
		private void show()
		{
			if (this.Id != Guid.Empty)
			{
				this.dvselect.Visible = false;
				this.txtReceiveName.Disabled = true;
				this.modelgucfg = this.bll_gucfg.GetModel(this.Id);
				this.dropStyle.SelectedValue = this.modelgucfg.Type;
				this.modeluser = this.blluser.GetModelByUserId(this.modelgucfg.UserId);
				if (this.modeluser != null)
				{
					this.txtReceiveName.InnerHtml = this.modeluser.TName;
				}
				this.hfReceiveIDs.Value = this.modelgucfg.UserId.ToString();
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00030910 File Offset: 0x0002EB10
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (!(this.Id != Guid.Empty))
			{
				this.modelgucfg = new OA.Model.OA_Goods_UserConfig();
				this.modelgucfg.ColumnID = base.modelAreaUser.ColumnID;
				this.modelgucfg.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelgucfg.Type = this.dropStyle.SelectedValue;
				this.strJson = "[" + this.hfReceiveIDs.Value.Remove(this.hfReceiveIDs.Value.Length - 1) + "]";
				List<AdminHomePage.Receive> list = JsonConvert.DeserializeObject<List<AdminHomePage.Receive>>(this.strJson);
				foreach (AdminHomePage.Receive receive in list)
				{
					this.modelgucfg.UserId = new Guid(receive.UserId.ToString());
					if (!this.bll_gucfg.ExistsByTypeUser(this.modelgucfg.Id, new Guid(receive.UserId.ToString()), this.dropStyle.SelectedValue))
					{
						if (this.bll_gucfg.Add(this.modelgucfg))
						{
							MessageBox.ShowAndRedirect(this, "操作成功", "Goods_User_Config.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
						}
						else
						{
							MessageBox.ShowAndRedirect(this, "操作失败", "Goods_User_Config.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
						}
					}
					else
					{
						MessageBox.Show(this, "该人员已存在此类型中");
					}
				}
				return;
			}
			this.modelgucfg = this.bll_gucfg.GetModel(this.Id);
			this.modelgucfg.Type = this.dropStyle.SelectedValue;
			if (this.bll_gucfg.Update(this.modelgucfg))
			{
				MessageBox.ShowAndRedirect(this, "操作成功", "Goods_User_Config.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				return;
			}
			MessageBox.ShowAndRedirect(this, "操作失败", "Goods_User_Config.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x0400051C RID: 1308
		public Guid Id = Guid.Empty;

		// Token: 0x0400051D RID: 1309
		public string _redirectMenuId = string.Empty;

		// Token: 0x0400051E RID: 1310
		private OA.Model.OA_Goods_UserConfig modelgucfg = new OA.Model.OA_Goods_UserConfig();

		// Token: 0x0400051F RID: 1311
		private OA.BLL.OA_Goods_UserConfig bll_gucfg = new OA.BLL.OA_Goods_UserConfig();

		// Token: 0x04000520 RID: 1312
		private OA.Model.UserInfos modeluser = new OA.Model.UserInfos();

		// Token: 0x04000521 RID: 1313
		private OA.BLL.UserInfos blluser = new OA.BLL.UserInfos();

		// Token: 0x04000522 RID: 1314
		private string strJson = "";

		// Token: 0x04000523 RID: 1315
		protected HtmlForm form1;

		// Token: 0x04000524 RID: 1316
		protected DropDownList dropStyle;

		// Token: 0x04000525 RID: 1317
		protected HtmlGenericControl txtReceiveName;

		// Token: 0x04000526 RID: 1318
		protected HiddenField hfReceiveIDs;

		// Token: 0x04000527 RID: 1319
		protected HiddenField hidSchoolReceive;

		// Token: 0x04000528 RID: 1320
		protected HtmlGenericControl dvselect;

		// Token: 0x04000529 RID: 1321
		protected Button btnSubmit;
	}
}

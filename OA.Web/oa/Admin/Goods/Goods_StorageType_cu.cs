using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x02000065 RID: 101
	public class Goods_StorageType_cu : AdminCommonJC
	{
		// Token: 0x06000258 RID: 600 RVA: 0x0003017C File Offset: 0x0002E37C
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack && text != null && text != "")
			{
				int storageTypeID = Convert.ToInt32(base.Request.QueryString["id"]);
				this.ShowInfo(storageTypeID);
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x000301DC File Offset: 0x0002E3DC
		private void ShowInfo(int StorageTypeID)
		{
			this.modelStorageType = this.bllStorageType.GetModel(StorageTypeID);
			this.txtStorTypeName.Value = this.modelStorageType.StorTypeName;
			this.dropStorModule.Value = this.modelStorageType.StorModule;
			this.chkIsUsed.Checked = this.modelStorageType.IsUsed;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00030240 File Offset: 0x0002E440
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string value = this.txtStorTypeName.Value;
			string value2 = this.dropStorModule.Value;
			bool @checked = this.chkIsUsed.Checked;
			string text = base.Request.QueryString["id"];
			if (text != null && text != "")
			{
				this.modelStorageType = this.bllStorageType.GetModel(int.Parse(text));
			}
			else
			{
				this.modelStorageType = new OA.Model.OA_Goods_StorageType();
			}
			this.modelStorageType.StorTypeName = value;
			this.modelStorageType.StorModule = value2;
			this.modelStorageType.IsUsed = @checked;
			this.modelStorageType.CreateTime = new DateTime?(DateTime.Now);
			this.modelStorageType.CreateUser = new Guid(base.UserId);
			if (text != null && text != "")
			{
				this.modelStorageType = this.bllStorageType.GetModel(int.Parse(text));
				this.modelStorageType.StorTypeName = value;
				this.modelStorageType.StorModule = value2;
				this.modelStorageType.IsUsed = @checked;
				this.bllStorageType.Update(this.modelStorageType);
				MessageBox.ShowAndRedirect(this, "修改成功", "Goods_StorageType.aspx");
				return;
			}
			if (string.IsNullOrWhiteSpace(value))
			{
				MessageBox.Show(this, "不能为空");
				return;
			}
			if (!this.bllStorageType.Exists(this.modelStorageType.StorageTypeID))
			{
				this.bllStorageType.Add(this.modelStorageType);
				MessageBox.ShowAndRedirect(this, "添加成功", "Goods_StorageType.aspx");
				return;
			}
			MessageBox.Show(this, "该报销单号已存在");
		}

		// Token: 0x040004FE RID: 1278
		private OA.BLL.OA_Goods_StorageType bllStorageType = new OA.BLL.OA_Goods_StorageType();

		// Token: 0x040004FF RID: 1279
		private OA.Model.OA_Goods_StorageType modelStorageType = new OA.Model.OA_Goods_StorageType();

		// Token: 0x04000500 RID: 1280
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x04000501 RID: 1281
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x04000502 RID: 1282
		protected HtmlForm form1;

		// Token: 0x04000503 RID: 1283
		protected HtmlInputText txtStorTypeName;

		// Token: 0x04000504 RID: 1284
		protected HtmlSelect dropStorModule;

		// Token: 0x04000505 RID: 1285
		protected HtmlInputCheckBox chkIsUsed;

		// Token: 0x04000506 RID: 1286
		protected Button btnSubmit;
	}
}

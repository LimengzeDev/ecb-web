using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x02000066 RID: 102
	public class Goods_Storage_cu : AdminCommonJC
	{
		// Token: 0x0600025C RID: 604 RVA: 0x00030408 File Offset: 0x0002E608
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack && text != null && text != "")
			{
				int storageID = Convert.ToInt32(base.Request.QueryString["id"]);
				this.ShowInfo(storageID);
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00030468 File Offset: 0x0002E668
		private void ShowInfo(int StorageID)
		{
			this.modelStorage = this.bllStorage.GetModel(StorageID);
			this.txtStorageType.Value = this.modelStorage.StorageType.ToString();
			this.txtStorageCount.Value = this.modelStorage.StorageCount.ToString();
			this.txtBeforeCount.Value = this.modelStorage.BeforeCount.ToString();
			this.txtAfterCount.Value = this.modelStorage.AfterCount.ToString();
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00030518 File Offset: 0x0002E718
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (text != null && text != "")
			{
				this.modelStorage = this.bllStorage.GetModel(int.Parse(text));
			}
			else
			{
				this.modelStorage = new OA.Model.OA_Goods_Storage();
			}
			this.modelStorage.StorageType = new int?(int.Parse(this.txtStorageType.Value));
			this.modelStorage.StorageCount = new int?(int.Parse(this.txtStorageCount.Value));
			this.modelStorage.BeforeCount = new int?(int.Parse(this.txtBeforeCount.Value));
			this.modelStorage.AfterCount = new int?(int.Parse(this.txtAfterCount.Value));
			this.modelStorage.CreateUser = new Guid(base.UserId);
			this.modelStorage.CreateTime = new DateTime?(DateTime.Now);
			if (text != null && text != "")
			{
				this.modelStorage = this.bllStorage.GetModel(int.Parse(text));
				this.modelStorage.StorageType = new int?(int.Parse(this.txtStorageType.Value));
				this.modelStorage.StorageCount = new int?(int.Parse(this.txtStorageCount.Value));
				this.modelStorage.BeforeCount = new int?(int.Parse(this.txtBeforeCount.Value));
				this.modelStorage.AfterCount = new int?(int.Parse(this.txtAfterCount.Value));
				this.modelStorage.CreateUser = new Guid(base.UserId);
				this.modelStorage.CreateTime = new DateTime?(DateTime.Now);
				this.bllStorage.Update(this.modelStorage);
				MessageBox.ShowAndRedirect(this, "修改成功", "Goods_Storage.aspx");
				return;
			}
			if (!this.bllStorage.Exists(this.modelStorage.StorageID))
			{
				this.bllStorage.Add(this.modelStorage);
				MessageBox.ShowAndRedirect(this, "添加成功", "Goods_Storage.aspx");
				return;
			}
			MessageBox.Show(this, "该报销单号已存在");
		}

		// Token: 0x04000507 RID: 1287
		private OA.BLL.OA_Goods_Storage bllStorage = new OA.BLL.OA_Goods_Storage();

		// Token: 0x04000508 RID: 1288
		private OA.Model.OA_Goods_Storage modelStorage = new OA.Model.OA_Goods_Storage();

		// Token: 0x04000509 RID: 1289
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x0400050A RID: 1290
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x0400050B RID: 1291
		protected HtmlForm form1;

		// Token: 0x0400050C RID: 1292
		protected HtmlInputText txtStorageType;

		// Token: 0x0400050D RID: 1293
		protected HtmlInputText txtStorageCount;

		// Token: 0x0400050E RID: 1294
		protected HtmlInputText txtBeforeCount;

		// Token: 0x0400050F RID: 1295
		protected HtmlInputText txtAfterCount;

		// Token: 0x04000510 RID: 1296
		protected Button btnSubmit;
	}
}

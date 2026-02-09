using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace XSDA.Web.xsda.comment
{
	// Token: 0x02000015 RID: 21
	public class masterComment_list : AdminCommonJC
	{
		// Token: 0x06000086 RID: 134 RVA: 0x0000AEC8 File Offset: 0x000090C8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(4.ToString()))
			{
				if (!base.IsPostBack)
				{
					this._modelMaster = this._bllMaster.GetModelByUserId(new Guid(base.UserId));
					if (this._modelMaster != null)
					{
						this.txtContents.Text = this._modelMaster.Contents;
						return;
					}
				}
				return;
			}
			throw new Exception("只有校长拥有该页面权限！");
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000AF3C File Offset: 0x0000913C
		protected void btnSave_Click(object sender, EventArgs e)
		{
			bool flag = false;
			this._modelMaster = this._bllMaster.GetModelByUserId(new Guid(base.UserId));
			this._bllMaster.GetList("CreatorUserId = '" + base.UserId + "'");
			if (this.txtContents.Text != null)
			{
				if (this._modelMaster != null)
				{
					this._modelMaster.Contents = this.txtContents.Text;
					this._modelMaster.CommentTime = new DateTime?(DateTime.Now);
					flag = this._bllMaster.Update(this._modelMaster);
				}
				else
				{
					this._modelMaster = new XSDA.Model.DA_XS_MasterCommen();
					this._modelMaster.Contents = this.txtContents.Text;
					this._modelMaster.CreatorUserId = new Guid(base.UserId);
					this._modelMaster.SchoolColumnId = new int?(base.modelAreaUser.ColumnID);
					this._modelMaster.SchoolColumnPath = base.modelAreaUser.ColumnPath;
					this._modelMaster.CommentTime = new DateTime?(DateTime.Now);
					flag = this._bllMaster.Add(this._modelMaster);
				}
			}
			else
			{
				MessageBox.Show(this, "校长寄语不能为空");
			}
			if (flag)
			{
				MessageBox.Show(this, "保存成功");
				return;
			}
			MessageBox.Show(this, "保存失败，请重试");
		}

		// Token: 0x040000C7 RID: 199
		private XSDA.Model.DA_XS_MasterCommen _modelMaster = new XSDA.Model.DA_XS_MasterCommen();

		// Token: 0x040000C8 RID: 200
		private XSDA.BLL.DA_XS_MasterCommen _bllMaster = new XSDA.BLL.DA_XS_MasterCommen();

		// Token: 0x040000C9 RID: 201
		protected HtmlForm form1;

		// Token: 0x040000CA RID: 202
		protected TextBox txtContents;

		// Token: 0x040000CB RID: 203
		protected Button btnSave;
	}
}

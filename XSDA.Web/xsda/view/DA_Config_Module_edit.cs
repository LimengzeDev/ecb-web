using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace XSDA.Web.xsda.view
{
	// Token: 0x02000035 RID: 53
	public class DA_Config_Module_edit : AdminCommonJC
	{
		// Token: 0x06000154 RID: 340 RVA: 0x00014FCC File Offset: 0x000131CC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				string text = this.bll_commonType.GetList(" TypeValue = 'czdamk'").Tables[0].Rows[0]["ID"].ToString();
				string strWhere = string.Concat(new object[]
				{
					"CommonTypeId ='",
					text,
					"' and SchoolColumnId=",
					base.modelAreaUser.ColumnID
				});
				GetRecordByPageOrder.BindCheckBoxList(this.chkModule, this._bllCommon.GetList(strWhere).Tables[0], "", "ItemText", "ItemValue", "请选择", "");
			}
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0001508C File Offset: 0x0001328C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string strWhere = "SchoolColumnId = '" + base.modelAreaUser.ColumnID + "'";
			bool flag = this._bllModule.GetList(strWhere).Tables[0].Rows.Count <= 0 || this._bllModule.DeleteListBySchoolColumnId(base.modelAreaUser.ColumnID.ToString());
			if (flag)
			{
				string empty = string.Empty;
				for (int i = 0; i < this.chkModule.Items.Count; i++)
				{
					if (this.chkModule.Items[i].Selected)
					{
						this._modleModule.ItemValue = this.chkModule.Items[i].Value.Trim();
						this._modleModule.ItemText = this.chkModule.Items[i].Text;
						this._modleModule.ModifyUserId = new Guid(base.UserId);
						this._modleModule.ModifyTime = new DateTime?(DateTime.Now);
						this._modleModule.SchoolColumnId = new int?(base.modelAreaUser.ColumnID);
						this._modleModule.SchoolColumnPath = base.modelAreaUser.ColumnPath;
						this._modleModule.OrderId = new int?(i);
						bool flag2 = this._bllModule.Add(this._modleModule);
						if (flag2)
						{
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "1", "<script>alert('保存成功！');CloseBox(1);</script>");
						}
						else
						{
							MessageBox.Show(this, "保存失败，请重试");
						}
					}
				}
				return;
			}
			MessageBox.Show(this, "清除数据失败，请重试");
		}

		// Token: 0x040002B4 RID: 692
		private XSDA.BLL.DA_Config_Module _bllModule = new XSDA.BLL.DA_Config_Module();

		// Token: 0x040002B5 RID: 693
		private XSDA.Model.DA_Config_Module _modleModule = new XSDA.Model.DA_Config_Module();

		// Token: 0x040002B6 RID: 694
		private XSDA.BLL.DA_ZD_CommonType bll_commonType = new XSDA.BLL.DA_ZD_CommonType();

		// Token: 0x040002B7 RID: 695
		private XSDA.BLL.DA_ZD_Common _bllCommon = new XSDA.BLL.DA_ZD_Common();

		// Token: 0x040002B8 RID: 696
		protected HtmlForm form1;

		// Token: 0x040002B9 RID: 697
		protected CheckBoxList chkModule;

		// Token: 0x040002BA RID: 698
		protected Button btnSubmit;

		// Token: 0x040002BB RID: 699
		protected HiddenField hidID;
	}
}

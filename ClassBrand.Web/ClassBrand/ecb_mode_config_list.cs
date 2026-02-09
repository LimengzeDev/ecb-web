using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using YunEdu.Authority;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000013 RID: 19
	public class ecb_mode_config_list : AdminCommonJC
	{
		// Token: 0x0600007F RID: 127 RVA: 0x00008D38 File Offset: 0x00006F38
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00008D5C File Offset: 0x00006F5C
		public void Bind()
		{
			DataTable dataTable = this.bll.GetModeList().Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					this.rbMode.Items.Add(dataTable.Rows[i]["DictText"].ToString());
					this.rbMode.Items[i].Value = dataTable.Rows[i]["DictValue"].ToString();
				}
			}
			DataTable dataTable2 = this.echbll.GetSchool(base.modelAreaUser.ColumnID).Tables[0];
			this.lbSchool.Text = dataTable2.Rows[0]["AreaName"].ToString();
		}

		// Token: 0x040000D2 RID: 210
		private ClassBrand.Model.ecb_mode_config model = new ClassBrand.Model.ecb_mode_config();

		// Token: 0x040000D3 RID: 211
		private ClassBrand.BLL.ecb_mode_config bll = new ClassBrand.BLL.ecb_mode_config();

		// Token: 0x040000D4 RID: 212
		private ClassBrand.BLL.ecb_class_honor echbll = new ClassBrand.BLL.ecb_class_honor();

		// Token: 0x040000D5 RID: 213
		protected HtmlForm form1;

		// Token: 0x040000D6 RID: 214
		protected Label lbSchool;

		// Token: 0x040000D7 RID: 215
		protected HiddenField txtBpId;

		// Token: 0x040000D8 RID: 216
		protected RadioButtonList rbMode;
	}
}

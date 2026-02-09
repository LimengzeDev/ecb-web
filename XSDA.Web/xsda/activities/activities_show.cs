using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace XSDA.Web.xsda.activities
{
	// Token: 0x02000004 RID: 4
	public class activities_show : AdminCommonJC
	{
		// Token: 0x06000011 RID: 17 RVA: 0x00003648 File Offset: 0x00001848
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
				{
					this.id = base.Request.QueryString["id"].ToString();
					this.Bind(this.id);
					return;
				}
				MessageBox.Show(this, "没有找到相应的特色活动，请重试");
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000036B4 File Offset: 0x000018B4
		protected void Bind(string id)
		{
			this._modelFeat = this._bllFeat.GetModel(new Guid(id));
			this.lblName.Text = this._modelFeat.Name;
			this.txtDesc.Text = this._modelFeat.Description;
			StringBuilder stringBuilder = new StringBuilder("[");
			DataTable dataTable = this._bllGrow.GetList("RelationId='" + this._modelFeat.ID + "'", "FileName,FilePath").Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append(string.Concat(new object[]
				{
					"{\"Name\":\"",
					dataRow["FileName"],
					"\",\"Path\":\"",
					dataRow["FilePath"],
					"\"},"
				}));
			}
			if (dataTable.Rows.Count > 0)
			{
				stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
			}
			stringBuilder.Append("]");
			base.ClientScript.RegisterStartupScript(base.GetType(), "uploadFile_List", "<script>$.uploadFile_List=JSON.parse('" + stringBuilder.ToString() + "');</script>");
		}

		// Token: 0x04000029 RID: 41
		private XSDA.BLL.DA_XS_FeaturedActivities _bllFeat = new XSDA.BLL.DA_XS_FeaturedActivities();

		// Token: 0x0400002A RID: 42
		private XSDA.Model.DA_XS_FeaturedActivities _modelFeat = new XSDA.Model.DA_XS_FeaturedActivities();

		// Token: 0x0400002B RID: 43
		private XSDA.BLL.DA_XS_GrowAttachment _bllGrow = new XSDA.BLL.DA_XS_GrowAttachment();

		// Token: 0x0400002C RID: 44
		private XSDA.Model.DA_XS_GrowAttachment _modelGrow = new XSDA.Model.DA_XS_GrowAttachment();

		// Token: 0x0400002D RID: 45
		private string id = string.Empty;

		// Token: 0x0400002E RID: 46
		protected HtmlForm form1;

		// Token: 0x0400002F RID: 47
		protected Label lblName;

		// Token: 0x04000030 RID: 48
		protected TextBox txtDesc;
	}
}

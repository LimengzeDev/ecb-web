using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using YunEdu.Authority;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000006 RID: 6
	public class ecb_class_honor_detail : AdminCommonJC
	{
		// Token: 0x0600001B RID: 27 RVA: 0x00003B04 File Offset: 0x00001D04
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.Id);
			}
			if (!base.IsPostBack)
			{
				this.bind();
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00003B64 File Offset: 0x00001D64
		private void bind()
		{
			DataTable dataTable = this.echbll.GetDetail(this.Id).Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.lblHonors.Text = dataRow["AwardsName"].ToString();
					this.lblTypeCode.Text = dataRow["TypeName"].ToString();
					this.lblLeveCode.Text = dataRow["LeveName"].ToString();
					this.lblRankCode.Text = dataRow["RankName"].ToString();
					this.lblClass.Text = dataRow["ClassName"].ToString();
					this.lblDate.Text = string.Format("{0:d}", dataRow["CreatDate"]);
					this.txtSummary.Text = dataRow["AwardsDesc"].ToString();
				}
				if (dataTable.Rows[0]["is_show"].ToString() == "1")
				{
					this.cb_isShow.Checked = true;
					this.cb_isShow.Enabled = false;
				}
				else
				{
					this.cb_isShow.Enabled = false;
				}
				if (dataTable.Rows[0]["is_top"].ToString() == "1")
				{
					this.cb_isTop.Checked = true;
					this.cb_isTop.Enabled = false;
				}
				else
				{
					this.cb_isTop.Enabled = false;
				}
			}
			DataTable dataTable2 = this.echbll.GetSchool(base.modelAreaUser.ColumnID).Tables[0];
			this.lblSchool.Text = dataTable2.Rows[0]["AreaName"].ToString();
			StringBuilder stringBuilder = new StringBuilder("[");
			DataTable dataTable3 = this.bll_attachement.GetList("HonorCode='" + dataTable.Rows[0]["Id"] + "'").Tables[0];
			foreach (object obj2 in dataTable3.Rows)
			{
				DataRow dataRow2 = (DataRow)obj2;
				stringBuilder.Append("{\"Path\":\"" + dataRow2["FilePath"] + "\"},");
				this._ImgName = this._ImgName + dataRow2["FileName"].ToString() + "|";
			}
			if (this._ImgName.Length > 0)
			{
				this._ImgName.Substring(0, this._ImgName.Length - 1);
			}
			if (dataTable3.Rows.Count > 0)
			{
				stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
			}
			stringBuilder.Append("]");
			base.ClientScript.RegisterStartupScript(base.GetType(), "uploadFile_List", "<script>$.uploadFile_List=JSON.parse('" + stringBuilder.ToString() + "');</script>");
		}

		// Token: 0x04000026 RID: 38
		private ClassBrand.Model.ecb_class_honor echmodel = new ClassBrand.Model.ecb_class_honor();

		// Token: 0x04000027 RID: 39
		private ClassBrand.BLL.ecb_class_honor echbll = new ClassBrand.BLL.ecb_class_honor();

		// Token: 0x04000028 RID: 40
		private ClassBrand.BLL.ecb_class_honor_attachement bll_attachement = new ClassBrand.BLL.ecb_class_honor_attachement();

		// Token: 0x04000029 RID: 41
		private Guid Id = Guid.Empty;

		// Token: 0x0400002A RID: 42
		public string _ImgName = "";

		// Token: 0x0400002B RID: 43
		protected HtmlForm form1;

		// Token: 0x0400002C RID: 44
		protected Label lblHonors;

		// Token: 0x0400002D RID: 45
		protected Label lblSchool;

		// Token: 0x0400002E RID: 46
		protected Label lblClass;

		// Token: 0x0400002F RID: 47
		protected Label lblTypeCode;

		// Token: 0x04000030 RID: 48
		protected Label lblLeveCode;

		// Token: 0x04000031 RID: 49
		protected Label lblRankCode;

		// Token: 0x04000032 RID: 50
		protected Label lblDate;

		// Token: 0x04000033 RID: 51
		protected HiddenField hidUploadFile;

		// Token: 0x04000034 RID: 52
		protected TextBox txtSummary;

		// Token: 0x04000035 RID: 53
		protected CheckBox cb_isShow;

		// Token: 0x04000036 RID: 54
		protected CheckBox cb_isTop;
	}
}

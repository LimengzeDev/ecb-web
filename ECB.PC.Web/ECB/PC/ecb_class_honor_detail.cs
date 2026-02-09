using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000012 RID: 18
	public class ecb_class_honor_detail : AdminCommonJC
	{
		// Token: 0x06000055 RID: 85 RVA: 0x0000856C File Offset: 0x0000676C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["Id"]);
			if (flag)
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.Id);
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.bind();
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000085D4 File Offset: 0x000067D4
		private void bind()
		{
			DataTable dataTable = this.echbll.GetDetail(this.Id).Tables[0];
			bool flag = dataTable != null && dataTable.Rows.Count > 0;
			if (flag)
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
				bool flag2 = dataTable.Rows[0]["is_show"].ToString() == "1";
				if (flag2)
				{
					this.cb_isShow.Checked = true;
					this.cb_isShow.Enabled = false;
				}
				else
				{
					this.cb_isShow.Enabled = false;
				}
				bool flag3 = dataTable.Rows[0]["is_top"].ToString() == "1";
				if (flag3)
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
			ECB.PC.BLL.ecb_class_honor_attachement ecb_class_honor_attachement = this.bll_attachement;
			string str = "HonorCode='";
			object obj2 = dataTable.Rows[0]["Id"];
			DataTable dataTable3 = ecb_class_honor_attachement.GetList(str + ((obj2 != null) ? obj2.ToString() : null) + "'").Tables[0];
			foreach (object obj3 in dataTable3.Rows)
			{
				DataRow dataRow2 = (DataRow)obj3;
				StringBuilder stringBuilder2 = stringBuilder;
				string str2 = "{\"Path\":\"";
				object obj4 = dataRow2["FilePath"];
				stringBuilder2.Append(str2 + ((obj4 != null) ? obj4.ToString() : null) + "\"},");
				this._ImgName = this._ImgName + dataRow2["FileName"].ToString() + "|";
			}
			bool flag4 = this._ImgName.Length > 0;
			if (flag4)
			{
				this._ImgName.Substring(0, this._ImgName.Length - 1);
			}
			bool flag5 = dataTable3.Rows.Count > 0;
			if (flag5)
			{
				stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
			}
			stringBuilder.Append("]");
			base.ClientScript.RegisterStartupScript(base.GetType(), "uploadFile_List", "<script>$.uploadFile_List=JSON.parse('" + stringBuilder.ToString() + "');</script>");
		}

		// Token: 0x040000E6 RID: 230
		private ECB.PC.Model.ecb_class_honor echmodel = new ECB.PC.Model.ecb_class_honor();

		// Token: 0x040000E7 RID: 231
		private ECB.PC.BLL.ecb_class_honor echbll = new ECB.PC.BLL.ecb_class_honor();

		// Token: 0x040000E8 RID: 232
		private ECB.PC.BLL.ecb_class_honor_attachement bll_attachement = new ECB.PC.BLL.ecb_class_honor_attachement();

		// Token: 0x040000E9 RID: 233
		private Guid Id = Guid.Empty;

		// Token: 0x040000EA RID: 234
		public string _ImgName = "";

		// Token: 0x040000EB RID: 235
		protected HtmlForm form1;

		// Token: 0x040000EC RID: 236
		protected Label lblHonors;

		// Token: 0x040000ED RID: 237
		protected Label lblSchool;

		// Token: 0x040000EE RID: 238
		protected Label lblClass;

		// Token: 0x040000EF RID: 239
		protected Label lblTypeCode;

		// Token: 0x040000F0 RID: 240
		protected Label lblLeveCode;

		// Token: 0x040000F1 RID: 241
		protected Label lblRankCode;

		// Token: 0x040000F2 RID: 242
		protected Label lblDate;

		// Token: 0x040000F3 RID: 243
		protected HiddenField hidUploadFile;

		// Token: 0x040000F4 RID: 244
		protected TextBox txtSummary;

		// Token: 0x040000F5 RID: 245
		protected CheckBox cb_isShow;

		// Token: 0x040000F6 RID: 246
		protected CheckBox cb_isTop;
	}
}

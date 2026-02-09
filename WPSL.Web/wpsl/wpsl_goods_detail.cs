using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using WPSL.Model;
using YunEdu.Authority;

namespace WPSL.Web.wpsl
{
	// Token: 0x0200001F RID: 31
	public class wpsl_goods_detail : AdminCommonJC
	{
		// Token: 0x060000F0 RID: 240 RVA: 0x000164A4 File Offset: 0x000146A4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.SerialNo = base.Request.QueryString["id"].ToString();
			}
			if (string.IsNullOrEmpty(this.SerialNo))
			{
				this.getSerialNo();
			}
			if (!base.IsPostBack)
			{
				this.BindddlBrand();
				this.Bindddltype();
				this.Show();
			}
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0001652C File Offset: 0x0001472C
		public void getSerialNo()
		{
			DateTime today = DateTime.Today;
			string text = string.Format("{0:yyyyMMdd}", today);
			DataTable dataTable = new WPSL.BLL.wpsl_goods().GetList(string.Concat(new object[]
			{
				"ColumnId='",
				base.modelAreaUser.ColumnID,
				"' and SerialNo like '%",
				text,
				"%' order by SerialNo desc"
			})).Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				int num = 0;
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (num >= 1)
					{
						break;
					}
					if (!string.IsNullOrEmpty(dataRow["SerialNo"].ToString()))
					{
						string text2 = dataRow["SerialNo"].ToString().Substring(10, 4);
						text2 = "WP" + text + (int.Parse(text2) + 1).ToString();
						this.txtSerialNo.Text = text2;
						num++;
					}
				}
			}
			else
			{
				this.txtSerialNo.Text = "WP" + text + "1001";
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000166D4 File Offset: 0x000148D4
		private void Bindddltype()
		{
			int index = 0;
			DataTable dataTable = new WPSL.BLL.wpsl_goods_type().GetList("ColumnId=" + base.modelAreaUser.ColumnID + " order by SortId desc").Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (Convert.ToInt32(dataRow["TypeDepth"]) == 1)
				{
					this.ddlType.Items.Insert(index, new ListItem(dataRow["TypeName"].ToString(), dataRow["Id"].ToString()));
				}
				else
				{
					this.ddlType.Items.Insert(index, new ListItem(HttpUtility.HtmlDecode("&nbsp;&nbsp;") + dataRow["TypeName"].ToString(), dataRow["Id"].ToString()));
				}
			}
			this.ddlType.Items.Insert(0, new ListItem("==请选择==", ""));
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00016838 File Offset: 0x00014A38
		private void BindddlBrand()
		{
			int index = 0;
			DataTable dataTable = new WPSL.BLL.wpsl_goods_brand().GetList("ColumnId=" + base.modelAreaUser.ColumnID + "order by SortId desc").Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (Convert.ToInt32(dataRow["BrandDepth"]) == 1)
				{
					this.ddlBrand.Items.Insert(index, new ListItem(dataRow["BrandName"].ToString(), dataRow["Id"].ToString()));
				}
				else
				{
					this.ddlBrand.Items.Insert(index, new ListItem(HttpUtility.HtmlDecode("&nbsp;&nbsp;") + dataRow["BrandName"].ToString(), dataRow["Id"].ToString()));
				}
			}
			this.ddlBrand.Items.Insert(0, new ListItem("==请选择==", ""));
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0001699C File Offset: 0x00014B9C
		public void Show()
		{
			this.ModelGoods = this.bllGoods.GetModel(this.SerialNo);
			if (!string.IsNullOrEmpty(this.SerialNo))
			{
				if (this.ModelGoods != null)
				{
					this.txtSerialNo.Text = this.ModelGoods.SerialNo;
					this.lblName.Text = this.ModelGoods.Name;
					this.lblUnit.Text = this.ModelGoods.Unit;
					this.txtDescription.Text = this.ModelGoods.Description;
					this.ddlType.SelectedValue = this.ModelGoods.TypeId.ToString();
					this.ddlBrand.SelectedValue = this.ModelGoods.BrandId.ToString();
					StringBuilder stringBuilder = new StringBuilder("[");
					DataTable dataTable = this.bllImages.GetList("SerialNo='" + this.ModelGoods.SerialNo + "'").Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("{\"Path\":\"" + dataRow["Image"] + "\"},");
						this._ImgName = this._ImgName + dataRow["Name"].ToString() + "|";
					}
					if (this._ImgName.Length > 0)
					{
						this._ImgName.Substring(0, this._ImgName.Length - 1);
					}
					if (dataTable.Rows.Count > 0)
					{
						stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
					}
					stringBuilder.Append("]");
					base.ClientScript.RegisterStartupScript(base.GetType(), "uploadFile_List", "<script>$.uploadFile_List=JSON.parse('" + stringBuilder.ToString() + "');</script>");
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>layer.msg('物品不存在！');</script>");
				}
			}
		}

		// Token: 0x04000136 RID: 310
		private WPSL.Model.wpsl_goods ModelGoods = new WPSL.Model.wpsl_goods();

		// Token: 0x04000137 RID: 311
		private WPSL.BLL.wpsl_goods bllGoods = new WPSL.BLL.wpsl_goods();

		// Token: 0x04000138 RID: 312
		private WPSL.Model.wpsl_good_images ModelImages = new WPSL.Model.wpsl_good_images();

		// Token: 0x04000139 RID: 313
		private WPSL.BLL.wpsl_good_images bllImages = new WPSL.BLL.wpsl_good_images();

		// Token: 0x0400013A RID: 314
		private WPSL.Model.wpsl_goods_brand ModelBrand = new WPSL.Model.wpsl_goods_brand();

		// Token: 0x0400013B RID: 315
		private WPSL.BLL.wpsl_goods_brand bllBrand = new WPSL.BLL.wpsl_goods_brand();

		// Token: 0x0400013C RID: 316
		private WPSL.Model.wpsl_goods_type ModelType = new WPSL.Model.wpsl_goods_type();

		// Token: 0x0400013D RID: 317
		private WPSL.BLL.wpsl_goods_type bllType = new WPSL.BLL.wpsl_goods_type();

		// Token: 0x0400013E RID: 318
		private string SerialNo = "";

		// Token: 0x0400013F RID: 319
		public string _ImgName = "";

		// Token: 0x04000140 RID: 320
		protected HtmlForm form1;

		// Token: 0x04000141 RID: 321
		protected TextBox txtSerialNo;

		// Token: 0x04000142 RID: 322
		protected Label lblName;

		// Token: 0x04000143 RID: 323
		protected DropDownList ddlType;

		// Token: 0x04000144 RID: 324
		protected DropDownList ddlBrand;

		// Token: 0x04000145 RID: 325
		protected Label lblUnit;

		// Token: 0x04000146 RID: 326
		protected TextBox txtDescription;

		// Token: 0x04000147 RID: 327
		protected HiddenField hidUploadFile;

		// Token: 0x04000148 RID: 328
		protected Image img_Up;

		// Token: 0x04000149 RID: 329
		protected Button btncancel;
	}
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.Common;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x0200000C RID: 12
	public class ecb_iccard_bind_edit : AdminCommonJC
	{
		// Token: 0x06000046 RID: 70 RVA: 0x00006628 File Offset: 0x00004828
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.CardNo = base.Request.QueryString["id"].ToString();
			}
			this.ecb_iccard_bindmodel = this.ecb_iccard_bindbll.GetModel(this.CardNo);
			string a = base.Request.QueryString["remove"].ToString();
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(this.CardNo))
				{
					if (a == "remove")
					{
						this.trUsers.Style.Add("display", "none");
						this.hidSelect.Visible = false;
						this.txtRemoveCardNo.Enabled = false;
						this.btnRemove.Visible = true;
						this.btnsubmit.Visible = false;
						this.removeNo.Visible = true;
						this.txtRemoveCardNo.Text = this.ecb_iccard_bindmodel.CardNo;
						this.hidMaster.Value = this.iniHidMaster(this.ecb_iccard_bindmodel.CardNo)[0];
					}
					else
					{
						this.txtNewCardNo.Text = this.ecb_iccard_bindmodel.CardNo;
					}
				}
				else
				{
					this.btnRemove.Visible = false;
					this.btnsubmit.Visible = true;
					this.removeNo.Visible = false;
				}
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000067B8 File Offset: 0x000049B8
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			string value = this.hidMaster.Value.Substring(0, this.hidMaster.Value.Length - 1);
			Dictionary<string, string> dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(value);
			this.ecb_iccard_bindmodel = new ClassBrand.Model.ecb_iccard_bind();
			this.ecb_iccard_bindmodel.CardNo = this.txtNewCardNo.Text;
			this.ecb_iccard_bindmodel.ColumnId = base.modelAreaUser.ColumnID;
			this.ecb_iccard_bindmodel.ColumnPath = base.modelAreaUser.ColumnPath;
			this.ecb_iccard_bindmodel.UpdateTime = new DateTime?(DateTime.Now);
			this.ecb_iccard_bindmodel.UpdateUser = Guid.Empty;
			this.ecb_iccard_bindmodel.UserId = new Guid(dictionary["UserId"]);
			this.ecb_iccard_bindmodel.Id = Guid.NewGuid();
			if (!this.ecb_iccard_bindbll.ExistsUser(Guid.Parse(dictionary["UserId"])))
			{
				if (!this.ecb_iccard_bindbll.Exists(this.ecb_iccard_bindmodel.CardNo))
				{
					if (this.ecb_iccard_bindbll.Add(this.ecb_iccard_bindmodel))
					{
						MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
					}
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','该卡号已存在 请勿重复添加',0)");
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "showMessage('false','该用户已存在卡号 请勿重复添加',0)");
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00006928 File Offset: 0x00004B28
		protected void btnRemove_Click(object sender, EventArgs e)
		{
			string value = this.hidMaster.Value.Substring(0, this.hidMaster.Value.Length - 1);
			Dictionary<string, string> dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(value);
			if (!string.IsNullOrEmpty(this.CardNo))
			{
				this.ecb_iccard_bindmodel = new ClassBrand.Model.ecb_iccard_bind();
				this.ecb_iccard_bindmodel.CardNo = this.txtNewCardNo.Text;
				this.ecb_iccard_bindmodel.ColumnId = base.modelAreaUser.ColumnID;
				this.ecb_iccard_bindmodel.ColumnPath = base.modelAreaUser.ColumnPath;
				this.ecb_iccard_bindmodel.UpdateTime = new DateTime?(DateTime.Now);
				this.ecb_iccard_bindmodel.UpdateUser = new Guid(base.UserId);
				this.ecb_iccard_bindmodel.UserId = new Guid(dictionary["UserId"]);
				this.ecb_iccard_bindmodel.Id = Guid.NewGuid();
				if (!this.ecb_iccard_bindbll.Exists(this.txtNewCardNo.Text))
				{
					if (this.ecb_iccard_bindbll.Add(this.ecb_iccard_bindmodel))
					{
						if (this.ecb_iccard_bindbll.Delete(this.txtRemoveCardNo.Text.ToString()))
						{
							MessageBox.ResponseScript(this, "showMessage('true','解绑成功！',1)");
						}
						else
						{
							MessageBox.ResponseScript(this, "showMessage('false','解绑失败！',0)");
						}
					}
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('flase','解绑失败！新绑定卡号已存在',0)");
				}
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00006AA8 File Offset: 0x00004CA8
		private string[] iniHidMaster(string CardNo)
		{
			string[] array = new string[]
			{
				""
			};
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			this.ecb_iccard_bindmodel = this.ecb_iccard_bindbll.GetModel(CardNo);
			if (this.ecb_iccard_bindmodel != null)
			{
				dictionary.Add("UserId", this.ecb_iccard_bindmodel.UserId.ToString());
			}
			DataTable dataTable = this.ecb_iccard_bindbll.GetCName(this.ecb_iccard_bindmodel.UserId).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dictionary.Add("Name", dataRow["CName"].ToString());
				}
			}
			array[0] = JsonConvert.SerializeObject(dictionary, new JsonSerializerSettings
			{
				NullValueHandling = NullValueHandling.Ignore
			}).TrimStart(new char[]
			{
				'['
			}).TrimEnd(new char[]
			{
				']'
			}) + ",";
			return array;
		}

		// Token: 0x04000081 RID: 129
		private ClassBrand.Model.ecb_iccard_bind ecb_iccard_bindmodel = new ClassBrand.Model.ecb_iccard_bind();

		// Token: 0x04000082 RID: 130
		private ClassBrand.BLL.ecb_iccard_bind ecb_iccard_bindbll = new ClassBrand.BLL.ecb_iccard_bind();

		// Token: 0x04000083 RID: 131
		private string CardNo = "";

		// Token: 0x04000084 RID: 132
		protected HtmlForm form1;

		// Token: 0x04000085 RID: 133
		protected HtmlTableRow trUsers;

		// Token: 0x04000086 RID: 134
		protected HtmlGenericControl txtMaster;

		// Token: 0x04000087 RID: 135
		protected HiddenField hidMaster;

		// Token: 0x04000088 RID: 136
		protected HtmlGenericControl hidSelect;

		// Token: 0x04000089 RID: 137
		protected HtmlInputButton btnSelMaster;

		// Token: 0x0400008A RID: 138
		protected HtmlInputButton btnClearMaster;

		// Token: 0x0400008B RID: 139
		protected HtmlTableRow removeNo;

		// Token: 0x0400008C RID: 140
		protected TextBox txtRemoveCardNo;

		// Token: 0x0400008D RID: 141
		protected TextBox txtNewCardNo;

		// Token: 0x0400008E RID: 142
		protected Button btnsubmit;

		// Token: 0x0400008F RID: 143
		protected Button btnRemove;

		// Token: 0x04000090 RID: 144
		protected Button btncancel;
	}
}

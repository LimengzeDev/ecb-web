using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Web.Admin;

namespace YunEdu.Web
{
	// Token: 0x02000225 RID: 549
	public class test : AdminCommon
	{
		// Token: 0x06000FF6 RID: 4086 RVA: 0x0014D6A4 File Offset: 0x0014B8A4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				HttpCookie httpCookie = new HttpCookie("AreaName");
				httpCookie.Value = DESEncrypt.Encrypt("test");
				httpCookie.Expires = DateTime.Now.AddMinutes(1.0);
				base.Response.Cookies.Add(httpCookie);
			}
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x0014D704 File Offset: 0x0014B904
		protected void Button1_Click(object sender, EventArgs e)
		{
			string s = this.TextBox1.Text.Trim();
			this.Label1.Text = int.Parse(s).ToString("0000");
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x0014D740 File Offset: 0x0014B940
		protected void Button2_Click(object sender, EventArgs e)
		{
			this.TextBox1.Text = DESEncrypt.Encrypt(this.TextBox1.Text.Trim());
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x0014D764 File Offset: 0x0014B964
		protected void Button3_Click(object sender, EventArgs e)
		{
			if (base.Request.Cookies["AreaName"] == null)
			{
				base.Response.Write("000");
				return;
			}
			base.Response.Write(base.Request.Cookies["AreaName"].Value);
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x0014D7C0 File Offset: 0x0014B9C0
		protected void Button4_Click(object sender, EventArgs e)
		{
			foreach (object obj in GetRecordByPageOrder.GetListByVW("Train_NewUsers", 0, "*", "modelId=1", "", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				YunEdu.BLL.Train_NewUsers train_NewUsers = new YunEdu.BLL.Train_NewUsers();
				YunEdu.Model.Train_NewUsers train_NewUsers2 = new YunEdu.Model.Train_NewUsers();
				train_NewUsers2 = train_NewUsers.GetModelUserIdModelId(new Guid(dataRow["userid"].ToString()), 1);
				if (train_NewUsers2 != null)
				{
					if (train_NewUsers2.XueDuan.Equals("幼儿园"))
					{
						train_NewUsers2.ProjectId = new Guid("c2b6b0fb-e8ea-4770-8f99-f274255d1ca9");
					}
					else
					{
						train_NewUsers2.ProjectId = new Guid("e0935776-a814-4994-b7d2-ab8e0dfb14a3");
					}
					train_NewUsers2.ModelId = new int?(2);
					train_NewUsers2.TrainUserID = Guid.NewGuid();
					train_NewUsers.Add(train_NewUsers2);
				}
			}
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x0014D8C0 File Offset: 0x0014BAC0
		protected void Button5_Click(object sender, EventArgs e)
		{
			System.Net.Http.HttpClient httpClient = new System.Net.Http.HttpClient();
			httpClient.BaseAddress = new Uri(this.txtUrl2.Text.Trim());
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (string text in this.txtParam.Text.Split(new char[]
			{
				'&'
			}))
			{
				if (text.Contains("="))
				{
					dictionary.Add(text.Split(new char[]
					{
						'='
					})[0], text.Split(new char[]
					{
						'='
					})[1]);
				}
			}
			httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
			HttpResponseMessage result = httpClient.PostAsJsonAsync(this.txtApi.Text, dictionary).Result;
			if (result.IsSuccessStatusCode)
			{
				this.txtResault.Text = result.Content.ReadAsStringAsync().Result;
			}
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x0014D9C7 File Offset: 0x0014BBC7
		private void bind()
		{
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x0014D9C9 File Offset: 0x0014BBC9
		protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x04001FC7 RID: 8135
		protected HtmlForm form1;

		// Token: 0x04001FC8 RID: 8136
		protected TextBox TextBox1;

		// Token: 0x04001FC9 RID: 8137
		protected Button Button1;

		// Token: 0x04001FCA RID: 8138
		protected Label Label1;

		// Token: 0x04001FCB RID: 8139
		protected Button Button2;

		// Token: 0x04001FCC RID: 8140
		protected Label Label2;

		// Token: 0x04001FCD RID: 8141
		protected Button Button3;

		// Token: 0x04001FCE RID: 8142
		protected DropDownList DropDownList1;

		// Token: 0x04001FCF RID: 8143
		protected Button Button4;

		// Token: 0x04001FD0 RID: 8144
		protected HtmlGenericControl container;

		// Token: 0x04001FD1 RID: 8145
		protected TextBox txtUrl2;

		// Token: 0x04001FD2 RID: 8146
		protected TextBox txtApi;

		// Token: 0x04001FD3 RID: 8147
		protected TextBox txtParam;

		// Token: 0x04001FD4 RID: 8148
		protected Button Button5;

		// Token: 0x04001FD5 RID: 8149
		protected Label txtResault;
	}
}

using System;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.BLL;
using YunEdu.Web.com.jxteacher.data;

namespace YunEdu.Web.Admin
{
	// Token: 0x020001DB RID: 475
	public class Search_School : Page
	{
		// Token: 0x06000DAF RID: 3503 RVA: 0x00126F58 File Offset: 0x00125158
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.User.Identity.IsAuthenticated && base.Request.Cookies["UserName"] != null)
			{
				if (base.Request.QueryString["ajax"] == "1")
				{
					string a;
					if ((a = base.Request.QueryString["action"]) != null)
					{
						if (a == "loadcounty")
						{
							this.loadcounty();
							return;
						}
						if (a == "loadschool")
						{
							this.loadschool();
							return;
						}
						if (!(a == "search"))
						{
							return;
						}
						this.search();
					}
					return;
				}
			}
			else
			{
				FormsAuthentication.SignOut();
				base.Response.Redirect("login.aspx");
			}
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x00127020 File Offset: 0x00125220
		private void loadcounty()
		{
			string s = "";
			string text = base.Request.Form["ddlcity"];
			string key;
			switch (key = text)
			{
			case "3601":
				s = this.data1.GetCountryCounty(this._nanchang);
				break;
			case "3602":
				s = this.data1.GetCountryCounty(this._jingdezhen);
				break;
			case "3603":
				s = this.data1.GetCountryCounty(this._pingxiang);
				break;
			case "3604":
				s = this.data1.GetCountryCounty(this._jiujiang);
				break;
			case "3605":
				s = this.data1.GetCountryCounty(this._xinyu);
				break;
			case "3606":
				s = this.data1.GetCountryCounty(this._yintan);
				break;
			case "3607":
				s = this.data1.GetCountryCounty(this._ganzhou);
				break;
			case "3608":
				s = this.data1.GetCountryCounty(this._jian);
				break;
			case "3609":
				s = this.data1.GetCountryCounty(this._yichun);
				break;
			case "3610":
				s = this.data1.GetCountryCounty(this._fuzhou);
				break;
			case "3611":
				s = this.data1.GetCountryCounty(this._shangrao);
				break;
			}
			base.Response.Write(s);
			base.Response.End();
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x0012723C File Offset: 0x0012543C
		private void loadschool()
		{
			this._columnPath = base.Request.Form["ddlcounty"];
			string text = base.Request.Form["ddlcity"];
			string s = "";
			string key;
			switch (key = text)
			{
			case "3601":
				s = this.data1.GetSchoolCount(this._columnPath, 0, "");
				break;
			case "3602":
				s = this.data1.GetSchoolCount(this._columnPath, 0, "");
				break;
			case "3603":
				s = this.data1.GetSchoolCount(this._columnPath, 0, "");
				break;
			case "3604":
				s = this.data1.GetSchoolCount(this._columnPath, 0, "");
				break;
			case "3605":
				s = this.data1.GetSchoolCount(this._columnPath, 0, "");
				break;
			case "3606":
				s = this.data1.GetSchoolCount(this._columnPath, 0, "");
				break;
			case "3607":
				s = this.data1.GetSchoolCount(this._columnPath, 0, "");
				break;
			case "3608":
				s = this.data1.GetSchoolCount(this._columnPath, 0, "");
				break;
			case "3609":
				s = this.data1.GetSchoolCount(this._columnPath, 0, "");
				break;
			case "3610":
				s = this.data1.GetSchoolCount(this._columnPath, 0, "");
				break;
			case "3611":
				s = this.data1.GetSchoolCount(this._columnPath, 0, "");
				break;
			}
			base.Response.Write(s);
			base.Response.End();
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x001274B8 File Offset: 0x001256B8
		private void search()
		{
			this._columnPath = base.Request.Form["ddlcounty"];
			string text = base.Request.Form["ddlcity"];
			string py = (base.Request.Form["texts"].Trim() == "全部") ? "" : base.Request.Form["texts"].Trim();
			string s = "";
			string key;
			switch (key = text)
			{
			case "3601":
				s = this.data1.GetSchoolCount(this._columnPath, 0, py);
				break;
			case "3602":
				s = this.data1.GetSchoolCount(this._columnPath, 0, py);
				break;
			case "3603":
				s = this.data1.GetSchoolCount(this._columnPath, 0, py);
				break;
			case "3604":
				s = this.data1.GetSchoolCount(this._columnPath, 0, py);
				break;
			case "3605":
				s = this.data1.GetSchoolCount(this._columnPath, 0, py);
				break;
			case "3606":
				s = this.data1.GetSchoolCount(this._columnPath, 0, py);
				break;
			case "3607":
				s = this.data1.GetSchoolCount(this._columnPath, 0, py);
				break;
			case "3608":
				s = this.data1.GetSchoolCount(this._columnPath, 0, py);
				break;
			case "3609":
				s = this.data1.GetSchoolCount(this._columnPath, 0, py);
				break;
			case "3610":
				s = this.data1.GetSchoolCount(this._columnPath, 0, py);
				break;
			case "3611":
				s = this.data1.GetSchoolCount(this._columnPath, 0, py);
				break;
			}
			base.Response.Write(s);
			base.Response.End();
		}

		// Token: 0x04001DA4 RID: 7588
		private BM_Areas bllareas = new BM_Areas();

		// Token: 0x04001DA5 RID: 7589
		private UserInfos blluserinfos = new UserInfos();

		// Token: 0x04001DA6 RID: 7590
		private string _columnPath = "";

		// Token: 0x04001DA7 RID: 7591
		private string _nanchang = "1|2";

		// Token: 0x04001DA8 RID: 7592
		private string _jiujiang = "1|35";

		// Token: 0x04001DA9 RID: 7593
		private string _pingxiang = "1|27";

		// Token: 0x04001DAA RID: 7594
		private string _jian = "1|86";

		// Token: 0x04001DAB RID: 7595
		private string _jingdezhen = "1|19";

		// Token: 0x04001DAC RID: 7596
		private string _fuzhou = "1|113";

		// Token: 0x04001DAD RID: 7597
		private string _xinyu = "1|52";

		// Token: 0x04001DAE RID: 7598
		private string _yintan = "1|59";

		// Token: 0x04001DAF RID: 7599
		private string _yichun = "1|101";

		// Token: 0x04001DB0 RID: 7600
		private string _ganzhou = "1|66";

		// Token: 0x04001DB1 RID: 7601
		private string _shangrao = "1|127";

		// Token: 0x04001DB2 RID: 7602
		private ws_Calculation data1 = new ws_Calculation();

		// Token: 0x04001DB3 RID: 7603
		protected HtmlForm schoolForm;
	}
}

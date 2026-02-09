using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.SSO;
using YunEdu.Authority;

namespace OA.Web.oa.Admin
{
	// Token: 0x0200006A RID: 106
	public class Home : AdminCommonJC
	{
		// Token: 0x06000268 RID: 616 RVA: 0x00030BBC File Offset: 0x0002EDBC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00030BCC File Offset: 0x0002EDCC
		private void DefaultDataBound()
		{
			this.modeluser = this.blluser.GetModel(new Guid(base.UserId));
			this.ltUserName.Text = this.blluser.GetCName(new Guid(base.UserId));
			this.ltTimes.Text = DateConvert.Togreet();
			this.sb.AppendFormat("<div class=\"days\">{0}</div>", DateTime.Now.ToShortDateString());
			this.sb.Append("<div id=\"clock\" class=\"times\"></div>");
			this.sb.AppendFormat("<div id=\"weeks\" class=\"weeks\">{0}</div>", DateConvert.Week());
			this.sb.AppendFormat("<span class=\"chinesetime\">{0}</span>", DateConvert.GetChineseDate(DateTime.Now));
			this.ltQiandao.Text = this.sb.ToString();
			this.modelset = this.bllset.GetModel(this.bllset.GetSetID(base.modelAreaUser.ColumnPath));
			if (this.modelset == null)
			{
				this.modelset = this.bllset.GetNomalSet();
			}
			this.ltSeason.Text = string.Concat(new string[]
			{
				"<p>现在是",
				this.modelset.Season,
				"作息时间：</p><p>上班：",
				this.modelset.WorkBeginTime,
				" <span id=\"sbtime\">-</span></p><p>下班：",
				this.modelset.WorkEndTime,
				" <span id=\"xbtime\">-</span></p></p>"
			});
			this._homeBase = AppConnection.GetOauth(base.Request.Url.Authority.ToLower()).SSOServicePath;
			this._columnId = base.modelAreaUser.ColumnID.ToString();
			MessageBox.ResponseScript(this, string.Concat(new string[]
			{
				"var _homeBase='",
				this._homeBase,
				"';var _columnId='",
				this._columnId,
				"';"
			}));
		}

		// Token: 0x0400052A RID: 1322
		private StringBuilder sb = new StringBuilder();

		// Token: 0x0400052B RID: 1323
		private OA.BLL.aspnet_Users blluser = new OA.BLL.aspnet_Users();

		// Token: 0x0400052C RID: 1324
		private OA.Model.aspnet_Users modeluser = new OA.Model.aspnet_Users();

		// Token: 0x0400052D RID: 1325
		private OA.BLL.OA_WorkCheckSetting bllset = new OA.BLL.OA_WorkCheckSetting();

		// Token: 0x0400052E RID: 1326
		private OA.Model.OA_WorkCheckSetting modelset = new OA.Model.OA_WorkCheckSetting();

		// Token: 0x0400052F RID: 1327
		public string _homeBase = "";

		// Token: 0x04000530 RID: 1328
		public string _columnId = "";

		// Token: 0x04000531 RID: 1329
		protected HtmlForm form1;

		// Token: 0x04000532 RID: 1330
		protected Literal ltUserName;

		// Token: 0x04000533 RID: 1331
		protected Literal ltTimes;

		// Token: 0x04000534 RID: 1332
		protected Literal ltSeason;

		// Token: 0x04000535 RID: 1333
		protected Literal ltQiandao;
	}
}

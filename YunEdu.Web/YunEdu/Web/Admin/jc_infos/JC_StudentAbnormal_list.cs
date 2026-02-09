using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020000D5 RID: 213
	public class JC_StudentAbnormal_list : Page
	{
		// Token: 0x060005D8 RID: 1496 RVA: 0x00080F13 File Offset: 0x0007F113
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.GetAbnormalType();
			}
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x00080F24 File Offset: 0x0007F124
		public void GetAbnormalType()
		{
			string format = "<li value=\"{0}\" onclick=\"changeType('{1}');\">{2}</li>";
			EnumDescription[] fieldTexts = EnumDescription.GetFieldTexts(typeof(CodeTable.AbnormalType));
			StringBuilder stringBuilder = new StringBuilder();
			if (fieldTexts != null && fieldTexts.Length > 0)
			{
				foreach (EnumDescription enumDescription in fieldTexts)
				{
					stringBuilder.AppendFormat(format, enumDescription.EnumValue, enumDescription.EnumValue, enumDescription.EnumDisplayText);
				}
			}
			this.litAbnormalType.Text = stringBuilder.ToString();
		}

		// Token: 0x04000BC9 RID: 3017
		private Site_Dictionary bllDict = new Site_Dictionary();

		// Token: 0x04000BCA RID: 3018
		protected HtmlForm form1;

		// Token: 0x04000BCB RID: 3019
		protected Literal litAbnormalType;

		// Token: 0x04000BCC RID: 3020
		protected HiddenField hidAbnormalType;
	}
}

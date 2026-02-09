using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace YunEdu.Common
{
	// Token: 0x02000011 RID: 17
	public class JQueryUtils
	{
		// Token: 0x06000082 RID: 130 RVA: 0x00006F98 File Offset: 0x00005F98
		public static void RegisterTextBoxForDatePicker(Page page, params TextBox[] textBoxes)
		{
			JQueryUtils.RegisterTextBoxForDatePicker(page, "dd-mm-yy", textBoxes);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00006FA8 File Offset: 0x00005FA8
		public static void RegisterTextBoxForDatePicker(Page page, string format, params TextBox[] textBoxes)
		{
			bool flag = true;
			foreach (TextBox textBox in textBoxes)
			{
				bool flag2 = textBox != null;
				if (flag2)
				{
					flag = false;
				}
			}
			bool flag3 = flag;
			if (!flag3)
			{
				page.ClientScript.RegisterClientScriptInclude(page.GetType(), "jquery", "../../js/jquery-1.3.1.min.js");
				page.ClientScript.RegisterClientScriptInclude(page.GetType(), "jquery.ui.all", "../../js/ui.core.js");
				page.ClientScript.RegisterClientScriptBlock(page.GetType(), "datepickerCss", "<link  rel=\"stylesheet\" href=\"../../css/smoothness/ui.all.css\" />");
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("$(document).ready(function() {");
				foreach (TextBox textBox2 in textBoxes)
				{
					bool flag4 = textBox2 != null;
					if (flag4)
					{
						stringBuilder.Append(string.Concat(new string[]
						{
							"$('#",
							textBox2.ClientID,
							"').datepicker({dateFormat: \"",
							format,
							"\"});"
						}));
					}
				}
				stringBuilder.Append("});");
				page.ClientScript.RegisterClientScriptBlock(page.GetType(), "jQueryScript", stringBuilder.ToString(), true);
			}
		}
	}
}

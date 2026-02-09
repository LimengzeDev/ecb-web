using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;

namespace YunEdu.Web.Admin
{
	// Token: 0x020000E0 RID: 224
	public class wx_test : Page
	{
		// Token: 0x06000626 RID: 1574 RVA: 0x00087D24 File Offset: 0x00085F24
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.Form["type"];
			string a;
			if ((a = text) != null)
			{
				if (a == "GetUserPath")
				{
					base.Response.Clear();
					base.Response.Write(this.ac.modelAreaUser.ColumnPath);
					base.Response.End();
					return;
				}
				if (a == "GetArea")
				{
					this.GetArea();
					return;
				}
				if (a == "GetGrade")
				{
					this.GetGrade();
					return;
				}
				if (!(a == "GetClass"))
				{
					return;
				}
				this.GetClass();
			}
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00087DC8 File Offset: 0x00085FC8
		private void GetArea()
		{
			string text = base.Request.Form["parentId"];
			string s = "{}";
			if (!string.IsNullOrEmpty(text))
			{
				BM_Areas bm_Areas = new BM_Areas();
				DataSet list = bm_Areas.GetList("parentId=" + text);
				s = JsonConvert.SerializeObject(list);
			}
			base.Response.Clear();
			base.Response.Write(s);
			base.Response.End();
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00087E3C File Offset: 0x0008603C
		private void GetGrade()
		{
			string text = base.Request.Form["parentId"];
			string s = "{}";
			if (!string.IsNullOrEmpty(text))
			{
				JC_GradeInfos jc_GradeInfos = new JC_GradeInfos();
				DataSet gradeBySchoolYear = jc_GradeInfos.GetGradeBySchoolYear(text, this.ac.ModelTermInfos(text).SchoolYear);
				s = JsonConvert.SerializeObject(gradeBySchoolYear);
			}
			base.Response.Clear();
			base.Response.Write(s);
			base.Response.End();
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00087EB8 File Offset: 0x000860B8
		private void GetClass()
		{
			string text = base.Request.Form["parentId"];
			string s = "{}";
			if (!string.IsNullOrEmpty(text))
			{
				JC_ClassInfos jc_ClassInfos = new JC_ClassInfos();
				DataSet list = jc_ClassInfos.GetList("GradeId='" + text + "'", "ID,ClassName", "OrderId");
				s = JsonConvert.SerializeObject(list);
			}
			base.Response.Clear();
			base.Response.Write(s);
			base.Response.End();
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00087F39 File Offset: 0x00086139
		protected void btnSend_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x04000C7B RID: 3195
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000C7C RID: 3196
		protected HtmlForm form1;

		// Token: 0x04000C7D RID: 3197
		protected DropDownList ddlS1;

		// Token: 0x04000C7E RID: 3198
		protected DropDownList ddlS2;

		// Token: 0x04000C7F RID: 3199
		protected DropDownList ddlS3;

		// Token: 0x04000C80 RID: 3200
		protected DropDownList ddlS4;

		// Token: 0x04000C81 RID: 3201
		protected DropDownList ddlS5;

		// Token: 0x04000C82 RID: 3202
		protected DropDownList ddlS6;

		// Token: 0x04000C83 RID: 3203
		protected HiddenField hidSchoolId;

		// Token: 0x04000C84 RID: 3204
		protected HiddenField hidColumnPath;

		// Token: 0x04000C85 RID: 3205
		protected HiddenField hidGradeId;

		// Token: 0x04000C86 RID: 3206
		protected HiddenField hidClassId;

		// Token: 0x04000C87 RID: 3207
		protected Button Button1;
	}
}

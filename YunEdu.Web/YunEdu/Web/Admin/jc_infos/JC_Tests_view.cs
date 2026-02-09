using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.Common;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001AC RID: 428
	public class JC_Tests_view : Page
	{
		// Token: 0x06000C68 RID: 3176 RVA: 0x00110940 File Offset: 0x0010EB40
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["ID"] != null)
			{
				this.id = base.Request.QueryString["ID"].ToString();
			}
			if (this.id != string.Empty)
			{
				if (base.Request.QueryString["Action"] == "GetData")
				{
					this.Bind();
				}
				if (base.Request.QueryString["Action"] == "GetDropData")
				{
					this.DropBind();
				}
			}
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x001109E4 File Offset: 0x0010EBE4
		private void Bind()
		{
			DataSet model = GetRecordByPageOrder.GetModel("JC_Tests LEFT JOIN JC_TermInfos ON JC_TermInfos.ID = JC_Tests.TermID join Site_Dictionary on Site_Dictionary.DictTypeId=48 and JC_Tests.PropertyCode=Site_Dictionary.DictValue", "jc_tests.ID,JC_TermInfos.SchoolYear,TestName,TermName,JC_Tests.BeginDate,JC_Tests.EndDate,Site_Dictionary.DictText PropertyName", "ClassID='" + this.id + "' ORDER BY TestName DESC,TermName desc,PropertyName", null);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{Rows:[");
			foreach (object obj in model.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("{");
				stringBuilder.Append(string.Concat(new object[]
				{
					"\"ID\":\"",
					dataRow["ID"],
					"\",\"Name\":\"",
					dataRow["TestName"],
					"\",\"Term\":\"[",
					dataRow["SchoolYear"],
					"]",
					dataRow["TermName"],
					"\","
				}));
				stringBuilder.Append(string.Concat(new object[]
				{
					"\"Property\":\"",
					dataRow["PropertyName"],
					"\",\"BeginDate\":\"",
					dataRow["BeginDate"],
					"\",\"EndDate\":\"",
					dataRow["EndDate"],
					"\","
				}));
				stringBuilder.Append("},");
			}
			if (model.Tables[0].Rows.Count > 0)
			{
				stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
			}
			stringBuilder.Append("],Total:" + model.Tables[0].Rows.Count + "}");
			base.Response.Write(stringBuilder.ToString());
			base.Response.End();
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x00110C0C File Offset: 0x0010EE0C
		private void DropBind()
		{
			DataSet model = GetRecordByPageOrder.GetModel("jc_TermInfos JOIN JC_ClassInfos ON JC_ClassInfos.SchoolId = jc_TermInfos.SchoolColumnId", "TermName,SchoolYear", "JC_ClassInfos.ID ='" + this.id + "' ORDER BY TermName DESC", null);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			foreach (object obj in model.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append(string.Concat(new object[]
				{
					"{Term:\"[",
					dataRow["SchoolYear"],
					"]",
					dataRow["TermName"],
					"\"},"
				}));
			}
			if (model.Tables[0].Rows.Count > 0)
			{
				stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
			}
			stringBuilder.Append("]");
			base.Response.Write(stringBuilder.ToString());
			base.Response.End();
		}

		// Token: 0x04001A72 RID: 6770
		private string id = string.Empty;

		// Token: 0x04001A73 RID: 6771
		protected HtmlForm form1;
	}
}

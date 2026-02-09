using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000190 RID: 400
	public class JC_StudentInfos_view : Page
	{
		// Token: 0x06000B7A RID: 2938 RVA: 0x000FC474 File Offset: 0x000FA674
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["ID"] != null)
			{
				this.id = base.Request.QueryString["ID"].ToString();
			}
			if (this.id != string.Empty && base.Request.QueryString["Action"] == "GetData")
			{
				this.Bind();
			}
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x000FC4F4 File Offset: 0x000FA6F4
		private void Bind()
		{
			try
			{
				string text = "ClassID='" + this.id + "'";
				if (this.ac.RoleLevel.Contains(8.ToString()) && !this.ac.RoleLevel.Contains(6.ToString()))
				{
					text = text + "and JC_StudentInfos.ID in( select StudentId from JC_StudentFamily where FamilyId in(select id from JC_FamilyInfos where UserId='" + this.ac.UserId + "'))";
				}
				DataSet model = GetRecordByPageOrder.GetModel("JC_StudentInfos LEFT JOIN Site_Dictionary ON Site_Dictionary.DictValue = JC_StudentInfos.NationCode AND Site_Dictionary.DictTypeId=29", "ID,StudentCode,StudentName,Sex,BirthDay,Native,DictText", text, null);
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
						"\",\"Code\":\"",
						dataRow["StudentCode"],
						"\",\"Name\":\"",
						dataRow["StudentName"],
						"\",\"Sex\":\"",
						dataRow["Sex"],
						"\","
					}));
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"Birthday\":\"",
						string.IsNullOrEmpty(dataRow["BirthDay"].ToString()) ? string.Empty : DateTime.Parse(dataRow["BirthDay"].ToString()).ToString("yyyy-MM-dd"),
						"\",\"Native\":\"",
						dataRow["Native"],
						"\",\"Nation\":\"",
						dataRow["DictText"],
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
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x0400182C RID: 6188
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x0400182D RID: 6189
		private string id = string.Empty;

		// Token: 0x0400182E RID: 6190
		protected HtmlForm form1;
	}
}

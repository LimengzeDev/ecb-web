using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using TCSBM.BLL;
using TCSBM.Model;
using YunEdu.Common;

namespace TCSBM.Web.tcsbm
{
	// Token: 0x0200000C RID: 12
	public class TCSBM_StudentInfo : Page
	{
		// Token: 0x0600004C RID: 76 RVA: 0x0000A694 File Offset: 0x00008894
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["stuid"]))
			{
				Guid.TryParse(base.Request.QueryString["stuid"], out this.StudentId);
			}
			TCSBM.Model.TCSBM_StudentInfo model = new TCSBM.BLL.TCSBM_StudentInfo().GetModel(this.StudentId);
			if (model != null)
			{
				this.lblName.Text = model.StudentName;
				string sex = model.Sex;
				if (sex != null)
				{
					if (!(sex == "1"))
					{
						if (sex == "2")
						{
							this.lblSex.Text = "女";
						}
					}
					else
					{
						this.lblSex.Text = "男";
					}
				}
				this.lblBirthDay.Text = model.BirthDay.Value.ToString("yyyy年MM月");
				this.lblGraduateSchool.Text = model.GraduateSchool;
				this.lblEnrolNo.Text = model.EnrolNo;
				this.lblIdCardNo.Text = model.IdCardNo;
				this.lblEnrolItem.Text = new TCSBM.BLL.TCSBM_EnrolItem().GetName(model.EnrolItem);
				this.lblTelPhone.Text = model.TelPhone;
				this.lblHomeAddress.Text = model.HomeAddress;
				this.imgPhoto.ImageUrl = model.Photo;
				DataTable dataTable = new TCSBM.BLL.TCSBM_Awards().GetList("StudentId='" + model.Id + "'").Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					Literal literal = this.litAwards;
					object text = literal.Text;
					literal.Text = string.Concat(new object[]
					{
						text,
						"<li><a href=\"javascript:;\" img=\"",
						dataRow["AwardsImg"],
						"\">",
						dataRow["AwardsDesc"],
						"</a></li>"
					});
				}
				string[] array = model.EnrolItem.Split(new string[]
				{
					"|"
				}, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text2 in array)
				{
					Literal literal2 = this.litScore;
					literal2.Text = literal2.Text + "<p>" + new TCSBM.BLL.TCSBM_EnrolItem().GetName(text2) + "：";
					DataTable dataTable2 = GetRecordByPageOrder.GetModel("TCSBM_TestScore INNER JOIN TCSBM_TestItem ON TCSBM_TestItem.Id=TCSBM_TestScore.ItemId", "Name,ItemScore", string.Concat(new object[]
					{
						" TCSBM_TestItem.EnrolItemId IN(SELECT Id FROM TCSBM_EnrolItem WHERE TCSBM_EnrolItem.Code='",
						text2,
						"')AND StudentId='",
						model.Id,
						"'"
					}), null).Tables[0];
					foreach (object obj2 in dataTable2.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						Literal literal3 = this.litScore;
						object text = literal3.Text;
						literal3.Text = string.Concat(new object[]
						{
							text,
							dataRow2["Name"],
							"（",
							dataRow2["ItemScore"],
							"）、"
						});
					}
					if (dataTable2.Rows.Count > 0)
					{
						this.litScore.Text = this.litScore.Text.Remove(this.litScore.Text.Length - 1);
					}
					Literal literal4 = this.litScore;
					literal4.Text += "</p>";
				}
			}
		}

		// Token: 0x0400009B RID: 155
		private Guid StudentId = Guid.Empty;

		// Token: 0x0400009C RID: 156
		protected HtmlForm form1;

		// Token: 0x0400009D RID: 157
		protected Label lblName;

		// Token: 0x0400009E RID: 158
		protected Label lblSex;

		// Token: 0x0400009F RID: 159
		protected Label lblBirthDay;

		// Token: 0x040000A0 RID: 160
		protected Image imgPhoto;

		// Token: 0x040000A1 RID: 161
		protected Label lblGraduateSchool;

		// Token: 0x040000A2 RID: 162
		protected Label lblEnrolNo;

		// Token: 0x040000A3 RID: 163
		protected Label lblIdCardNo;

		// Token: 0x040000A4 RID: 164
		protected Label lblEnrolItem;

		// Token: 0x040000A5 RID: 165
		protected Label lblHomeAddress;

		// Token: 0x040000A6 RID: 166
		protected Label lblTelPhone;

		// Token: 0x040000A7 RID: 167
		protected Literal litAwards;

		// Token: 0x040000A8 RID: 168
		protected Literal litScore;
	}
}

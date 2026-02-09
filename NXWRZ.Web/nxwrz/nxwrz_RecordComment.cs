using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x0200001A RID: 26
	public class nxwrz_RecordComment : Page
	{
		// Token: 0x060000A6 RID: 166 RVA: 0x0001031C File Offset: 0x0000E51C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (Guid.TryParse(base.Request["classId"], out this.ClassId) && DateTime.TryParse(base.Request["date"], out this.date))
			{
				if (!base.IsPostBack)
				{
					DataTable dataTable = this.bllRecord.GetList(0, string.Format("ClassId='{0}' and convert(nvarchar(10),CreateTime,120)=convert(nvarchar(10),'{1}',120) AND ISNULL(Comment,'')<>''", this.ClassId, this.date.ToString("yyyy-MM-dd")), "Id").Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.lblComment.Text = this.lblComment.Text + " " + dataRow["Comment"].ToString();
					}
				}
				StringBuilder stringBuilder = new StringBuilder("");
				DataTable dataTable2 = this.bllImg.GetList(0, string.Format(" ClassId='{0}' and datediff(day,UploadTime,'{1}')=0", this.ClassId, this.date.ToString("yyyy-MM-dd")), "RecordId").Tables[0];
				foreach (object obj2 in dataTable2.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					string text = dataRow2["ImgUrl"].ToString();
					string text2 = text.Insert(dataRow2["ImgUrl"].ToString().LastIndexOf("."), "_");
					if (File.Exists(base.Server.MapPath(text2)))
					{
						stringBuilder.Append(string.Concat(new object[]
						{
							text2,
							",",
							dataRow2["Id"],
							"|"
						}));
					}
					else
					{
						stringBuilder.Append(string.Concat(new object[]
						{
							text,
							",",
							dataRow2["Id"],
							"|"
						}));
					}
				}
				this.hidImgList.Value = stringBuilder.ToString();
			}
		}

		// Token: 0x04000116 RID: 278
		private nxwrz_records_img bllImg = new nxwrz_records_img();

		// Token: 0x04000117 RID: 279
		private nxwrz_records bllRecord = new nxwrz_records();

		// Token: 0x04000118 RID: 280
		private Guid ClassId;

		// Token: 0x04000119 RID: 281
		private DateTime date;

		// Token: 0x0400011A RID: 282
		protected HtmlForm form1;

		// Token: 0x0400011B RID: 283
		protected Label lblComment;

		// Token: 0x0400011C RID: 284
		protected HiddenField hidUploadFile;

		// Token: 0x0400011D RID: 285
		protected HiddenField hidImgList;
	}
}

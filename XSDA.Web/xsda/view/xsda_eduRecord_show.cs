using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace XSDA.Web.xsda.view
{
	// Token: 0x02000037 RID: 55
	public class xsda_eduRecord_show : AdminCommonJC
	{
		// Token: 0x06000160 RID: 352 RVA: 0x0001557C File Offset: 0x0001377C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["EduRecordId"]))
			{
				Guid.TryParse(base.Request.QueryString["EduRecordId"], out this.EduRecordId);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["StudentId"]))
			{
				Guid.TryParse(base.Request.QueryString["StudentId"], out this.StudentId);
			}
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00015614 File Offset: 0x00013814
		private void Show()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<table border=\"1\" cellspacing=\"0\" cellpadding=\"0\" style=\"min-width: 820px;\">");
			this.modelEduRecord = this.bllEduRecord.GetModel(this.EduRecordId);
			stringBuilder.AppendLine("<tr><td rowspan=\"3\" width=\"30\">养成教育记录</td><td colspan=\"2\">本周养成教育主题：" + ((this.modelEduRecord != null) ? this.modelEduRecord.Theme : string.Empty) + "</td></tr>");
			StringBuilder stringBuilder2 = new StringBuilder();
			StringBuilder stringBuilder3 = new StringBuilder();
			StringBuilder stringBuilder4 = new StringBuilder();
			StringBuilder stringBuilder5 = new StringBuilder();
			int num = 2;
			if (this.modelEduRecord != null)
			{
				this.modelEduCommentSelf = this.bllEduCommentSelf.GetModel(this.modelEduRecord.ID, this.StudentId);
				XSDA.Model.DA_ZD_CommonType model = new XSDA.BLL.DA_ZD_CommonType().GetModel("ycjyzwpjlx");
				stringBuilder2.AppendLine("<table name=\"tableFamily\" cellspacing=\"0\" cellpadding=\"0\" border=\"1\" width=\"100%\" style=\"border-style:hidden;\"><tr>");
				foreach (object obj in this.bllZD_Common.GetList(string.Concat(new object[]
				{
					"SchoolColumnId=",
					this.modelEduRecord.SchoolColumnId,
					" and CommonTypeId='",
					(model != null) ? model.ID : Guid.Empty,
					"' order by OrderId,ModifyTime desc,CreateTime desc"
				}), "ItemText,ItemValue").Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (this.modelEduCommentSelf != null && dataRow["ItemValue"].ToString() == this.modelEduCommentSelf.CommentValue)
					{
						stringBuilder2.AppendLine("<td style=\"background:url(../images/yes.png) no-repeat right;\">" + dataRow["ItemText"] + "</td>");
					}
					else
					{
						stringBuilder2.AppendLine("<td>" + dataRow["ItemText"] + "</td>");
					}
				}
				stringBuilder2.AppendLine("</tr></table>");
				DataSet list = new JC_FamilyInfos().GetList("StudentId='" + this.StudentId + "'");
				foreach (object obj2 in list.Tables[0].Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					if (!string.IsNullOrEmpty(dataRow2["UserId"].ToString()))
					{
						this.modelEduCommentParent = this.bllEduCommentParent.GetModel(this.modelEduRecord.ID, this.StudentId, (Guid)dataRow2["UserId"]);
						if (this.modelEduCommentParent != null)
						{
							break;
						}
					}
				}
				model = new XSDA.BLL.DA_ZD_CommonType().GetModel("ycjyjzpjlx");
				stringBuilder3.AppendLine("<table name=\"tableFamily\" cellspacing=\"0\" cellpadding=\"0\" border=\"1\" width=\"100%\" style=\"border-style:hidden;\"><tr>");
				foreach (object obj3 in this.bllZD_Common.GetList(string.Concat(new object[]
				{
					"SchoolColumnId=",
					this.modelEduRecord.SchoolColumnId,
					" and CommonTypeId='",
					(model != null) ? model.ID : Guid.Empty,
					"' order by OrderId,ModifyTime desc,CreateTime desc"
				}), "ItemText,ItemValue").Tables[0].Rows)
				{
					DataRow dataRow3 = (DataRow)obj3;
					if (this.modelEduCommentParent != null && dataRow3["ItemValue"].ToString() == this.modelEduCommentParent.CommentValue)
					{
						stringBuilder3.AppendLine("<td style=\"background:url(../images/yes.png) no-repeat right;\">" + dataRow3["ItemText"] + "</td>");
					}
					else
					{
						stringBuilder3.AppendLine("<td>" + dataRow3["ItemText"] + "</td>");
					}
				}
				stringBuilder3.AppendLine("</tr></table>");
				stringBuilder4.AppendLine("<table class=\"teacher\" cellspacing=\"0\" cellpadding=\"0\" border=\"1\" width=\"100%\" style=\"border-style:hidden;\">");
				DataSet model2 = GetRecordByPageOrder.GetModel("DA_XS_EduCommentClassTeacher inner join DA_ZD_EduRecords on DA_ZD_EduRecords.SchoolColumnId=DA_XS_EduCommentClassTeacher.SchoolColumnId and itemcode=DA_ZD_EduRecords.id", "itemname,itemvalue", string.Concat(new object[]
				{
					"EduRecordId='",
					this.modelEduRecord.ID,
					"'and StudentId='",
					this.StudentId,
					"'ORDER BY orderId"
				}), null);
				foreach (object obj4 in model2.Tables[0].Rows)
				{
					DataRow dataRow4 = (DataRow)obj4;
					stringBuilder4.AppendLine(string.Concat(new object[]
					{
						"<tr><td name=\"tdItem\">",
						dataRow4["ItemName"],
						"</td><td><div class='star' data-score=\"",
						dataRow4["ItemValue"],
						"\"></div></td></tr>"
					}));
				}
				stringBuilder4.AppendLine("</table>");
				DataSet model3 = GetRecordByPageOrder.GetModel("DA_XS_EduCommentTeacher INNER JOIN DA_ZD_Common ON  DA_ZD_Common.ID =DA_XS_EduCommentTeacher.ItemCode", "DA_XS_EduCommentTeacher.ItemName,SubjectCode,DA_XS_EduCommentTeacher.ItemValue", string.Concat(new object[]
				{
					"EduRecordId='",
					this.modelEduRecord.ID,
					"'and StudentId='",
					this.StudentId,
					"'ORDER BY DA_ZD_Common.OrderId"
				}), null);
				if (model3.Tables[0].Rows.Count > 0)
				{
					foreach (object obj5 in new Site_Dictionary().GetList("DictTypeId=28 order by dictValue").Tables[0].Rows)
					{
						DataRow dataRow5 = (DataRow)obj5;
						model3.Tables[0].DefaultView.RowFilter = "SubjectCode='" + dataRow5["dictValue"] + "'";
						if (model3.Tables[0].DefaultView.Count > 0)
						{
							num++;
							StringBuilder stringBuilder6 = new StringBuilder();
							stringBuilder6.AppendLine("<table class=\"teacher\" cellspacing=\"0\" cellpadding=\"0\" border=\"1\" width=\"100%\" style=\"border-style:hidden;\">");
							foreach (object obj6 in model3.Tables[0].DefaultView.ToTable().Rows)
							{
								DataRow dataRow6 = (DataRow)obj6;
								stringBuilder6.AppendLine(string.Concat(new object[]
								{
									"<tr><td name=\"tdItem\">",
									dataRow6["ItemName"],
									"</td><td><div class='star' data-score=\"",
									dataRow6["ItemValue"],
									"\"></div></td></tr>"
								}));
							}
							stringBuilder6.AppendLine("</table>");
							stringBuilder5.AppendLine(string.Concat(new object[]
							{
								"<tr><td>",
								dataRow5["dictText"],
								"</td><td>",
								stringBuilder6.ToString(),
								"</td></tr>"
							}));
						}
					}
				}
			}
			this.modelEduCommentSelf = this.bllEduCommentSelf.GetModel(this.EduRecordId, this.StudentId);
			stringBuilder.AppendLine("<tr><td width=\"200\">自我评价</td><td>" + stringBuilder2.ToString() + "</td></tr>");
			stringBuilder.AppendLine("<tr><td>家长评价</td><td>" + stringBuilder3.ToString() + "</td></tr>");
			stringBuilder.AppendLine("<tr><td rowspan=\"" + num + "\">老师眼中的我</td></tr>");
			stringBuilder.AppendLine("<tr><td>班主任</td><td>" + stringBuilder4.ToString() + "</td></tr>");
			stringBuilder.AppendLine(stringBuilder5.ToString());
			stringBuilder.AppendLine("<tr><td>父母的评价</td><td colspan=\"2\">" + ((this.modelEduCommentParent != null) ? this.modelEduCommentParent.Comments : string.Empty) + "</td></tr>");
			stringBuilder.AppendLine("</table>");
			this.litTable.Text = stringBuilder.ToString();
		}

		// Token: 0x040002CB RID: 715
		private XSDA.BLL.DA_ZD_Common bllZD_Common = new XSDA.BLL.DA_ZD_Common();

		// Token: 0x040002CC RID: 716
		private XSDA.Model.DA_XS_EduRecord modelEduRecord = new XSDA.Model.DA_XS_EduRecord();

		// Token: 0x040002CD RID: 717
		private XSDA.BLL.DA_XS_EduRecord bllEduRecord = new XSDA.BLL.DA_XS_EduRecord();

		// Token: 0x040002CE RID: 718
		private XSDA.Model.DA_XS_EduCommentSelf modelEduCommentSelf = new XSDA.Model.DA_XS_EduCommentSelf();

		// Token: 0x040002CF RID: 719
		private XSDA.BLL.DA_XS_EduCommentSelf bllEduCommentSelf = new XSDA.BLL.DA_XS_EduCommentSelf();

		// Token: 0x040002D0 RID: 720
		private XSDA.Model.DA_XS_EduCommentParent modelEduCommentParent = new XSDA.Model.DA_XS_EduCommentParent();

		// Token: 0x040002D1 RID: 721
		private XSDA.BLL.DA_XS_EduCommentParent bllEduCommentParent = new XSDA.BLL.DA_XS_EduCommentParent();

		// Token: 0x040002D2 RID: 722
		private XSDA.BLL.DA_ZD_EduRecords bllZD_EduRecords = new XSDA.BLL.DA_ZD_EduRecords();

		// Token: 0x040002D3 RID: 723
		private new Guid StudentId;

		// Token: 0x040002D4 RID: 724
		private Guid EduRecordId = Guid.Empty;

		// Token: 0x040002D5 RID: 725
		protected HtmlForm form1;

		// Token: 0x040002D6 RID: 726
		protected Literal litTable;
	}
}

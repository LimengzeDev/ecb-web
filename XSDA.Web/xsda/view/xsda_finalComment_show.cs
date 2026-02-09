using System;
using System.Collections;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace XSDA.Web.xsda.view
{
	// Token: 0x02000039 RID: 57
	public class xsda_finalComment_show : AdminCommonJC
	{
		// Token: 0x06000167 RID: 359 RVA: 0x00016314 File Offset: 0x00014514
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["TermId"]))
			{
				Guid.TryParse(base.Request.QueryString["TermId"], out this.TermId);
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

		// Token: 0x06000168 RID: 360 RVA: 0x000163AC File Offset: 0x000145AC
		private void Show()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<table border=\"1\" cellpadding=\"0\" cellspacing=\"0\"><tbody>");
			stringBuilder.AppendLine("<tr><th>项目</th><th colspan=\"0\">评价等级</th></tr>");
			if (this.StudentId != Guid.Empty && this.TermId != Guid.Empty)
			{
				DataTable dataTable = this.bllCommentClassTeacher.GetList(string.Concat(new object[]
				{
					"TermId='",
					this.TermId,
					"'AND StudentID='",
					this.StudentId,
					"'"
				})).Tables[0];
				if (dataTable.Rows.Count <= 0)
				{
					goto IL_3EE;
				}
				XSDA.Model.DA_ZD_CommonType model = new XSDA.BLL.DA_ZD_CommonType().GetModel("qmpjrank");
				DataTable dataTable2 = new XSDA.BLL.DA_ZD_Common().GetList(string.Concat(new object[]
				{
					" SchoolColumnId=",
					dataTable.Rows[0]["SchoolColumnId"],
					" and CommonTypeId='",
					(model != null) ? model.ID : Guid.Empty,
					"' order by OrderId,ModifyTime desc,CreateTime desc"
				}), "ItemText,ItemValue").Tables[0];
				dataTable2.PrimaryKey = new DataColumn[]
				{
					dataTable2.Columns["ItemValue"]
				};
				StringBuilder stringBuilder2 = new StringBuilder();
				int num = 80;
				foreach (object obj in dataTable2.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					num = ((dataRow["ItemText"].ToString().Length > 1) ? (num + dataRow["ItemText"].ToString().Length * 10) : num);
					stringBuilder2.AppendLine(string.Concat(new object[]
					{
						"<td align=\"center\" width=\"",
						num,
						"px\" val=",
						dataRow["ItemValue"],
						">",
						dataRow["ItemText"],
						"</td>"
					}));
				}
				stringBuilder.Replace("colspan=\"0\"", "colspan=\"" + dataTable2.Rows.Count + "\"");
				string text = string.Empty;
				using (IEnumerator enumerator2 = GetRecordByPageOrder.GetModel("DA_XS_CommentClassTeacher inner join DA_ZD_CommentItems on DA_ZD_CommentItems.id=DA_XS_CommentClassTeacher.CommentItemsId", "DA_ZD_CommentItems.Name,DA_XS_CommentClassTeacher.CommentValue", string.Concat(new object[]
				{
					"TermId='",
					this.TermId,
					"'AND StudentID='",
					this.StudentId,
					"' ORDER BY DA_ZD_CommentItems.OrderId,ModifyUserId desc"
				}), null).Tables[0].Rows.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						DataRow dataRow2 = (DataRow)obj2;
						DataRow dataRow3 = dataTable2.Rows.Find(dataRow2["CommentValue"]);
						if (dataRow3 != null)
						{
							text = stringBuilder2.ToString().Replace("val=" + dataRow3["ItemValue"], "style=\"background:url(../images/yes.png) no-repeat right;\"");
						}
						else
						{
							text = stringBuilder2.ToString().Replace("val=" + dataRow3["ItemValue"], "");
						}
						stringBuilder.AppendLine(string.Concat(new object[]
						{
							"<tr><td align=\"left\">",
							dataRow2["name"],
							"</td>",
							text,
							"</tr>"
						}));
					}
					goto IL_3EE;
				}
			}
			stringBuilder.AppendLine("<tr><td>&nbsp;</td><td></td></tr>");
			IL_3EE:
			stringBuilder.AppendLine("</tbody></table>");
			stringBuilder.AppendLine("<table border=\"1\" style=\"border-top:0;border-top-style:hidden;\"><tbody>");
			stringBuilder.AppendLine("<tr><td width=\"30\">我对自己说</td><td>{[val=我]}</td></tr>");
			stringBuilder.AppendLine("<tr><td>同学对我说</td><td>{[val=同学]}</td></tr>");
			stringBuilder.AppendLine("<tr><td>班主任对我说</td><td>{[val=班主任]}</td></tr>");
			stringBuilder.AppendLine("<tr><td>父母对我说</td><td>{[val=父母]}</td></tr>");
			DataTable dataTable3 = this.bllComment.GetList(string.Concat(new object[]
			{
				"TermId='",
				this.TermId,
				"'AND StudentID='",
				this.StudentId,
				"'AND Type='",
				2,
				"'"
			})).Tables[0];
			dataTable3.DefaultView.RowFilter = "StudentID=CreatorUserId";
			if (dataTable3.DefaultView.Count > 0)
			{
				stringBuilder.Replace("{[val=我]}", dataTable3.DefaultView.ToTable().Rows[0]["Contents"].ToString());
			}
			else
			{
				stringBuilder.Replace("{[val=我]}", string.Empty);
			}
			dataTable3.DefaultView.RowFilter = "StudentID<>CreatorUserId and CreatorType='" + 1 + "'";
			if (dataTable3.DefaultView.Count > 0)
			{
				stringBuilder.Replace("{[val=同学]}", dataTable3.DefaultView.ToTable().Rows[0]["Contents"].ToString());
			}
			else
			{
				stringBuilder.Replace("{[val=同学]}", string.Empty);
			}
			dataTable3.DefaultView.RowFilter = "CreatorType='" + 3 + "'";
			if (dataTable3.DefaultView.Count > 0)
			{
				stringBuilder.Replace("{[val=班主任]}", dataTable3.DefaultView.ToTable().Rows[0]["Contents"].ToString());
			}
			else
			{
				stringBuilder.Replace("{[val=班主任]}", string.Empty);
			}
			dataTable3.DefaultView.RowFilter = "CreatorType='" + 2 + "'";
			if (dataTable3.DefaultView.Count > 0)
			{
				stringBuilder.Replace("{[val=父母]}", dataTable3.DefaultView.ToTable().Rows[0]["Contents"].ToString());
			}
			else
			{
				stringBuilder.Replace("{[val=父母]}", string.Empty);
			}
			stringBuilder.AppendLine("</tbody></table>");
			this.litTable.Text = stringBuilder.ToString();
		}

		// Token: 0x040002EC RID: 748
		private XSDA.BLL.DA_XS_CommentClassTeacher bllCommentClassTeacher = new XSDA.BLL.DA_XS_CommentClassTeacher();

		// Token: 0x040002ED RID: 749
		private XSDA.BLL.DA_XS_Comment bllComment = new XSDA.BLL.DA_XS_Comment();

		// Token: 0x040002EE RID: 750
		private XSDA.BLL.DA_ZD_CommentItems bllZDCommentItems = new XSDA.BLL.DA_ZD_CommentItems();

		// Token: 0x040002EF RID: 751
		private new Guid StudentId = Guid.Empty;

		// Token: 0x040002F0 RID: 752
		private Guid TermId = Guid.Empty;

		// Token: 0x040002F1 RID: 753
		protected HtmlForm form1;

		// Token: 0x040002F2 RID: 754
		protected Literal litTable;
	}
}

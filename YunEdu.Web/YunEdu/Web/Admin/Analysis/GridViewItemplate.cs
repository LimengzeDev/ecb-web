using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x02000118 RID: 280
	public class GridViewItemplate : ITemplate
	{
		// Token: 0x0600077D RID: 1917 RVA: 0x000A39AE File Offset: 0x000A1BAE
		public GridViewItemplate(DataControlRowType templateType, string columnName, HttpRequest request)
		{
			this._templateType = templateType;
			this._columnName = columnName;
			this._request = request;
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x000A39CC File Offset: 0x000A1BCC
		public void InstantiateIn(Control container)
		{
			switch (this._templateType)
			{
			case DataControlRowType.Header:
			{
				Literal literal = new Literal();
				literal.Text = "<b><i><u>" + this._columnName + "</u></i></b>";
				container.Controls.Add(literal);
				break;
			}
			case DataControlRowType.Footer:
				break;
			case DataControlRowType.DataRow:
			{
				HyperLink hyperLink = new HyperLink();
				hyperLink.DataBinding += this.hlDetail_DataBinding;
				hyperLink.Text = "查看";
				hyperLink.ID = "hlDetail";
				container.Controls.Add(hyperLink);
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x000A3A5C File Offset: 0x000A1C5C
		private void hlDetail_DataBinding(object sender, EventArgs e)
		{
			HyperLink hyperLink = (HyperLink)sender;
			GridViewRow gridViewRow = (GridViewRow)hyperLink.NamingContainer;
			string arg = DataBinder.Eval(gridViewRow.DataItem, this._columnName).ToString();
			hyperLink.NavigateUrl = string.Format(string.Concat(new string[]
			{
				"/admin/Analysis/A_student_score_rank.aspx?t=",
				DESEncrypt.Decrypt(this._request.QueryString["MenuId"]),
				"&MenuId=",
				this._request.QueryString["MenuId"],
				"&ctlId=hlDetail&StudentId={0}&SecondPctlId=",
				this._request.QueryString["ctlId"],
				"&TopPctlId=",
				this._request.QueryString["TopPctlId"],
				"&preUrl=",
				this._request.QueryString["preUrl"]
			}), arg);
		}

		// Token: 0x04000E25 RID: 3621
		private DataControlRowType _templateType;

		// Token: 0x04000E26 RID: 3622
		private string _columnName;

		// Token: 0x04000E27 RID: 3623
		private HttpRequest _request;
	}
}

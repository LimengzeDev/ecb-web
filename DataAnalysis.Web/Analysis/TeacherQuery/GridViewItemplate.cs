using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using YunEdu.Common.DEncrypt;

namespace DataAnalysis.Web.Analysis.TeacherQuery
{
	// Token: 0x0200003E RID: 62
	public class GridViewItemplate : ITemplate
	{
		// Token: 0x06000143 RID: 323 RVA: 0x00017FB0 File Offset: 0x000161B0
		public GridViewItemplate(DataControlRowType templateType, string columnName, HttpRequest request)
		{
			this._templateType = templateType;
			this._columnName = columnName;
			this._request = request;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00017FD0 File Offset: 0x000161D0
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
			case DataControlRowType.DataRow:
			{
				HyperLink hyperLink = new HyperLink();
				hyperLink.DataBinding += this.hlDetail_DataBinding;
				hyperLink.Text = "查看";
				hyperLink.ID = "hlDetail";
				container.Controls.Add(hyperLink);
				break;
			}
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0001806C File Offset: 0x0001626C
		private void hlDetail_DataBinding(object sender, EventArgs e)
		{
			HyperLink hyperLink = (HyperLink)sender;
			GridViewRow gridViewRow = (GridViewRow)hyperLink.NamingContainer;
			string arg = DataBinder.Eval(gridViewRow.DataItem, this._columnName).ToString();
			hyperLink.NavigateUrl = string.Format(string.Concat(new string[]
			{
				"/Analysis/StudentQuery/Student_Score.aspx?t=",
				DESEncrypt.Decrypt(this._request.QueryString["MenuId"]),
				"&MenuId=",
				this._request.QueryString["MenuId"],
				"&ctlId=hlDetail&id={0}&SecondPctlId=",
				this._request.QueryString["ctlId"],
				"&TopPctlId=",
				this._request.QueryString["TopPctlId"],
				"&preUrl=",
				this._request.QueryString["preUrl"]
			}), arg);
		}

		// Token: 0x040002E5 RID: 741
		private DataControlRowType _templateType;

		// Token: 0x040002E6 RID: 742
		private string _columnName;

		// Token: 0x040002E7 RID: 743
		private HttpRequest _request;
	}
}

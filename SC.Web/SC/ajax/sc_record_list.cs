using System;
using System.Web;
using SC.BLL;
using YunEdu.Authority;

namespace SC.Web.SC.ajax
{
	// Token: 0x02000002 RID: 2
	public class sc_record_list : IHttpHandler
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (text2 == "CopyToSchool")
				{
					this.CopyToSchool(context);
				}
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002094 File Offset: 0x00000294
		private void CopyToSchool(HttpContext context)
		{
			string s = string.Empty;
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["Id"], out id))
			{
				SC_Record sc_Record = new SC_Record();
				string strWhere = string.Format("ColumnId={0} and TermId='{1}'", this._ac.modelAreaUser.ColumnID, this._ac.ModelTermInfos(this._ac.modelAreaUser.ColumnID.ToString()).ID);
				if (sc_Record.GetRecordCount(strWhere) == 0)
				{
					if (sc_Record.CopyFromModel(id, this._ac.modelAreaUser.ColumnID, new Guid(this._ac.UserId)))
					{
						s = "复用成功！";
					}
					else
					{
						s = "复用失败！";
					}
				}
				else
				{
					s = "当前学期已有校历！";
				}
			}
			else
			{
				s = "不正确的参数！";
			}
			context.Response.Write(s);
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x000021A0 File Offset: 0x000003A0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000001 RID: 1
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}

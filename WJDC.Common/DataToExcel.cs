using System;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;

namespace WJDC.Common
{
	// Token: 0x02000008 RID: 8
	public class DataToExcel
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00002E10 File Offset: 0x00001010
		public void ControlToExcel(Control ctrl, string FileName)
		{
			HttpContext.Current.Response.Clear();
			HttpContext.Current.Response.Buffer = true;
			HttpContext.Current.Response.Charset = "GB2312";
			HttpContext.Current.Response.ContentEncoding = Encoding.UTF8;
			HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(FileName + ".xls", Encoding.UTF8).ToString());
			HttpContext.Current.Response.ContentType = "application/ms-excel";
			if (ctrl.Page != null)
			{
				ctrl.Page.EnableViewState = false;
			}
			StringWriter stringWriter = new StringWriter();
			HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
			ctrl.RenderControl(writer);
			HttpContext.Current.Response.Write(stringWriter.ToString());
			HttpContext.Current.Response.End();
		}
	}
}

using System;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common;

namespace WPSL.Web.wpsl
{
	// Token: 0x02000026 RID: 38
	public class wpsl_goods_stock_detail : AdminCommonJC
	{
		// Token: 0x0600011B RID: 283 RVA: 0x00019650 File Offset: 0x00017850
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.InitBind();
			}
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00019674 File Offset: 0x00017874
		private void InitBind()
		{
			string str = DataSecurity.FilteSQLStrAll(base.Request.QueryString["SerialNo"]);
			this.rptEntry.DataSource = GetRecordByPageOrder.GetModel("wpsl_entry left join wpsl_entry_detail on wpsl_entry.EntryNo=wpsl_entry_detail.EntryNo left join wpsl_goods on wpsl_goods.SerialNo=wpsl_entry_detail.SerialNo", "wpsl_entry.EntryNo,Unit,Num,Price,EntryUser,EntryTime", "wpsl_entry_detail.SerialNo='" + str + "'order by EntryTime", null);
			this.rptEntry.DataBind();
			this.rptDelivery.DataSource = GetRecordByPageOrder.GetModel("wpsl_delivery left join wpsl_delivery_detail on wpsl_delivery.DeliveryNo=wpsl_delivery_detail.DeliveryNo left join wpsl_goods on wpsl_goods.SerialNo=wpsl_delivery_detail.SerialNo LEFT JOIN wpsl_apply on wpsl_apply.ApplyNo=wpsl_delivery.ApplyNo", "wpsl_delivery.ApplyNo,Unit,Num,ISNULL(Applier,'00000000-0000-0000-0000-000000000000')Applier,DeliverTime,Deliverer", "wpsl_delivery_detail.SerialNo = '" + str + "'order by DeliverTime", null);
			this.rptDelivery.DataBind();
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00019710 File Offset: 0x00017910
		protected void btnDelivery_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.BufferOutput = true;
			base.Response.Charset = "GB2312";
			base.Response.ContentEncoding = Encoding.UTF8;
			base.Response.HeaderEncoding = Encoding.GetEncoding("GB2312");
			base.Response.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("出库记录" + DateTime.Now.ToString("yyyyMMdd") + ".doc", Encoding.UTF8));
			base.Response.ContentType = "application/ms-word";
			this.Page.EnableViewState = false;
			StringWriter stringWriter = new StringWriter();
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			htmlTextWriter.Write("<html xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:w=\"urn:schemas-microsoft-com:office:word\" xmlns:m=\"http://schemas.microsoft.com/office/2004/12/omml\" xmlns= \"http://www.w3.org/TR/REC-html40\">");
			htmlTextWriter.Write("<head><meta http-equiv=Content-Type  content=\"text/html; charset=utf-8\"></head>");
			htmlTextWriter.Write("<body>");
			this.rptDelivery.RenderControl(htmlTextWriter);
			htmlTextWriter.Write("</body>");
			htmlTextWriter.Write("</html>");
			base.Response.Write(stringWriter.ToString());
			base.Response.End();
			base.Response.Flush();
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00019854 File Offset: 0x00017A54
		protected void btnEntrt_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.BufferOutput = true;
			base.Response.Charset = "GB2312";
			base.Response.ContentEncoding = Encoding.UTF8;
			base.Response.HeaderEncoding = Encoding.GetEncoding("GB2312");
			base.Response.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("入库记录" + DateTime.Now.ToString("yyyyMMdd") + ".doc", Encoding.UTF8));
			base.Response.ContentType = "application/ms-word";
			this.Page.EnableViewState = false;
			StringWriter stringWriter = new StringWriter();
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			htmlTextWriter.Write("<html xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:w=\"urn:schemas-microsoft-com:office:word\" xmlns:m=\"http://schemas.microsoft.com/office/2004/12/omml\" xmlns= \"http://www.w3.org/TR/REC-html40\">");
			htmlTextWriter.Write("<head><meta http-equiv=Content-Type  content=\"text/html; charset=utf-8\"></head>");
			htmlTextWriter.Write("<body>");
			this.rptEntry.RenderControl(htmlTextWriter);
			htmlTextWriter.Write("</body>");
			htmlTextWriter.Write("</html>");
			base.Response.Write(stringWriter.ToString());
			base.Response.End();
			base.Response.Flush();
		}

		// Token: 0x04000190 RID: 400
		protected HtmlGenericControl style1;

		// Token: 0x04000191 RID: 401
		protected HtmlForm form1;

		// Token: 0x04000192 RID: 402
		protected Button btnEntrt;

		// Token: 0x04000193 RID: 403
		protected Repeater rptEntry;

		// Token: 0x04000194 RID: 404
		protected Button btnDelivery;

		// Token: 0x04000195 RID: 405
		protected Repeater rptDelivery;
	}
}

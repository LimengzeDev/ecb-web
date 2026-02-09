using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;

namespace OA.WebApi
{
	// Token: 0x0200000E RID: 14
	public class JsonpMediaTypeFormatter : JsonMediaTypeFormatter
	{
		// Token: 0x0600008B RID: 139 RVA: 0x00003B58 File Offset: 0x00001D58
		public JsonpMediaTypeFormatter()
		{
			base.SupportedMediaTypes.Add(JsonMediaTypeFormatter.DefaultMediaType);
			base.SupportedMediaTypes.Add(new MediaTypeWithQualityHeaderValue("text/javascript"));
			base.MediaTypeMappings.Add(new UriPathExtensionMapping("jsonp", JsonMediaTypeFormatter.DefaultMediaType));
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00003BAA File Offset: 0x00001DAA
		// (set) Token: 0x0600008D RID: 141 RVA: 0x00003BBB File Offset: 0x00001DBB
		public string CallbackQueryParameter
		{
			get
			{
				return this._callbackQueryParamter ?? "callback";
			}
			set
			{
				this._callbackQueryParamter = value;
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00003C40 File Offset: 0x00001E40
		public override Task WriteToStreamAsync(Type type, object value, Stream writeStream, HttpContent content, TransportContext transportContext)
		{
			string callback;
			if (this.IsJsonpRequest(out callback))
			{
				return Task.Factory.StartNew(delegate()
				{
					StreamWriter streamWriter = new StreamWriter(writeStream);
					streamWriter.Write(callback + "(");
					streamWriter.Flush();
					this.<>n__FabricatedMethod4(type, value, writeStream, content, transportContext).Wait();
					streamWriter.Write(")");
					streamWriter.Flush();
				});
			}
			return base.WriteToStreamAsync(type, value, writeStream, content, transportContext);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00003CD0 File Offset: 0x00001ED0
		private bool IsJsonpRequest(out string callback)
		{
			callback = null;
			string httpMethod;
			if ((httpMethod = HttpContext.Current.Request.HttpMethod) != null && httpMethod == "POST")
			{
				callback = HttpContext.Current.Request.Form[this.CallbackQueryParameter];
			}
			else
			{
				callback = HttpContext.Current.Request.QueryString[this.CallbackQueryParameter];
			}
			return !string.IsNullOrEmpty(callback);
		}

		// Token: 0x04000048 RID: 72
		private string _callbackQueryParamter;
	}
}

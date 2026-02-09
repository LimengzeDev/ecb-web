using System;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Web.Http.Controllers;
using System.Web.Http.Routing;

namespace System.Web.Http.Description
{
	// Token: 0x02000028 RID: 40
	public class ApiDescription
	{
		// Token: 0x060000BF RID: 191 RVA: 0x00004D64 File Offset: 0x00002F64
		public ApiDescription()
		{
			this.SupportedRequestBodyFormatters = new Collection<MediaTypeFormatter>();
			this.SupportedResponseFormatters = new Collection<MediaTypeFormatter>();
			this.ParameterDescriptions = new Collection<ApiParameterDescription>();
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00004D8D File Offset: 0x00002F8D
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00004D95 File Offset: 0x00002F95
		public HttpMethod HttpMethod { get; set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00004D9E File Offset: 0x00002F9E
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00004DA6 File Offset: 0x00002FA6
		public string RelativePath { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00004DAF File Offset: 0x00002FAF
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00004DB7 File Offset: 0x00002FB7
		public HttpActionDescriptor ActionDescriptor { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00004DC0 File Offset: 0x00002FC0
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00004DC8 File Offset: 0x00002FC8
		public IHttpRoute Route { get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00004DD1 File Offset: 0x00002FD1
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00004DD9 File Offset: 0x00002FD9
		public string Documentation { get; set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00004DE2 File Offset: 0x00002FE2
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00004DEA File Offset: 0x00002FEA
		public Collection<MediaTypeFormatter> SupportedResponseFormatters { get; internal set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00004DF3 File Offset: 0x00002FF3
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00004DFB File Offset: 0x00002FFB
		public Collection<MediaTypeFormatter> SupportedRequestBodyFormatters { get; internal set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00004E04 File Offset: 0x00003004
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00004E0C File Offset: 0x0000300C
		public Collection<ApiParameterDescription> ParameterDescriptions { get; internal set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00004E15 File Offset: 0x00003015
		public string ID
		{
			get
			{
				return ((this.HttpMethod != null) ? this.HttpMethod.Method : string.Empty) + (this.RelativePath ?? string.Empty);
			}
		}
	}
}

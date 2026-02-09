using System;
using System.Web.Http.Controllers;

namespace System.Web.Http.Description
{
	// Token: 0x0200002C RID: 44
	public class ApiParameterDescription
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000ED RID: 237 RVA: 0x000058C6 File Offset: 0x00003AC6
		// (set) Token: 0x060000EE RID: 238 RVA: 0x000058CE File Offset: 0x00003ACE
		public string Name { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000EF RID: 239 RVA: 0x000058D7 File Offset: 0x00003AD7
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x000058DF File Offset: 0x00003ADF
		public string Documentation { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x000058E8 File Offset: 0x00003AE8
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x000058F0 File Offset: 0x00003AF0
		public ApiParameterSource Source { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x000058F9 File Offset: 0x00003AF9
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00005901 File Offset: 0x00003B01
		public HttpParameterDescriptor ParameterDescriptor { get; set; }
	}
}

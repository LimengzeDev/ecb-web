using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;

namespace System.Web.Http.Tracing
{
	// Token: 0x020000CD RID: 205
	public class TraceRecord
	{
		// Token: 0x0600051C RID: 1308 RVA: 0x0001235C File Offset: 0x0001055C
		public TraceRecord(HttpRequestMessage request, string category, TraceLevel level)
		{
			this.Timestamp = DateTime.UtcNow;
			this.Request = request;
			this.RequestId = ((request != null) ? request.GetCorrelationId() : Guid.Empty);
			this.Category = category;
			this.Level = level;
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x000123CD File Offset: 0x000105CD
		// (set) Token: 0x0600051E RID: 1310 RVA: 0x000123D5 File Offset: 0x000105D5
		public string Category { get; set; }

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x000123DE File Offset: 0x000105DE
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x000123E6 File Offset: 0x000105E6
		public Exception Exception { get; set; }

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x000123EF File Offset: 0x000105EF
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x000123F7 File Offset: 0x000105F7
		public TraceKind Kind { get; set; }

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x00012400 File Offset: 0x00010600
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x00012408 File Offset: 0x00010608
		public TraceLevel Level { get; set; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x00012411 File Offset: 0x00010611
		// (set) Token: 0x06000526 RID: 1318 RVA: 0x00012419 File Offset: 0x00010619
		public string Message { get; set; }

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x00012422 File Offset: 0x00010622
		// (set) Token: 0x06000528 RID: 1320 RVA: 0x0001242A File Offset: 0x0001062A
		public string Operation { get; set; }

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x00012433 File Offset: 0x00010633
		// (set) Token: 0x0600052A RID: 1322 RVA: 0x0001243B File Offset: 0x0001063B
		public string Operator { get; set; }

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x00012444 File Offset: 0x00010644
		public Dictionary<object, object> Properties
		{
			get
			{
				return this._properties.Value;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x00012451 File Offset: 0x00010651
		// (set) Token: 0x0600052D RID: 1325 RVA: 0x00012459 File Offset: 0x00010659
		public HttpRequestMessage Request { get; private set; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x00012462 File Offset: 0x00010662
		// (set) Token: 0x0600052F RID: 1327 RVA: 0x0001246A File Offset: 0x0001066A
		public Guid RequestId { get; private set; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x00012473 File Offset: 0x00010673
		// (set) Token: 0x06000531 RID: 1329 RVA: 0x0001247B File Offset: 0x0001067B
		public HttpStatusCode Status { get; set; }

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x00012484 File Offset: 0x00010684
		// (set) Token: 0x06000533 RID: 1331 RVA: 0x0001248C File Offset: 0x0001068C
		public DateTime Timestamp { get; private set; }

		// Token: 0x04000175 RID: 373
		private Lazy<Dictionary<object, object>> _properties = new Lazy<Dictionary<object, object>>(() => new Dictionary<object, object>());
	}
}

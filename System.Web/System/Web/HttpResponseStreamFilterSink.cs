using System;

namespace System.Web
{
	// Token: 0x020000C9 RID: 201
	internal sealed class HttpResponseStreamFilterSink : HttpResponseStream
	{
		// Token: 0x06000DA0 RID: 3488 RVA: 0x0002618B File Offset: 0x0002438B
		internal HttpResponseStreamFilterSink(HttpWriter writer) : base(writer)
		{
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x00026194 File Offset: 0x00024394
		private void VerifyState()
		{
			if (!this._filtering)
			{
				throw new HttpException(SR.GetString("Invalid_use_of_response_filter"));
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x000261AE File Offset: 0x000243AE
		// (set) Token: 0x06000DA3 RID: 3491 RVA: 0x000261B6 File Offset: 0x000243B6
		internal bool Filtering
		{
			get
			{
				return this._filtering;
			}
			set
			{
				this._filtering = value;
			}
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x000261BF File Offset: 0x000243BF
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x00003A85 File Offset: 0x00001C85
		public override void Flush()
		{
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x000261C8 File Offset: 0x000243C8
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.VerifyState();
			base.Write(buffer, offset, count);
		}

		// Token: 0x04000509 RID: 1289
		private bool _filtering;
	}
}

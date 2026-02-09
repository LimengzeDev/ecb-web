using System;
using System.Globalization;

namespace System.Web.Management
{
	// Token: 0x0200017D RID: 381
	internal class TemplatedMailCompileErrorFormatter : DynamicCompileErrorFormatter
	{
		// Token: 0x060014F6 RID: 5366 RVA: 0x0003FF3C File Offset: 0x0003E13C
		internal TemplatedMailCompileErrorFormatter(HttpCompileException e, int eventsRemaining, bool showDetails) : base(e)
		{
			this._eventsRemaining = eventsRemaining;
			this._showDetails = showDetails;
			this._hideDetailedCompilerOutput = true;
			this._dontShowVersion = true;
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x060014F7 RID: 5367 RVA: 0x0003FF61 File Offset: 0x0003E161
		protected override string ErrorTitle
		{
			get
			{
				return SR.GetString("MailWebEventProvider_template_compile_error", new object[]
				{
					this._eventsRemaining.ToString(CultureInfo.InstalledUICulture)
				});
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x060014F8 RID: 5368 RVA: 0x0003FF86 File Offset: 0x0003E186
		protected override string Description
		{
			get
			{
				if (this._showDetails)
				{
					return base.Description;
				}
				return SR.GetString("MailWebEventProvider_template_error_no_details");
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x060014F9 RID: 5369 RVA: 0x0003FFA1 File Offset: 0x0003E1A1
		protected override string MiscSectionTitle
		{
			get
			{
				if (this._showDetails)
				{
					return base.MiscSectionTitle;
				}
				return null;
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x060014FA RID: 5370 RVA: 0x0003FFB3 File Offset: 0x0003E1B3
		protected override string MiscSectionContent
		{
			get
			{
				if (this._showDetails)
				{
					return base.MiscSectionContent;
				}
				return null;
			}
		}

		// Token: 0x040015A1 RID: 5537
		private int _eventsRemaining;

		// Token: 0x040015A2 RID: 5538
		private bool _showDetails;
	}
}

using System;
using System.Globalization;

namespace System.Web.Management
{
	// Token: 0x0200017E RID: 382
	internal class TemplatedMailRuntimeErrorFormatter : UnhandledErrorFormatter
	{
		// Token: 0x060014FB RID: 5371 RVA: 0x0003FFC5 File Offset: 0x0003E1C5
		internal TemplatedMailRuntimeErrorFormatter(Exception e, int eventsRemaining, bool showDetails) : base(e)
		{
			this._eventsRemaining = eventsRemaining;
			this._showDetails = showDetails;
			this._dontShowVersion = true;
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x060014FC RID: 5372 RVA: 0x0003FFE4 File Offset: 0x0003E1E4
		protected override string ErrorTitle
		{
			get
			{
				if (HttpException.GetHttpCodeForException(this.Exception) == 404)
				{
					return SR.GetString("MailWebEventProvider_template_file_not_found_error", new object[]
					{
						this._eventsRemaining.ToString(CultureInfo.InstalledUICulture)
					});
				}
				return SR.GetString("MailWebEventProvider_template_runtime_error", new object[]
				{
					this._eventsRemaining.ToString(CultureInfo.InstalledUICulture)
				});
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x060014FD RID: 5373 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected override string ColoredSquareTitle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x060014FE RID: 5374 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected override string ColoredSquareContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x060014FF RID: 5375 RVA: 0x0004004A File Offset: 0x0003E24A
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

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06001500 RID: 5376 RVA: 0x00040065 File Offset: 0x0003E265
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

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06001501 RID: 5377 RVA: 0x00040077 File Offset: 0x0003E277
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

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001502 RID: 5378 RVA: 0x00040089 File Offset: 0x0003E289
		protected override string ColoredSquare2Title
		{
			get
			{
				if (this._showDetails)
				{
					return base.ColoredSquare2Title;
				}
				return null;
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06001503 RID: 5379 RVA: 0x0004009B File Offset: 0x0003E29B
		protected override string ColoredSquare2Content
		{
			get
			{
				if (this._showDetails)
				{
					return base.ColoredSquare2Content;
				}
				return null;
			}
		}

		// Token: 0x040015A3 RID: 5539
		private int _eventsRemaining;

		// Token: 0x040015A4 RID: 5540
		private bool _showDetails;
	}
}

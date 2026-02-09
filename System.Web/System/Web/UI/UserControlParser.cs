using System;
using System.Collections;
using System.Web.Caching;

namespace System.Web.UI
{
	// Token: 0x02000320 RID: 800
	internal class UserControlParser : TemplateControlParser
	{
		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06002536 RID: 9526 RVA: 0x0007A96A File Offset: 0x00078B6A
		internal bool FSharedPartialCaching
		{
			get
			{
				return this._fSharedPartialCaching;
			}
		}

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06002537 RID: 9527 RVA: 0x0007A972 File Offset: 0x00078B72
		internal string Provider
		{
			get
			{
				return this._provider;
			}
		}

		// Token: 0x06002538 RID: 9528 RVA: 0x0007A97A File Offset: 0x00078B7A
		internal override void ProcessConfigSettings()
		{
			base.ProcessConfigSettings();
			this.ApplyBaseType();
		}

		// Token: 0x06002539 RID: 9529 RVA: 0x0007A988 File Offset: 0x00078B88
		internal virtual void ApplyBaseType()
		{
			if (PageParser.DefaultUserControlBaseType != null)
			{
				base.BaseType = PageParser.DefaultUserControlBaseType;
				return;
			}
			if (base.PagesConfig != null && base.PagesConfig.UserControlBaseTypeInternal != null)
			{
				base.BaseType = base.PagesConfig.UserControlBaseTypeInternal;
			}
		}

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x0600253A RID: 9530 RVA: 0x0007A9DA File Offset: 0x00078BDA
		internal override Type DefaultBaseType
		{
			get
			{
				return typeof(UserControl);
			}
		}

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x0600253B RID: 9531 RVA: 0x00054E43 File Offset: 0x00053043
		internal override string DefaultDirectiveName
		{
			get
			{
				return "control";
			}
		}

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x0600253C RID: 9532 RVA: 0x0007A9E6 File Offset: 0x00078BE6
		internal override Type DefaultFileLevelBuilderType
		{
			get
			{
				return typeof(FileLevelUserControlBuilder);
			}
		}

		// Token: 0x0600253D RID: 9533 RVA: 0x0007A9F2 File Offset: 0x00078BF2
		internal override RootBuilder CreateDefaultFileLevelBuilder()
		{
			return new FileLevelUserControlBuilder();
		}

		// Token: 0x0600253E RID: 9534 RVA: 0x0007A9FC File Offset: 0x00078BFC
		internal override void ProcessOutputCacheDirective(string directiveName, IDictionary directive)
		{
			Util.GetAndRemoveBooleanAttribute(directive, "shared", ref this._fSharedPartialCaching);
			this._provider = Util.GetAndRemoveNonEmptyAttribute(directive, "providerName");
			if (this._provider == "AspNetInternalProvider")
			{
				this._provider = null;
			}
			OutputCache.ThrowIfProviderNotFound(this._provider);
			string andRemoveNonEmptyAttribute = Util.GetAndRemoveNonEmptyAttribute(directive, "sqldependency");
			if (andRemoveNonEmptyAttribute != null)
			{
				SqlCacheDependency.ValidateOutputCacheDependencyString(andRemoveNonEmptyAttribute, false);
				base.OutputCacheParameters.SqlDependency = andRemoveNonEmptyAttribute;
			}
			base.ProcessOutputCacheDirective(directiveName, directive);
		}

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x0600253F RID: 9535 RVA: 0x0007AA7A File Offset: 0x00078C7A
		internal override bool FVaryByParamsRequiredOnOutputCache
		{
			get
			{
				return base.OutputCacheParameters.VaryByControl == null;
			}
		}

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06002540 RID: 9536 RVA: 0x0007AA8A File Offset: 0x00078C8A
		internal override string UnknownOutputCacheAttributeError
		{
			get
			{
				return "Attr_not_supported_in_ucdirective";
			}
		}

		// Token: 0x04001D6F RID: 7535
		private bool _fSharedPartialCaching;

		// Token: 0x04001D70 RID: 7536
		private string _provider;

		// Token: 0x04001D71 RID: 7537
		internal const string defaultDirectiveName = "control";
	}
}

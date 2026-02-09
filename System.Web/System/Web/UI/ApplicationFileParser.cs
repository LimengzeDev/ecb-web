using System;

namespace System.Web.UI
{
	// Token: 0x0200023C RID: 572
	internal sealed class ApplicationFileParser : TemplateParser
	{
		// Token: 0x06001AC0 RID: 6848 RVA: 0x00053E4E File Offset: 0x0005204E
		internal ApplicationFileParser()
		{
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06001AC1 RID: 6849 RVA: 0x00053E56 File Offset: 0x00052056
		internal override Type DefaultBaseType
		{
			get
			{
				return PageParser.DefaultApplicationBaseType ?? typeof(HttpApplication);
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06001AC2 RID: 6850 RVA: 0x000098C3 File Offset: 0x00007AC3
		internal override bool FApplicationFile
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06001AC3 RID: 6851 RVA: 0x00053E6B File Offset: 0x0005206B
		internal override string DefaultDirectiveName
		{
			get
			{
				return "application";
			}
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x00053E72 File Offset: 0x00052072
		internal override void CheckObjectTagScope(ref ObjectTagScope scope)
		{
			if (scope == ObjectTagScope.Default)
			{
				scope = ObjectTagScope.AppInstance;
			}
			if (scope == ObjectTagScope.Page)
			{
				throw new HttpException(SR.GetString("Page_scope_in_global_asax"));
			}
		}

		// Token: 0x0400185A RID: 6234
		internal const string defaultDirectiveName = "application";
	}
}

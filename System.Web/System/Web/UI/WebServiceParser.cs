using System;
using System.Security.Permissions;
using System.Web.Compilation;

namespace System.Web.UI
{
	// Token: 0x020002FB RID: 763
	public class WebServiceParser : SimpleWebHandlerParser
	{
		// Token: 0x0600234C RID: 9036 RVA: 0x00072FE0 File Offset: 0x000711E0
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public static Type GetCompiledType(string inputFile, HttpContext context)
		{
			BuildResultCompiledType buildResultCompiledType = (BuildResultCompiledType)BuildManager.GetVPathBuildResult(context, VirtualPath.Create(inputFile));
			return buildResultCompiledType.ResultType;
		}

		// Token: 0x0600234D RID: 9037 RVA: 0x00072FB9 File Offset: 0x000711B9
		internal WebServiceParser(string virtualPath) : base(null, virtualPath, null)
		{
		}

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x0600234E RID: 9038 RVA: 0x00073005 File Offset: 0x00071205
		protected override string DefaultDirectiveName
		{
			get
			{
				return "webservice";
			}
		}
	}
}

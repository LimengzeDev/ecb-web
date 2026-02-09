using System;

namespace System.Web.UI
{
	// Token: 0x020002FA RID: 762
	internal class WebHandlerParser : SimpleWebHandlerParser
	{
		// Token: 0x06002349 RID: 9033 RVA: 0x00072FB9 File Offset: 0x000711B9
		internal WebHandlerParser(string virtualPath) : base(null, virtualPath, null)
		{
		}

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x0600234A RID: 9034 RVA: 0x00072FC4 File Offset: 0x000711C4
		protected override string DefaultDirectiveName
		{
			get
			{
				return "webhandler";
			}
		}

		// Token: 0x0600234B RID: 9035 RVA: 0x00072FCB File Offset: 0x000711CB
		internal override void ValidateBaseType(Type t)
		{
			Util.CheckAssignableType(typeof(IHttpHandler), t);
		}
	}
}

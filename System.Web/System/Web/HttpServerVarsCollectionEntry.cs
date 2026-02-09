using System;

namespace System.Web
{
	// Token: 0x020000BB RID: 187
	internal class HttpServerVarsCollectionEntry
	{
		// Token: 0x06000D20 RID: 3360 RVA: 0x00024D8B File Offset: 0x00022F8B
		internal HttpServerVarsCollectionEntry(string name, string value)
		{
			this.Name = name;
			this.Value = value;
			this.IsDynamic = false;
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x00024DA8 File Offset: 0x00022FA8
		internal HttpServerVarsCollectionEntry(string name, DynamicServerVariable var)
		{
			this.Name = name;
			this.Var = var;
			this.IsDynamic = true;
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x00024DC8 File Offset: 0x00022FC8
		internal string GetValue(HttpRequest request)
		{
			string result = null;
			if (this.IsDynamic)
			{
				if (request != null)
				{
					result = request.CalcDynamicServerVariable(this.Var);
				}
			}
			else
			{
				result = this.Value;
			}
			return result;
		}

		// Token: 0x040004DF RID: 1247
		internal readonly string Name;

		// Token: 0x040004E0 RID: 1248
		internal readonly bool IsDynamic;

		// Token: 0x040004E1 RID: 1249
		internal readonly string Value;

		// Token: 0x040004E2 RID: 1250
		internal readonly DynamicServerVariable Var;
	}
}

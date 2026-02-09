using System;
using System.Reflection;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200050D RID: 1293
	internal static class ValidatorCompatibilityHelper
	{
		// Token: 0x06004115 RID: 16661 RVA: 0x000D4F58 File Offset: 0x000D3158
		public static void RegisterArrayDeclaration(Control control, string arrayName, string arrayValue)
		{
			Type scriptManagerType = control.Page.ScriptManagerType;
			scriptManagerType.InvokeMember("RegisterArrayDeclaration", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[]
			{
				control,
				arrayName,
				arrayValue
			});
		}

		// Token: 0x06004116 RID: 16662 RVA: 0x000D4F98 File Offset: 0x000D3198
		public static void RegisterClientScriptResource(Control control, string resourceName)
		{
			Type scriptManagerType = control.Page.ScriptManagerType;
			scriptManagerType.InvokeMember("RegisterNamedClientScriptResource", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[]
			{
				control,
				resourceName
			});
		}

		// Token: 0x06004117 RID: 16663 RVA: 0x000D4FD4 File Offset: 0x000D31D4
		public static void RegisterClientScriptResource(Control control, Type type, string resourceName)
		{
			Type scriptManagerType = control.Page.ScriptManagerType;
			scriptManagerType.InvokeMember("RegisterClientScriptResource", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[]
			{
				control,
				type,
				resourceName
			});
		}

		// Token: 0x06004118 RID: 16664 RVA: 0x000D5014 File Offset: 0x000D3214
		public static void RegisterExpandoAttribute(Control control, string controlId, string attributeName, string attributeValue, bool encode)
		{
			Type scriptManagerType = control.Page.ScriptManagerType;
			scriptManagerType.InvokeMember("RegisterExpandoAttribute", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[]
			{
				control,
				controlId,
				attributeName,
				attributeValue,
				encode
			});
		}

		// Token: 0x06004119 RID: 16665 RVA: 0x000D5060 File Offset: 0x000D3260
		public static void RegisterOnSubmitStatement(Control control, Type type, string key, string script)
		{
			Type scriptManagerType = control.Page.ScriptManagerType;
			scriptManagerType.InvokeMember("RegisterOnSubmitStatement", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[]
			{
				control,
				type,
				key,
				script
			});
		}

		// Token: 0x0600411A RID: 16666 RVA: 0x000D50A4 File Offset: 0x000D32A4
		public static void RegisterStartupScript(Control control, Type type, string key, string script, bool addScriptTags)
		{
			Type scriptManagerType = control.Page.ScriptManagerType;
			scriptManagerType.InvokeMember("RegisterStartupScript", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[]
			{
				control,
				type,
				key,
				script,
				addScriptTags
			});
		}
	}
}

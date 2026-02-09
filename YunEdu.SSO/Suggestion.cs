using System;

namespace YunEdu.SSO
{
	// Token: 0x02000033 RID: 51
	public class Suggestion
	{
		// Token: 0x06000147 RID: 327 RVA: 0x00006120 File Offset: 0x00004320
		public static string SuggestionMessage(string errorType)
		{
			string str;
			if (errorType != null)
			{
				if (errorType == "error01")
				{
					str = "登陆发生异常。";
					goto IL_55;
				}
				if (errorType == "error02")
				{
					str = "验证过程失败。";
					goto IL_55;
				}
				if (errorType == "error03")
				{
					str = "登录信息已丢失。";
					goto IL_55;
				}
			}
			str = "未知错误。";
			IL_55:
			return str + "请尝试重新登录。";
		}
	}
}

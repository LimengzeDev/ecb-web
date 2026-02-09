using System;
using System.Text.RegularExpressions;

namespace System.Web.Util
{
	// Token: 0x020001C8 RID: 456
	internal class RegexUtil
	{
		// Token: 0x06001754 RID: 5972 RVA: 0x00049370 File Offset: 0x00047570
		public static bool IsMatch(string stringToMatch, string pattern, RegexOptions regOption, int? timeoutInMillsec)
		{
			int regexTimeout = RegexUtil.GetRegexTimeout(timeoutInMillsec);
			if (regexTimeout > 0 || timeoutInMillsec != null)
			{
				return Regex.IsMatch(stringToMatch, pattern, regOption, TimeSpan.FromMilliseconds((double)regexTimeout));
			}
			return Regex.IsMatch(stringToMatch, pattern, regOption);
		}

		// Token: 0x06001755 RID: 5973 RVA: 0x000493AC File Offset: 0x000475AC
		public static Match Match(string stringToMatch, string pattern, RegexOptions regOption, int? timeoutInMillsec)
		{
			int regexTimeout = RegexUtil.GetRegexTimeout(timeoutInMillsec);
			if (regexTimeout > 0 || timeoutInMillsec != null)
			{
				return Regex.Match(stringToMatch, pattern, regOption, TimeSpan.FromMilliseconds((double)regexTimeout));
			}
			return Regex.Match(stringToMatch, pattern, regOption);
		}

		// Token: 0x06001756 RID: 5974 RVA: 0x000493E8 File Offset: 0x000475E8
		public static Regex CreateRegex(string pattern, RegexOptions option, int? timeoutInMillsec)
		{
			int regexTimeout = RegexUtil.GetRegexTimeout(timeoutInMillsec);
			if (regexTimeout > 0 || timeoutInMillsec != null)
			{
				return new Regex(pattern, option, TimeSpan.FromMilliseconds((double)regexTimeout));
			}
			return new Regex(pattern, option);
		}

		// Token: 0x06001757 RID: 5975 RVA: 0x00049420 File Offset: 0x00047620
		internal static Regex CreateRegex(string pattern, RegexOptions option)
		{
			return RegexUtil.CreateRegex(pattern, option, null);
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06001758 RID: 5976 RVA: 0x00049440 File Offset: 0x00047640
		private static bool IsRegexTimeoutSetInAppDomain
		{
			get
			{
				if (RegexUtil._isRegexTimeoutSetInAppDomain == null)
				{
					bool value = false;
					try
					{
						value = (AppDomain.CurrentDomain.GetData("REGEX_DEFAULT_MATCH_TIMEOUT") != null);
					}
					catch
					{
					}
					RegexUtil._isRegexTimeoutSetInAppDomain = new bool?(value);
				}
				return RegexUtil._isRegexTimeoutSetInAppDomain.Value;
			}
		}

		// Token: 0x06001759 RID: 5977 RVA: 0x00049498 File Offset: 0x00047698
		private static int GetRegexTimeout(int? timeoutInMillsec)
		{
			int result = -1;
			if (timeoutInMillsec != null)
			{
				result = timeoutInMillsec.Value;
			}
			else if (!RegexUtil.IsRegexTimeoutSetInAppDomain && BinaryCompatibility.Current.TargetsAtLeastFramework461)
			{
				result = 2000;
			}
			return result;
		}

		// Token: 0x04001701 RID: 5889
		private static bool? _isRegexTimeoutSetInAppDomain;
	}
}

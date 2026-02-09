using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.RegularExpressions;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x0200073F RID: 1855
	public class RegexWorker
	{
		// Token: 0x06005965 RID: 22885 RVA: 0x00137AB0 File Offset: 0x00135CB0
		public RegexWorker(HttpBrowserCapabilities browserCaps)
		{
			this._browserCaps = browserCaps;
		}

		// Token: 0x06005966 RID: 22886 RVA: 0x00137AC0 File Offset: 0x00135CC0
		private string Lookup(string from)
		{
			MatchCollection matchCollection = RegexWorker.RefPat.Matches(from);
			if (matchCollection.Count == 0)
			{
				return from;
			}
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				int length = match.Index - num;
				stringBuilder.Append(from.Substring(num, length));
				num = match.Index + match.Length;
				string value = match.Groups["name"].Value;
				string text = null;
				if (this._groups != null)
				{
					text = (string)this._groups[value];
				}
				if (text == null)
				{
					text = this._browserCaps[value];
				}
				stringBuilder.Append(text);
			}
			stringBuilder.Append(from, num, from.Length - num);
			string text2 = stringBuilder.ToString();
			if (text2.Length == 0)
			{
				return null;
			}
			return text2;
		}

		// Token: 0x170019E3 RID: 6627
		public string this[string key]
		{
			get
			{
				return this.Lookup(key);
			}
		}

		// Token: 0x06005968 RID: 22888 RVA: 0x00137BE8 File Offset: 0x00135DE8
		public bool ProcessRegex(string target, string regexExpression)
		{
			if (target == null)
			{
				target = string.Empty;
			}
			Regex regex = RegexUtil.CreateRegex(regexExpression, RegexOptions.ExplicitCapture);
			Match match = regex.Match(target);
			if (!match.Success)
			{
				return false;
			}
			string[] groupNames = regex.GetGroupNames();
			if (groupNames.Length != 0)
			{
				if (this._groups == null)
				{
					this._groups = new Hashtable();
				}
				for (int i = 0; i < groupNames.Length; i++)
				{
					this._groups[groupNames[i]] = match.Groups[i].Value;
				}
			}
			return true;
		}

		// Token: 0x04002F5E RID: 12126
		internal static readonly Regex RefPat = new BrowserCapsRefRegex();

		// Token: 0x04002F5F RID: 12127
		private Hashtable _groups;

		// Token: 0x04002F60 RID: 12128
		private HttpBrowserCapabilities _browserCaps;
	}
}

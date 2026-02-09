using System;
using System.Collections.Generic;

namespace HtmlAgilityPack
{
	// Token: 0x02000010 RID: 16
	internal class NameValuePairList
	{
		// Token: 0x060000DA RID: 218 RVA: 0x00006528 File Offset: 0x00004728
		internal NameValuePairList() : this(null)
		{
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00006531 File Offset: 0x00004731
		internal NameValuePairList(string text)
		{
			this.Text = text;
			this._allPairs = new List<KeyValuePair<string, string>>();
			this._pairsWithName = new Dictionary<string, List<KeyValuePair<string, string>>>();
			this.Parse(text);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00006560 File Offset: 0x00004760
		internal static string GetNameValuePairsValue(string text, string name)
		{
			NameValuePairList nameValuePairList = new NameValuePairList(text);
			return nameValuePairList.GetNameValuePairValue(name);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000657B File Offset: 0x0000477B
		internal List<KeyValuePair<string, string>> GetNameValuePairs(string name)
		{
			if (name == null)
			{
				return this._allPairs;
			}
			if (!this._pairsWithName.ContainsKey(name))
			{
				return new List<KeyValuePair<string, string>>();
			}
			return this._pairsWithName[name];
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000065A8 File Offset: 0x000047A8
		internal string GetNameValuePairValue(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException();
			}
			List<KeyValuePair<string, string>> nameValuePairs = this.GetNameValuePairs(name);
			if (nameValuePairs.Count == 0)
			{
				return string.Empty;
			}
			return nameValuePairs[0].Value.Trim();
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000065E8 File Offset: 0x000047E8
		private void Parse(string text)
		{
			this._allPairs.Clear();
			this._pairsWithName.Clear();
			if (text == null)
			{
				return;
			}
			string[] array = text.Split(new char[]
			{
				';'
			});
			foreach (string text2 in array)
			{
				if (text2.Length != 0)
				{
					string[] array3 = text2.Split(new char[]
					{
						'='
					}, 2);
					if (array3.Length != 0)
					{
						KeyValuePair<string, string> item = new KeyValuePair<string, string>(array3[0].Trim().ToLower(), (array3.Length < 2) ? "" : array3[1]);
						this._allPairs.Add(item);
						List<KeyValuePair<string, string>> list;
						if (!this._pairsWithName.ContainsKey(item.Key))
						{
							list = new List<KeyValuePair<string, string>>();
							this._pairsWithName[item.Key] = list;
						}
						else
						{
							list = this._pairsWithName[item.Key];
						}
						list.Add(item);
					}
				}
			}
		}

		// Token: 0x0400004A RID: 74
		internal readonly string Text;

		// Token: 0x0400004B RID: 75
		private List<KeyValuePair<string, string>> _allPairs;

		// Token: 0x0400004C RID: 76
		private Dictionary<string, List<KeyValuePair<string, string>>> _pairsWithName;
	}
}

using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Ionic.Zip;

namespace Ionic
{
	// Token: 0x02000012 RID: 18
	internal class NameCriterion : SelectionCriterion
	{
		// Token: 0x17000038 RID: 56
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00003904 File Offset: 0x00001B04
		internal virtual string MatchingFileSpec
		{
			set
			{
				if (Directory.Exists(value))
				{
					this._MatchingFileSpec = ".\\" + value + "\\*";
				}
				else
				{
					this._MatchingFileSpec = value;
				}
				this._regexString = "^" + Regex.Escape(this._MatchingFileSpec).Replace("\\*\\.\\*", "([^\\.]+|.*\\.[^\\\\\\.]*)").Replace("\\.\\*", "\\.[^\\\\\\.]*").Replace("\\*", ".*").Replace("\\?", "[^\\\\\\.]") + "$";
				base.CriterionTrace("NameCriterion regexString({0})", new object[]
				{
					this._regexString
				});
				this._re = new Regex(this._regexString, RegexOptions.IgnoreCase);
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000039CC File Offset: 0x00001BCC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("name ").Append(EnumUtil.GetDescription(this.Operator)).Append(" ").Append(this._MatchingFileSpec);
			return stringBuilder.ToString();
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00003A20 File Offset: 0x00001C20
		internal override bool Evaluate(string filename)
		{
			return this._Evaluate(filename);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00003A2C File Offset: 0x00001C2C
		private bool _Evaluate(string fullpath)
		{
			string input = (this._MatchingFileSpec.IndexOf('\\') == -1) ? Path.GetFileName(fullpath) : fullpath;
			bool flag = this._re.IsMatch(input);
			if (this.Operator != ComparisonOperator.EqualTo)
			{
				flag = !flag;
			}
			return flag;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00003A7C File Offset: 0x00001C7C
		internal override bool Evaluate(ZipEntry entry)
		{
			string fullpath = entry.FileName.Replace("/", "\\");
			return this._Evaluate(fullpath);
		}

		// Token: 0x04000068 RID: 104
		private Regex _re;

		// Token: 0x04000069 RID: 105
		private string _regexString;

		// Token: 0x0400006A RID: 106
		internal ComparisonOperator Operator;

		// Token: 0x0400006B RID: 107
		private string _MatchingFileSpec;
	}
}

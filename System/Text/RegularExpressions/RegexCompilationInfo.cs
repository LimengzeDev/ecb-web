using System;
using System.Runtime.Serialization;

namespace System.Text.RegularExpressions
{
	// Token: 0x0200068F RID: 1679
	[Serializable]
	public class RegexCompilationInfo
	{
		// Token: 0x06003E1D RID: 15901 RVA: 0x000FFDB1 File Offset: 0x000FDFB1
		[OnDeserializing]
		private void InitMatchTimeoutDefaultForOldVersionDeserialization(StreamingContext unusedContext)
		{
			this.matchTimeout = Regex.DefaultMatchTimeout;
		}

		// Token: 0x06003E1E RID: 15902 RVA: 0x000FFDBE File Offset: 0x000FDFBE
		public RegexCompilationInfo(string pattern, RegexOptions options, string name, string fullnamespace, bool ispublic) : this(pattern, options, name, fullnamespace, ispublic, Regex.DefaultMatchTimeout)
		{
		}

		// Token: 0x06003E1F RID: 15903 RVA: 0x000FFDD2 File Offset: 0x000FDFD2
		public RegexCompilationInfo(string pattern, RegexOptions options, string name, string fullnamespace, bool ispublic, TimeSpan matchTimeout)
		{
			this.Pattern = pattern;
			this.Name = name;
			this.Namespace = fullnamespace;
			this.options = options;
			this.isPublic = ispublic;
			this.MatchTimeout = matchTimeout;
		}

		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x06003E20 RID: 15904 RVA: 0x000FFE07 File Offset: 0x000FE007
		// (set) Token: 0x06003E21 RID: 15905 RVA: 0x000FFE0F File Offset: 0x000FE00F
		public string Pattern
		{
			get
			{
				return this.pattern;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.pattern = value;
			}
		}

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x06003E22 RID: 15906 RVA: 0x000FFE26 File Offset: 0x000FE026
		// (set) Token: 0x06003E23 RID: 15907 RVA: 0x000FFE2E File Offset: 0x000FE02E
		public RegexOptions Options
		{
			get
			{
				return this.options;
			}
			set
			{
				this.options = value;
			}
		}

		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x06003E24 RID: 15908 RVA: 0x000FFE37 File Offset: 0x000FE037
		// (set) Token: 0x06003E25 RID: 15909 RVA: 0x000FFE40 File Offset: 0x000FE040
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Length == 0)
				{
					throw new ArgumentException(SR.GetString("InvalidNullEmptyArgument", new object[]
					{
						"value"
					}), "value");
				}
				this.name = value;
			}
		}

		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x06003E26 RID: 15910 RVA: 0x000FFE8D File Offset: 0x000FE08D
		// (set) Token: 0x06003E27 RID: 15911 RVA: 0x000FFE95 File Offset: 0x000FE095
		public string Namespace
		{
			get
			{
				return this.nspace;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.nspace = value;
			}
		}

		// Token: 0x17000EB3 RID: 3763
		// (get) Token: 0x06003E28 RID: 15912 RVA: 0x000FFEAC File Offset: 0x000FE0AC
		// (set) Token: 0x06003E29 RID: 15913 RVA: 0x000FFEB4 File Offset: 0x000FE0B4
		public bool IsPublic
		{
			get
			{
				return this.isPublic;
			}
			set
			{
				this.isPublic = value;
			}
		}

		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x06003E2A RID: 15914 RVA: 0x000FFEBD File Offset: 0x000FE0BD
		// (set) Token: 0x06003E2B RID: 15915 RVA: 0x000FFEC5 File Offset: 0x000FE0C5
		public TimeSpan MatchTimeout
		{
			get
			{
				return this.matchTimeout;
			}
			set
			{
				Regex.ValidateMatchTimeout(value);
				this.matchTimeout = value;
			}
		}

		// Token: 0x04002D4C RID: 11596
		private string pattern;

		// Token: 0x04002D4D RID: 11597
		private RegexOptions options;

		// Token: 0x04002D4E RID: 11598
		private string name;

		// Token: 0x04002D4F RID: 11599
		private string nspace;

		// Token: 0x04002D50 RID: 11600
		private bool isPublic;

		// Token: 0x04002D51 RID: 11601
		[OptionalField(VersionAdded = 2)]
		private TimeSpan matchTimeout;
	}
}

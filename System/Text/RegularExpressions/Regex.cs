using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Threading;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000684 RID: 1668
	[__DynamicallyInvokable]
	[Serializable]
	public class Regex : ISerializable
	{
		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x06003D82 RID: 15746 RVA: 0x000FBC7F File Offset: 0x000F9E7F
		// (set) Token: 0x06003D83 RID: 15747 RVA: 0x000FBC87 File Offset: 0x000F9E87
		[CLSCompliant(false)]
		protected IDictionary Caps
		{
			get
			{
				return this.caps;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.caps = (value as Hashtable);
				if (this.caps == null)
				{
					this.caps = new Hashtable(value);
				}
			}
		}

		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x06003D84 RID: 15748 RVA: 0x000FBCB7 File Offset: 0x000F9EB7
		// (set) Token: 0x06003D85 RID: 15749 RVA: 0x000FBCBF File Offset: 0x000F9EBF
		[CLSCompliant(false)]
		protected IDictionary CapNames
		{
			get
			{
				return this.capnames;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.capnames = (value as Hashtable);
				if (this.capnames == null)
				{
					this.capnames = new Hashtable(value);
				}
			}
		}

		// Token: 0x06003D86 RID: 15750 RVA: 0x000FBCEF File Offset: 0x000F9EEF
		[__DynamicallyInvokable]
		protected Regex()
		{
			this.internalMatchTimeout = Regex.DefaultMatchTimeout;
		}

		// Token: 0x06003D87 RID: 15751 RVA: 0x000FBD02 File Offset: 0x000F9F02
		[__DynamicallyInvokable]
		public Regex(string pattern) : this(pattern, RegexOptions.None, Regex.DefaultMatchTimeout, false)
		{
		}

		// Token: 0x06003D88 RID: 15752 RVA: 0x000FBD12 File Offset: 0x000F9F12
		[__DynamicallyInvokable]
		public Regex(string pattern, RegexOptions options) : this(pattern, options, Regex.DefaultMatchTimeout, false)
		{
		}

		// Token: 0x06003D89 RID: 15753 RVA: 0x000FBD22 File Offset: 0x000F9F22
		[__DynamicallyInvokable]
		public Regex(string pattern, RegexOptions options, TimeSpan matchTimeout) : this(pattern, options, matchTimeout, false)
		{
		}

		// Token: 0x06003D8A RID: 15754 RVA: 0x000FBD30 File Offset: 0x000F9F30
		private Regex(string pattern, RegexOptions options, TimeSpan matchTimeout, bool useCache)
		{
			if (pattern == null)
			{
				throw new ArgumentNullException("pattern");
			}
			if (options < RegexOptions.None || options >> 10 != RegexOptions.None)
			{
				throw new ArgumentOutOfRangeException("options");
			}
			if ((options & RegexOptions.ECMAScript) != RegexOptions.None && (options & ~(RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Compiled | RegexOptions.ECMAScript | RegexOptions.CultureInvariant)) != RegexOptions.None)
			{
				throw new ArgumentOutOfRangeException("options");
			}
			Regex.ValidateMatchTimeout(matchTimeout);
			string text;
			if ((options & RegexOptions.CultureInvariant) != RegexOptions.None)
			{
				text = CultureInfo.InvariantCulture.ToString();
			}
			else
			{
				text = CultureInfo.CurrentCulture.ToString();
			}
			string[] array = new string[5];
			int num = 0;
			int num2 = (int)options;
			array[num] = num2.ToString(NumberFormatInfo.InvariantInfo);
			array[1] = ":";
			array[2] = text;
			array[3] = ":";
			array[4] = pattern;
			string key = string.Concat(array);
			CachedCodeEntry cachedCodeEntry = Regex.LookupCachedAndUpdate(key);
			this.pattern = pattern;
			this.roptions = options;
			this.internalMatchTimeout = matchTimeout;
			if (cachedCodeEntry == null)
			{
				RegexTree regexTree = RegexParser.Parse(pattern, this.roptions);
				this.capnames = regexTree._capnames;
				this.capslist = regexTree._capslist;
				this.code = RegexWriter.Write(regexTree);
				this.caps = this.code._caps;
				this.capsize = this.code._capsize;
				this.InitializeReferences();
				if (useCache)
				{
					cachedCodeEntry = this.CacheCode(key);
				}
			}
			else
			{
				this.caps = cachedCodeEntry._caps;
				this.capnames = cachedCodeEntry._capnames;
				this.capslist = cachedCodeEntry._capslist;
				this.capsize = cachedCodeEntry._capsize;
				this.code = cachedCodeEntry._code;
				this.factory = cachedCodeEntry._factory;
				this.runnerref = cachedCodeEntry._runnerref;
				this.replref = cachedCodeEntry._replref;
				this.refsInitialized = true;
			}
			if (this.UseOptionC() && this.factory == null)
			{
				this.factory = this.Compile(this.code, this.roptions);
				if (useCache && cachedCodeEntry != null)
				{
					cachedCodeEntry.AddCompiled(this.factory);
				}
				this.code = null;
			}
		}

		// Token: 0x06003D8B RID: 15755 RVA: 0x000FBF18 File Offset: 0x000FA118
		protected Regex(SerializationInfo info, StreamingContext context) : this(info.GetString("pattern"), (RegexOptions)info.GetInt32("options"))
		{
			try
			{
				long @int = info.GetInt64("matchTimeout");
				TimeSpan matchTimeout = new TimeSpan(@int);
				Regex.ValidateMatchTimeout(matchTimeout);
				this.internalMatchTimeout = matchTimeout;
			}
			catch (SerializationException)
			{
			}
		}

		// Token: 0x06003D8C RID: 15756 RVA: 0x000FBF78 File Offset: 0x000FA178
		void ISerializable.GetObjectData(SerializationInfo si, StreamingContext context)
		{
			si.AddValue("pattern", this.ToString());
			si.AddValue("options", this.Options);
			si.AddValue("matchTimeout", this.MatchTimeout.Ticks);
		}

		// Token: 0x06003D8D RID: 15757 RVA: 0x000FBFC5 File Offset: 0x000FA1C5
		protected internal static void ValidateMatchTimeout(TimeSpan matchTimeout)
		{
			if (Regex.InfiniteMatchTimeout == matchTimeout)
			{
				return;
			}
			if (TimeSpan.Zero < matchTimeout && matchTimeout <= Regex.MaximumMatchTimeout)
			{
				return;
			}
			throw new ArgumentOutOfRangeException("matchTimeout");
		}

		// Token: 0x06003D8E RID: 15758 RVA: 0x000FBFFC File Offset: 0x000FA1FC
		private static TimeSpan InitDefaultMatchTimeout()
		{
			AppDomain currentDomain = AppDomain.CurrentDomain;
			object data = currentDomain.GetData("REGEX_DEFAULT_MATCH_TIMEOUT");
			if (data == null)
			{
				return Regex.FallbackDefaultMatchTimeout;
			}
			if (!(data is TimeSpan))
			{
				throw new InvalidCastException(SR.GetString("IllegalDefaultRegexMatchTimeoutInAppDomain", new object[]
				{
					"REGEX_DEFAULT_MATCH_TIMEOUT"
				}));
			}
			TimeSpan timeSpan = (TimeSpan)data;
			try
			{
				Regex.ValidateMatchTimeout(timeSpan);
			}
			catch (ArgumentOutOfRangeException)
			{
				throw new ArgumentOutOfRangeException(SR.GetString("IllegalDefaultRegexMatchTimeoutInAppDomain", new object[]
				{
					"REGEX_DEFAULT_MATCH_TIMEOUT"
				}));
			}
			return timeSpan;
		}

		// Token: 0x06003D8F RID: 15759 RVA: 0x000FC08C File Offset: 0x000FA28C
		[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
		[MethodImpl(MethodImplOptions.NoInlining)]
		internal RegexRunnerFactory Compile(RegexCode code, RegexOptions roptions)
		{
			return RegexCompiler.Compile(code, roptions);
		}

		// Token: 0x06003D90 RID: 15760 RVA: 0x000FC095 File Offset: 0x000FA295
		[__DynamicallyInvokable]
		public static string Escape(string str)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			return RegexParser.Escape(str);
		}

		// Token: 0x06003D91 RID: 15761 RVA: 0x000FC0AB File Offset: 0x000FA2AB
		[__DynamicallyInvokable]
		public static string Unescape(string str)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			return RegexParser.Unescape(str);
		}

		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x06003D92 RID: 15762 RVA: 0x000FC0C1 File Offset: 0x000FA2C1
		// (set) Token: 0x06003D93 RID: 15763 RVA: 0x000FC0C8 File Offset: 0x000FA2C8
		[__DynamicallyInvokable]
		public static int CacheSize
		{
			[__DynamicallyInvokable]
			get
			{
				return Regex.cacheSize;
			}
			[__DynamicallyInvokable]
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				Regex.cacheSize = value;
				if (Regex.livecode.Count > Regex.cacheSize)
				{
					LinkedList<CachedCodeEntry> obj = Regex.livecode;
					lock (obj)
					{
						while (Regex.livecode.Count > Regex.cacheSize)
						{
							Regex.livecode.RemoveLast();
						}
					}
				}
			}
		}

		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x06003D94 RID: 15764 RVA: 0x000FC144 File Offset: 0x000FA344
		[__DynamicallyInvokable]
		public RegexOptions Options
		{
			[__DynamicallyInvokable]
			get
			{
				return this.roptions;
			}
		}

		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x06003D95 RID: 15765 RVA: 0x000FC14C File Offset: 0x000FA34C
		[__DynamicallyInvokable]
		public TimeSpan MatchTimeout
		{
			[__DynamicallyInvokable]
			get
			{
				return this.internalMatchTimeout;
			}
		}

		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x06003D96 RID: 15766 RVA: 0x000FC154 File Offset: 0x000FA354
		[__DynamicallyInvokable]
		public bool RightToLeft
		{
			[__DynamicallyInvokable]
			get
			{
				return this.UseOptionR();
			}
		}

		// Token: 0x06003D97 RID: 15767 RVA: 0x000FC15C File Offset: 0x000FA35C
		[__DynamicallyInvokable]
		public override string ToString()
		{
			return this.pattern;
		}

		// Token: 0x06003D98 RID: 15768 RVA: 0x000FC164 File Offset: 0x000FA364
		[__DynamicallyInvokable]
		public string[] GetGroupNames()
		{
			string[] array;
			if (this.capslist == null)
			{
				int num = this.capsize;
				array = new string[num];
				for (int i = 0; i < num; i++)
				{
					array[i] = Convert.ToString(i, CultureInfo.InvariantCulture);
				}
			}
			else
			{
				array = new string[this.capslist.Length];
				Array.Copy(this.capslist, 0, array, 0, this.capslist.Length);
			}
			return array;
		}

		// Token: 0x06003D99 RID: 15769 RVA: 0x000FC1C8 File Offset: 0x000FA3C8
		[__DynamicallyInvokable]
		public int[] GetGroupNumbers()
		{
			int[] array;
			if (this.caps == null)
			{
				int num = this.capsize;
				array = new int[num];
				for (int i = 0; i < num; i++)
				{
					array[i] = i;
				}
			}
			else
			{
				array = new int[this.caps.Count];
				IDictionaryEnumerator enumerator = this.caps.GetEnumerator();
				while (enumerator.MoveNext())
				{
					array[(int)enumerator.Value] = (int)enumerator.Key;
				}
			}
			return array;
		}

		// Token: 0x06003D9A RID: 15770 RVA: 0x000FC240 File Offset: 0x000FA440
		[__DynamicallyInvokable]
		public string GroupNameFromNumber(int i)
		{
			if (this.capslist == null)
			{
				if (i >= 0 && i < this.capsize)
				{
					return i.ToString(CultureInfo.InvariantCulture);
				}
				return string.Empty;
			}
			else
			{
				if (this.caps != null)
				{
					object obj = this.caps[i];
					if (obj == null)
					{
						return string.Empty;
					}
					i = (int)obj;
				}
				if (i >= 0 && i < this.capslist.Length)
				{
					return this.capslist[i];
				}
				return string.Empty;
			}
		}

		// Token: 0x06003D9B RID: 15771 RVA: 0x000FC2C0 File Offset: 0x000FA4C0
		[__DynamicallyInvokable]
		public int GroupNumberFromName(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (this.capnames != null)
			{
				object obj = this.capnames[name];
				if (obj == null)
				{
					return -1;
				}
				return (int)obj;
			}
			else
			{
				int num = 0;
				foreach (char c in name)
				{
					if (c > '9' || c < '0')
					{
						return -1;
					}
					num *= 10;
					num += (int)(c - '0');
				}
				if (num >= 0 && num < this.capsize)
				{
					return num;
				}
				return -1;
			}
		}

		// Token: 0x06003D9C RID: 15772 RVA: 0x000FC341 File Offset: 0x000FA541
		[__DynamicallyInvokable]
		public static bool IsMatch(string input, string pattern)
		{
			return Regex.IsMatch(input, pattern, RegexOptions.None, Regex.DefaultMatchTimeout);
		}

		// Token: 0x06003D9D RID: 15773 RVA: 0x000FC350 File Offset: 0x000FA550
		[__DynamicallyInvokable]
		public static bool IsMatch(string input, string pattern, RegexOptions options)
		{
			return Regex.IsMatch(input, pattern, options, Regex.DefaultMatchTimeout);
		}

		// Token: 0x06003D9E RID: 15774 RVA: 0x000FC35F File Offset: 0x000FA55F
		[__DynamicallyInvokable]
		public static bool IsMatch(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
		{
			return new Regex(pattern, options, matchTimeout, true).IsMatch(input);
		}

		// Token: 0x06003D9F RID: 15775 RVA: 0x000FC370 File Offset: 0x000FA570
		[__DynamicallyInvokable]
		public bool IsMatch(string input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return this.IsMatch(input, this.UseOptionR() ? input.Length : 0);
		}

		// Token: 0x06003DA0 RID: 15776 RVA: 0x000FC398 File Offset: 0x000FA598
		[__DynamicallyInvokable]
		public bool IsMatch(string input, int startat)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return this.Run(true, -1, input, 0, input.Length, startat) == null;
		}

		// Token: 0x06003DA1 RID: 15777 RVA: 0x000FC3BC File Offset: 0x000FA5BC
		[__DynamicallyInvokable]
		public static Match Match(string input, string pattern)
		{
			return Regex.Match(input, pattern, RegexOptions.None, Regex.DefaultMatchTimeout);
		}

		// Token: 0x06003DA2 RID: 15778 RVA: 0x000FC3CB File Offset: 0x000FA5CB
		[__DynamicallyInvokable]
		public static Match Match(string input, string pattern, RegexOptions options)
		{
			return Regex.Match(input, pattern, options, Regex.DefaultMatchTimeout);
		}

		// Token: 0x06003DA3 RID: 15779 RVA: 0x000FC3DA File Offset: 0x000FA5DA
		[__DynamicallyInvokable]
		public static Match Match(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
		{
			return new Regex(pattern, options, matchTimeout, true).Match(input);
		}

		// Token: 0x06003DA4 RID: 15780 RVA: 0x000FC3EB File Offset: 0x000FA5EB
		[__DynamicallyInvokable]
		public Match Match(string input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return this.Match(input, this.UseOptionR() ? input.Length : 0);
		}

		// Token: 0x06003DA5 RID: 15781 RVA: 0x000FC413 File Offset: 0x000FA613
		[__DynamicallyInvokable]
		public Match Match(string input, int startat)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return this.Run(false, -1, input, 0, input.Length, startat);
		}

		// Token: 0x06003DA6 RID: 15782 RVA: 0x000FC434 File Offset: 0x000FA634
		[__DynamicallyInvokable]
		public Match Match(string input, int beginning, int length)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return this.Run(false, -1, input, beginning, length, this.UseOptionR() ? (beginning + length) : beginning);
		}

		// Token: 0x06003DA7 RID: 15783 RVA: 0x000FC45D File Offset: 0x000FA65D
		[__DynamicallyInvokable]
		public static MatchCollection Matches(string input, string pattern)
		{
			return Regex.Matches(input, pattern, RegexOptions.None, Regex.DefaultMatchTimeout);
		}

		// Token: 0x06003DA8 RID: 15784 RVA: 0x000FC46C File Offset: 0x000FA66C
		[__DynamicallyInvokable]
		public static MatchCollection Matches(string input, string pattern, RegexOptions options)
		{
			return Regex.Matches(input, pattern, options, Regex.DefaultMatchTimeout);
		}

		// Token: 0x06003DA9 RID: 15785 RVA: 0x000FC47B File Offset: 0x000FA67B
		[__DynamicallyInvokable]
		public static MatchCollection Matches(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
		{
			return new Regex(pattern, options, matchTimeout, true).Matches(input);
		}

		// Token: 0x06003DAA RID: 15786 RVA: 0x000FC48C File Offset: 0x000FA68C
		[__DynamicallyInvokable]
		public MatchCollection Matches(string input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return this.Matches(input, this.UseOptionR() ? input.Length : 0);
		}

		// Token: 0x06003DAB RID: 15787 RVA: 0x000FC4B4 File Offset: 0x000FA6B4
		[__DynamicallyInvokable]
		public MatchCollection Matches(string input, int startat)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return new MatchCollection(this, input, 0, input.Length, startat);
		}

		// Token: 0x06003DAC RID: 15788 RVA: 0x000FC4D3 File Offset: 0x000FA6D3
		[__DynamicallyInvokable]
		public static string Replace(string input, string pattern, string replacement)
		{
			return Regex.Replace(input, pattern, replacement, RegexOptions.None, Regex.DefaultMatchTimeout);
		}

		// Token: 0x06003DAD RID: 15789 RVA: 0x000FC4E3 File Offset: 0x000FA6E3
		[__DynamicallyInvokable]
		public static string Replace(string input, string pattern, string replacement, RegexOptions options)
		{
			return Regex.Replace(input, pattern, replacement, options, Regex.DefaultMatchTimeout);
		}

		// Token: 0x06003DAE RID: 15790 RVA: 0x000FC4F3 File Offset: 0x000FA6F3
		[__DynamicallyInvokable]
		public static string Replace(string input, string pattern, string replacement, RegexOptions options, TimeSpan matchTimeout)
		{
			return new Regex(pattern, options, matchTimeout, true).Replace(input, replacement);
		}

		// Token: 0x06003DAF RID: 15791 RVA: 0x000FC506 File Offset: 0x000FA706
		[__DynamicallyInvokable]
		public string Replace(string input, string replacement)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return this.Replace(input, replacement, -1, this.UseOptionR() ? input.Length : 0);
		}

		// Token: 0x06003DB0 RID: 15792 RVA: 0x000FC530 File Offset: 0x000FA730
		[__DynamicallyInvokable]
		public string Replace(string input, string replacement, int count)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return this.Replace(input, replacement, count, this.UseOptionR() ? input.Length : 0);
		}

		// Token: 0x06003DB1 RID: 15793 RVA: 0x000FC55C File Offset: 0x000FA75C
		[__DynamicallyInvokable]
		public string Replace(string input, string replacement, int count, int startat)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (replacement == null)
			{
				throw new ArgumentNullException("replacement");
			}
			RegexReplacement regexReplacement = (RegexReplacement)this.replref.Get();
			if (regexReplacement == null || !regexReplacement.Pattern.Equals(replacement))
			{
				regexReplacement = RegexParser.ParseReplacement(replacement, this.caps, this.capsize, this.capnames, this.roptions);
				this.replref.Cache(regexReplacement);
			}
			return regexReplacement.Replace(this, input, count, startat);
		}

		// Token: 0x06003DB2 RID: 15794 RVA: 0x000FC5DD File Offset: 0x000FA7DD
		[__DynamicallyInvokable]
		public static string Replace(string input, string pattern, MatchEvaluator evaluator)
		{
			return Regex.Replace(input, pattern, evaluator, RegexOptions.None, Regex.DefaultMatchTimeout);
		}

		// Token: 0x06003DB3 RID: 15795 RVA: 0x000FC5ED File Offset: 0x000FA7ED
		[__DynamicallyInvokable]
		public static string Replace(string input, string pattern, MatchEvaluator evaluator, RegexOptions options)
		{
			return Regex.Replace(input, pattern, evaluator, options, Regex.DefaultMatchTimeout);
		}

		// Token: 0x06003DB4 RID: 15796 RVA: 0x000FC5FD File Offset: 0x000FA7FD
		[__DynamicallyInvokable]
		public static string Replace(string input, string pattern, MatchEvaluator evaluator, RegexOptions options, TimeSpan matchTimeout)
		{
			return new Regex(pattern, options, matchTimeout, true).Replace(input, evaluator);
		}

		// Token: 0x06003DB5 RID: 15797 RVA: 0x000FC610 File Offset: 0x000FA810
		[__DynamicallyInvokable]
		public string Replace(string input, MatchEvaluator evaluator)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return this.Replace(input, evaluator, -1, this.UseOptionR() ? input.Length : 0);
		}

		// Token: 0x06003DB6 RID: 15798 RVA: 0x000FC63A File Offset: 0x000FA83A
		[__DynamicallyInvokable]
		public string Replace(string input, MatchEvaluator evaluator, int count)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return this.Replace(input, evaluator, count, this.UseOptionR() ? input.Length : 0);
		}

		// Token: 0x06003DB7 RID: 15799 RVA: 0x000FC664 File Offset: 0x000FA864
		[__DynamicallyInvokable]
		public string Replace(string input, MatchEvaluator evaluator, int count, int startat)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return RegexReplacement.Replace(evaluator, this, input, count, startat);
		}

		// Token: 0x06003DB8 RID: 15800 RVA: 0x000FC67F File Offset: 0x000FA87F
		[__DynamicallyInvokable]
		public static string[] Split(string input, string pattern)
		{
			return Regex.Split(input, pattern, RegexOptions.None, Regex.DefaultMatchTimeout);
		}

		// Token: 0x06003DB9 RID: 15801 RVA: 0x000FC68E File Offset: 0x000FA88E
		[__DynamicallyInvokable]
		public static string[] Split(string input, string pattern, RegexOptions options)
		{
			return Regex.Split(input, pattern, options, Regex.DefaultMatchTimeout);
		}

		// Token: 0x06003DBA RID: 15802 RVA: 0x000FC69D File Offset: 0x000FA89D
		[__DynamicallyInvokable]
		public static string[] Split(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
		{
			return new Regex(pattern, options, matchTimeout, true).Split(input);
		}

		// Token: 0x06003DBB RID: 15803 RVA: 0x000FC6AE File Offset: 0x000FA8AE
		[__DynamicallyInvokable]
		public string[] Split(string input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return this.Split(input, 0, this.UseOptionR() ? input.Length : 0);
		}

		// Token: 0x06003DBC RID: 15804 RVA: 0x000FC6D7 File Offset: 0x000FA8D7
		[__DynamicallyInvokable]
		public string[] Split(string input, int count)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return RegexReplacement.Split(this, input, count, this.UseOptionR() ? input.Length : 0);
		}

		// Token: 0x06003DBD RID: 15805 RVA: 0x000FC700 File Offset: 0x000FA900
		[__DynamicallyInvokable]
		public string[] Split(string input, int count, int startat)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return RegexReplacement.Split(this, input, count, startat);
		}

		// Token: 0x06003DBE RID: 15806 RVA: 0x000FC719 File Offset: 0x000FA919
		[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
		public static void CompileToAssembly(RegexCompilationInfo[] regexinfos, AssemblyName assemblyname)
		{
			Regex.CompileToAssemblyInternal(regexinfos, assemblyname, null, null);
		}

		// Token: 0x06003DBF RID: 15807 RVA: 0x000FC724 File Offset: 0x000FA924
		[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
		public static void CompileToAssembly(RegexCompilationInfo[] regexinfos, AssemblyName assemblyname, CustomAttributeBuilder[] attributes)
		{
			Regex.CompileToAssemblyInternal(regexinfos, assemblyname, attributes, null);
		}

		// Token: 0x06003DC0 RID: 15808 RVA: 0x000FC72F File Offset: 0x000FA92F
		[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
		public static void CompileToAssembly(RegexCompilationInfo[] regexinfos, AssemblyName assemblyname, CustomAttributeBuilder[] attributes, string resourceFile)
		{
			Regex.CompileToAssemblyInternal(regexinfos, assemblyname, attributes, resourceFile);
		}

		// Token: 0x06003DC1 RID: 15809 RVA: 0x000FC73A File Offset: 0x000FA93A
		private static void CompileToAssemblyInternal(RegexCompilationInfo[] regexinfos, AssemblyName assemblyname, CustomAttributeBuilder[] attributes, string resourceFile)
		{
			if (assemblyname == null)
			{
				throw new ArgumentNullException("assemblyname");
			}
			if (regexinfos == null)
			{
				throw new ArgumentNullException("regexinfos");
			}
			RegexCompiler.CompileToAssembly(regexinfos, assemblyname, attributes, resourceFile);
		}

		// Token: 0x06003DC2 RID: 15810 RVA: 0x000FC761 File Offset: 0x000FA961
		protected void InitializeReferences()
		{
			if (this.refsInitialized)
			{
				throw new NotSupportedException(SR.GetString("OnlyAllowedOnce"));
			}
			this.refsInitialized = true;
			this.runnerref = new ExclusiveReference();
			this.replref = new SharedReference();
		}

		// Token: 0x06003DC3 RID: 15811 RVA: 0x000FC798 File Offset: 0x000FA998
		internal Match Run(bool quick, int prevlen, string input, int beginning, int length, int startat)
		{
			RegexRunner regexRunner = null;
			if (startat < 0 || startat > input.Length)
			{
				throw new ArgumentOutOfRangeException("start", SR.GetString("BeginIndexNotNegative"));
			}
			if (length < 0 || length > input.Length)
			{
				throw new ArgumentOutOfRangeException("length", SR.GetString("LengthNotNegative"));
			}
			regexRunner = (RegexRunner)this.runnerref.Get();
			if (regexRunner == null)
			{
				if (this.factory != null)
				{
					regexRunner = this.factory.CreateInstance();
				}
				else
				{
					regexRunner = new RegexInterpreter(this.code, this.UseOptionInvariant() ? CultureInfo.InvariantCulture : CultureInfo.CurrentCulture);
				}
			}
			Match result;
			try
			{
				result = regexRunner.Scan(this, input, beginning, beginning + length, startat, prevlen, quick, this.internalMatchTimeout);
			}
			finally
			{
				this.runnerref.Release(regexRunner);
			}
			return result;
		}

		// Token: 0x06003DC4 RID: 15812 RVA: 0x000FC874 File Offset: 0x000FAA74
		private static CachedCodeEntry LookupCachedAndUpdate(string key)
		{
			LinkedList<CachedCodeEntry> obj = Regex.livecode;
			lock (obj)
			{
				for (LinkedListNode<CachedCodeEntry> linkedListNode = Regex.livecode.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
				{
					if (linkedListNode.Value._key == key)
					{
						Regex.livecode.Remove(linkedListNode);
						Regex.livecode.AddFirst(linkedListNode);
						return linkedListNode.Value;
					}
				}
			}
			return null;
		}

		// Token: 0x06003DC5 RID: 15813 RVA: 0x000FC8FC File Offset: 0x000FAAFC
		private CachedCodeEntry CacheCode(string key)
		{
			CachedCodeEntry cachedCodeEntry = null;
			LinkedList<CachedCodeEntry> obj = Regex.livecode;
			lock (obj)
			{
				for (LinkedListNode<CachedCodeEntry> linkedListNode = Regex.livecode.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
				{
					if (linkedListNode.Value._key == key)
					{
						Regex.livecode.Remove(linkedListNode);
						Regex.livecode.AddFirst(linkedListNode);
						return linkedListNode.Value;
					}
				}
				if (Regex.cacheSize != 0)
				{
					cachedCodeEntry = new CachedCodeEntry(key, this.capnames, this.capslist, this.code, this.caps, this.capsize, this.runnerref, this.replref);
					Regex.livecode.AddFirst(cachedCodeEntry);
					if (Regex.livecode.Count > Regex.cacheSize)
					{
						Regex.livecode.RemoveLast();
					}
				}
			}
			return cachedCodeEntry;
		}

		// Token: 0x06003DC6 RID: 15814 RVA: 0x000FC9E4 File Offset: 0x000FABE4
		protected bool UseOptionC()
		{
			return (this.roptions & RegexOptions.Compiled) > RegexOptions.None;
		}

		// Token: 0x06003DC7 RID: 15815 RVA: 0x000FC9F1 File Offset: 0x000FABF1
		protected bool UseOptionR()
		{
			return (this.roptions & RegexOptions.RightToLeft) > RegexOptions.None;
		}

		// Token: 0x06003DC8 RID: 15816 RVA: 0x000FC9FF File Offset: 0x000FABFF
		internal bool UseOptionInvariant()
		{
			return (this.roptions & RegexOptions.CultureInvariant) > RegexOptions.None;
		}

		// Token: 0x04002CAF RID: 11439
		protected internal string pattern;

		// Token: 0x04002CB0 RID: 11440
		protected internal RegexRunnerFactory factory;

		// Token: 0x04002CB1 RID: 11441
		protected internal RegexOptions roptions;

		// Token: 0x04002CB2 RID: 11442
		[NonSerialized]
		private static readonly TimeSpan MaximumMatchTimeout = TimeSpan.FromMilliseconds(2147483646.0);

		// Token: 0x04002CB3 RID: 11443
		[__DynamicallyInvokable]
		[NonSerialized]
		public static readonly TimeSpan InfiniteMatchTimeout = Timeout.InfiniteTimeSpan;

		// Token: 0x04002CB4 RID: 11444
		[OptionalField(VersionAdded = 2)]
		protected internal TimeSpan internalMatchTimeout;

		// Token: 0x04002CB5 RID: 11445
		private const string DefaultMatchTimeout_ConfigKeyName = "REGEX_DEFAULT_MATCH_TIMEOUT";

		// Token: 0x04002CB6 RID: 11446
		[NonSerialized]
		internal static readonly TimeSpan FallbackDefaultMatchTimeout = Regex.InfiniteMatchTimeout;

		// Token: 0x04002CB7 RID: 11447
		[NonSerialized]
		internal static readonly TimeSpan DefaultMatchTimeout = Regex.InitDefaultMatchTimeout();

		// Token: 0x04002CB8 RID: 11448
		protected internal Hashtable caps;

		// Token: 0x04002CB9 RID: 11449
		protected internal Hashtable capnames;

		// Token: 0x04002CBA RID: 11450
		protected internal string[] capslist;

		// Token: 0x04002CBB RID: 11451
		protected internal int capsize;

		// Token: 0x04002CBC RID: 11452
		internal ExclusiveReference runnerref;

		// Token: 0x04002CBD RID: 11453
		internal SharedReference replref;

		// Token: 0x04002CBE RID: 11454
		internal RegexCode code;

		// Token: 0x04002CBF RID: 11455
		internal bool refsInitialized;

		// Token: 0x04002CC0 RID: 11456
		internal static LinkedList<CachedCodeEntry> livecode = new LinkedList<CachedCodeEntry>();

		// Token: 0x04002CC1 RID: 11457
		internal static int cacheSize = 15;

		// Token: 0x04002CC2 RID: 11458
		internal const int MaxOptionShift = 10;
	}
}

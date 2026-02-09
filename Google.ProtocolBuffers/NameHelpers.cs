using System;
using System.Text.RegularExpressions;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000AD RID: 173
	public class NameHelpers
	{
		// Token: 0x06000BA0 RID: 2976 RVA: 0x0001C050 File Offset: 0x0001A250
		public static string UnderscoresToPascalCase(string input)
		{
			string text = NameHelpers.UnderscoresToUpperCase(input);
			if (char.IsLower(text[0]))
			{
				char[] array = text.ToCharArray();
				array[0] = char.ToUpper(array[0]);
				return new string(array);
			}
			return text;
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x0001C08C File Offset: 0x0001A28C
		public static string UnderscoresToCamelCase(string input)
		{
			string text = NameHelpers.UnderscoresToUpperCase(input);
			if (char.IsUpper(text[0]))
			{
				char[] array = text.ToCharArray();
				array[0] = char.ToLower(array[0]);
				return new string(array);
			}
			return text;
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x0001C0D8 File Offset: 0x0001A2D8
		private static string UnderscoresToUpperCase(string input)
		{
			string text = NameHelpers.UnderscoreOrNumberWithLowerCase.Replace(input, (Match x) => x.Value.ToUpper());
			text = NameHelpers.NonAlphaNumericCharacters.Replace(text, string.Empty);
			if (text.Length == 0)
			{
				throw new ArgumentException(string.Format("The field name '{0}' is invalid.", input));
			}
			if (char.IsNumber(text[0]))
			{
				text = '_' + text;
			}
			return text;
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x0001C155 File Offset: 0x0001A355
		internal static string StripProto(string text)
		{
			if (!NameHelpers.StripSuffix(ref text, ".protodevel"))
			{
				NameHelpers.StripSuffix(ref text, ".proto");
			}
			return text;
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x0001C173 File Offset: 0x0001A373
		public static bool StripSuffix(ref string text, string suffix)
		{
			if (text.EndsWith(suffix))
			{
				text = text.Substring(0, text.Length - suffix.Length);
				return true;
			}
			return false;
		}

		// Token: 0x040002B2 RID: 690
		private static readonly Regex NonAlphaNumericCharacters = new Regex("[^a-zA-Z0-9]+");

		// Token: 0x040002B3 RID: 691
		private static readonly Regex UnderscoreOrNumberWithLowerCase = new Regex("[0-9_][a-z]");
	}
}

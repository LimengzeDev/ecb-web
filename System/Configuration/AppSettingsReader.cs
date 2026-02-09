using System;
using System.Collections.Specialized;
using System.Globalization;

namespace System.Configuration
{
	// Token: 0x020000BB RID: 187
	public class AppSettingsReader
	{
		// Token: 0x0600063E RID: 1598 RVA: 0x000240DE File Offset: 0x000222DE
		public AppSettingsReader()
		{
			this.map = ConfigurationManager.AppSettings;
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x000240F4 File Offset: 0x000222F4
		public object GetValue(string key, Type type)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			string text = this.map[key];
			if (text == null)
			{
				throw new InvalidOperationException(SR.GetString("AppSettingsReaderNoKey", new object[]
				{
					key
				}));
			}
			if (!(type == AppSettingsReader.stringType))
			{
				object result;
				try
				{
					result = Convert.ChangeType(text, type, CultureInfo.InvariantCulture);
				}
				catch (Exception)
				{
					string text2 = (text.Length == 0) ? "AppSettingsReaderEmptyString" : text;
					throw new InvalidOperationException(SR.GetString("AppSettingsReaderCantParse", new object[]
					{
						text2,
						key,
						type.ToString()
					}));
				}
				return result;
			}
			int noneNesting = this.GetNoneNesting(text);
			if (noneNesting == 0)
			{
				return text;
			}
			if (noneNesting == 1)
			{
				return null;
			}
			return text.Substring(1, text.Length - 2);
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x000241D8 File Offset: 0x000223D8
		private int GetNoneNesting(string val)
		{
			int num = 0;
			int length = val.Length;
			if (length > 1)
			{
				while (val[num] == '(' && val[length - num - 1] == ')')
				{
					num++;
				}
				if (num > 0 && string.Compare(AppSettingsReader.NullString, 0, val, num, length - 2 * num, StringComparison.Ordinal) != 0)
				{
					num = 0;
				}
			}
			return num;
		}

		// Token: 0x04000C68 RID: 3176
		private NameValueCollection map;

		// Token: 0x04000C69 RID: 3177
		private static Type stringType = typeof(string);

		// Token: 0x04000C6A RID: 3178
		private static Type[] paramsArray = new Type[]
		{
			AppSettingsReader.stringType
		};

		// Token: 0x04000C6B RID: 3179
		private static string NullString = "None";
	}
}

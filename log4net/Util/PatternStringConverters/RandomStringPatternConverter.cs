using System;
using System.IO;
using log4net.Core;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x02000102 RID: 258
	internal sealed class RandomStringPatternConverter : PatternConverter, IOptionHandler
	{
		// Token: 0x060007AB RID: 1963 RVA: 0x0001E79C File Offset: 0x0001D79C
		public void ActivateOptions()
		{
			string option = this.Option;
			if (option != null && option.Length > 0)
			{
				int length;
				if (SystemInfo.TryParse(option, out length))
				{
					this.m_length = length;
				}
				else
				{
					LogLog.Error(RandomStringPatternConverter.declaringType, "RandomStringPatternConverter: Could not convert Option [" + option + "] to Length Int32");
				}
			}
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0001E804 File Offset: 0x0001D804
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				lock (RandomStringPatternConverter.s_random)
				{
					for (int i = 0; i < this.m_length; i++)
					{
						int num = RandomStringPatternConverter.s_random.Next(36);
						if (num < 26)
						{
							char value = (char)(65 + num);
							writer.Write(value);
						}
						else if (num < 36)
						{
							char value = (char)(48 + (num - 26));
							writer.Write(value);
						}
						else
						{
							writer.Write('X');
						}
					}
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(RandomStringPatternConverter.declaringType, "Error occurred while converting.", exception);
			}
		}

		// Token: 0x040002DC RID: 732
		private static readonly Random s_random = new Random();

		// Token: 0x040002DD RID: 733
		private int m_length = 4;

		// Token: 0x040002DE RID: 734
		private static readonly Type declaringType = typeof(RandomStringPatternConverter);
	}
}

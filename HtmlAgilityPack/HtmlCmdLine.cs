using System;

namespace HtmlAgilityPack
{
	// Token: 0x02000020 RID: 32
	internal class HtmlCmdLine
	{
		// Token: 0x060001A4 RID: 420 RVA: 0x00010E24 File Offset: 0x0000F024
		static HtmlCmdLine()
		{
			HtmlCmdLine.ParseArgs();
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00010E34 File Offset: 0x0000F034
		internal static string GetOption(string name, string def)
		{
			string result = def;
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			for (int i = 1; i < commandLineArgs.Length; i++)
			{
				HtmlCmdLine.GetStringArg(commandLineArgs[i], name, ref result);
			}
			return result;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00010E64 File Offset: 0x0000F064
		internal static string GetOption(int index, string def)
		{
			string result = def;
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			int num = 0;
			for (int i = 1; i < commandLineArgs.Length; i++)
			{
				if (HtmlCmdLine.GetStringArg(commandLineArgs[i], ref result))
				{
					if (index == num)
					{
						return result;
					}
					result = def;
					num++;
				}
			}
			return result;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00010EA4 File Offset: 0x0000F0A4
		internal static bool GetOption(string name, bool def)
		{
			bool result = def;
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			for (int i = 1; i < commandLineArgs.Length; i++)
			{
				HtmlCmdLine.GetBoolArg(commandLineArgs[i], name, ref result);
			}
			return result;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00010ED4 File Offset: 0x0000F0D4
		internal static int GetOption(string name, int def)
		{
			int result = def;
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			for (int i = 1; i < commandLineArgs.Length; i++)
			{
				HtmlCmdLine.GetIntArg(commandLineArgs[i], name, ref result);
			}
			return result;
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00010F04 File Offset: 0x0000F104
		private static void GetBoolArg(string Arg, string Name, ref bool ArgValue)
		{
			if (Arg.Length < Name.Length + 1)
			{
				return;
			}
			if ('/' != Arg[0] && '-' != Arg[0])
			{
				return;
			}
			if (Arg.Substring(1, Name.Length).ToLower() == Name.ToLower())
			{
				ArgValue = true;
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00010F5C File Offset: 0x0000F15C
		private static void GetIntArg(string Arg, string Name, ref int ArgValue)
		{
			if (Arg.Length < Name.Length + 3)
			{
				return;
			}
			if ('/' != Arg[0] && '-' != Arg[0])
			{
				return;
			}
			if (Arg.Substring(1, Name.Length).ToLower() == Name.ToLower())
			{
				try
				{
					ArgValue = Convert.ToInt32(Arg.Substring(Name.Length + 2, Arg.Length - Name.Length - 2));
				}
				catch
				{
				}
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00010FEC File Offset: 0x0000F1EC
		private static bool GetStringArg(string Arg, ref string ArgValue)
		{
			if ('/' == Arg[0] || '-' == Arg[0])
			{
				return false;
			}
			ArgValue = Arg;
			return true;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0001100C File Offset: 0x0000F20C
		private static void GetStringArg(string Arg, string Name, ref string ArgValue)
		{
			if (Arg.Length < Name.Length + 3)
			{
				return;
			}
			if ('/' != Arg[0] && '-' != Arg[0])
			{
				return;
			}
			if (Arg.Substring(1, Name.Length).ToLower() == Name.ToLower())
			{
				ArgValue = Arg.Substring(Name.Length + 2, Arg.Length - Name.Length - 2);
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00011080 File Offset: 0x0000F280
		private static void ParseArgs()
		{
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			for (int i = 1; i < commandLineArgs.Length; i++)
			{
				HtmlCmdLine.GetBoolArg(commandLineArgs[i], "?", ref HtmlCmdLine.Help);
				HtmlCmdLine.GetBoolArg(commandLineArgs[i], "h", ref HtmlCmdLine.Help);
				HtmlCmdLine.GetBoolArg(commandLineArgs[i], "help", ref HtmlCmdLine.Help);
			}
		}

		// Token: 0x040000AD RID: 173
		internal static bool Help = false;
	}
}

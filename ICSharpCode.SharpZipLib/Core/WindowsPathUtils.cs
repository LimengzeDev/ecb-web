using System;

namespace ICSharpCode.SharpZipLib.Core
{
	// Token: 0x0200001E RID: 30
	public abstract class WindowsPathUtils
	{
		// Token: 0x060000DC RID: 220 RVA: 0x00007E08 File Offset: 0x00006E08
		internal WindowsPathUtils()
		{
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00007E1C File Offset: 0x00006E1C
		public static string DropPathRoot(string path)
		{
			string text = path;
			if (path != null && path.Length > 0)
			{
				if (path[0] == '\\' || path[0] == '/')
				{
					if (path.Length > 1 && (path[1] == '\\' || path[1] == '/'))
					{
						int num = 2;
						int num2 = 2;
						while (num <= path.Length && ((path[num] != '\\' && path[num] != '/') || --num2 > 0))
						{
							num++;
						}
						num++;
						if (num < path.Length)
						{
							text = path.Substring(num);
						}
						else
						{
							text = "";
						}
					}
				}
				else if (path.Length > 1 && path[1] == ':')
				{
					int count = 2;
					if (path.Length > 2 && (path[2] == '\\' || path[2] == '/'))
					{
						count = 3;
					}
					text = text.Remove(0, count);
				}
			}
			return text;
		}
	}
}

using System;
using System.Drawing;
using System.Resources;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000002 RID: 2
	internal class Util
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000010D0
		internal static ResourceManager GetResourceManager()
		{
			if (Util._ResourceManager == null)
			{
				Type typeFromHandle = typeof(Util);
				Util._ResourceManager = new ResourceManager(typeFromHandle.Namespace, typeFromHandle.Module.Assembly);
			}
			return Util._ResourceManager;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002110 File Offset: 0x00001110
		internal static string GetStringResource(string name)
		{
			return (string)Util.GetResourceManager().GetObject(name);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002130 File Offset: 0x00001130
		internal static string ConvertToHtmlFontSize(FontUnit fu)
		{
			if (fu.Type > FontSize.Larger)
			{
				return (fu.Type - FontSize.Larger).ToString();
			}
			if (fu.Type != FontSize.AsUnit || fu.Unit.Type != UnitType.Point)
			{
				return null;
			}
			if (fu.Unit.Value <= 8.0)
			{
				return "1";
			}
			if (fu.Unit.Value <= 10.0)
			{
				return "2";
			}
			if (fu.Unit.Value <= 12.0)
			{
				return "3";
			}
			if (fu.Unit.Value <= 14.0)
			{
				return "4";
			}
			if (fu.Unit.Value <= 18.0)
			{
				return "5";
			}
			if (fu.Unit.Value <= 24.0)
			{
				return "6";
			}
			return "7";
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002244 File Offset: 0x00001244
		internal static Control FindForm(Control child)
		{
			Control control = child;
			while (control != null && !(control is HtmlForm))
			{
				control = control.Parent;
			}
			return control;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002268 File Offset: 0x00001268
		internal static string ExtractNumberString(string str)
		{
			string[] array = Util.ExtractNumberStrings(str);
			if (array.Length > 0)
			{
				return array[0];
			}
			return string.Empty;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000228C File Offset: 0x0000128C
		internal static string[] ExtractNumberStrings(string str)
		{
			if (str == null)
			{
				return new string[0];
			}
			MatchCollection matchCollection = Regex.Matches(str, "(\\d+)", RegexOptions.IgnoreCase | RegexOptions.Singleline);
			string[] array = new string[checked((uint)matchCollection.Count)];
			int num = 0;
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				if (match.Success)
				{
					array[num] = match.Value;
				}
				else
				{
					array[num] = string.Empty;
				}
				num++;
			}
			return array;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002334 File Offset: 0x00001334
		internal static string ColorToHexString(string color)
		{
			if (color[0] == '#')
			{
				return color;
			}
			Color c = ColorTranslator.FromHtml(color);
			return Util.ColorToHexString(c);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000235C File Offset: 0x0000135C
		internal static string ColorToHexString(Color c)
		{
			string text = Convert.ToString(c.R, 16);
			if (text.Length < 2)
			{
				text = "0" + text;
			}
			string text2 = Convert.ToString(c.G, 16);
			if (text2.Length < 2)
			{
				text2 = "0" + text2;
			}
			string text3 = Convert.ToString(c.B, 16);
			if (text3.Length < 2)
			{
				text3 = "0" + text3;
			}
			return "#" + text + text2 + text3;
		}

		// Token: 0x04000001 RID: 1
		private static ResourceManager _ResourceManager = null;
	}
}

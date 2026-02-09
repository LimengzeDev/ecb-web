using System;
using System.Collections;
using System.Text;
using System.Web;
using System.Web.UI;

namespace InfoSoftGlobal
{
	// Token: 0x02000005 RID: 5
	public class FusionCharts
	{
		// Token: 0x06000021 RID: 33 RVA: 0x00002C0C File Offset: 0x00000E0C
		private static string RenderChartALL(string chartSWF, string dataUrl, string dataStr, string chartId, string chartWidth, string chartHeight, bool debugMode, bool registerWithJS, bool allowTransparent, string bgColor, string scaleMode, string language)
		{
			FusionCharts.__INIT();
			Hashtable hashtable = (Hashtable)FusionCharts.__CONFIG__.Clone();
			FusionCharts.SetConfiguration(ref hashtable, "debugMode", FusionCharts.boolToNum(debugMode));
			FusionCharts.SetConfiguration(ref hashtable, "registerWithJS", FusionCharts.boolToNum(true));
			FusionCharts.boolToNum(debugMode);
			FusionCharts.boolToNum(true);
			string text = FusionCharts.GetConfiguration(ref hashtable, "dataFormat");
			text = ((text == "") ? ("xml" + ((dataStr == "") ? "url" : "")) : (text + ((dataStr == "") ? "url" : "")));
			if (FusionCharts.GetConfiguration(ref hashtable, "renderAt") == "")
			{
				FusionCharts.SetConfiguration(ref hashtable, "renderAt", chartId + "Div");
			}
			string text2 = FusionCharts.GetConfiguration(ref hashtable, "wMode");
			if (text2.Trim() == "" || text2 == null)
			{
				text2 = (allowTransparent ? "transparent" : "opaque");
			}
			FusionCharts.SetConfiguration(ref hashtable, "swfUrl", chartSWF);
			FusionCharts.SetConfiguration(ref hashtable, "dataFormat", text);
			FusionCharts.SetConfiguration(ref hashtable, "id", chartId);
			FusionCharts.SetConfiguration(ref hashtable, "width", chartWidth);
			FusionCharts.SetConfiguration(ref hashtable, "height", chartHeight);
			FusionCharts.SetConfiguration(ref hashtable, "wMode", text2);
			FusionCharts.SetConfiguration(ref hashtable, "bgColor", bgColor);
			FusionCharts.SetConfiguration(ref hashtable, "scaleMode", scaleMode);
			FusionCharts.SetConfiguration(ref hashtable, "lang", language);
			string text3 = (dataStr == "") ? dataUrl : dataStr.Replace("\n\r", "");
			string text4 = "\"dataSource\" : " + ((text == "json") ? text3 : ("\"" + text3 + "\""));
			string arg = string.Concat(new string[]
			{
				"{",
				FusionCharts.fc_encodeJSON(FusionCharts.GetConfigurationGroup(ref hashtable, "params"), false),
				",",
				text4,
				"}"
			});
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("<!-- Using ASP.NET FusionCharts v3.2.2.1 Wrapper and JavaScript rendering --><!-- START Script Block for Chart {0} -->" + Environment.NewLine, chartId);
			stringBuilder.AppendFormat("<div id='{0}Div' >" + Environment.NewLine, chartId);
			stringBuilder.Append("Chart." + Environment.NewLine);
			stringBuilder.Append("</div>" + Environment.NewLine);
			stringBuilder.Append("<script type=\"text/javascript\">" + Environment.NewLine);
			stringBuilder.AppendFormat("if (FusionCharts && FusionCharts(\"{0}\") ) FusionCharts(\"{0}\").dispose();\n", chartId);
			stringBuilder.AppendFormat("var chart_{0} = new FusionCharts({1}).render();", chartId, arg);
			stringBuilder.Append("</script>" + Environment.NewLine);
			stringBuilder.AppendFormat("<!-- END Script Block for Chart {0} -->" + Environment.NewLine, chartId);
			FusionCharts.__fc__initialize__();
			hashtable = null;
			return stringBuilder.ToString();
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002F14 File Offset: 0x00001114
		private static string RenderChartHTMLALL(string chartSWF, string dataUrl, string dataStr, string chartId, string chartWidth, string chartHeight, bool debugMode, bool registerWithJS, bool allowTransparent, string bgColor, string scaleMode, string language)
		{
			FusionCharts.__INIT();
			Hashtable hashtable = (Hashtable)FusionCharts.__CONFIG__.Clone();
			string text = FusionCharts.GetConfiguration(ref hashtable, "wMode");
			if (text.Trim() == "" || text == null)
			{
				text = (allowTransparent ? "transparent" : "opaque");
			}
			FusionCharts.SetConfiguration(ref hashtable, "data", chartSWF);
			FusionCharts.SetConfiguration(ref hashtable, "movie", chartSWF);
			FusionCharts.SetConfiguration(ref hashtable, "dataURL", dataUrl);
			FusionCharts.SetConfiguration(ref hashtable, "dataXML", dataStr);
			FusionCharts.SetConfiguration(ref hashtable, "DOMId", chartId);
			FusionCharts.SetConfiguration(ref hashtable, "id", chartId);
			FusionCharts.SetConfiguration(ref hashtable, "width", chartWidth);
			FusionCharts.SetConfiguration(ref hashtable, "chartWidth", chartWidth);
			FusionCharts.SetConfiguration(ref hashtable, "height", chartHeight);
			FusionCharts.SetConfiguration(ref hashtable, "chartHeight", chartHeight);
			FusionCharts.SetConfiguration(ref hashtable, "debugMode", FusionCharts.boolToNum(debugMode));
			FusionCharts.SetConfiguration(ref hashtable, "registerWithJS", FusionCharts.boolToNum(true));
			FusionCharts.SetConfiguration(ref hashtable, "wMode", text);
			FusionCharts.SetConfiguration(ref hashtable, "bgColor", bgColor);
			FusionCharts.SetConfiguration(ref hashtable, "scaleMode", scaleMode);
			FusionCharts.SetConfiguration(ref hashtable, "lang", language);
			string value = FusionCharts.FC_Transform(FusionCharts.GetConfigurationGroup(ref hashtable, "fvars"), "&{key}={value}", true);
			FusionCharts.SetConfiguration(ref hashtable, "flashvars", value);
			string arg = FusionCharts.FC_Transform(FusionCharts.GetConfigurationGroup(ref hashtable, "object"), " {key}=\"{value}\"", true);
			string text2 = FusionCharts.FC_Transform(FusionCharts.GetConfigurationGroup(ref hashtable, "objparams"), "\t<param name=\"{key}\" value=\"{value}\">\n", true);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("<!-- Using ASP.NET FusionCharts v3.2.2.1 Wrapper --><!-- START HTML Code Block for Chart {0} -->\n", chartId);
			stringBuilder.AppendFormat("<object classid='clsid:d27cdb6e-ae6d-11cf-96b8-444553540000' {0}>\n", arg);
			stringBuilder.Append(text2 + Environment.NewLine);
			stringBuilder.AppendFormat("<!--[if !IE]>-->\n<object type='application/x-shockwave-flash' {0}>\n{1}</object>\n<!--<![endif]-->\n</object>\n", arg, text2);
			stringBuilder.AppendFormat("<!-- END HTML Code Block for Chart {0} -->\n", chartId);
			FusionCharts.__fc__initialize__();
			return stringBuilder.ToString();
		}

		// Token: 0x06000023 RID: 35 RVA: 0x0000310C File Offset: 0x0000130C
		[Obsolete("")]
		public static string RenderChart(string chartSWF, string dataUrl, string dataStr, string chartId, string chartWidth, string chartHeight, bool debugMode, bool registerWithJS)
		{
			return FusionCharts.RenderChartALL(chartSWF, dataUrl, dataStr, chartId, chartWidth, chartHeight, debugMode, registerWithJS, false, "", "noScale", "EN");
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000313C File Offset: 0x0000133C
		[Obsolete("")]
		public static string RenderChart(string chartSWF, string dataUrl, string dataStr, string chartId, string chartWidth, string chartHeight, bool debugMode, bool registerWithJS, bool allowTransparent)
		{
			return FusionCharts.RenderChartALL(chartSWF, dataUrl, dataStr, chartId, chartWidth, chartHeight, debugMode, registerWithJS, allowTransparent, "", "noScale", "EN");
		}

		// Token: 0x06000025 RID: 37 RVA: 0x0000316C File Offset: 0x0000136C
		[Obsolete("")]
		public static string RenderChart(string chartSWF, string dataUrl, string dataStr, string chartId, string chartWidth, string chartHeight, bool debugMode, bool registerWithJS, bool allowTransparent, string bgColor, string scaleMode, string language)
		{
			return FusionCharts.RenderChartALL(chartSWF, dataUrl, dataStr, chartId, chartWidth, chartHeight, debugMode, registerWithJS, allowTransparent, bgColor, scaleMode, language);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003194 File Offset: 0x00001394
		[Obsolete("")]
		public static string RenderChartHTML(string chartSWF, string dataUrl, string dataStr, string chartId, string chartWidth, string chartHeight, bool debugMode)
		{
			return FusionCharts.RenderChartHTMLALL(chartSWF, dataUrl, dataStr, chartId, chartWidth, chartHeight, debugMode, false, false, "", "noScale", "EN");
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000031C4 File Offset: 0x000013C4
		[Obsolete("")]
		public static string RenderChartHTML(string chartSWF, string dataUrl, string dataStr, string chartId, string chartWidth, string chartHeight, bool debugMode, bool registerWithJS)
		{
			return FusionCharts.RenderChartHTMLALL(chartSWF, dataUrl, dataStr, chartId, chartWidth, chartHeight, debugMode, registerWithJS, false, "", "noScale", "EN");
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000031F4 File Offset: 0x000013F4
		[Obsolete("")]
		public static string RenderChartHTML(string chartSWF, string dataUrl, string dataStr, string chartId, string chartWidth, string chartHeight, bool debugMode, bool registerWithJS, bool allowTransparent)
		{
			return FusionCharts.RenderChartHTMLALL(chartSWF, dataUrl, dataStr, chartId, chartWidth, chartHeight, debugMode, registerWithJS, allowTransparent, "", "noScale", "EN");
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003224 File Offset: 0x00001424
		[Obsolete("")]
		public static string RenderChartHTML(string chartSWF, string dataUrl, string dataStr, string chartId, string chartWidth, string chartHeight, bool debugMode, bool registerWithJS, bool allowTransparent, string bgColor, string scaleMode, string language)
		{
			return FusionCharts.RenderChartHTMLALL(chartSWF, dataUrl, dataStr, chartId, chartWidth, chartHeight, debugMode, registerWithJS, allowTransparent, bgColor, scaleMode, language);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000324C File Offset: 0x0000144C
		[Obsolete("")]
		public static string EncodeDataURL(string dataUrl, bool noCacheStr)
		{
			string text = dataUrl;
			if (noCacheStr)
			{
				text += ((dataUrl.IndexOf("?") != -1) ? "&" : "?");
				text = text + "FCCurrTime=" + DateTime.Now.ToString().Replace(":", "_");
			}
			return HttpUtility.UrlEncode(text);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000032B4 File Offset: 0x000014B4
		[Obsolete("")]
		public static string EnablePrintManager()
		{
			return "<script type=\"text/javascript\"><!--\n if(FusionCharts && FusionCharts.printManager) FusionCharts.printManager.enabled(true);\n// --></script>";
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000032C8 File Offset: 0x000014C8
		[Obsolete("")]
		public static void EnablePrintManager(object CurrentPage)
		{
			Page page = (Page)CurrentPage;
			string script = "<script type=\"text/javascript\"><!--\n if(FusionCharts && FusionCharts.printManager) FusionCharts.printManager.enabled(true);\n// --></script>";
			page.ClientScript.RegisterClientScriptBlock(page.GetType(), "", script);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000032F9 File Offset: 0x000014F9
		private static void __INIT()
		{
			if (!FusionCharts.__CONFIG__Initialized)
			{
				FusionCharts.__fc__initialize__();
				FusionCharts.__fc__initstatic__();
				FusionCharts.__CONFIG__Initialized = true;
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003312 File Offset: 0x00001512
		[Obsolete("")]
		public static void SetDataFormat(string format)
		{
			FusionCharts.__INIT();
			if (format.Trim().Length == 0)
			{
				format = "xml";
			}
			FusionCharts.SetConfiguration("dataFormat", format);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003338 File Offset: 0x00001538
		[Obsolete("")]
		public static void SetRenderer(string renderer)
		{
			FusionCharts.__INIT();
			if (renderer.Trim().Length == 0)
			{
				renderer = "flash";
			}
			FusionCharts.SetConfiguration("renderer", renderer);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0000335E File Offset: 0x0000155E
		[Obsolete("")]
		public static void SetWindowMode(string mode)
		{
			FusionCharts.__INIT();
			FusionCharts.SetConfiguration("wMode", mode);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00003370 File Offset: 0x00001570
		[Obsolete("")]
		public static void SetConfiguration(string setting, object value)
		{
			foreach (object obj in FusionCharts.__CONFIG__)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (((Hashtable)FusionCharts.__CONFIG__[dictionaryEntry.Key]).ContainsKey(setting))
				{
					((Hashtable)FusionCharts.__CONFIG__[dictionaryEntry.Key])[setting] = value;
				}
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000033FC File Offset: 0x000015FC
		private static void SetConfiguration(ref Hashtable __TEMPHASH__, string setting, object value)
		{
			foreach (object obj in __TEMPHASH__)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (((Hashtable)__TEMPHASH__[dictionaryEntry.Key]).ContainsKey(setting))
				{
					((Hashtable)__TEMPHASH__[dictionaryEntry.Key])[setting] = value;
				}
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003480 File Offset: 0x00001680
		private static string GetHTTP()
		{
			string text = HttpContext.Current.Request.ServerVariables["HTTPS"];
			HttpContext.Current.Request.ServerVariables["HTTP_USER_AGENT"].Contains("MSIE");
			string result = "http";
			if (text.ToLower() == "on")
			{
				result = "https";
			}
			return result;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000034EA File Offset: 0x000016EA
		private static int boolToNum(bool value)
		{
			if (!value)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000034F2 File Offset: 0x000016F2
		private static void SetCONSTANTConfiguration(string setting, object value)
		{
			((Hashtable)FusionCharts.__CONFIG__["constants"])[setting] = value;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003510 File Offset: 0x00001710
		private static string GetConfiguration(string setting)
		{
			foreach (object obj in FusionCharts.__CONFIG__)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (((Hashtable)FusionCharts.__CONFIG__[dictionaryEntry.Key]).ContainsKey(setting))
				{
					return ((Hashtable)FusionCharts.__CONFIG__[dictionaryEntry.Key])[setting].ToString();
				}
			}
			return null;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000035A8 File Offset: 0x000017A8
		private static string GetConfiguration(ref Hashtable __TEMPHASH__, string setting)
		{
			foreach (object obj in __TEMPHASH__)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (((Hashtable)__TEMPHASH__[dictionaryEntry.Key]).ContainsKey(setting))
				{
					return ((Hashtable)__TEMPHASH__[dictionaryEntry.Key])[setting].ToString();
				}
			}
			return null;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00003638 File Offset: 0x00001838
		private static Hashtable GetConfigurationGroup(string setting)
		{
			if (FusionCharts.__CONFIG__.ContainsKey(setting))
			{
				return (Hashtable)FusionCharts.__CONFIG__[setting];
			}
			return null;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003659 File Offset: 0x00001859
		private static Hashtable GetConfigurationGroup(ref Hashtable __TEMPHASH__, string setting)
		{
			if (__TEMPHASH__.ContainsKey(setting))
			{
				return (Hashtable)__TEMPHASH__[setting];
			}
			return null;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00003674 File Offset: 0x00001874
		private static string FC_Transform(Hashtable arr, string tFormat, bool ignoreBlankValues)
		{
			string text = "";
			foreach (object obj in arr)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (!ignoreBlankValues || !(dictionaryEntry.Value.ToString().Trim() == ""))
				{
					string text2 = dictionaryEntry.Key.ToString();
					string text3 = dictionaryEntry.Value.ToString();
					if (text2.ToLower().Equals("codebase"))
					{
						text3 = text3.Replace("http", FusionCharts.GetHTTP());
					}
					string text4 = tFormat.Replace("{key}", text2);
					text4 = text4.Replace("{value}", text3);
					text += text4;
				}
			}
			return text;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00003764 File Offset: 0x00001964
		private static string fc_encodeJSON(Hashtable json, bool enclosed)
		{
			string text = "";
			if (enclosed)
			{
				text = "{";
			}
			text += FusionCharts.FC_Transform(json, "\"{key}\" : \"{value}\", ", true);
			text = text.Trim();
			if (text.EndsWith(","))
			{
				text = text.Remove(text.Length - 1);
			}
			return text;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000037B8 File Offset: 0x000019B8
		private static void __fc__initstatic__()
		{
			Hashtable hashtable = new Hashtable(StringComparer.InvariantCultureIgnoreCase);
			hashtable["scriptbaseUri"] = "";
			FusionCharts.__CONFIG__["constants"] = hashtable;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000037F4 File Offset: 0x000019F4
		private static void __fc__initialize__()
		{
			FusionCharts.__CONFIG__ = null;
			FusionCharts.__CONFIG__ = new Hashtable(StringComparer.InvariantCultureIgnoreCase);
			Hashtable hashtable = new Hashtable(StringComparer.InvariantCultureIgnoreCase);
			hashtable["swfUrl"] = "";
			hashtable["width"] = "";
			hashtable["height"] = "";
			hashtable["renderAt"] = "";
			hashtable["renderer"] = "";
			hashtable["dataSource"] = "";
			hashtable["dataFormat"] = "";
			hashtable["id"] = "";
			hashtable["lang"] = "";
			hashtable["debugMode"] = "";
			hashtable["registerWithJS"] = "";
			hashtable["detectFlashVersion"] = "";
			hashtable["autoInstallRedirect"] = "";
			hashtable["wMode"] = "";
			hashtable["scaleMode"] = "";
			hashtable["menu"] = "";
			hashtable["bgColor"] = "";
			hashtable["quality"] = "";
			FusionCharts.__CONFIG__["params"] = hashtable;
			Hashtable hashtable2 = new Hashtable(StringComparer.InvariantCultureIgnoreCase);
			hashtable2["dataURL"] = "";
			hashtable2["dataXML"] = "";
			hashtable2["chartWidth"] = "";
			hashtable2["chartHeight"] = "";
			hashtable2["DOMId"] = "";
			hashtable2["registerWithJS"] = "1";
			hashtable2["debugMode"] = "0";
			hashtable2["scaleMode"] = "noScale";
			hashtable2["lang"] = "EN";
			hashtable2["animation"] = "undefined";
			FusionCharts.__CONFIG__["fvars"] = hashtable2;
			Hashtable hashtable3 = new Hashtable(StringComparer.InvariantCultureIgnoreCase);
			hashtable3["height"] = "";
			hashtable3["width"] = "";
			hashtable3["id"] = "";
			hashtable3["lang"] = "EN";
			hashtable3["class"] = "FusionCharts";
			hashtable3["data"] = "";
			FusionCharts.__CONFIG__["object"] = hashtable3;
			Hashtable hashtable4 = new Hashtable(StringComparer.InvariantCultureIgnoreCase);
			hashtable4["movie"] = "noScale";
			hashtable4["scaleMode"] = "noScale";
			hashtable4["scale"] = "";
			hashtable4["wMode"] = "";
			hashtable4["allowScriptAccess"] = "always";
			hashtable4["quality"] = "best";
			hashtable4["FlashVars"] = "";
			hashtable4["bgColor"] = "";
			hashtable4["swLiveConnect"] = "";
			hashtable4["base"] = "";
			hashtable4["align"] = "";
			hashtable4["salign"] = "";
			hashtable4["menu"] = "";
			FusionCharts.__CONFIG__["objparams"] = hashtable4;
			Hashtable hashtable5 = new Hashtable(StringComparer.InvariantCultureIgnoreCase);
			hashtable5["height"] = "";
			hashtable5["width"] = "";
			hashtable5["id"] = "";
			hashtable5["src"] = "";
			hashtable5["flashvars"] = "";
			hashtable5["name"] = "";
			hashtable5["scaleMode"] = "noScale";
			hashtable5["wMode"] = "";
			hashtable5["bgColor"] = "";
			hashtable5["quality"] = "best";
			hashtable5["allowScriptAccess"] = "always";
			hashtable5["type"] = "application/x-shockwave-flash";
			hashtable5["pluginspage"] = "http://www.macromedia.com/go/getflashplayer";
			hashtable5["swLiveConnect"] = "";
			hashtable5["base"] = "";
			hashtable5["align"] = "";
			hashtable5["salign"] = "";
			hashtable5["scale"] = "";
			hashtable5["menu"] = "";
			FusionCharts.__CONFIG__["embed"] = hashtable5;
		}

		// Token: 0x04000013 RID: 19
		private static Hashtable __CONFIG__ = new Hashtable(StringComparer.InvariantCultureIgnoreCase);

		// Token: 0x04000014 RID: 20
		private static bool __CONFIG__Initialized = false;
	}
}

using System;
using System.Collections;
using System.Text;

namespace FusionCharts.Charts
{
	// Token: 0x02000002 RID: 2
	public class Chart : ICloneable
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		public Chart()
		{
			this.__INIT();
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020DE File Offset: 0x000002DE
		public Chart(string chartType)
		{
			this.__INIT();
			this.SetChartParameter("type", chartType);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020F8 File Offset: 0x000002F8
		public Chart(string chartType, string chartId)
		{
			this.__INIT();
			this.SetChartParameter("type", chartType);
			this.SetChartParameter("id", chartId);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000211E File Offset: 0x0000031E
		public Chart(string chartType, string chartId, string chartWidth)
		{
			this.__INIT();
			this.SetChartParameter("type", chartType);
			this.SetChartParameter("id", chartId);
			this.SetChartParameter("width", chartWidth);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002150 File Offset: 0x00000350
		public Chart(string chartType, string chartId, string chartWidth, string chartHeight)
		{
			this.__INIT();
			this.SetChartParameter("type", chartType);
			this.SetChartParameter("id", chartId);
			this.SetChartParameter("width", chartWidth);
			this.SetChartParameter("height", chartHeight);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002190 File Offset: 0x00000390
		public Chart(string chartType, string chartId, string chartWidth, string chartHeight, string dataFormat)
		{
			this.__INIT();
			this.SetChartParameter("type", chartType);
			this.SetChartParameter("dataFormat", dataFormat);
			this.SetChartParameter("id", chartId);
			this.SetChartParameter("width", chartWidth);
			this.SetChartParameter("height", chartHeight);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000021E8 File Offset: 0x000003E8
		public Chart(string chartType, string chartId, string chartWidth, string chartHeight, string dataFormat, string dataSource)
		{
			this.__INIT();
			this.SetChartParameter("type", chartType);
			this.SetChartParameter("dataFormat", dataFormat);
			this.SetData(dataSource);
			this.SetChartParameter("id", chartId);
			this.SetChartParameter("width", chartWidth);
			this.SetChartParameter("height", chartHeight);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002248 File Offset: 0x00000448
		public Chart(string chartType, string chartId, string chartWidth, string chartHeight, string dataFormat, string dataSource, string bgColor)
		{
			this.__INIT();
			this.SetChartParameter("type", chartType);
			this.SetChartParameter("dataFormat", dataFormat);
			this.SetData(dataSource);
			this.SetChartParameter("id", chartId);
			this.SetChartParameter("width", chartWidth);
			this.SetChartParameter("height", chartHeight);
			this.SetChartParameter("containerBackgroundColor", bgColor);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000022B4 File Offset: 0x000004B4
		public Chart(string chartType, string chartId, string chartWidth, string chartHeight, string dataFormat, string dataSource, string bgColor, string bgOpacity)
		{
			this.__INIT();
			this.SetChartParameter("type", chartType);
			this.SetChartParameter("dataFormat", dataFormat);
			this.SetData(dataSource);
			this.SetChartParameter("id", chartId);
			this.SetChartParameter("width", chartWidth);
			this.SetChartParameter("height", chartHeight);
			this.SetChartParameter("containerBackgroundColor", bgColor);
			this.SetChartParameter("containerBackgroundOpacity", bgOpacity);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002330 File Offset: 0x00000530
		private string RenderChartALL()
		{
			this.GetChartParameter("dataSource");
			this.GetChartParameter("dataFormat");
			string chartParameter = this.GetChartParameter("id");
			string text = this.GetChartParameter("renderAt");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("<!-- Using ASP.NET FusionCharts Wrapper and JavaScript rendering --><!-- START Script Block for Chart {0} -->" + Environment.NewLine, chartParameter);
			if (text.Trim().Length == 0)
			{
				text = chartParameter + "_div";
				stringBuilder.AppendFormat("<div id='{0}' >" + Environment.NewLine, text);
				stringBuilder.Append("Chart..." + Environment.NewLine);
				stringBuilder.Append("</div>" + Environment.NewLine);
			}
			string arg = this.fc_encodeJSON(this.GetConfigurationGroup("params"), true);
			stringBuilder.Append("<script type=\"text/javascript\">" + Environment.NewLine);
			stringBuilder.Append("FusionCharts && FusionCharts.ready(function () {" + Environment.NewLine);
			stringBuilder.AppendFormat("if (FusionCharts(\"{0}\") ) FusionCharts(\"{0}\").dispose();\n", chartParameter);
			stringBuilder.AppendFormat("var chart_{0} = new FusionCharts({1}).render();" + Environment.NewLine, chartParameter, arg);
			stringBuilder.Append("});" + Environment.NewLine);
			stringBuilder.Append("</script>" + Environment.NewLine);
			stringBuilder.AppendFormat("<!-- END Script Block for Chart {0} -->" + Environment.NewLine, chartParameter);
			return stringBuilder.ToString();
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002494 File Offset: 0x00000694
		public object Clone()
		{
			Chart chart = new Chart();
			chart.__CONFIG__ = (Hashtable)this.__CONFIG__.Clone();
			chart.SetChartParameter("id", ((Hashtable)chart.__CONFIG__["params"])["id"].ToString() + "_clone");
			return chart;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000024F7 File Offset: 0x000006F7
		public string Render()
		{
			return this.RenderChartALL();
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000024FF File Offset: 0x000006FF
		public string Render(string chartType)
		{
			this.SetChartParameter("type", chartType);
			return this.RenderChartALL();
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002513 File Offset: 0x00000713
		public string Render(string chartType, string chartId)
		{
			this.SetChartParameter("type", chartType);
			this.SetChartParameter("id", chartId);
			return this.RenderChartALL();
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002533 File Offset: 0x00000733
		public string Render(string chartType, string chartId, string chartWidth)
		{
			this.SetChartParameter("type", chartType);
			this.SetChartParameter("id", chartId);
			this.SetChartParameter("width", chartWidth);
			return this.RenderChartALL();
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000255F File Offset: 0x0000075F
		public string Render(string chartType, string chartId, string chartWidth, string chartHeight)
		{
			this.SetChartParameter("type", chartType);
			this.SetChartParameter("id", chartId);
			this.SetChartParameter("width", chartWidth);
			this.SetChartParameter("height", chartHeight);
			return this.RenderChartALL();
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002598 File Offset: 0x00000798
		public string Render(string chartType, string chartId, string chartWidth, string chartHeight, string dataFormat)
		{
			this.SetChartParameter("type", chartType);
			this.SetChartParameter("dataFormat", dataFormat);
			this.SetChartParameter("id", chartId);
			this.SetChartParameter("width", chartWidth);
			this.SetChartParameter("height", chartHeight);
			return this.RenderChartALL();
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000025EC File Offset: 0x000007EC
		public string Render(string chartType, string chartId, string chartWidth, string chartHeight, string dataFormat, string dataSource)
		{
			this.SetChartParameter("type", chartType);
			this.SetChartParameter("dataFormat", dataFormat);
			this.SetData(dataSource);
			this.SetChartParameter("id", chartId);
			this.SetChartParameter("width", chartWidth);
			this.SetChartParameter("height", chartHeight);
			return this.RenderChartALL();
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002648 File Offset: 0x00000848
		public string Render(string chartType, string chartId, string chartWidth, string chartHeight, string dataFormat, string dataSource, string bgColor)
		{
			this.SetChartParameter("type", chartType);
			this.SetChartParameter("dataFormat", dataFormat);
			this.SetData(dataSource);
			this.SetChartParameter("id", chartId);
			this.SetChartParameter("width", chartWidth);
			this.SetChartParameter("height", chartHeight);
			this.SetChartParameter("containerBackgroundColor", bgColor);
			return this.RenderChartALL();
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000026B0 File Offset: 0x000008B0
		public string Render(string chartType, string chartId, string chartWidth, string chartHeight, string dataFormat, string dataSource, string bgColor, string bgOpacity)
		{
			this.SetChartParameter("type", chartType);
			this.SetChartParameter("dataFormat", dataFormat);
			this.SetData(dataSource);
			this.SetChartParameter("id", chartId);
			this.SetChartParameter("width", chartWidth);
			this.SetChartParameter("height", chartHeight);
			this.SetChartParameter("containerBackgroundColor", bgColor);
			this.SetChartParameter("containerBackgroundOpacity", bgOpacity);
			return this.RenderChartALL();
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002723 File Offset: 0x00000923
		public void SetChartParameter(Chart.ChartParameter param, object value)
		{
			this.SetChartParameter(Chart.__PARAMMAP__[param.ToString()].ToString(), value);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002746 File Offset: 0x00000946
		public string GetChartParameter(Chart.ChartParameter param)
		{
			return this.GetChartParameter(Chart.__PARAMMAP__[param.ToString()].ToString());
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002768 File Offset: 0x00000968
		public void SetData(string dataSource)
		{
			this.SetChartParameter("dataSource", dataSource);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002776 File Offset: 0x00000976
		public void SetData(string dataSource, Chart.DataFormat format)
		{
			this.SetChartParameter("dataSource", dataSource);
			this.SetChartParameter("dataFormat", format.ToString());
		}

		// Token: 0x06000019 RID: 25 RVA: 0x0000279A File Offset: 0x0000099A
		private void SetChartParameter(string setting, object value)
		{
			if (((Hashtable)this.__CONFIG__["params"]).ContainsKey(setting))
			{
				((Hashtable)this.__CONFIG__["params"])[setting] = value;
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000027D8 File Offset: 0x000009D8
		private void SetParamsMap()
		{
			if (Chart.__PARAMMAP__ == null)
			{
				Chart.__PARAMMAP__ = new Hashtable(StringComparer.InvariantCultureIgnoreCase);
				Chart.__PARAMMAP__["chartType"] = "type";
				Chart.__PARAMMAP__["chartId"] = "id";
				Chart.__PARAMMAP__["chartWidth"] = "width";
				Chart.__PARAMMAP__["chartHeight"] = "height";
				Chart.__PARAMMAP__["dataFormat"] = "dataFormat";
				Chart.__PARAMMAP__["dataSource"] = "dataSource";
				Chart.__PARAMMAP__["renderAt"] = "renderAt";
				Chart.__PARAMMAP__["bgColor"] = "containerBackgroundColor";
				Chart.__PARAMMAP__["bgOpacity"] = "containerBackgroundOpacity";
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000028B4 File Offset: 0x00000AB4
		private void __INIT()
		{
			this.__CONFIG__ = new Hashtable(StringComparer.InvariantCultureIgnoreCase);
			Hashtable hashtable = new Hashtable(StringComparer.InvariantCultureIgnoreCase);
			hashtable["type"] = "";
			hashtable["width"] = "";
			hashtable["height"] = "";
			hashtable["renderAt"] = "";
			hashtable["dataSource"] = "";
			hashtable["dataFormat"] = "";
			hashtable["id"] = Guid.NewGuid().ToString().Replace("-", "_");
			hashtable["containerBackgroundColor"] = "";
			hashtable["containerBackgroundOpacity"] = "";
			this.__CONFIG__["params"] = hashtable;
			this.SetParamsMap();
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000029A2 File Offset: 0x00000BA2
		private static int boolToNum(bool value)
		{
			if (!value)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000029AC File Offset: 0x00000BAC
		private string GetChartParameter(string setting)
		{
			if (((Hashtable)this.__CONFIG__["params"]).ContainsKey(setting))
			{
				return ((Hashtable)this.__CONFIG__["params"])[setting].ToString();
			}
			return null;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000029F8 File Offset: 0x00000BF8
		private string fc_encodeJSON(Hashtable json, bool enclosed)
		{
			string text = "";
			foreach (object obj in json)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (dictionaryEntry.Value.ToString().Trim() != "")
				{
					string text2 = dictionaryEntry.Key.ToString();
					string text3 = dictionaryEntry.Value.ToString();
					if (text2.ToLower().Equals("datasource"))
					{
						text3.Replace("\n\r", "");
						if (!text3.StartsWith("{") || !text3.EndsWith("}"))
						{
							text3 = "\"" + text3 + "\"";
						}
					}
					else
					{
						text3 = "\"" + text3 + "\"";
					}
					text = string.Concat(new string[]
					{
						text,
						Environment.NewLine,
						"\"",
						text2,
						"\" : ",
						text3,
						", "
					});
				}
				else if (dictionaryEntry.Key.ToString().Equals("renderAt"))
				{
					text = string.Concat(new string[]
					{
						text,
						Environment.NewLine,
						"\"renderAt\" : \"",
						json["id"].ToString(),
						"_div\", "
					});
				}
			}
			if (text.EndsWith(","))
			{
				text = text.Remove(text.Length - 1);
			}
			if (enclosed)
			{
				text = "{" + text + Environment.NewLine + "}";
			}
			return text;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002BE4 File Offset: 0x00000DE4
		private Hashtable GetConfigurationGroup(string setting)
		{
			if (this.__CONFIG__.ContainsKey(setting))
			{
				return (Hashtable)this.__CONFIG__[setting];
			}
			return null;
		}

		// Token: 0x04000001 RID: 1
		private Hashtable __CONFIG__;

		// Token: 0x04000002 RID: 2
		private static Hashtable __PARAMMAP__;

		// Token: 0x02000003 RID: 3
		public enum ChartParameter
		{
			// Token: 0x04000004 RID: 4
			chartType,
			// Token: 0x04000005 RID: 5
			chartId,
			// Token: 0x04000006 RID: 6
			chartWidth,
			// Token: 0x04000007 RID: 7
			chartHeight,
			// Token: 0x04000008 RID: 8
			dataFormat,
			// Token: 0x04000009 RID: 9
			dataSource,
			// Token: 0x0400000A RID: 10
			renderAt,
			// Token: 0x0400000B RID: 11
			bgColor,
			// Token: 0x0400000C RID: 12
			bgOpacity
		}

		// Token: 0x02000004 RID: 4
		public enum DataFormat
		{
			// Token: 0x0400000E RID: 14
			json,
			// Token: 0x0400000F RID: 15
			jsonurl,
			// Token: 0x04000010 RID: 16
			xml,
			// Token: 0x04000011 RID: 17
			xmlurl,
			// Token: 0x04000012 RID: 18
			csv
		}
	}
}

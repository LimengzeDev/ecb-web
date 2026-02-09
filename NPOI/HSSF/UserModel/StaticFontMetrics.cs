using System;
using System.Collections;
using System.Configuration;
using System.Drawing;
using System.IO;
using NPOI.Util.Collections;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020003BC RID: 956
	internal class StaticFontMetrics
	{
		// Token: 0x0600263D RID: 9789 RVA: 0x0007A1DC File Offset: 0x000783DC
		public static FontDetails GetFontDetails(Font font)
		{
			if (StaticFontMetrics.fontMetricsProps == null)
			{
				Stream stream = null;
				try
				{
					StaticFontMetrics.fontMetricsProps = new Properties();
					string text = null;
					try
					{
						text = ConfigurationManager.AppSettings["font.metrics.filename"];
					}
					catch (Exception)
					{
					}
					if (text != null)
					{
						if (!File.Exists(text))
						{
							throw new FileNotFoundException("font_metrics.properties not found at path " + Path.GetFullPath(text));
						}
						stream = typeof(StaticFontMetrics).Assembly.GetManifestResourceStream("font_metrics.properties");
					}
					else
					{
						stream = typeof(StaticFontMetrics).Assembly.GetManifestResourceStream("font_metrics.properties");
						if (stream == null)
						{
							throw new FileNotFoundException("font_metrics.properties not found in classpath");
						}
					}
					StaticFontMetrics.fontMetricsProps.Load(stream);
				}
				catch (IOException ex)
				{
					throw new Exception("Could not Load font metrics: " + ex.Message);
				}
				finally
				{
					if (stream != null)
					{
						try
						{
							stream.Close();
						}
						catch (IOException)
						{
						}
					}
				}
			}
			string text2 = font.FontFamily.Name;
			string text3 = "";
			if (font.Bold)
			{
				text3 += "bold";
			}
			if (font.Italic)
			{
				text3 += "italic";
			}
			if (StaticFontMetrics.fontMetricsProps[FontDetails.BuildFontHeightProperty(text2)] == null && StaticFontMetrics.fontMetricsProps[FontDetails.BuildFontHeightProperty(text2 + "." + text3)] != null)
			{
				text2 = text2 + "." + text3;
			}
			if (StaticFontMetrics.fontDetailsMap[text2] == null)
			{
				FontDetails fontDetails = FontDetails.Create(text2, StaticFontMetrics.fontMetricsProps);
				StaticFontMetrics.fontDetailsMap[text2] = fontDetails;
				return fontDetails;
			}
			return (FontDetails)StaticFontMetrics.fontDetailsMap[text2];
		}

		// Token: 0x0400128C RID: 4748
		private const string FONT_METRICS_PROPERTIES_FILE_NAME = "font_metrics.properties";

		// Token: 0x0400128D RID: 4749
		private static Properties fontMetricsProps;

		// Token: 0x0400128E RID: 4750
		private static Hashtable fontDetailsMap = new Hashtable();
	}
}

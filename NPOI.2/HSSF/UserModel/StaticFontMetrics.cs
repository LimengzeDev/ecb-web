using System;
using System.Collections;
using System.Configuration;
using System.Drawing;
using System.IO;
using NPOI.Util.Collections;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000201 RID: 513
	internal class StaticFontMetrics
	{
		// Token: 0x06001265 RID: 4709 RVA: 0x0002F968 File Offset: 0x0002DB68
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
						text = ConfigurationSettings.AppSettings["font.metrics.filename"];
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
						stream = new MemoryStream(Resource1.font_metrics);
					}
					else
					{
						stream = new MemoryStream(Resource1.font_metrics);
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

		// Token: 0x04000822 RID: 2082
		private static Properties fontMetricsProps;

		// Token: 0x04000823 RID: 2083
		private static Hashtable fontDetailsMap = new Hashtable();
	}
}

using System;
using System.Configuration;
using System.Globalization;

namespace NPOI.Util
{
	// Token: 0x0200059A RID: 1434
	public class SystemOutLogger : POILogger
	{
		// Token: 0x06003117 RID: 12567 RVA: 0x0009F594 File Offset: 0x0009D794
		public override void Initialize(string cat)
		{
			this._cat = cat;
		}

		// Token: 0x06003118 RID: 12568 RVA: 0x0009F59D File Offset: 0x0009D79D
		public override void Log(int level, object obj1)
		{
			this.Log(level, obj1, null);
		}

		// Token: 0x06003119 RID: 12569 RVA: 0x0009F5A8 File Offset: 0x0009D7A8
		public override void Log(int level, object obj1, Exception exception)
		{
			if (this.Check(level))
			{
				Console.WriteLine(string.Concat(new object[]
				{
					"[",
					this._cat,
					"] ",
					obj1
				}));
				if (exception != null)
				{
					Console.Write(exception.StackTrace);
				}
			}
		}

		// Token: 0x0600311A RID: 12570 RVA: 0x0009F5FC File Offset: 0x0009D7FC
		public override bool Check(int level)
		{
			int num;
			try
			{
				string text = ConfigurationManager.AppSettings["poi.log.level"];
				if (string.IsNullOrEmpty(text))
				{
					text = 5.ToString(CultureInfo.InvariantCulture);
				}
				num = int.Parse(text, CultureInfo.InvariantCulture);
			}
			catch (Exception)
			{
				num = 1;
			}
			return level >= num;
		}

		// Token: 0x04001818 RID: 6168
		private string _cat;
	}
}
